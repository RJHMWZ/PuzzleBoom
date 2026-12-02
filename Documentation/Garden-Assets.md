# Sunny garden assets

The new production background was generated with the built-in image_gen tool, then reduced to 512 ? 768 JPEG for import. Workspace asset: Assets/Art/Textures/Garden.jpg (18,820 source bytes). Unity uses Android ASTC 6?6, no mipmaps, clamp wrapping and a non-readable texture. A screen-space sampler in BluzzleBackground.shader keeps the artwork fixed behind the playable board.

Final image prompt:

> Create a finished portrait 2:3 background illustration for a sunny garden mobile puzzle game for mature women in North America. Warm ivory almost blank center taking up 85% of the image. Tiny tasteful soft sage botanical leaves and a few chamomile flowers at the extreme bottom corners and outer edges only. Premium restrained gouache editorial illustration, soft daylight, warm calm welcoming. No text, no logo, no frame, no game UI, no character, no dark color, no objects in center. Large clean negative space for readable puzzle UI.

Other theme assets:

- Assets/Audio/Music/garden.wav: original synthesized 16-second pentatonic loop, mono 24 kHz; Unity imports Vorbis at quality 0.32. The only music track loaded by GameTuning.
- Assets/Art/Fonts/Garden Sans SDF.asset: Liberation Sans, static 512 ? 512 ASCII atlas. Font license remains with the source font in Assets/TextMesh Pro/Fonts.
- Assets/Art/Materials/Block.mat: brighter ambient lighting, restrained sheen and warm reflected colours. Existing beveled meshes avoid per-block texture files.
- Assets/Art/Materials/Background.mat: botanical background texture and warm cream theme.

Build entry: Bluzzle > Build Android produces Builds/Bluzzle-Garden.apk, IL2CPP ARM64, non-development, managed stripping Medium and engine stripping. No advertising/analytics SDK was added.

The deletion audit in Verification/garden-assets.txt records source asset bytes and the exact removed paths. Reference APKs outside Resources would not ordinarily count toward a player build; their removal reduces the workspace, not necessarily the APK. Actual build size is reported separately after a successful build.

Launcher icon: Assets/Art/Textures/GardenIcon.png, 512 ? 512. Generated with the built-in image_gen tool and assigned to default and Android launcher icon slots. The large original remains outside the project.

Final launcher icon prompt:

> Use case: logo-brand. Asset type: production square Android mobile puzzle app launcher icon. A premium friendly casual puzzle game for women aged 45+ in Europe and North America, sunny garden theme. Full bleed soft sage green background, no rounded outer border (Android will mask). Center a simple bold recognizable arrangement of four smooth gently beveled ceramic puzzle blocks, warm coral, honey gold, soft teal and lilac, arranged compactly as a 2x2 with very small gaps and a slight playful offset. A single small tasteful white chamomile flower with golden center tucked at the upper right of the blocks. Soft daylight, restrained clay 3D illustration, clear silhouette and high legibility at tiny sizes, elegant and warm, not childish, no face, no character, no text, no typography, no watermark, no dark background. Keep all important art inside center 70 percent for adaptive masking. Square composition.

Verified Android release: Builds/Bluzzle-Garden.apk, 22,634,420 bytes (22.63 MB / 21.59 MiB), ARM64 only, zero build errors or warnings. Full result and SHA256: Verification/garden-build.txt. This is the actual APK file length, distinct from Unity BuildReport totals that also account for other build outputs. No device installation was performed in this task.
