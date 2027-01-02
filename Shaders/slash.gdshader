shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

// Crescent that is drawn along the path of the blade, then burns away behind it.
// Meant for one particle on a QuadMesh: the particle's lifetime drives the animation
// and its Angle sets the tilt (0 = straight down).

uniform vec4 core_color : source_color = vec4(1.0, 0.98, 0.92, 1.0);
uniform vec4 edge_color : source_color = vec4(0.55, 0.66, 0.82, 1.0);
uniform float brightness : hint_range(0.0, 8.0) = 1.6;
uniform float thickness : hint_range(0.02, 0.6) = 0.26;
// Part of the lifetime spent drawing the arc
uniform float sweep_time : hint_range(0.05, 1.0) = 0.3;
// Part of the lifetime after which the arc starts to disappear
uniform float fade_start : hint_range(0.0, 0.95) = 0.25;
// Metres the arc is pulled towards the camera, so it isn't buried in the body
uniform float camera_offset = 0.2;

varying float progress;

const float RADIUS = 1.5;
const float HALF_ANGLE = 0.68;

float hash(float n) {
	return fract(sin(n * 127.1) * 43758.5453);
}

// Smooth 1D noise, gives the streaks that run along the arc
float streaks(float x) {
	float i = floor(x);
	return mix(hash(i), hash(i + 1.0), smoothstep(0.0, 1.0, fract(x)));
}

void vertex() {
	progress = INSTANCE_CUSTOM.y;

	// Face the camera, tilted by the particle's angle
	float c = cos(INSTANCE_CUSTOM.x);
	float s = sin(INSTANCE_CUSTOM.x);
	vec2 corner = mat2(vec2(c, s), vec2(-s, c)) * VERTEX.xy * length(MODEL_MATRIX[0].xyz);
	vec3 center = (VIEW_MATRIX * vec4(MODEL_MATRIX[3].xyz, 1.0)).xyz;
	center.z += camera_offset;
	POSITION = PROJECTION_MATRIX * vec4(center + vec3(corner, 0.0), 1.0);
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	p.x += RADIUS - 0.2;   // the middle of the arc passes just right of the centre

	float along = atan(p.y, p.x) / HALF_ANGLE * 0.5 + 0.5;   // 0 = top, 1 = bottom
	float taper = max(1.0 - pow(abs(along * 2.0 - 1.0), 2.0), 0.0);

	float sweep = clamp(progress / sweep_time, 0.0, 1.0);
	float head = 1.0 - pow(1.0 - sweep, 2.0);
	float fade = clamp((progress - fade_start) / (1.0 - fade_start), 0.0, 1.0);

	// 0 on the sharp outer edge, 1 on the soft inner one. Thins out while fading.
	float width = thickness * taper * mix(1.0, 0.35, fade);
	float across = (RADIUS - length(p)) / max(width, 0.001);
	float shape = step(0.0, across) * clamp(1.0 - across, 0.0, 1.0);

	// Drawn up to the head, then erased from the top with a ragged end
	float ragged = streaks(across * 5.0 + 3.0) * 0.45;
	float drawn = step(along, head * 1.05);
	float kept = smoothstep(fade * 1.5 - 0.2, fade * 1.5, along + ragged);

	float core = smoothstep(0.55, 0.95, shape);
	float glow = shape * mix(0.55, 1.0, streaks(across * 7.0));

	ALBEDO = mix(edge_color.rgb, core_color.rgb, core) * brightness;
	ALPHA = clamp(glow + core, 0.0, 1.0) * drawn * kept * (1.0 - fade * fade);
}
