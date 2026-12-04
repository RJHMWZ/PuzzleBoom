var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i576 = root || request.c( 'UnityEngine.JointSpring' )
  var i577 = data
  i576.spring = i577[0]
  i576.damper = i577[1]
  i576.targetPosition = i577[2]
  return i576
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i578 = root || request.c( 'UnityEngine.JointMotor' )
  var i579 = data
  i578.m_TargetVelocity = i579[0]
  i578.m_Force = i579[1]
  i578.m_FreeSpin = i579[2]
  return i578
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i580 = root || request.c( 'UnityEngine.JointLimits' )
  var i581 = data
  i580.m_Min = i581[0]
  i580.m_Max = i581[1]
  i580.m_Bounciness = i581[2]
  i580.m_BounceMinVelocity = i581[3]
  i580.m_ContactDistance = i581[4]
  i580.minBounce = i581[5]
  i580.maxBounce = i581[6]
  return i580
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i582 = root || request.c( 'UnityEngine.JointDrive' )
  var i583 = data
  i582.m_PositionSpring = i583[0]
  i582.m_PositionDamper = i583[1]
  i582.m_MaximumForce = i583[2]
  i582.m_UseAcceleration = i583[3]
  return i582
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i584 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i585 = data
  i584.m_Spring = i585[0]
  i584.m_Damper = i585[1]
  return i584
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i586 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i587 = data
  i586.m_Limit = i587[0]
  i586.m_Bounciness = i587[1]
  i586.m_ContactDistance = i587[2]
  return i586
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i588 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i589 = data
  i588.m_ExtremumSlip = i589[0]
  i588.m_ExtremumValue = i589[1]
  i588.m_AsymptoteSlip = i589[2]
  i588.m_AsymptoteValue = i589[3]
  i588.m_Stiffness = i589[4]
  return i588
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i590 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i591 = data
  i590.m_LowerAngle = i591[0]
  i590.m_UpperAngle = i591[1]
  return i590
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i592 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i593 = data
  i592.m_MotorSpeed = i593[0]
  i592.m_MaximumMotorTorque = i593[1]
  return i592
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i594 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i595 = data
  i594.m_DampingRatio = i595[0]
  i594.m_Frequency = i595[1]
  i594.m_Angle = i595[2]
  return i594
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i596 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i597 = data
  i596.m_LowerTranslation = i597[0]
  i596.m_UpperTranslation = i597[1]
  return i596
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i598 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i599 = data
  i598.name = i599[0]
  i598.halfPrecision = !!i599[1]
  i598.useSimplification = !!i599[2]
  i598.useUInt32IndexFormat = !!i599[3]
  i598.vertexCount = i599[4]
  i598.aabb = i599[5]
  var i601 = i599[6]
  var i600 = []
  for(var i = 0; i < i601.length; i += 1) {
    i600.push( !!i601[i + 0] );
  }
  i598.streams = i600
  i598.vertices = i599[7]
  var i603 = i599[8]
  var i602 = []
  for(var i = 0; i < i603.length; i += 1) {
    i602.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i603[i + 0]) );
  }
  i598.subMeshes = i602
  var i605 = i599[9]
  var i604 = []
  for(var i = 0; i < i605.length; i += 16) {
    i604.push( new pc.Mat4().setData(i605[i + 0], i605[i + 1], i605[i + 2], i605[i + 3],  i605[i + 4], i605[i + 5], i605[i + 6], i605[i + 7],  i605[i + 8], i605[i + 9], i605[i + 10], i605[i + 11],  i605[i + 12], i605[i + 13], i605[i + 14], i605[i + 15]) );
  }
  i598.bindposes = i604
  var i607 = i599[10]
  var i606 = []
  for(var i = 0; i < i607.length; i += 1) {
    i606.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i607[i + 0]) );
  }
  i598.blendShapes = i606
  return i598
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i612 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i613 = data
  i612.triangles = i613[0]
  return i612
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i618 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i619 = data
  i618.name = i619[0]
  var i621 = i619[1]
  var i620 = []
  for(var i = 0; i < i621.length; i += 1) {
    i620.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i621[i + 0]) );
  }
  i618.frames = i620
  return i618
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i622 = root || new pc.UnityMaterial()
  var i623 = data
  i622.name = i623[0]
  request.r(i623[1], i623[2], 0, i622, 'shader')
  i622.renderQueue = i623[3]
  i622.enableInstancing = !!i623[4]
  var i625 = i623[5]
  var i624 = []
  for(var i = 0; i < i625.length; i += 1) {
    i624.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i625[i + 0]) );
  }
  i622.floatParameters = i624
  var i627 = i623[6]
  var i626 = []
  for(var i = 0; i < i627.length; i += 1) {
    i626.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i627[i + 0]) );
  }
  i622.colorParameters = i626
  var i629 = i623[7]
  var i628 = []
  for(var i = 0; i < i629.length; i += 1) {
    i628.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i629[i + 0]) );
  }
  i622.vectorParameters = i628
  var i631 = i623[8]
  var i630 = []
  for(var i = 0; i < i631.length; i += 1) {
    i630.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i631[i + 0]) );
  }
  i622.textureParameters = i630
  var i633 = i623[9]
  var i632 = []
  for(var i = 0; i < i633.length; i += 1) {
    i632.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i633[i + 0]) );
  }
  i622.materialFlags = i632
  return i622
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i636 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i637 = data
  i636.name = i637[0]
  i636.value = i637[1]
  return i636
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i640 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i641 = data
  i640.name = i641[0]
  i640.value = new pc.Color(i641[1], i641[2], i641[3], i641[4])
  return i640
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i644 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i645 = data
  i644.name = i645[0]
  i644.value = new pc.Vec4( i645[1], i645[2], i645[3], i645[4] )
  return i644
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i648 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i649 = data
  i648.name = i649[0]
  request.r(i649[1], i649[2], 0, i648, 'value')
  return i648
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i652 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i653 = data
  i652.name = i653[0]
  i652.enabled = !!i653[1]
  return i652
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i654 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i655 = data
  i654.name = i655[0]
  i654.width = i655[1]
  i654.height = i655[2]
  i654.mipmapCount = i655[3]
  i654.anisoLevel = i655[4]
  i654.filterMode = i655[5]
  i654.hdr = !!i655[6]
  i654.format = i655[7]
  i654.wrapMode = i655[8]
  i654.alphaIsTransparency = !!i655[9]
  i654.alphaSource = i655[10]
  i654.graphicsFormat = i655[11]
  i654.sRGBTexture = !!i655[12]
  i654.desiredColorSpace = i655[13]
  i654.wrapU = i655[14]
  i654.wrapV = i655[15]
  return i654
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i656 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i657 = data
  i656.name = i657[0]
  i656.index = i657[1]
  i656.startup = !!i657[2]
  return i656
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i658 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i659 = data
  i658.aspect = i659[0]
  i658.orthographic = !!i659[1]
  i658.orthographicSize = i659[2]
  i658.backgroundColor = new pc.Color(i659[3], i659[4], i659[5], i659[6])
  i658.nearClipPlane = i659[7]
  i658.farClipPlane = i659[8]
  i658.fieldOfView = i659[9]
  i658.depth = i659[10]
  i658.clearFlags = i659[11]
  i658.cullingMask = i659[12]
  i658.rect = i659[13]
  request.r(i659[14], i659[15], 0, i658, 'targetTexture')
  i658.usePhysicalProperties = !!i659[16]
  i658.focalLength = i659[17]
  i658.sensorSize = new pc.Vec2( i659[18], i659[19] )
  i658.lensShift = new pc.Vec2( i659[20], i659[21] )
  i658.gateFit = i659[22]
  i658.commandBufferCount = i659[23]
  i658.cameraType = i659[24]
  i658.enabled = !!i659[25]
  return i658
}

Deserializers["UnityEngine.Rendering.Universal.UniversalAdditionalCameraData"] = function (request, data, root) {
  var i660 = root || request.c( 'UnityEngine.Rendering.Universal.UniversalAdditionalCameraData' )
  var i661 = data
  i660.m_RenderShadows = !!i661[0]
  i660.m_RequiresDepthTextureOption = i661[1]
  i660.m_RequiresOpaqueTextureOption = i661[2]
  i660.m_CameraType = i661[3]
  var i663 = i661[4]
  var i662 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Camera')))
  for(var i = 0; i < i663.length; i += 2) {
  request.r(i663[i + 0], i663[i + 1], 1, i662, '')
  }
  i660.m_Cameras = i662
  i660.m_RendererIndex = i661[5]
  i660.m_VolumeLayerMask = UnityEngine.LayerMask.FromIntegerValue( i661[6] )
  request.r(i661[7], i661[8], 0, i660, 'm_VolumeTrigger')
  i660.m_VolumeFrameworkUpdateModeOption = i661[9]
  i660.m_RenderPostProcessing = !!i661[10]
  i660.m_Antialiasing = i661[11]
  i660.m_AntialiasingQuality = i661[12]
  i660.m_StopNaN = !!i661[13]
  i660.m_Dithering = !!i661[14]
  i660.m_ClearDepth = !!i661[15]
  i660.m_AllowXRRendering = !!i661[16]
  i660.m_AllowHDROutput = !!i661[17]
  i660.m_UseScreenCoordOverride = !!i661[18]
  i660.m_ScreenSizeOverride = new pc.Vec4( i661[19], i661[20], i661[21], i661[22] )
  i660.m_ScreenCoordScaleBias = new pc.Vec4( i661[23], i661[24], i661[25], i661[26] )
  i660.m_RequiresDepthTexture = !!i661[27]
  i660.m_RequiresColorTexture = !!i661[28]
  i660.m_Version = i661[29]
  i660.m_TaaSettings = request.d('UnityEngine.Rendering.Universal.TemporalAA+Settings', i661[30], i660.m_TaaSettings)
  return i660
}

Deserializers["UnityEngine.Rendering.Universal.TemporalAA+Settings"] = function (request, data, root) {
  var i666 = root || request.c( 'UnityEngine.Rendering.Universal.TemporalAA+Settings' )
  var i667 = data
  i666.m_Quality = i667[0]
  i666.m_FrameInfluence = i667[1]
  i666.m_JitterScale = i667[2]
  i666.m_MipBias = i667[3]
  i666.m_VarianceClampScale = i667[4]
  i666.m_ContrastAdaptiveSharpening = i667[5]
  return i666
}

Deserializers["Bluzzle.Art.PortraitCamera"] = function (request, data, root) {
  var i668 = root || request.c( 'Bluzzle.Art.PortraitCamera' )
  var i669 = data
  request.r(i669[0], i669[1], 0, i668, 'profile')
  return i668
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i671 = data
  i670.name = i671[0]
  i670.tagId = i671[1]
  i670.enabled = !!i671[2]
  i670.isStatic = !!i671[3]
  i670.layer = i671[4]
  return i670
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i672 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i673 = data
  i672.type = i673[0]
  i672.color = new pc.Color(i673[1], i673[2], i673[3], i673[4])
  i672.cullingMask = i673[5]
  i672.intensity = i673[6]
  i672.range = i673[7]
  i672.spotAngle = i673[8]
  i672.shadows = i673[9]
  i672.shadowNormalBias = i673[10]
  i672.shadowBias = i673[11]
  i672.shadowStrength = i673[12]
  i672.shadowResolution = i673[13]
  i672.lightmapBakeType = i673[14]
  i672.renderMode = i673[15]
  request.r(i673[16], i673[17], 0, i672, 'cookie')
  i672.cookieSize = i673[18]
  i672.shadowNearPlane = i673[19]
  i672.occlusionMaskChannel = i673[20]
  i672.enabled = !!i673[21]
  return i672
}

Deserializers["UnityEngine.Rendering.Universal.UniversalAdditionalLightData"] = function (request, data, root) {
  var i674 = root || request.c( 'UnityEngine.Rendering.Universal.UniversalAdditionalLightData' )
  var i675 = data
  i674.m_Version = i675[0]
  i674.m_UsePipelineSettings = !!i675[1]
  i674.m_AdditionalLightsShadowResolutionTier = i675[2]
  i674.m_LightLayerMask = i675[3]
  i674.m_RenderingLayers = i675[4]
  i674.m_CustomShadowLayers = !!i675[5]
  i674.m_ShadowLayerMask = i675[6]
  i674.m_ShadowRenderingLayers = i675[7]
  i674.m_LightCookieSize = new pc.Vec2( i675[8], i675[9] )
  i674.m_LightCookieOffset = new pc.Vec2( i675[10], i675[11] )
  i674.m_SoftShadowQuality = i675[12]
  return i674
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i676 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i677 = data
  request.r(i677[0], i677[1], 0, i676, 'sharedMesh')
  return i676
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i678 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i679 = data
  request.r(i679[0], i679[1], 0, i678, 'additionalVertexStreams')
  i678.enabled = !!i679[2]
  request.r(i679[3], i679[4], 0, i678, 'sharedMaterial')
  var i681 = i679[5]
  var i680 = []
  for(var i = 0; i < i681.length; i += 2) {
  request.r(i681[i + 0], i681[i + 1], 2, i680, '')
  }
  i678.sharedMaterials = i680
  i678.receiveShadows = !!i679[6]
  i678.shadowCastingMode = i679[7]
  i678.sortingLayerID = i679[8]
  i678.sortingOrder = i679[9]
  i678.lightmapIndex = i679[10]
  i678.lightmapSceneIndex = i679[11]
  i678.lightmapScaleOffset = new pc.Vec4( i679[12], i679[13], i679[14], i679[15] )
  i678.lightProbeUsage = i679[16]
  i678.reflectionProbeUsage = i679[17]
  return i678
}

