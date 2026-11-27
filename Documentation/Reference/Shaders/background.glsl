// Bluzzle's backdrop, drawn on the floor plane under everything (BluzzleApp::floor_): a vertical
// gradient across the screen, a soft pool of light behind the board, a vignette, the sun's shadows,
// and dithering against banding. Colours come from the theme (bluzzle_palette.h).
shader_type mesh;
#include "wlw/shadows.glsl"

uniform vec3 uTop;     // the gradient at the top of the screen...
uniform vec3 uBottom;  // ...and at the bottom
uniform vec3 uGlow;    // the light pool's colour at its centre
uniform vec4 uPool;    // xy: the pool's centre (world), zw: its radii (world units)

void fragment() {
  // The gradient runs up the screen, not across the tilted floor: the floor point's screen height.
  highp vec4 clip = uViewProjection * vec4(vWorldPos, 1.0);
  vec2 screen = clip.xy / clip.w;  // -1..1
  vec3 color = mix(uBottom, uTop, smoothstep(-1.0, 1.0, screen.y));

  // The pool lies on the floor (it moves with the board when the screen shakes), a gaussian falloff.
  vec2 d = (vWorldPos.xy - uPool.xy) / uPool.zw;
  color = mix(color, uGlow, exp(-2.0 * dot(d, d)));

  // Corners a little darker: the eye goes to the middle.
  color *= 1.0 - 0.35 * smoothstep(0.7, 1.6, length(screen * vec2(1.0, 0.75)));

  // Unlit (the theme's colours show exactly), only darkened by the sun's shadows: a "shadow catcher".
  // SceneShadow is 1 - the sun's shadow strength in full shadow; at 0.6 of it a shadow here is as dark
  // as on a lit surface, where the ambient and the fill light still reach.
  color *= mix(1.0, SceneShadow(vWorldPos, normalize(vNormal)), 0.6);

  // A dark gradient over a tall screen moves one 8-bit step every ~80 pixels: visible bands. Noise
  // of +-1 step (two random numbers added: a triangle-shaped spread) turns the edges into grain the
  // eye averages away.
  highp vec2 p = gl_FragCoord.xy;
  highp float a = fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
  highp float b = fract(sin(dot(p, vec2(39.3468, 11.1351))) * 24634.6345);
  color += (a + b - 1.0) / 255.0;

  FragColor = vec4(color, 1.0);
}
