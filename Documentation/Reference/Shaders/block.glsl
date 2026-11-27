// Bluzzle's blocks (board, tray, previews, particles): the engine's lighting and shadows on the
// painted bevel shades (MakeBlockModel), plus the shine an orthographic camera can't produce by
// itself. With uGloss, uRim, uGlint.z, uEmission, uFlash and uDim at 0 it looks exactly like the engine's own shader.
//  - Gloss: a soft band of reflected "softbox" light across the upward faces. It is added white
//    (specular keeps the light's colour) and placed by where the pixel is on the block, since
//    every pixel of a flat face sees the same light and view directions.
//  - Rim: Fresnel (Schlick) reflection of a tiny fake environment, sky above and the theme's
//    glow below: faces seen at a grazing angle pick up the scene's colour.
//  - Glint: a narrow bright stripe in world space that the game sweeps across the board or tray.
// One material for every block: its params are the board's look; what differs per block (tray, gold, matte,
// tiles, glowing particles, a flashing block) is an instance uniform each node sets (the game's Wear).
shader_type mesh;
#include "wlw/common.glsl"
#include "wlw/lighting.glsl"
#include "wlw/shadows.glsl"

instance uniform float uGloss;  // the band's strength (0 = none)
uniform vec2 uBand;    // x: its distance from the block's centre towards the top-left corner, y: its width
instance uniform float uRim;    // Fresnel reflection strength (0 = none)
uniform vec3 uSky;     // what the rim reflects from above...
uniform vec3 uGround;  // ...and from below (the theme's glow)
instance uniform vec4 uGlint;   // x: the stripe's position along kGlintAxis (world), y: its half width, z: strength
instance uniform float uEmission;  // light of its own (0 = none): above the glow's threshold it blooms
instance uniform vec3 uEmissionColor;  // that light's colour; black = the block's own colour
instance uniform float uFlash;  // white added on top: a cleared block flashing (0 = none)
instance uniform float uDim;    // darker by this much (0 = none): the board around a charging clear

// The glint stripe leans like "/" and moves left to right: positions are measured along this axis.
// Twin: kGlintAxis in bluzzle_app.cpp.
const vec2 kGlintAxis = vec2(0.894427, -0.447214);  // normalize(1, -0.5)

// The usual transform, and in vUV where this point is on its block, rotation-free: its offset from
// the block's centre in world x / y, in block sizes (-0.5..0.5 across a face). Tray pieces spin
// about z, so the band stays put relative to the sun however the piece is turned.
void vertex() {
  highp vec4 world_pos = WorldPosition(aPos);
  highp vec3 center = WorldPosition(vec3(0.0)).xyz;
  highp float size = length(WorldPosition(vec3(1.0, 0.0, 0.0)).xyz - center);
  gl_Position = uViewProjection * world_pos;
  vWorldPos = world_pos.xyz;
  vNormal = WorldNormal(aNormal);
  vUV = (world_pos.xy - center.xy) / max(size, 1e-4);
  vColor = uInstanced ? aColor * aInstanceTint : aColor;
}

void fragment() {
  vec3 n = normalize(vNormal);
  vec3 v = ViewDirection(vWorldPos);
  float shadow = SceneShadow(vWorldPos, n);
  vec3 color = vColor.rgb * SceneLighting(vWorldPos, n, v, 64.0, shadow);
  // How much of the sun reaches here, 0..1 (SceneShadow bottoms out at 1 - strength): the shine is
  // a reflection of the light, so it fades in shadow.
  float sun = Saturate((shadow - (1.0 - uShadowStrength)) / max(uShadowStrength, 0.001));
  float upward = smoothstep(0.3, 0.95, n.z);

  // Rim: a grazing view reflects more (Schlick, F0 = 0.04 for plastic). The reflected ray picks a
  // colour from the fake environment: the theme's glow below, the sky above.
  float fresnel = 0.04 + 0.96 * pow(1.0 - Saturate(dot(n, v)), 5.0);
  vec3 reflected = reflect(-v, n);
  vec3 environment = mix(uGround, uSky, smoothstep(-0.3, 0.5, reflected.z));
  color = mix(color, environment, Saturate(fresnel * uRim));

  // Gloss: a soft band running top-right to bottom-left, set towards the top-left corner (where
  // the sun comes from), plus a faint wide sheen over that half.
  float across = dot(vUV, vec2(-0.707107, 0.707107));  // + towards the top-left corner
  float band = exp(-pow((across - uBand.x) / max(uBand.y, 0.001), 2.0));
  float sheen = 0.25 * smoothstep(-0.2, 0.5, across);
  color += vec3(1.0, 0.98, 0.94) * uGloss * (band + sheen) * upward * mix(0.3, 1.0, sun);

  // Glint: the sweeping stripe, strongest on the faces that look up.
  float along = dot(vWorldPos.xy, kGlintAxis);
  float glint = exp(-pow((along - uGlint.x) / max(uGlint.y, 0.001), 2.0));
  color += vec3(1.0, 0.98, 0.92) * uGlint.z * glint * mix(0.5, 1.0, upward);

  color *= 1.0 - uDim;

  // Emission: the golden block's inner light (amber, while the block stays pale), the sparks' own
  // colours (lit or not, in shadow or not).
  vec3 emission_color = any(greaterThan(uEmissionColor, vec3(0.0))) ? uEmissionColor : vColor.rgb;
  color += emission_color * uEmission;
  color += vec3(uFlash);

  FragColor = vec4(color, 1.0);
}