Deserializers["Bluzzle.Presentation.BluzzleSession"] = function (request, data, root) {
  var i684 = root || request.c( 'Bluzzle.Presentation.BluzzleSession' )
  var i685 = data
  request.r(i685[0], i685[1], 0, i684, 'tuning')
  request.r(i685[2], i685[3], 0, i684, 'scenePresentation')
  request.r(i685[4], i685[5], 0, i684, 'mainCamera')
  request.r(i685[6], i685[7], 0, i684, 'floor')
  return i684
}

Deserializers["Bluzzle.Presentation.ScenePresentation"] = function (request, data, root) {
  var i686 = root || request.c( 'Bluzzle.Presentation.ScenePresentation' )
  var i687 = data
  var i689 = i687[0]
  var i688 = new (System.Collections.Generic.List$1(Bridge.ns('Bluzzle.Presentation.ScenePresentation+Template')))
  for(var i = 0; i < i689.length; i += 1) {
    i688.add(request.d('Bluzzle.Presentation.ScenePresentation+Template', i689[i + 0]));
  }
  i686.templates = i688
  return i686
}

Deserializers["Bluzzle.Presentation.ScenePresentation+Template"] = function (request, data, root) {
  var i692 = root || request.c( 'Bluzzle.Presentation.ScenePresentation+Template' )
  var i693 = data
  i692.key = i693[0]
  request.r(i693[1], i693[2], 0, i692, 'root')
  var i695 = i693[3]
  var i694 = new (System.Collections.Generic.List$1(Bridge.ns('Bluzzle.Presentation.ScenePresentation+Node')))
  for(var i = 0; i < i695.length; i += 1) {
    i694.add(request.d('Bluzzle.Presentation.ScenePresentation+Node', i695[i + 0]));
  }
  i692.nodes = i694
  return i692
}

Deserializers["Bluzzle.Presentation.ScenePresentation+Node"] = function (request, data, root) {
  var i698 = root || request.c( 'Bluzzle.Presentation.ScenePresentation+Node' )
  var i699 = data
  request.r(i699[0], i699[1], 0, i698, 'source')
  i698.path = i699[2]
  i698.position = new pc.Vec3( i699[3], i699[4], i699[5] )
  i698.scale = new pc.Vec3( i699[6], i699[7], i699[8] )
  i698.rotation = new pc.Quat(i699[9], i699[10], i699[11], i699[12])
  i698.anchorMin = new pc.Vec2( i699[13], i699[14] )
  i698.anchorMax = new pc.Vec2( i699[15], i699[16] )
  i698.pivot = new pc.Vec2( i699[17], i699[18] )
  i698.size = new pc.Vec2( i699[19], i699[20] )
  i698.anchored = new pc.Vec2( i699[21], i699[22] )
  i698.color = new pc.Color(i699[23], i699[24], i699[25], i699[26])
  i698.bottom = new pc.Color(i699[27], i699[28], i699[29], i699[30])
  i698.fontSize = i699[31]
  i698.radius = i699[32]
  i698.text = i699[33]
  return i698
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i700 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i701 = data
  i700.pivot = new pc.Vec2( i701[0], i701[1] )
  i700.anchorMin = new pc.Vec2( i701[2], i701[3] )
  i700.anchorMax = new pc.Vec2( i701[4], i701[5] )
  i700.sizeDelta = new pc.Vec2( i701[6], i701[7] )
  i700.anchoredPosition3D = new pc.Vec3( i701[8], i701[9], i701[10] )
  i700.rotation = new pc.Quat(i701[11], i701[12], i701[13], i701[14])
  i700.scale = new pc.Vec3( i701[15], i701[16], i701[17] )
  return i700
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i702 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i703 = data
  i702.planeDistance = i703[0]
  i702.referencePixelsPerUnit = i703[1]
  i702.isFallbackOverlay = !!i703[2]
  i702.renderMode = i703[3]
  i702.renderOrder = i703[4]
  i702.sortingLayerName = i703[5]
  i702.sortingOrder = i703[6]
  i702.scaleFactor = i703[7]
  request.r(i703[8], i703[9], 0, i702, 'worldCamera')
  i702.overrideSorting = !!i703[10]
  i702.pixelPerfect = !!i703[11]
  i702.targetDisplay = i703[12]
  i702.overridePixelPerfect = !!i703[13]
  i702.enabled = !!i703[14]
  return i702
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i704 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i705 = data
  i704.m_UiScaleMode = i705[0]
  i704.m_ReferencePixelsPerUnit = i705[1]
  i704.m_ScaleFactor = i705[2]
  i704.m_ReferenceResolution = new pc.Vec2( i705[3], i705[4] )
  i704.m_ScreenMatchMode = i705[5]
  i704.m_MatchWidthOrHeight = i705[6]
  i704.m_PhysicalUnit = i705[7]
  i704.m_FallbackScreenDPI = i705[8]
  i704.m_DefaultSpriteDPI = i705[9]
  i704.m_DynamicPixelsPerUnit = i705[10]
  i704.m_PresetInfoIsWorld = !!i705[11]
  return i704
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i706 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i707 = data
  i706.cullTransparentMesh = !!i707[0]
  return i706
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i708 = root || request.c( 'UnityEngine.UI.Button' )
  var i709 = data
  i708.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i709[0], i708.m_OnClick)
  i708.m_Navigation = request.d('UnityEngine.UI.Navigation', i709[1], i708.m_Navigation)
  i708.m_Transition = i709[2]
  i708.m_Colors = request.d('UnityEngine.UI.ColorBlock', i709[3], i708.m_Colors)
  i708.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i709[4], i708.m_SpriteState)
  i708.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i709[5], i708.m_AnimationTriggers)
  i708.m_Interactable = !!i709[6]
  request.r(i709[7], i709[8], 0, i708, 'm_TargetGraphic')
  return i708
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i710 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i711 = data
  i710.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i711[0], i710.m_PersistentCalls)
  return i710
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i712 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i713 = data
  var i715 = i713[0]
  var i714 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i715.length; i += 1) {
    i714.add(request.d('UnityEngine.Events.PersistentCall', i715[i + 0]));
  }
  i712.m_Calls = i714
  return i712
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i718 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i719 = data
  request.r(i719[0], i719[1], 0, i718, 'm_Target')
  i718.m_TargetAssemblyTypeName = i719[2]
  i718.m_MethodName = i719[3]
  i718.m_Mode = i719[4]
  i718.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i719[5], i718.m_Arguments)
  i718.m_CallState = i719[6]
  return i718
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i720 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i721 = data
  i720.m_Mode = i721[0]
  i720.m_WrapAround = !!i721[1]
  request.r(i721[2], i721[3], 0, i720, 'm_SelectOnUp')
  request.r(i721[4], i721[5], 0, i720, 'm_SelectOnDown')
  request.r(i721[6], i721[7], 0, i720, 'm_SelectOnLeft')
  request.r(i721[8], i721[9], 0, i720, 'm_SelectOnRight')
  return i720
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i722 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i723 = data
  i722.m_NormalColor = new pc.Color(i723[0], i723[1], i723[2], i723[3])
  i722.m_HighlightedColor = new pc.Color(i723[4], i723[5], i723[6], i723[7])
  i722.m_PressedColor = new pc.Color(i723[8], i723[9], i723[10], i723[11])
  i722.m_SelectedColor = new pc.Color(i723[12], i723[13], i723[14], i723[15])
  i722.m_DisabledColor = new pc.Color(i723[16], i723[17], i723[18], i723[19])
  i722.m_ColorMultiplier = i723[20]
  i722.m_FadeDuration = i723[21]
  return i722
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i724 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i725 = data
  request.r(i725[0], i725[1], 0, i724, 'm_HighlightedSprite')
  request.r(i725[2], i725[3], 0, i724, 'm_PressedSprite')
  request.r(i725[4], i725[5], 0, i724, 'm_SelectedSprite')
  request.r(i725[6], i725[7], 0, i724, 'm_DisabledSprite')
  return i724
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i726 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i727 = data
  i726.m_NormalTrigger = i727[0]
  i726.m_HighlightedTrigger = i727[1]
  i726.m_PressedTrigger = i727[2]
  i726.m_SelectedTrigger = i727[3]
  i726.m_DisabledTrigger = i727[4]
  return i726
}

Deserializers["Bluzzle.Presentation.SoftGraphic"] = function (request, data, root) {
  var i728 = root || request.c( 'Bluzzle.Presentation.SoftGraphic' )
  var i729 = data
  i728.radius = i729[0]
  i728.bottom = new pc.Color(i729[1], i729[2], i729[3], i729[4])
  request.r(i729[5], i729[6], 0, i728, 'm_Material')
  i728.m_Maskable = !!i729[7]
  i728.m_Color = new pc.Color(i729[8], i729[9], i729[10], i729[11])
  i728.m_RaycastTarget = !!i729[12]
  i728.m_RaycastPadding = new pc.Vec4( i729[13], i729[14], i729[15], i729[16] )
  return i728
}

Deserializers["Bluzzle.Presentation.SymbolGraphic"] = function (request, data, root) {
  var i730 = root || request.c( 'Bluzzle.Presentation.SymbolGraphic' )
  var i731 = data
  i730.symbol = i731[0]
  request.r(i731[1], i731[2], 0, i730, 'm_Material')
  i730.m_Maskable = !!i731[3]
  i730.m_Color = new pc.Color(i731[4], i731[5], i731[6], i731[7])
  i730.m_RaycastTarget = !!i731[8]
  i730.m_RaycastPadding = new pc.Vec4( i731[9], i731[10], i731[11], i731[12] )
  return i730
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i732 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i733 = data
  i732.m_hasFontAssetChanged = !!i733[0]
  request.r(i733[1], i733[2], 0, i732, 'm_baseMaterial')
  i732.m_maskOffset = new pc.Vec4( i733[3], i733[4], i733[5], i733[6] )
  i732.m_text = i733[7]
  i732.m_isRightToLeft = !!i733[8]
  request.r(i733[9], i733[10], 0, i732, 'm_fontAsset')
  request.r(i733[11], i733[12], 0, i732, 'm_sharedMaterial')
  var i735 = i733[13]
  var i734 = []
  for(var i = 0; i < i735.length; i += 2) {
  request.r(i735[i + 0], i735[i + 1], 2, i734, '')
  }
  i732.m_fontSharedMaterials = i734
  request.r(i733[14], i733[15], 0, i732, 'm_fontMaterial')
  var i737 = i733[16]
  var i736 = []
  for(var i = 0; i < i737.length; i += 2) {
  request.r(i737[i + 0], i737[i + 1], 2, i736, '')
  }
  i732.m_fontMaterials = i736
  i732.m_fontColor32 = UnityEngine.Color32.ConstructColor(i733[17], i733[18], i733[19], i733[20])
  i732.m_fontColor = new pc.Color(i733[21], i733[22], i733[23], i733[24])
  i732.m_enableVertexGradient = !!i733[25]
  i732.m_colorMode = i733[26]
  i732.m_fontColorGradient = request.d('TMPro.VertexGradient', i733[27], i732.m_fontColorGradient)
  request.r(i733[28], i733[29], 0, i732, 'm_fontColorGradientPreset')
  request.r(i733[30], i733[31], 0, i732, 'm_spriteAsset')
  i732.m_tintAllSprites = !!i733[32]
  request.r(i733[33], i733[34], 0, i732, 'm_StyleSheet')
  i732.m_TextStyleHashCode = i733[35]
  i732.m_overrideHtmlColors = !!i733[36]
  i732.m_faceColor = UnityEngine.Color32.ConstructColor(i733[37], i733[38], i733[39], i733[40])
  i732.m_fontSize = i733[41]
  i732.m_fontSizeBase = i733[42]
  i732.m_fontWeight = i733[43]
  i732.m_enableAutoSizing = !!i733[44]
  i732.m_fontSizeMin = i733[45]
  i732.m_fontSizeMax = i733[46]
  i732.m_fontStyle = i733[47]
  i732.m_HorizontalAlignment = i733[48]
  i732.m_VerticalAlignment = i733[49]
  i732.m_textAlignment = i733[50]
  i732.m_characterSpacing = i733[51]
  i732.m_wordSpacing = i733[52]
  i732.m_lineSpacing = i733[53]
  i732.m_lineSpacingMax = i733[54]
  i732.m_paragraphSpacing = i733[55]
  i732.m_charWidthMaxAdj = i733[56]
  i732.m_enableWordWrapping = !!i733[57]
  i732.m_wordWrappingRatios = i733[58]
  i732.m_overflowMode = i733[59]
  request.r(i733[60], i733[61], 0, i732, 'm_linkedTextComponent')
  request.r(i733[62], i733[63], 0, i732, 'parentLinkedComponent')
  i732.m_enableKerning = !!i733[64]
  i732.m_enableExtraPadding = !!i733[65]
  i732.checkPaddingRequired = !!i733[66]
  i732.m_isRichText = !!i733[67]
  i732.m_parseCtrlCharacters = !!i733[68]
  i732.m_isOrthographic = !!i733[69]
  i732.m_isCullingEnabled = !!i733[70]
  i732.m_horizontalMapping = i733[71]
  i732.m_verticalMapping = i733[72]
  i732.m_uvLineOffset = i733[73]
  i732.m_geometrySortingOrder = i733[74]
  i732.m_IsTextObjectScaleStatic = !!i733[75]
  i732.m_VertexBufferAutoSizeReduction = !!i733[76]
  i732.m_useMaxVisibleDescender = !!i733[77]
  i732.m_pageToDisplay = i733[78]
  i732.m_margin = new pc.Vec4( i733[79], i733[80], i733[81], i733[82] )
  i732.m_isUsingLegacyAnimationComponent = !!i733[83]
  i732.m_isVolumetricText = !!i733[84]
  request.r(i733[85], i733[86], 0, i732, 'm_Material')
  i732.m_Maskable = !!i733[87]
  i732.m_Color = new pc.Color(i733[88], i733[89], i733[90], i733[91])
  i732.m_RaycastTarget = !!i733[92]
  i732.m_RaycastPadding = new pc.Vec4( i733[93], i733[94], i733[95], i733[96] )
  return i732
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i738 = root || request.c( 'TMPro.VertexGradient' )
  var i739 = data
  i738.topLeft = new pc.Color(i739[0], i739[1], i739[2], i739[3])
  i738.topRight = new pc.Color(i739[4], i739[5], i739[6], i739[7])
  i738.bottomLeft = new pc.Color(i739[8], i739[9], i739[10], i739[11])
  i738.bottomRight = new pc.Color(i739[12], i739[13], i739[14], i739[15])
  return i738
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i740 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i741 = data
  request.r(i741[0], i741[1], 0, i740, 'm_Texture')
  i740.m_UVRect = UnityEngine.Rect.MinMaxRect(i741[2], i741[3], i741[4], i741[5])
  request.r(i741[6], i741[7], 0, i740, 'm_Material')
  i740.m_Maskable = !!i741[8]
  i740.m_Color = new pc.Color(i741[9], i741[10], i741[11], i741[12])
  i740.m_RaycastTarget = !!i741[13]
  i740.m_RaycastPadding = new pc.Vec4( i741[14], i741[15], i741[16], i741[17] )
  return i740
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i742 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i743 = data
  i742.m_Alpha = i743[0]
  i742.m_Interactable = !!i743[1]
  i742.m_BlocksRaycasts = !!i743[2]
  i742.m_IgnoreParentGroups = !!i743[3]
  i742.enabled = !!i743[4]
  return i742
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i744 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i745 = data
  i744.ambientIntensity = i745[0]
  i744.reflectionIntensity = i745[1]
  i744.ambientMode = i745[2]
  i744.ambientLight = new pc.Color(i745[3], i745[4], i745[5], i745[6])
  i744.ambientSkyColor = new pc.Color(i745[7], i745[8], i745[9], i745[10])
  i744.ambientGroundColor = new pc.Color(i745[11], i745[12], i745[13], i745[14])
  i744.ambientEquatorColor = new pc.Color(i745[15], i745[16], i745[17], i745[18])
  i744.fogColor = new pc.Color(i745[19], i745[20], i745[21], i745[22])
  i744.fogEndDistance = i745[23]
  i744.fogStartDistance = i745[24]
  i744.fogDensity = i745[25]
  i744.fog = !!i745[26]
  request.r(i745[27], i745[28], 0, i744, 'skybox')
  i744.fogMode = i745[29]
  var i747 = i745[30]
  var i746 = []
  for(var i = 0; i < i747.length; i += 1) {
    i746.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i747[i + 0]) );
  }
  i744.lightmaps = i746
  i744.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i745[31], i744.lightProbes)
  i744.lightmapsMode = i745[32]
  i744.mixedBakeMode = i745[33]
  i744.environmentLightingMode = i745[34]
  i744.ambientProbe = new pc.SphericalHarmonicsL2(i745[35])
  i744.referenceAmbientProbe = new pc.SphericalHarmonicsL2(i745[36])
  i744.useReferenceAmbientProbe = !!i745[37]
  request.r(i745[38], i745[39], 0, i744, 'customReflection')
  request.r(i745[40], i745[41], 0, i744, 'defaultReflection')
  i744.defaultReflectionMode = i745[42]
  i744.defaultReflectionResolution = i745[43]
  i744.sunLightObjectId = i745[44]
  i744.pixelLightCount = i745[45]
  i744.defaultReflectionHDR = !!i745[46]
  i744.hasLightDataAsset = !!i745[47]
  i744.hasManualGenerate = !!i745[48]
  return i744
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i750 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i751 = data
  request.r(i751[0], i751[1], 0, i750, 'lightmapColor')
  request.r(i751[2], i751[3], 0, i750, 'lightmapDirection')
  request.r(i751[4], i751[5], 0, i750, 'shadowMask')
  return i750
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i752 = root || new UnityEngine.LightProbes()
  var i753 = data
  return i752
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i760 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i761 = data
  i760.m_IgnoreReversedGraphics = !!i761[0]
  i760.m_BlockingObjects = i761[1]
  i760.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i761[2] )
  return i760
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerCanvas"] = function (request, data, root) {
  var i762 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerCanvas' )
  var i763 = data
  request.r(i763[0], i763[1], 0, i762, 'panelPrefab')
  var i765 = i763[2]
  var i764 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Rendering.UI.DebugUIPrefabBundle')))
  for(var i = 0; i < i765.length; i += 1) {
    i764.add(request.d('UnityEngine.Rendering.UI.DebugUIPrefabBundle', i765[i + 0]));
  }
  i762.prefabs = i764
  return i762
}

Deserializers["UnityEngine.Rendering.UI.DebugUIPrefabBundle"] = function (request, data, root) {
  var i768 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIPrefabBundle' )
  var i769 = data
  i768.type = i769[0]
  request.r(i769[1], i769[2], 0, i768, 'prefab')
  return i768
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i770 = root || request.c( 'UnityEngine.UI.Image' )
  var i771 = data
  request.r(i771[0], i771[1], 0, i770, 'm_Sprite')
  i770.m_Type = i771[2]
  i770.m_PreserveAspect = !!i771[3]
  i770.m_FillCenter = !!i771[4]
  i770.m_FillMethod = i771[5]
  i770.m_FillAmount = i771[6]
  i770.m_FillClockwise = !!i771[7]
  i770.m_FillOrigin = i771[8]
  i770.m_UseSpriteMesh = !!i771[9]
  i770.m_PixelsPerUnitMultiplier = i771[10]
  request.r(i771[11], i771[12], 0, i770, 'm_Material')
  i770.m_Maskable = !!i771[13]
  i770.m_Color = new pc.Color(i771[14], i771[15], i771[16], i771[17])
  i770.m_RaycastTarget = !!i771[18]
  i770.m_RaycastPadding = new pc.Vec4( i771[19], i771[20], i771[21], i771[22] )
  return i770
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i772 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i773 = data
  i772.m_Spacing = i773[0]
  i772.m_ChildForceExpandWidth = !!i773[1]
  i772.m_ChildForceExpandHeight = !!i773[2]
  i772.m_ChildControlWidth = !!i773[3]
  i772.m_ChildControlHeight = !!i773[4]
  i772.m_ChildScaleWidth = !!i773[5]
  i772.m_ChildScaleHeight = !!i773[6]
  i772.m_ReverseArrangement = !!i773[7]
  i772.m_Padding = UnityEngine.RectOffset.FromPaddings(i773[8], i773[9], i773[10], i773[11])
  i772.m_ChildAlignment = i773[12]
  return i772
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i774 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i775 = data
  i774.m_HorizontalFit = i775[0]
  i774.m_VerticalFit = i775[1]
  return i774
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerContainer"] = function (request, data, root) {
  var i776 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerContainer' )
  var i777 = data
  request.r(i777[0], i777[1], 0, i776, 'contentHolder')
  return i776
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerPanel"] = function (request, data, root) {
  var i778 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerPanel' )
  var i779 = data
  request.r(i779[0], i779[1], 0, i778, 'nameLabel')
  request.r(i779[2], i779[3], 0, i778, 'scrollRect')
  request.r(i779[4], i779[5], 0, i778, 'viewport')
  request.r(i779[6], i779[7], 0, i778, 'Canvas')
  return i778
}

Deserializers["UnityEngine.UI.LayoutElement"] = function (request, data, root) {
  var i780 = root || request.c( 'UnityEngine.UI.LayoutElement' )
  var i781 = data
  i780.m_IgnoreLayout = !!i781[0]
  i780.m_MinWidth = i781[1]
  i780.m_MinHeight = i781[2]
  i780.m_PreferredWidth = i781[3]
  i780.m_PreferredHeight = i781[4]
  i780.m_FlexibleWidth = i781[5]
  i780.m_FlexibleHeight = i781[6]
  i780.m_LayoutPriority = i781[7]
  return i780
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i782 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i783 = data
  request.r(i783[0], i783[1], 0, i782, 'm_ObjectArgument')
  i782.m_ObjectArgumentAssemblyTypeName = i783[2]
  i782.m_IntArgument = i783[3]
  i782.m_FloatArgument = i783[4]
  i782.m_StringArgument = i783[5]
  i782.m_BoolArgument = !!i783[6]
  return i782
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i784 = root || request.c( 'UnityEngine.UI.Text' )
  var i785 = data
  i784.m_FontData = request.d('UnityEngine.UI.FontData', i785[0], i784.m_FontData)
  i784.m_Text = i785[1]
  request.r(i785[2], i785[3], 0, i784, 'm_Material')
  i784.m_Maskable = !!i785[4]
  i784.m_Color = new pc.Color(i785[5], i785[6], i785[7], i785[8])
  i784.m_RaycastTarget = !!i785[9]
  i784.m_RaycastPadding = new pc.Vec4( i785[10], i785[11], i785[12], i785[13] )
  return i784
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i786 = root || request.c( 'UnityEngine.UI.FontData' )
  var i787 = data
  request.r(i787[0], i787[1], 0, i786, 'm_Font')
  i786.m_FontSize = i787[2]
  i786.m_FontStyle = i787[3]
  i786.m_BestFit = !!i787[4]
  i786.m_MinSize = i787[5]
  i786.m_MaxSize = i787[6]
  i786.m_Alignment = i787[7]
  i786.m_AlignByGeometry = !!i787[8]
  i786.m_RichText = !!i787[9]
  i786.m_HorizontalOverflow = i787[10]
  i786.m_VerticalOverflow = i787[11]
  i786.m_LineSpacing = i787[12]
  return i786
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i788 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i789 = data
  request.r(i789[0], i789[1], 0, i788, 'm_Content')
  i788.m_Horizontal = !!i789[2]
  i788.m_Vertical = !!i789[3]
  i788.m_MovementType = i789[4]
  i788.m_Elasticity = i789[5]
  i788.m_Inertia = !!i789[6]
  i788.m_DecelerationRate = i789[7]
  i788.m_ScrollSensitivity = i789[8]
  request.r(i789[9], i789[10], 0, i788, 'm_Viewport')
  request.r(i789[11], i789[12], 0, i788, 'm_HorizontalScrollbar')
  request.r(i789[13], i789[14], 0, i788, 'm_VerticalScrollbar')
  i788.m_HorizontalScrollbarVisibility = i789[15]
  i788.m_VerticalScrollbarVisibility = i789[16]
  i788.m_HorizontalScrollbarSpacing = i789[17]
  i788.m_VerticalScrollbarSpacing = i789[18]
  i788.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i789[19], i788.m_OnValueChanged)
  return i788
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i790 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i791 = data
  i790.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i791[0], i790.m_PersistentCalls)
  return i790
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i792 = root || request.c( 'UnityEngine.UI.Mask' )
  var i793 = data
  i792.m_ShowMaskGraphic = !!i793[0]
  return i792
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i794 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i795 = data
  request.r(i795[0], i795[1], 0, i794, 'm_HandleRect')
  i794.m_Direction = i795[2]
  i794.m_Value = i795[3]
  i794.m_Size = i795[4]
  i794.m_NumberOfSteps = i795[5]
  i794.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i795[6], i794.m_OnValueChanged)
  i794.m_Navigation = request.d('UnityEngine.UI.Navigation', i795[7], i794.m_Navigation)
  i794.m_Transition = i795[8]
  i794.m_Colors = request.d('UnityEngine.UI.ColorBlock', i795[9], i794.m_Colors)
  i794.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i795[10], i794.m_SpriteState)
  i794.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i795[11], i794.m_AnimationTriggers)
  i794.m_Interactable = !!i795[12]
  request.r(i795[13], i795[14], 0, i794, 'm_TargetGraphic')
  return i794
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i796 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i797 = data
  i796.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i797[0], i796.m_PersistentCalls)
  return i796
}

Deserializers["UnityEngine.EventSystems.EventTrigger"] = function (request, data, root) {
  var i798 = root || request.c( 'UnityEngine.EventSystems.EventTrigger' )
  var i799 = data
  var i801 = i799[0]
  var i800 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.EventSystems.EventTrigger+Entry')))
  for(var i = 0; i < i801.length; i += 1) {
    i800.add(request.d('UnityEngine.EventSystems.EventTrigger+Entry', i801[i + 0]));
  }
  i798.m_Delegates = i800
  return i798
}

Deserializers["UnityEngine.EventSystems.EventTrigger+Entry"] = function (request, data, root) {
  var i804 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+Entry' )
  var i805 = data
  i804.eventID = i805[0]
  i804.callback = request.d('UnityEngine.EventSystems.EventTrigger+TriggerEvent', i805[1], i804.callback)
  return i804
}

Deserializers["UnityEngine.EventSystems.EventTrigger+TriggerEvent"] = function (request, data, root) {
  var i806 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+TriggerEvent' )
  var i807 = data
  i806.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i807[0], i806.m_PersistentCalls)
  return i806
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerValue"] = function (request, data, root) {
  var i808 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerValue' )
  var i809 = data
  request.r(i809[0], i809[1], 0, i808, 'nameLabel')
  request.r(i809[2], i809[3], 0, i808, 'valueLabel')
  i808.colorDefault = new pc.Color(i809[4], i809[5], i809[6], i809[7])
  i808.colorSelected = new pc.Color(i809[8], i809[9], i809[10], i809[11])
  return i808
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerToggle"] = function (request, data, root) {
  var i810 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerToggle' )
  var i811 = data
  request.r(i811[0], i811[1], 0, i810, 'nameLabel')
  request.r(i811[2], i811[3], 0, i810, 'valueToggle')
  request.r(i811[4], i811[5], 0, i810, 'checkmarkImage')
  i810.colorDefault = new pc.Color(i811[6], i811[7], i811[8], i811[9])
  i810.colorSelected = new pc.Color(i811[10], i811[11], i811[12], i811[13])
  return i810
}

Deserializers["UnityEngine.UI.Toggle"] = function (request, data, root) {
  var i812 = root || request.c( 'UnityEngine.UI.Toggle' )
  var i813 = data
  i812.toggleTransition = i813[0]
  request.r(i813[1], i813[2], 0, i812, 'graphic')
  i812.onValueChanged = request.d('UnityEngine.UI.Toggle+ToggleEvent', i813[3], i812.onValueChanged)
  request.r(i813[4], i813[5], 0, i812, 'm_Group')
  i812.m_IsOn = !!i813[6]
  i812.m_Navigation = request.d('UnityEngine.UI.Navigation', i813[7], i812.m_Navigation)
  i812.m_Transition = i813[8]
  i812.m_Colors = request.d('UnityEngine.UI.ColorBlock', i813[9], i812.m_Colors)
  i812.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i813[10], i812.m_SpriteState)
  i812.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i813[11], i812.m_AnimationTriggers)
  i812.m_Interactable = !!i813[12]
  request.r(i813[13], i813[14], 0, i812, 'm_TargetGraphic')
  return i812
}

Deserializers["UnityEngine.UI.Toggle+ToggleEvent"] = function (request, data, root) {
  var i814 = root || request.c( 'UnityEngine.UI.Toggle+ToggleEvent' )
  var i815 = data
  i814.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i815[0], i814.m_PersistentCalls)
  return i814
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerIntField"] = function (request, data, root) {
  var i816 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerIntField' )
  var i817 = data
  request.r(i817[0], i817[1], 0, i816, 'nameLabel')
  request.r(i817[2], i817[3], 0, i816, 'valueLabel')
  i816.colorDefault = new pc.Color(i817[4], i817[5], i817[6], i817[7])
  i816.colorSelected = new pc.Color(i817[8], i817[9], i817[10], i817[11])
  return i816
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerUIntField"] = function (request, data, root) {
  var i818 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerUIntField' )
  var i819 = data
  request.r(i819[0], i819[1], 0, i818, 'nameLabel')
  request.r(i819[2], i819[3], 0, i818, 'valueLabel')
  i818.colorDefault = new pc.Color(i819[4], i819[5], i819[6], i819[7])
  i818.colorSelected = new pc.Color(i819[8], i819[9], i819[10], i819[11])
  return i818
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerFloatField"] = function (request, data, root) {
  var i820 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerFloatField' )
  var i821 = data
  request.r(i821[0], i821[1], 0, i820, 'nameLabel')
  request.r(i821[2], i821[3], 0, i820, 'valueLabel')
  i820.colorDefault = new pc.Color(i821[4], i821[5], i821[6], i821[7])
  i820.colorSelected = new pc.Color(i821[8], i821[9], i821[10], i821[11])
  return i820
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerEnumField"] = function (request, data, root) {
  var i822 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerEnumField' )
  var i823 = data
  request.r(i823[0], i823[1], 0, i822, 'nextButtonText')
  request.r(i823[2], i823[3], 0, i822, 'previousButtonText')
  request.r(i823[4], i823[5], 0, i822, 'nameLabel')
  request.r(i823[6], i823[7], 0, i822, 'valueLabel')
  i822.colorDefault = new pc.Color(i823[8], i823[9], i823[10], i823[11])
  i822.colorSelected = new pc.Color(i823[12], i823[13], i823[14], i823[15])
  return i822
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerButton"] = function (request, data, root) {
  var i824 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerButton' )
  var i825 = data
  request.r(i825[0], i825[1], 0, i824, 'nameLabel')
  i824.colorDefault = new pc.Color(i825[2], i825[3], i825[4], i825[5])
  i824.colorSelected = new pc.Color(i825[6], i825[7], i825[8], i825[9])
  return i824
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerFoldout"] = function (request, data, root) {
  var i826 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerFoldout' )
  var i827 = data
  request.r(i827[0], i827[1], 0, i826, 'nameLabel')
  request.r(i827[2], i827[3], 0, i826, 'valueToggle')
  i826.colorDefault = new pc.Color(i827[4], i827[5], i827[6], i827[7])
  i826.colorSelected = new pc.Color(i827[8], i827[9], i827[10], i827[11])
  return i826
}

Deserializers["UnityEngine.Rendering.UI.UIFoldout"] = function (request, data, root) {
  var i828 = root || request.c( 'UnityEngine.Rendering.UI.UIFoldout' )
  var i829 = data
  request.r(i829[0], i829[1], 0, i828, 'content')
  request.r(i829[2], i829[3], 0, i828, 'arrowOpened')
  request.r(i829[4], i829[5], 0, i828, 'arrowClosed')
  i828.toggleTransition = i829[6]
  request.r(i829[7], i829[8], 0, i828, 'graphic')
  i828.onValueChanged = request.d('UnityEngine.UI.Toggle+ToggleEvent', i829[9], i828.onValueChanged)
  request.r(i829[10], i829[11], 0, i828, 'm_Group')
  i828.m_IsOn = !!i829[12]
  i828.m_Navigation = request.d('UnityEngine.UI.Navigation', i829[13], i828.m_Navigation)
  i828.m_Transition = i829[14]
  i828.m_Colors = request.d('UnityEngine.UI.ColorBlock', i829[15], i828.m_Colors)
  i828.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i829[16], i828.m_SpriteState)
  i828.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i829[17], i828.m_AnimationTriggers)
  i828.m_Interactable = !!i829[18]
  request.r(i829[19], i829[20], 0, i828, 'm_TargetGraphic')
  return i828
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerColor"] = function (request, data, root) {
  var i830 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerColor' )
  var i831 = data
  request.r(i831[0], i831[1], 0, i830, 'nameLabel')
  request.r(i831[2], i831[3], 0, i830, 'valueToggle')
  request.r(i831[4], i831[5], 0, i830, 'colorImage')
  request.r(i831[6], i831[7], 0, i830, 'fieldR')
  request.r(i831[8], i831[9], 0, i830, 'fieldG')
  request.r(i831[10], i831[11], 0, i830, 'fieldB')
  request.r(i831[12], i831[13], 0, i830, 'fieldA')
  i830.colorDefault = new pc.Color(i831[14], i831[15], i831[16], i831[17])
  i830.colorSelected = new pc.Color(i831[18], i831[19], i831[20], i831[21])
  return i830
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField"] = function (request, data, root) {
  var i832 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField' )
  var i833 = data
  request.r(i833[0], i833[1], 0, i832, 'nameLabel')
  request.r(i833[2], i833[3], 0, i832, 'valueLabel')
  i832.colorDefault = new pc.Color(i833[4], i833[5], i833[6], i833[7])
  i832.colorSelected = new pc.Color(i833[8], i833[9], i833[10], i833[11])
  return i832
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVector2"] = function (request, data, root) {
  var i834 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVector2' )
  var i835 = data
  request.r(i835[0], i835[1], 0, i834, 'nameLabel')
  request.r(i835[2], i835[3], 0, i834, 'valueToggle')
  request.r(i835[4], i835[5], 0, i834, 'fieldX')
  request.r(i835[6], i835[7], 0, i834, 'fieldY')
  i834.colorDefault = new pc.Color(i835[8], i835[9], i835[10], i835[11])
  i834.colorSelected = new pc.Color(i835[12], i835[13], i835[14], i835[15])
  return i834
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVector3"] = function (request, data, root) {
  var i836 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVector3' )
  var i837 = data
  request.r(i837[0], i837[1], 0, i836, 'nameLabel')
  request.r(i837[2], i837[3], 0, i836, 'valueToggle')
  request.r(i837[4], i837[5], 0, i836, 'fieldX')
  request.r(i837[6], i837[7], 0, i836, 'fieldY')
  request.r(i837[8], i837[9], 0, i836, 'fieldZ')
  i836.colorDefault = new pc.Color(i837[10], i837[11], i837[12], i837[13])
  i836.colorSelected = new pc.Color(i837[14], i837[15], i837[16], i837[17])
  return i836
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVector4"] = function (request, data, root) {
  var i838 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVector4' )
  var i839 = data
  request.r(i839[0], i839[1], 0, i838, 'nameLabel')
  request.r(i839[2], i839[3], 0, i838, 'valueToggle')
  request.r(i839[4], i839[5], 0, i838, 'fieldX')
  request.r(i839[6], i839[7], 0, i838, 'fieldY')
  request.r(i839[8], i839[9], 0, i838, 'fieldZ')
  request.r(i839[10], i839[11], 0, i838, 'fieldW')
  i838.colorDefault = new pc.Color(i839[12], i839[13], i839[14], i839[15])
  i838.colorSelected = new pc.Color(i839[16], i839[17], i839[18], i839[19])
  return i838
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVBox"] = function (request, data, root) {
  var i840 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVBox' )
  var i841 = data
  i840.colorDefault = new pc.Color(i841[0], i841[1], i841[2], i841[3])
  i840.colorSelected = new pc.Color(i841[4], i841[5], i841[6], i841[7])
  return i840
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i842 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i843 = data
  i842.m_Spacing = i843[0]
  i842.m_ChildForceExpandWidth = !!i843[1]
  i842.m_ChildForceExpandHeight = !!i843[2]
  i842.m_ChildControlWidth = !!i843[3]
  i842.m_ChildControlHeight = !!i843[4]
  i842.m_ChildScaleWidth = !!i843[5]
  i842.m_ChildScaleHeight = !!i843[6]
  i842.m_ReverseArrangement = !!i843[7]
  i842.m_Padding = UnityEngine.RectOffset.FromPaddings(i843[8], i843[9], i843[10], i843[11])
  i842.m_ChildAlignment = i843[12]
  return i842
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerHBox"] = function (request, data, root) {
  var i844 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerHBox' )
  var i845 = data
  i844.colorDefault = new pc.Color(i845[0], i845[1], i845[2], i845[3])
  i844.colorSelected = new pc.Color(i845[4], i845[5], i845[6], i845[7])
  return i844
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerGroup"] = function (request, data, root) {
  var i846 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerGroup' )
  var i847 = data
  request.r(i847[0], i847[1], 0, i846, 'nameLabel')
  request.r(i847[2], i847[3], 0, i846, 'header')
  i846.colorDefault = new pc.Color(i847[4], i847[5], i847[6], i847[7])
  i846.colorSelected = new pc.Color(i847[8], i847[9], i847[10], i847[11])
  return i846
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerBitField"] = function (request, data, root) {
  var i848 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerBitField' )
  var i849 = data
  request.r(i849[0], i849[1], 0, i848, 'nameLabel')
  request.r(i849[2], i849[3], 0, i848, 'valueToggle')
  var i851 = i849[4]
  var i850 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle')))
  for(var i = 0; i < i851.length; i += 2) {
  request.r(i851[i + 0], i851[i + 1], 1, i850, '')
  }
  i848.toggles = i850
  i848.colorDefault = new pc.Color(i849[5], i849[6], i849[7], i849[8])
  i848.colorSelected = new pc.Color(i849[9], i849[10], i849[11], i849[12])
  return i848
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle"] = function (request, data, root) {
  var i854 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle' )
  var i855 = data
  request.r(i855[0], i855[1], 0, i854, 'nameLabel')
  request.r(i855[2], i855[3], 0, i854, 'valueToggle')
  request.r(i855[4], i855[5], 0, i854, 'checkmarkImage')
  i854.colorDefault = new pc.Color(i855[6], i855[7], i855[8], i855[9])
  i854.colorSelected = new pc.Color(i855[10], i855[11], i855[12], i855[13])
  return i854
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory"] = function (request, data, root) {
  var i856 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory' )
  var i857 = data
  request.r(i857[0], i857[1], 0, i856, 'nameLabel')
  request.r(i857[2], i857[3], 0, i856, 'valueToggle')
  request.r(i857[4], i857[5], 0, i856, 'checkmarkImage')
  i856.colorDefault = new pc.Color(i857[6], i857[7], i857[8], i857[9])
  i856.colorSelected = new pc.Color(i857[10], i857[11], i857[12], i857[13])
  return i856
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory"] = function (request, data, root) {
  var i858 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory' )
  var i859 = data
  request.r(i859[0], i859[1], 0, i858, 'nextButtonText')
  request.r(i859[2], i859[3], 0, i858, 'previousButtonText')
  request.r(i859[4], i859[5], 0, i858, 'nameLabel')
  request.r(i859[6], i859[7], 0, i858, 'valueLabel')
  i858.colorDefault = new pc.Color(i859[8], i859[9], i859[10], i859[11])
  i858.colorSelected = new pc.Color(i859[12], i859[13], i859[14], i859[15])
  return i858
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerRow"] = function (request, data, root) {
  var i860 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerRow' )
  var i861 = data
  request.r(i861[0], i861[1], 0, i860, 'nameLabel')
  request.r(i861[2], i861[3], 0, i860, 'valueToggle')
  i860.colorDefault = new pc.Color(i861[4], i861[5], i861[6], i861[7])
  i860.colorSelected = new pc.Color(i861[8], i861[9], i861[10], i861[11])
  return i860
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerMessageBox"] = function (request, data, root) {
  var i862 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerMessageBox' )
  var i863 = data
  request.r(i863[0], i863[1], 0, i862, 'nameLabel')
  i862.colorDefault = new pc.Color(i863[2], i863[3], i863[4], i863[5])
  i862.colorSelected = new pc.Color(i863[6], i863[7], i863[8], i863[9])
  return i862
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerProgressBar"] = function (request, data, root) {
  var i864 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerProgressBar' )
  var i865 = data
  request.r(i865[0], i865[1], 0, i864, 'nameLabel')
  request.r(i865[2], i865[3], 0, i864, 'valueLabel')
  request.r(i865[4], i865[5], 0, i864, 'progressBarRect')
  i864.colorDefault = new pc.Color(i865[6], i865[7], i865[8], i865[9])
  i864.colorSelected = new pc.Color(i865[10], i865[11], i865[12], i865[13])
  return i864
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerValueTuple"] = function (request, data, root) {
  var i866 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerValueTuple' )
  var i867 = data
  request.r(i867[0], i867[1], 0, i866, 'nameLabel')
  request.r(i867[2], i867[3], 0, i866, 'valueLabel')
  i866.colorDefault = new pc.Color(i867[4], i867[5], i867[6], i867[7])
  i866.colorSelected = new pc.Color(i867[8], i867[9], i867[10], i867[11])
  return i866
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerObject"] = function (request, data, root) {
  var i868 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerObject' )
  var i869 = data
  request.r(i869[0], i869[1], 0, i868, 'nameLabel')
  request.r(i869[2], i869[3], 0, i868, 'valueLabel')
  i868.colorDefault = new pc.Color(i869[4], i869[5], i869[6], i869[7])
  i868.colorSelected = new pc.Color(i869[8], i869[9], i869[10], i869[11])
  return i868
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerObjectList"] = function (request, data, root) {
  var i870 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerObjectList' )
  var i871 = data
  request.r(i871[0], i871[1], 0, i870, 'nextButtonText')
  request.r(i871[2], i871[3], 0, i870, 'previousButtonText')
  request.r(i871[4], i871[5], 0, i870, 'nameLabel')
  request.r(i871[6], i871[7], 0, i870, 'valueLabel')
  i870.colorDefault = new pc.Color(i871[8], i871[9], i871[10], i871[11])
  i870.colorSelected = new pc.Color(i871[12], i871[13], i871[14], i871[15])
  return i870
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerObjectPopupField"] = function (request, data, root) {
  var i872 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerObjectPopupField' )
  var i873 = data
  request.r(i873[0], i873[1], 0, i872, 'nextButtonText')
  request.r(i873[2], i873[3], 0, i872, 'previousButtonText')
  request.r(i873[4], i873[5], 0, i872, 'nameLabel')
  request.r(i873[6], i873[7], 0, i872, 'valueLabel')
  i872.colorDefault = new pc.Color(i873[8], i873[9], i873[10], i873[11])
  i872.colorSelected = new pc.Color(i873[12], i873[13], i873[14], i873[15])
  return i872
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas"] = function (request, data, root) {
  var i874 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas' )
  var i875 = data
  request.r(i875[0], i875[1], 0, i874, 'panel')
  request.r(i875[2], i875[3], 0, i874, 'valuePrefab')
  return i874
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset"] = function (request, data, root) {
  var i876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset' )
  var i877 = data
  i876.AdditionalLightsRenderingMode = i877[0]
  i876.LightRenderingMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode', i877[1], i876.LightRenderingMode)
  i876.MainLightRenderingModeValue = i877[2]
  i876.SupportsMainLightShadows = !!i877[3]
  i876.MainLightShadowmapResolutionValue = i877[4]
  i876.SupportsSoftShadows = !!i877[5]
  i876.SoftShadowQualityValue = i877[6]
  i876.ShadowDistance = i877[7]
  i876.ShadowCascadeCount = i877[8]
  i876.Cascade2Split = i877[9]
  i876.Cascade3Split = new pc.Vec2( i877[10], i877[11] )
  i876.Cascade4Split = new pc.Vec3( i877[12], i877[13], i877[14] )
  i876.CascadeBorder = i877[15]
  i876.ShadowDepthBias = i877[16]
  i876.ShadowNormalBias = i877[17]
  i876.RequireDepthTexture = !!i877[18]
  i876.RequireOpaqueTexture = !!i877[19]
  i876.scriptableRendererData = request.d('Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData', i877[20], i876.scriptableRendererData)
  return i876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode"] = function (request, data, root) {
  var i878 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode' )
  var i879 = data
  i878.Disabled = i879[0]
  i878.PerVertex = i879[1]
  i878.PerPixel = i879[2]
  return i878
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData"] = function (request, data, root) {
  var i880 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData' )
  var i881 = data
  i880.opaqueLayerMask = i881[0]
  i880.transparentLayerMask = i881[1]
  var i883 = i881[2]
  var i882 = []
  for(var i = 0; i < i883.length; i += 1) {
    i882.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects', i883[i + 0]) );
  }
  i880.RenderObjectsFeatures = i882
  i880.name = i881[3]
  return i880
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects"] = function (request, data, root) {
  var i886 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects' )
  var i887 = data
  i886.settings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings', i887[0], i886.settings)
  i886.name = i887[1]
  i886.typeName = i887[2]
  return i886
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i888 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i889 = data
  var i891 = i889[0]
  var i890 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i891.length; i += 1) {
    i890.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i891[i + 0]));
  }
  i888.ShaderCompilationErrors = i890
  i888.name = i889[1]
  i888.guid = i889[2]
  var i893 = i889[3]
  var i892 = []
  for(var i = 0; i < i893.length; i += 1) {
    i892.push( i893[i + 0] );
  }
  i888.shaderDefinedKeywords = i892
  var i895 = i889[4]
  var i894 = []
  for(var i = 0; i < i895.length; i += 1) {
    i894.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i895[i + 0]) );
  }
  i888.passes = i894
  var i897 = i889[5]
  var i896 = []
  for(var i = 0; i < i897.length; i += 1) {
    i896.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i897[i + 0]) );
  }
  i888.usePasses = i896
  var i899 = i889[6]
  var i898 = []
  for(var i = 0; i < i899.length; i += 1) {
    i898.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i899[i + 0]) );
  }
  i888.defaultParameterValues = i898
  request.r(i889[7], i889[8], 0, i888, 'unityFallbackShader')
  i888.readDepth = !!i889[9]
  i888.hasDepthOnlyPass = !!i889[10]
  i888.isCreatedByShaderGraph = !!i889[11]
  i888.disableBatching = !!i889[12]
  i888.compiled = !!i889[13]
  return i888
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i903 = data
  i902.shaderName = i903[0]
  i902.errorMessage = i903[1]
  return i902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i908 = root || new pc.UnityShaderPass()
  var i909 = data
  i908.id = i909[0]
  i908.subShaderIndex = i909[1]
  i908.name = i909[2]
  i908.passType = i909[3]
  i908.grabPassTextureName = i909[4]
  i908.usePass = !!i909[5]
  i908.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[6], i908.zTest)
  i908.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[7], i908.zWrite)
  i908.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[8], i908.culling)
  i908.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i909[9], i908.blending)
  i908.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i909[10], i908.alphaBlending)
  i908.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[11], i908.colorWriteMask)
  i908.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[12], i908.offsetUnits)
  i908.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[13], i908.offsetFactor)
  i908.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[14], i908.stencilRef)
  i908.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[15], i908.stencilReadMask)
  i908.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i909[16], i908.stencilWriteMask)
  i908.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i909[17], i908.stencilOp)
  i908.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i909[18], i908.stencilOpFront)
  i908.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i909[19], i908.stencilOpBack)
  var i911 = i909[20]
  var i910 = []
  for(var i = 0; i < i911.length; i += 1) {
    i910.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i911[i + 0]) );
  }
  i908.tags = i910
  var i913 = i909[21]
  var i912 = []
  for(var i = 0; i < i913.length; i += 1) {
    i912.push( i913[i + 0] );
  }
  i908.passDefinedKeywords = i912
  var i915 = i909[22]
  var i914 = []
  for(var i = 0; i < i915.length; i += 1) {
    i914.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i915[i + 0]) );
  }
  i908.passDefinedKeywordGroups = i914
  var i917 = i909[23]
  var i916 = []
  for(var i = 0; i < i917.length; i += 1) {
    i916.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i917[i + 0]) );
  }
  i908.variants = i916
  var i919 = i909[24]
  var i918 = []
  for(var i = 0; i < i919.length; i += 1) {
    i918.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i919[i + 0]) );
  }
  i908.excludedVariants = i918
  i908.hasDepthReader = !!i909[25]
  return i908
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i920 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i921 = data
  i920.val = i921[0]
  i920.name = i921[1]
  return i920
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i922 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i923 = data
  i922.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i923[0], i922.src)
  i922.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i923[1], i922.dst)
  i922.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i923[2], i922.op)
  return i922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i924 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i925 = data
  i924.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i925[0], i924.pass)
  i924.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i925[1], i924.fail)
  i924.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i925[2], i924.zFail)
  i924.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i925[3], i924.comp)
  return i924
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i928 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i929 = data
  i928.name = i929[0]
  i928.value = i929[1]
  return i928
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i932 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i933 = data
  var i935 = i933[0]
  var i934 = []
  for(var i = 0; i < i935.length; i += 1) {
    i934.push( i935[i + 0] );
  }
  i932.keywords = i934
  i932.hasDiscard = !!i933[1]
  return i932
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i938 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i939 = data
  i938.passId = i939[0]
  i938.subShaderIndex = i939[1]
  var i941 = i939[2]
  var i940 = []
  for(var i = 0; i < i941.length; i += 1) {
    i940.push( i941[i + 0] );
  }
  i938.keywords = i940
  i938.vertexProgram = i939[3]
  i938.fragmentProgram = i939[4]
  i938.exportedForWebGl2 = !!i939[5]
  i938.readDepth = !!i939[6]
  return i938
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i944 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i945 = data
  request.r(i945[0], i945[1], 0, i944, 'shader')
  i944.pass = i945[2]
  return i944
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i948 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i949 = data
  i948.name = i949[0]
  i948.type = i949[1]
  i948.value = new pc.Vec4( i949[2], i949[3], i949[4], i949[5] )
  i948.textureValue = i949[6]
  i948.shaderPropertyFlag = i949[7]
  return i948
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i950 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i951 = data
  i950.name = i951[0]
  request.r(i951[1], i951[2], 0, i950, 'texture')
  i950.aabb = i951[3]
  i950.vertices = i951[4]
  i950.triangles = i951[5]
  i950.textureRect = UnityEngine.Rect.MinMaxRect(i951[6], i951[7], i951[8], i951[9])
  i950.packedRect = UnityEngine.Rect.MinMaxRect(i951[10], i951[11], i951[12], i951[13])
  i950.border = new pc.Vec4( i951[14], i951[15], i951[16], i951[17] )
  i950.transparency = i951[18]
  i950.bounds = i951[19]
  i950.pixelsPerUnit = i951[20]
  i950.textureWidth = i951[21]
  i950.textureHeight = i951[22]
  i950.nativeSize = new pc.Vec2( i951[23], i951[24] )
  i950.pivot = new pc.Vec2( i951[25], i951[26] )
  i950.textureRectOffset = new pc.Vec2( i951[27], i951[28] )
  return i950
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i952 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i953 = data
  i952.name = i953[0]
  return i952
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i954 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i955 = data
  i954.name = i955[0]
  i954.ascent = i955[1]
  i954.originalLineHeight = i955[2]
  i954.fontSize = i955[3]
  var i957 = i955[4]
  var i956 = []
  for(var i = 0; i < i957.length; i += 1) {
    i956.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i957[i + 0]) );
  }
  i954.characterInfo = i956
  request.r(i955[5], i955[6], 0, i954, 'texture')
  i954.originalFontSize = i955[7]
  return i954
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i960 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i961 = data
  i960.index = i961[0]
  i960.advance = i961[1]
  i960.bearing = i961[2]
  i960.glyphWidth = i961[3]
  i960.glyphHeight = i961[4]
  i960.minX = i961[5]
  i960.maxX = i961[6]
  i960.minY = i961[7]
  i960.maxY = i961[8]
  i960.uvBottomLeftX = i961[9]
  i960.uvBottomLeftY = i961[10]
  i960.uvBottomRightX = i961[11]
  i960.uvBottomRightY = i961[12]
  i960.uvTopLeftX = i961[13]
  i960.uvTopLeftY = i961[14]
  i960.uvTopRightX = i961[15]
  i960.uvTopRightY = i961[16]
  return i960
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i962 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i963 = data
  i962.name = i963[0]
  i962.bytes64 = i963[1]
  i962.data = i963[2]
  return i962
}

Deserializers["Bluzzle.Art.VisualProfile"] = function (request, data, root) {
  var i964 = root || request.c( 'Bluzzle.Art.VisualProfile' )
  var i965 = data
  i964.boardSize = new pc.Vec2( i965[0], i965[1] )
  i964.cameraTilt = i965[2]
  i964.referenceWidth = i965[3]
  i964.referenceAspect = i965[4]
  i964.blockSize = new pc.Vec3( i965[5], i965[6], i965[7] )
  i964.bevel = i965[8]
  i964.bevelSegments = i965[9]
  i964.top = new pc.Color(i965[10], i965[11], i965[12], i965[13])
  i964.bottom = new pc.Color(i965[14], i965[15], i965[16], i965[17])
  i964.glow = new pc.Color(i965[18], i965[19], i965[20], i965[21])
  i964.board = new pc.Color(i965[22], i965[23], i965[24], i965[25])
  i964.frame = new pc.Color(i965[26], i965[27], i965[28], i965[29])
  var i967 = i965[30]
  var i966 = []
  for(var i = 0; i < i967.length; i += 4) {
    i966.push( new pc.Color(i967[i + 0], i967[i + 1], i967[i + 2], i967[i + 3]) );
  }
  i964.palette = i966
  i964.gloss = i965[31]
  i964.rim = i965[32]
  i964.ambient = i965[33]
  i964.glossBand = new pc.Vec2( i965[34], i965[35] )
  i964.poolRadii = new pc.Vec2( i965[36], i965[37] )
  return i964
}

Deserializers["Bluzzle.Game.GameTuning"] = function (request, data, root) {
  var i970 = root || request.c( 'Bluzzle.Game.GameTuning' )
  var i971 = data
  request.r(i971[0], i971[1], 0, i970, 'visuals')
  request.r(i971[2], i971[3], 0, i970, 'blockMesh')
  request.r(i971[4], i971[5], 0, i970, 'tileMesh')
  request.r(i971[6], i971[7], 0, i970, 'frameMesh')
  request.r(i971[8], i971[9], 0, i970, 'floorMesh')
  request.r(i971[10], i971[11], 0, i970, 'blockMaterial')
  request.r(i971[12], i971[13], 0, i970, 'backgroundMaterial')
  request.r(i971[14], i971[15], 0, i970, 'glowMaterial')
  request.r(i971[16], i971[17], 0, i970, 'font')
  var i973 = i971[18]
  var i972 = []
  for(var i = 0; i < i973.length; i += 2) {
  request.r(i973[i + 0], i973[i + 1], 2, i972, '')
  }
  i970.music = i972
  var i975 = i971[19]
  var i974 = []
  for(var i = 0; i < i975.length; i += 2) {
  request.r(i975[i + 0], i975[i + 1], 2, i974, '')
  }
  i970.sounds = i974
  request.r(i971[20], i971[21], 0, i970, 'inlayAtlas')
  var i977 = i971[22]
  var i976 = []
  for(var i = 0; i < i977.length; i += 1) {
    i976.push( request.d('Bluzzle.Game.GameTuning+Plate', i977[i + 0]) );
  }
  i970.plates = i976
  i970.puzzleClay = new pc.Color(i971[23], i971[24], i971[25], i971[26])
  i970.puzzleGuideTint = new pc.Color(i971[27], i971[28], i971[29], i971[30])
  i970.puzzleGuideInk = i971[31]
  i970.unfinishedInk = i971[32]
  i970.revealSeconds = i971[33]
  i970.predictionInk = i971[34]
  i970.rushAfterglow = i971[35]
  i970.flipTurnSeconds = i971[36]
  i970.mosaicGlaze = i971[37]
  i970.flipBloomSeconds = i971[38]
  i970.mosaicBloomSeconds = i971[39]
  i970.failureWiltSeconds = i971[40]
  var i979 = i971[41]
  var i978 = []
  for(var i = 0; i < i979.length; i += 1) {
    i978.push( request.d('Bluzzle.Game.GameTuning+RoundLimits', i979[i + 0]) );
  }
  i970.flipLimits = i978
  var i981 = i971[42]
  var i980 = []
  for(var i = 0; i < i981.length; i += 1) {
    i980.push( request.d('Bluzzle.Game.GameTuning+RoundLimits', i981[i + 0]) );
  }
  i970.mosaicLimits = i980
  return i970
}

Deserializers["Bluzzle.Game.GameTuning+Plate"] = function (request, data, root) {
  var i986 = root || request.c( 'Bluzzle.Game.GameTuning+Plate' )
  var i987 = data
  i986.title = i987[0]
  i986.offsetInCells = new pc.Vec2( i987[1], i987[2] )
  i986.scale = i987[3]
  i986.tint = new pc.Color(i987[4], i987[5], i987[6], i987[7])
  return i986
}

Deserializers["Bluzzle.Game.GameTuning+RoundLimits"] = function (request, data, root) {
  var i990 = root || request.c( 'Bluzzle.Game.GameTuning+RoundLimits' )
  var i991 = data
  i990.seconds = i991[0]
  i990.moves = i991[1]
  return i990
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i992 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i993 = data
  request.r(i993[0], i993[1], 0, i992, 'atlas')
  i992.normalStyle = i993[2]
  i992.normalSpacingOffset = i993[3]
  i992.boldStyle = i993[4]
  i992.boldSpacing = i993[5]
  i992.italicStyle = i993[6]
  i992.tabSize = i993[7]
  i992.hashCode = i993[8]
  request.r(i993[9], i993[10], 0, i992, 'material')
  i992.materialHashCode = i993[11]
  i992.m_Version = i993[12]
  i992.m_SourceFontFileGUID = i993[13]
  request.r(i993[14], i993[15], 0, i992, 'm_SourceFontFile_EditorRef')
  request.r(i993[16], i993[17], 0, i992, 'm_SourceFontFile')
  i992.m_AtlasPopulationMode = i993[18]
  i992.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i993[19], i992.m_FaceInfo)
  var i995 = i993[20]
  var i994 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i995.length; i += 1) {
    i994.add(request.d('UnityEngine.TextCore.Glyph', i995[i + 0]));
  }
  i992.m_GlyphTable = i994
  var i997 = i993[21]
  var i996 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i997.length; i += 1) {
    i996.add(request.d('TMPro.TMP_Character', i997[i + 0]));
  }
  i992.m_CharacterTable = i996
  var i999 = i993[22]
  var i998 = []
  for(var i = 0; i < i999.length; i += 2) {
  request.r(i999[i + 0], i999[i + 1], 2, i998, '')
  }
  i992.m_AtlasTextures = i998
  i992.m_AtlasTextureIndex = i993[23]
  i992.m_IsMultiAtlasTexturesEnabled = !!i993[24]
  i992.m_ClearDynamicDataOnBuild = !!i993[25]
  var i1001 = i993[26]
  var i1000 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i1001.length; i += 1) {
    i1000.add(request.d('UnityEngine.TextCore.GlyphRect', i1001[i + 0]));
  }
  i992.m_UsedGlyphRects = i1000
  var i1003 = i993[27]
  var i1002 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i1003.length; i += 1) {
    i1002.add(request.d('UnityEngine.TextCore.GlyphRect', i1003[i + 0]));
  }
  i992.m_FreeGlyphRects = i1002
  i992.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i993[28], i992.m_fontInfo)
  i992.m_AtlasWidth = i993[29]
  i992.m_AtlasHeight = i993[30]
  i992.m_AtlasPadding = i993[31]
  i992.m_AtlasRenderMode = i993[32]
  var i1005 = i993[33]
  var i1004 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i1005.length; i += 1) {
    i1004.add(request.d('TMPro.TMP_Glyph', i1005[i + 0]));
  }
  i992.m_glyphInfoList = i1004
  i992.m_KerningTable = request.d('TMPro.KerningTable', i993[34], i992.m_KerningTable)
  i992.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i993[35], i992.m_FontFeatureTable)
  var i1007 = i993[36]
  var i1006 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1007.length; i += 2) {
  request.r(i1007[i + 0], i1007[i + 1], 1, i1006, '')
  }
  i992.fallbackFontAssets = i1006
  var i1009 = i993[37]
  var i1008 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1009.length; i += 2) {
  request.r(i1009[i + 0], i1009[i + 1], 1, i1008, '')
  }
  i992.m_FallbackFontAssetTable = i1008
  i992.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i993[38], i992.m_CreationSettings)
  var i1011 = i993[39]
  var i1010 = []
  for(var i = 0; i < i1011.length; i += 1) {
    i1010.push( request.d('TMPro.TMP_FontWeightPair', i1011[i + 0]) );
  }
  i992.m_FontWeightTable = i1010
  var i1013 = i993[40]
  var i1012 = []
  for(var i = 0; i < i1013.length; i += 1) {
    i1012.push( request.d('TMPro.TMP_FontWeightPair', i1013[i + 0]) );
  }
  i992.fontWeights = i1012
  return i992
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i1014 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i1015 = data
  i1014.m_FaceIndex = i1015[0]
  i1014.m_FamilyName = i1015[1]
  i1014.m_StyleName = i1015[2]
  i1014.m_PointSize = i1015[3]
  i1014.m_Scale = i1015[4]
  i1014.m_UnitsPerEM = i1015[5]
  i1014.m_LineHeight = i1015[6]
  i1014.m_AscentLine = i1015[7]
  i1014.m_CapLine = i1015[8]
  i1014.m_MeanLine = i1015[9]
  i1014.m_Baseline = i1015[10]
  i1014.m_DescentLine = i1015[11]
  i1014.m_SuperscriptOffset = i1015[12]
  i1014.m_SuperscriptSize = i1015[13]
  i1014.m_SubscriptOffset = i1015[14]
  i1014.m_SubscriptSize = i1015[15]
  i1014.m_UnderlineOffset = i1015[16]
  i1014.m_UnderlineThickness = i1015[17]
  i1014.m_StrikethroughOffset = i1015[18]
  i1014.m_StrikethroughThickness = i1015[19]
  i1014.m_TabWidth = i1015[20]
  return i1014
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i1018 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i1019 = data
  i1018.m_Index = i1019[0]
  i1018.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i1019[1], i1018.m_Metrics)
  i1018.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i1019[2], i1018.m_GlyphRect)
  i1018.m_Scale = i1019[3]
  i1018.m_AtlasIndex = i1019[4]
  i1018.m_ClassDefinitionType = i1019[5]
  return i1018
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i1020 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i1021 = data
  i1020.m_Width = i1021[0]
  i1020.m_Height = i1021[1]
  i1020.m_HorizontalBearingX = i1021[2]
  i1020.m_HorizontalBearingY = i1021[3]
  i1020.m_HorizontalAdvance = i1021[4]
  return i1020
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i1022 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i1023 = data
  i1022.m_X = i1023[0]
  i1022.m_Y = i1023[1]
  i1022.m_Width = i1023[2]
  i1022.m_Height = i1023[3]
  return i1022
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i1026 = root || request.c( 'TMPro.TMP_Character' )
  var i1027 = data
  i1026.m_ElementType = i1027[0]
  i1026.m_Unicode = i1027[1]
  i1026.m_GlyphIndex = i1027[2]
  i1026.m_Scale = i1027[3]
  return i1026
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i1032 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i1033 = data
  i1032.Name = i1033[0]
  i1032.PointSize = i1033[1]
  i1032.Scale = i1033[2]
  i1032.CharacterCount = i1033[3]
  i1032.LineHeight = i1033[4]
  i1032.Baseline = i1033[5]
  i1032.Ascender = i1033[6]
  i1032.CapHeight = i1033[7]
  i1032.Descender = i1033[8]
  i1032.CenterLine = i1033[9]
  i1032.SuperscriptOffset = i1033[10]
  i1032.SubscriptOffset = i1033[11]
  i1032.SubSize = i1033[12]
  i1032.Underline = i1033[13]
  i1032.UnderlineThickness = i1033[14]
  i1032.strikethrough = i1033[15]
  i1032.strikethroughThickness = i1033[16]
  i1032.TabWidth = i1033[17]
  i1032.Padding = i1033[18]
  i1032.AtlasWidth = i1033[19]
  i1032.AtlasHeight = i1033[20]
  return i1032
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i1036 = root || request.c( 'TMPro.TMP_Glyph' )
  var i1037 = data
  i1036.id = i1037[0]
  i1036.x = i1037[1]
  i1036.y = i1037[2]
  i1036.width = i1037[3]
  i1036.height = i1037[4]
  i1036.xOffset = i1037[5]
  i1036.yOffset = i1037[6]
  i1036.xAdvance = i1037[7]
  i1036.scale = i1037[8]
  return i1036
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i1038 = root || request.c( 'TMPro.KerningTable' )
  var i1039 = data
  var i1041 = i1039[0]
  var i1040 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i1041.length; i += 1) {
    i1040.add(request.d('TMPro.KerningPair', i1041[i + 0]));
  }
  i1038.kerningPairs = i1040
  return i1038
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i1044 = root || request.c( 'TMPro.KerningPair' )
  var i1045 = data
  i1044.xOffset = i1045[0]
  i1044.m_FirstGlyph = i1045[1]
  i1044.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i1045[2], i1044.m_FirstGlyphAdjustments)
  i1044.m_SecondGlyph = i1045[3]
  i1044.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i1045[4], i1044.m_SecondGlyphAdjustments)
  i1044.m_IgnoreSpacingAdjustments = !!i1045[5]
  return i1044
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i1046 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i1047 = data
  var i1049 = i1047[0]
  var i1048 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i1049.length; i += 1) {
    i1048.add(request.d('TMPro.TMP_GlyphPairAdjustmentRecord', i1049[i + 0]));
  }
  i1046.m_GlyphPairAdjustmentRecords = i1048
  return i1046
}

Deserializers["TMPro.TMP_GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i1052 = root || request.c( 'TMPro.TMP_GlyphPairAdjustmentRecord' )
  var i1053 = data
  i1052.m_FirstAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i1053[0], i1052.m_FirstAdjustmentRecord)
  i1052.m_SecondAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i1053[1], i1052.m_SecondAdjustmentRecord)
  i1052.m_FeatureLookupFlags = i1053[2]
  return i1052
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i1056 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i1057 = data
  i1056.sourceFontFileName = i1057[0]
  i1056.sourceFontFileGUID = i1057[1]
  i1056.pointSizeSamplingMode = i1057[2]
  i1056.pointSize = i1057[3]
  i1056.padding = i1057[4]
  i1056.packingMode = i1057[5]
  i1056.atlasWidth = i1057[6]
  i1056.atlasHeight = i1057[7]
  i1056.characterSetSelectionMode = i1057[8]
  i1056.characterSequence = i1057[9]
  i1056.referencedFontAssetGUID = i1057[10]
  i1056.referencedTextAssetGUID = i1057[11]
  i1056.fontStyle = i1057[12]
  i1056.fontStyleModifier = i1057[13]
  i1056.renderMode = i1057[14]
  i1056.includeFontFeatures = !!i1057[15]
  return i1056
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i1060 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i1061 = data
  request.r(i1061[0], i1061[1], 0, i1060, 'regularTypeface')
  request.r(i1061[2], i1061[3], 0, i1060, 'italicTypeface')
  return i1060
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i1062 = root || request.c( 'TMPro.TMP_Settings' )
  var i1063 = data
  i1062.m_enableWordWrapping = !!i1063[0]
  i1062.m_enableKerning = !!i1063[1]
  i1062.m_enableExtraPadding = !!i1063[2]
  i1062.m_enableTintAllSprites = !!i1063[3]
  i1062.m_enableParseEscapeCharacters = !!i1063[4]
  i1062.m_EnableRaycastTarget = !!i1063[5]
  i1062.m_GetFontFeaturesAtRuntime = !!i1063[6]
  i1062.m_missingGlyphCharacter = i1063[7]
  i1062.m_warningsDisabled = !!i1063[8]
  request.r(i1063[9], i1063[10], 0, i1062, 'm_defaultFontAsset')
  i1062.m_defaultFontAssetPath = i1063[11]
  i1062.m_defaultFontSize = i1063[12]
  i1062.m_defaultAutoSizeMinRatio = i1063[13]
  i1062.m_defaultAutoSizeMaxRatio = i1063[14]
  i1062.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i1063[15], i1063[16] )
  i1062.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i1063[17], i1063[18] )
  i1062.m_autoSizeTextContainer = !!i1063[19]
  i1062.m_IsTextObjectScaleStatic = !!i1063[20]
  var i1065 = i1063[21]
  var i1064 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1065.length; i += 2) {
  request.r(i1065[i + 0], i1065[i + 1], 1, i1064, '')
  }
  i1062.m_fallbackFontAssets = i1064
  i1062.m_matchMaterialPreset = !!i1063[22]
  request.r(i1063[23], i1063[24], 0, i1062, 'm_defaultSpriteAsset')
  i1062.m_defaultSpriteAssetPath = i1063[25]
  i1062.m_enableEmojiSupport = !!i1063[26]
  i1062.m_MissingCharacterSpriteUnicode = i1063[27]
  i1062.m_defaultColorGradientPresetsPath = i1063[28]
  request.r(i1063[29], i1063[30], 0, i1062, 'm_defaultStyleSheet')
  i1062.m_StyleSheetsResourcePath = i1063[31]
  request.r(i1063[32], i1063[33], 0, i1062, 'm_leadingCharacters')
  request.r(i1063[34], i1063[35], 0, i1062, 'm_followingCharacters')
  i1062.m_UseModernHangulLineBreakingRules = !!i1063[36]
  return i1062
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i1066 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i1067 = data
  var i1069 = i1067[0]
  var i1068 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i1069.length; i += 1) {
    i1068.add(request.d('TMPro.TMP_Style', i1069[i + 0]));
  }
  i1066.m_StyleList = i1068
  return i1066
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i1072 = root || request.c( 'TMPro.TMP_Style' )
  var i1073 = data
  i1072.m_Name = i1073[0]
  i1072.m_HashCode = i1073[1]
  i1072.m_OpeningDefinition = i1073[2]
  i1072.m_ClosingDefinition = i1073[3]
  i1072.m_OpeningTagArray = i1073[4]
  i1072.m_ClosingTagArray = i1073[5]
  i1072.m_OpeningTagUnicodeArray = i1073[6]
  i1072.m_ClosingTagUnicodeArray = i1073[7]
  return i1072
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i1074 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i1075 = data
  var i1077 = i1075[0]
  var i1076 = []
  for(var i = 0; i < i1077.length; i += 1) {
    i1076.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i1077[i + 0]) );
  }
  i1074.files = i1076
  i1074.componentToPrefabIds = i1075[1]
  return i1074
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i1080 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i1081 = data
  i1080.path = i1081[0]
  request.r(i1081[1], i1081[2], 0, i1080, 'unityObject')
  return i1080
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i1082 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i1083 = data
  var i1085 = i1083[0]
  var i1084 = []
  for(var i = 0; i < i1085.length; i += 1) {
    i1084.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i1085[i + 0]) );
  }
  i1082.scriptsExecutionOrder = i1084
  var i1087 = i1083[1]
  var i1086 = []
  for(var i = 0; i < i1087.length; i += 1) {
    i1086.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i1087[i + 0]) );
  }
  i1082.sortingLayers = i1086
  var i1089 = i1083[2]
  var i1088 = []
  for(var i = 0; i < i1089.length; i += 1) {
    i1088.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i1089[i + 0]) );
  }
  i1082.cullingLayers = i1088
  i1082.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i1083[3], i1082.timeSettings)
  i1082.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i1083[4], i1082.physicsSettings)
  i1082.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i1083[5], i1082.physics2DSettings)
  i1082.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1083[6], i1082.qualitySettings)
  i1082.enableRealtimeShadows = !!i1083[7]
  i1082.enableAutoInstancing = !!i1083[8]
  i1082.enableStaticBatching = !!i1083[9]
  i1082.enableDynamicBatching = !!i1083[10]
  i1082.lightmapEncodingQuality = i1083[11]
  i1082.desiredColorSpace = i1083[12]
  var i1091 = i1083[13]
  var i1090 = []
  for(var i = 0; i < i1091.length; i += 1) {
    i1090.push( i1091[i + 0] );
  }
  i1082.allTags = i1090
  return i1082
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i1094 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i1095 = data
  i1094.name = i1095[0]
  i1094.value = i1095[1]
  return i1094
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i1098 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i1099 = data
  i1098.id = i1099[0]
  i1098.name = i1099[1]
  i1098.value = i1099[2]
  return i1098
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i1102 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i1103 = data
  i1102.id = i1103[0]
  i1102.name = i1103[1]
  return i1102
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i1104 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i1105 = data
  i1104.fixedDeltaTime = i1105[0]
  i1104.maximumDeltaTime = i1105[1]
  i1104.timeScale = i1105[2]
  i1104.maximumParticleTimestep = i1105[3]
  return i1104
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i1106 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i1107 = data
  i1106.gravity = new pc.Vec3( i1107[0], i1107[1], i1107[2] )
  i1106.defaultSolverIterations = i1107[3]
  i1106.bounceThreshold = i1107[4]
  i1106.autoSyncTransforms = !!i1107[5]
  i1106.autoSimulation = !!i1107[6]
  var i1109 = i1107[7]
  var i1108 = []
  for(var i = 0; i < i1109.length; i += 1) {
    i1108.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i1109[i + 0]) );
  }
  i1106.collisionMatrix = i1108
  return i1106
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i1112 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i1113 = data
  i1112.enabled = !!i1113[0]
  i1112.layerId = i1113[1]
  i1112.otherLayerId = i1113[2]
  return i1112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i1114 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i1115 = data
  request.r(i1115[0], i1115[1], 0, i1114, 'material')
  i1114.gravity = new pc.Vec2( i1115[2], i1115[3] )
  i1114.positionIterations = i1115[4]
  i1114.velocityIterations = i1115[5]
  i1114.velocityThreshold = i1115[6]
  i1114.maxLinearCorrection = i1115[7]
  i1114.maxAngularCorrection = i1115[8]
  i1114.maxTranslationSpeed = i1115[9]
  i1114.maxRotationSpeed = i1115[10]
  i1114.baumgarteScale = i1115[11]
  i1114.baumgarteTOIScale = i1115[12]
  i1114.timeToSleep = i1115[13]
  i1114.linearSleepTolerance = i1115[14]
  i1114.angularSleepTolerance = i1115[15]
  i1114.defaultContactOffset = i1115[16]
  i1114.autoSimulation = !!i1115[17]
  i1114.queriesHitTriggers = !!i1115[18]
  i1114.queriesStartInColliders = !!i1115[19]
  i1114.callbacksOnDisable = !!i1115[20]
  i1114.reuseCollisionCallbacks = !!i1115[21]
  i1114.autoSyncTransforms = !!i1115[22]
  var i1117 = i1115[23]
  var i1116 = []
  for(var i = 0; i < i1117.length; i += 1) {
    i1116.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i1117[i + 0]) );
  }
  i1114.collisionMatrix = i1116
  return i1114
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i1120 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i1121 = data
  i1120.enabled = !!i1121[0]
  i1120.layerId = i1121[1]
  i1120.otherLayerId = i1121[2]
  return i1120
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i1122 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i1123 = data
  var i1125 = i1123[0]
  var i1124 = []
  for(var i = 0; i < i1125.length; i += 1) {
    i1124.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1125[i + 0]) );
  }
  i1122.qualityLevels = i1124
  var i1127 = i1123[1]
  var i1126 = []
  for(var i = 0; i < i1127.length; i += 1) {
    i1126.push( i1127[i + 0] );
  }
  i1122.names = i1126
  i1122.shadows = i1123[2]
  i1122.anisotropicFiltering = i1123[3]
  i1122.antiAliasing = i1123[4]
  i1122.lodBias = i1123[5]
  i1122.shadowCascades = i1123[6]
  i1122.shadowDistance = i1123[7]
  i1122.shadowmaskMode = i1123[8]
  i1122.shadowProjection = i1123[9]
  i1122.shadowResolution = i1123[10]
  i1122.softParticles = !!i1123[11]
  i1122.softVegetation = !!i1123[12]
  i1122.activeColorSpace = i1123[13]
  i1122.desiredColorSpace = i1123[14]
  i1122.masterTextureLimit = i1123[15]
  i1122.maxQueuedFrames = i1123[16]
  i1122.particleRaycastBudget = i1123[17]
  i1122.pixelLightCount = i1123[18]
  i1122.realtimeReflectionProbes = !!i1123[19]
  i1122.shadowCascade2Split = i1123[20]
  i1122.shadowCascade4Split = new pc.Vec3( i1123[21], i1123[22], i1123[23] )
  i1122.streamingMipmapsActive = !!i1123[24]
  i1122.vSyncCount = i1123[25]
  i1122.asyncUploadBufferSize = i1123[26]
  i1122.asyncUploadTimeSlice = i1123[27]
  i1122.billboardsFaceCameraPosition = !!i1123[28]
  i1122.shadowNearPlaneOffset = i1123[29]
  i1122.streamingMipmapsMemoryBudget = i1123[30]
  i1122.maximumLODLevel = i1123[31]
  i1122.streamingMipmapsAddAllCameras = !!i1123[32]
  i1122.streamingMipmapsMaxLevelReduction = i1123[33]
  i1122.streamingMipmapsRenderersPerFrame = i1123[34]
  i1122.resolutionScalingFixedDPIFactor = i1123[35]
  i1122.streamingMipmapsMaxFileIORequests = i1123[36]
  i1122.currentQualityLevel = i1123[37]
  return i1122
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i1132 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i1133 = data
  i1132.weight = i1133[0]
  i1132.vertices = i1133[1]
  i1132.normals = i1133[2]
  i1132.tangents = i1133[3]
  return i1132
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings"] = function (request, data, root) {
  var i1134 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings' )
  var i1135 = data
  i1134.Event = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1135[0], i1134.Event)
  i1134.filterSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings', i1135[1], i1134.filterSettings)
  i1134.overrideMaterialId = i1135[2]
  i1134.overrideMaterialPassIndex = i1135[3]
  i1134.overrideShaderId = i1135[4]
  i1134.overrideShaderPassIndex = i1135[5]
  i1134.overrideMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1135[6], i1134.overrideMode)
  i1134.overrideDepthState = !!i1135[7]
  i1134.depthCompareFunction = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1135[8], i1134.depthCompareFunction)
  i1134.enableWrite = !!i1135[9]
  i1134.stencilSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.StencilStateData', i1135[10], i1134.stencilSettings)
  i1134.cameraSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings', i1135[11], i1134.cameraSettings)
  return i1134
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i1136 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i1137 = data
  i1136.xPlacement = i1137[0]
  i1136.yPlacement = i1137[1]
  i1136.xAdvance = i1137[2]
  i1136.yAdvance = i1137[3]
  return i1136
}

Deserializers["TMPro.TMP_GlyphAdjustmentRecord"] = function (request, data, root) {
  var i1138 = root || request.c( 'TMPro.TMP_GlyphAdjustmentRecord' )
  var i1139 = data
  i1138.m_GlyphIndex = i1139[0]
  i1138.m_GlyphValueRecord = request.d('TMPro.TMP_GlyphValueRecord', i1139[1], i1138.m_GlyphValueRecord)
  return i1138
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.EnumDescription"] = function (request, data, root) {
  var i1140 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.EnumDescription' )
  var i1141 = data
  i1140.Value = i1141[0]
  return i1140
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings"] = function (request, data, root) {
  var i1142 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings' )
  var i1143 = data
  i1142.RenderQueueType = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1143[0], i1142.RenderQueueType)
  i1142.LayerMask = i1143[1]
  var i1145 = i1143[2]
  var i1144 = []
  for(var i = 0; i < i1145.length; i += 1) {
    i1144.push( i1145[i + 0] );
  }
  i1142.PassNames = i1144
  return i1142
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.StencilStateData"] = function (request, data, root) {
  var i1146 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.StencilStateData' )
  var i1147 = data
  i1146.overrideStencilState = !!i1147[0]
  i1146.stencilReference = i1147[1]
  i1146.stencilCompareFunctionValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1147[2], i1146.stencilCompareFunctionValue)
  i1146.passOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1147[3], i1146.passOperationValue)
  i1146.failOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1147[4], i1146.failOperationValue)
  i1146.zFailOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i1147[5], i1146.zFailOperationValue)
  return i1146
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings"] = function (request, data, root) {
  var i1148 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings' )
  var i1149 = data
  i1148.overrideCamera = !!i1149[0]
  i1148.restoreCamera = !!i1149[1]
  i1148.offset = new pc.Vec4( i1149[2], i1149[3], i1149[4], i1149[5] )
  i1148.cameraFieldOfView = i1149[6]
  return i1148
}

Deserializers["TMPro.TMP_GlyphValueRecord"] = function (request, data, root) {
  var i1150 = root || request.c( 'TMPro.TMP_GlyphValueRecord' )
  var i1151 = data
  i1150.m_XPlacement = i1151[0]
  i1150.m_YPlacement = i1151[1]
  i1150.m_XAdvance = i1151[2]
  i1150.m_YAdvance = i1151[3]
  return i1150
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"enabled":21},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"referenceAmbientProbe":36,"useReferenceAmbientProbe":37,"customReflection":38,"defaultReflection":40,"defaultReflectionMode":42,"defaultReflectionResolution":43,"sunLightObjectId":44,"pixelLightCount":45,"defaultReflectionHDR":46,"hasLightDataAsset":47,"hasManualGenerate":48},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset":{"AdditionalLightsRenderingMode":0,"LightRenderingMode":1,"MainLightRenderingModeValue":2,"SupportsMainLightShadows":3,"MainLightShadowmapResolutionValue":4,"SupportsSoftShadows":5,"SoftShadowQualityValue":6,"ShadowDistance":7,"ShadowCascadeCount":8,"Cascade2Split":9,"Cascade3Split":10,"Cascade4Split":12,"CascadeBorder":15,"ShadowDepthBias":16,"ShadowNormalBias":17,"RequireDepthTexture":18,"RequireOpaqueTexture":19,"scriptableRendererData":20},"Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode":{"Disabled":0,"PerVertex":1,"PerPixel":2},"Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData":{"opaqueLayerMask":0,"transparentLayerMask":1,"RenderObjectsFeatures":2,"name":3},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects":{"settings":0,"name":1,"typeName":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"lightmapEncodingQuality":11,"desiredColorSpace":12,"allTags":13},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings":{"Event":0,"filterSettings":1,"overrideMaterialId":2,"overrideMaterialPassIndex":3,"overrideShaderId":4,"overrideShaderPassIndex":5,"overrideMode":6,"overrideDepthState":7,"depthCompareFunction":8,"enableWrite":9,"stencilSettings":10,"cameraSettings":11},"Luna.Unity.DTO.UnityEngine.Assets.EnumDescription":{"Value":0},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings":{"RenderQueueType":0,"LayerMask":1,"PassNames":2},"Luna.Unity.DTO.UnityEngine.Assets.StencilStateData":{"overrideStencilState":0,"stencilReference":1,"stencilCompareFunctionValue":2,"passOperationValue":3,"failOperationValue":4,"zFailOperationValue":5},"Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings":{"overrideCamera":0,"restoreCamera":1,"offset":2,"cameraFieldOfView":6}}

Deserializers.requiredComponents = {"80":[81],"82":[81],"83":[81],"84":[81],"85":[81],"86":[81],"87":[88],"89":[2],"90":[91],"92":[91],"93":[91],"94":[91],"95":[91],"96":[91],"97":[91],"98":[99],"100":[99],"101":[99],"102":[99],"103":[99],"104":[99],"105":[99],"106":[99],"107":[99],"108":[99],"109":[99],"110":[99],"111":[99],"112":[2],"113":[12],"114":[115],"116":[115],"18":[17],"117":[12],"6":[2],"118":[21,17],"119":[21,17],"120":[21,17],"121":[21,17],"122":[21,17],"23":[21,17],"24":[21,17],"53":[17],"123":[2],"5":[2],"9":[8],"124":[17],"125":[17],"29":[18],"31":[21,17],"126":[17],"20":[18],"34":[17],"127":[17],"61":[17],"128":[17],"39":[17],"129":[17],"33":[17],"42":[17],"130":[17],"27":[21,17],"131":[17],"41":[17],"38":[17],"132":[17],"37":[21,17],"46":[17],"133":[134],"135":[134],"136":[134],"137":[134],"138":[2],"139":[2],"140":[134],"141":[18],"142":[17],"143":[12,17],"25":[17,21],"144":[17],"145":[21,17],"146":[12],"147":[21,17],"148":[17]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Camera","UnityEngine.AudioListener","UnityEngine.MonoBehaviour","UnityEngine.Rendering.Universal.UniversalAdditionalCameraData","Bluzzle.Art.PortraitCamera","Bluzzle.Art.VisualProfile","UnityEngine.Light","UnityEngine.Rendering.Universal.UniversalAdditionalLightData","UnityEngine.MeshFilter","UnityEngine.Mesh","UnityEngine.MeshRenderer","UnityEngine.Material","Bluzzle.Presentation.BluzzleSession","Bluzzle.Game.GameTuning","Bluzzle.Presentation.ScenePresentation","UnityEngine.RectTransform","UnityEngine.Canvas","UnityEngine.EventSystems.UIBehaviour","UnityEngine.UI.CanvasScaler","UnityEngine.CanvasRenderer","UnityEngine.UI.Button","Bluzzle.Presentation.SoftGraphic","Bluzzle.Presentation.SymbolGraphic","TMPro.TextMeshProUGUI","TMPro.TMP_FontAsset","UnityEngine.UI.RawImage","UnityEngine.CanvasGroup","UnityEngine.UI.GraphicRaycaster","UnityEngine.Rendering.UI.DebugUIHandlerCanvas","UnityEngine.UI.Image","UnityEngine.Sprite","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.ContentSizeFitter","UnityEngine.Rendering.UI.DebugUIHandlerContainer","UnityEngine.Rendering.UI.DebugUIHandlerPanel","UnityEngine.UI.Text","UnityEngine.UI.ScrollRect","UnityEngine.UI.LayoutElement","UnityEngine.Font","UnityEngine.UI.Scrollbar","UnityEngine.UI.Mask","UnityEngine.EventSystems.EventTrigger","UnityEngine.Rendering.UI.DebugUIHandlerValue","UnityEngine.Rendering.UI.DebugUIHandlerToggle","UnityEngine.UI.Toggle","UnityEngine.Rendering.UI.DebugUIHandlerIntField","UnityEngine.Rendering.UI.DebugUIHandlerUIntField","UnityEngine.Rendering.UI.DebugUIHandlerFloatField","UnityEngine.Rendering.UI.DebugUIHandlerEnumField","UnityEngine.Rendering.UI.DebugUIHandlerButton","UnityEngine.Rendering.UI.DebugUIHandlerFoldout","UnityEngine.Rendering.UI.UIFoldout","UnityEngine.GameObject","UnityEngine.Rendering.UI.DebugUIHandlerColor","UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField","UnityEngine.Rendering.UI.DebugUIHandlerVector2","UnityEngine.Rendering.UI.DebugUIHandlerVector3","UnityEngine.Rendering.UI.DebugUIHandlerVector4","UnityEngine.Rendering.UI.DebugUIHandlerVBox","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.Rendering.UI.DebugUIHandlerHBox","UnityEngine.Rendering.UI.DebugUIHandlerGroup","UnityEngine.Rendering.UI.DebugUIHandlerBitField","UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle","UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory","UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory","UnityEngine.Rendering.UI.DebugUIHandlerRow","UnityEngine.Rendering.UI.DebugUIHandlerMessageBox","UnityEngine.Rendering.UI.DebugUIHandlerProgressBar","UnityEngine.Rendering.UI.DebugUIHandlerValueTuple","UnityEngine.Rendering.UI.DebugUIHandlerObject","UnityEngine.Rendering.UI.DebugUIHandlerObjectList","UnityEngine.Rendering.UI.DebugUIHandlerObjectPopupField","UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas","UnityEngine.AudioClip","TMPro.TMP_Settings","TMPro.TMP_StyleSheet","UnityEngine.TextAsset","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.ConstantForce","UnityEngine.Rigidbody","UnityEngine.Joint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.FixedJoint","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","Bluzzle.Art.BlockSurface","Bluzzle.Presentation.ArcGraphic","Bluzzle.Presentation.FlipBloomGraphic","Bluzzle.Presentation.FlowerTransitionGraphic","Bluzzle.Presentation.GardenArtGraphic","Bluzzle.Presentation.MosaicFlourishGraphic","UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutGroup","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RectMask2D","UnityEngine.UI.Slider","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster","UnityEngine.InputSystem.UI.InputSystemUIInputModule","UnityEngine.InputSystem.UI.TrackedDeviceRaycaster","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text"]

Deserializers.unityVersion = "2022.3.62f2";

Deserializers.productName = "Bluzzle";

Deserializers.lunaInitializationTime = "12/03/2026 11:46:21";

Deserializers.lunaDaysRunning = "0.8";

Deserializers.lunaVersion = "7.1.0";

Deserializers.lunaSHA = "cf93782349542fe0b84ad13951a26809f8419628";

Deserializers.creativeName = "10086";

Deserializers.lunaAppID = "35874";

Deserializers.projectId = "371e689aff19b214997fb2b4b3a7625f";

Deserializers.packagesInfo = "com.unity.inputsystem: 1.14.0\ncom.unity.nuget.newtonsoft-json: 3.2.2\ncom.unity.render-pipelines.universal: 14.0.12\ncom.unity.textmeshpro: 3.0.6\ncom.unity.ugui: 1.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "True";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1689";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4478";

Deserializers.runtimeAnalysisExcludedModules = "physics3d, physics2d, particle-system, reflection, prefabs, mecanim-wasm";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "True";

Deserializers.isReferenceAmbientProbeBaked = "True";

Deserializers.isLunaCompilerV2Used = "True";

Deserializers.companyName = "PuzzleBoom";

Deserializers.buildPlatform = "StandaloneWindows64";

Deserializers.applicationIdentifier = "com.Unity-Technologies.com.unity.template.urp-blank";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 28;

Deserializers.linearColorSpace = true;

Deserializers.buildID = "c01ed17c-a82a-42cd-bb03-90d46b013c96";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["UnityEngine","InputSystem","InputSystem","RunInitialUpdate"]],[],[["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","InputSystem","InputSystem","RunInitializeInPlayer"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

