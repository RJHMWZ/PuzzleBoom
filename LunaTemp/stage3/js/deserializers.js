var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i1728 = root || request.c( 'UnityEngine.JointSpring' )
  var i1729 = data
  i1728.spring = i1729[0]
  i1728.damper = i1729[1]
  i1728.targetPosition = i1729[2]
  return i1728
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i1730 = root || request.c( 'UnityEngine.JointMotor' )
  var i1731 = data
  i1730.m_TargetVelocity = i1731[0]
  i1730.m_Force = i1731[1]
  i1730.m_FreeSpin = i1731[2]
  return i1730
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i1732 = root || request.c( 'UnityEngine.JointLimits' )
  var i1733 = data
  i1732.m_Min = i1733[0]
  i1732.m_Max = i1733[1]
  i1732.m_Bounciness = i1733[2]
  i1732.m_BounceMinVelocity = i1733[3]
  i1732.m_ContactDistance = i1733[4]
  i1732.minBounce = i1733[5]
  i1732.maxBounce = i1733[6]
  return i1732
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i1734 = root || request.c( 'UnityEngine.JointDrive' )
  var i1735 = data
  i1734.m_PositionSpring = i1735[0]
  i1734.m_PositionDamper = i1735[1]
  i1734.m_MaximumForce = i1735[2]
  i1734.m_UseAcceleration = i1735[3]
  return i1734
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i1736 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i1737 = data
  i1736.m_Spring = i1737[0]
  i1736.m_Damper = i1737[1]
  return i1736
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i1738 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i1739 = data
  i1738.m_Limit = i1739[0]
  i1738.m_Bounciness = i1739[1]
  i1738.m_ContactDistance = i1739[2]
  return i1738
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i1740 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i1741 = data
  i1740.m_ExtremumSlip = i1741[0]
  i1740.m_ExtremumValue = i1741[1]
  i1740.m_AsymptoteSlip = i1741[2]
  i1740.m_AsymptoteValue = i1741[3]
  i1740.m_Stiffness = i1741[4]
  return i1740
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i1742 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i1743 = data
  i1742.m_LowerAngle = i1743[0]
  i1742.m_UpperAngle = i1743[1]
  return i1742
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i1744 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i1745 = data
  i1744.m_MotorSpeed = i1745[0]
  i1744.m_MaximumMotorTorque = i1745[1]
  return i1744
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i1746 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i1747 = data
  i1746.m_DampingRatio = i1747[0]
  i1746.m_Frequency = i1747[1]
  i1746.m_Angle = i1747[2]
  return i1746
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i1748 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i1749 = data
  i1748.m_LowerTranslation = i1749[0]
  i1748.m_UpperTranslation = i1749[1]
  return i1748
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i1750 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i1751 = data
  i1750.name = i1751[0]
  i1750.halfPrecision = !!i1751[1]
  i1750.useSimplification = !!i1751[2]
  i1750.useUInt32IndexFormat = !!i1751[3]
  i1750.vertexCount = i1751[4]
  i1750.aabb = i1751[5]
  var i1753 = i1751[6]
  var i1752 = []
  for(var i = 0; i < i1753.length; i += 1) {
    i1752.push( !!i1753[i + 0] );
  }
  i1750.streams = i1752
  i1750.vertices = i1751[7]
  var i1755 = i1751[8]
  var i1754 = []
  for(var i = 0; i < i1755.length; i += 1) {
    i1754.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i1755[i + 0]) );
  }
  i1750.subMeshes = i1754
  var i1757 = i1751[9]
  var i1756 = []
  for(var i = 0; i < i1757.length; i += 16) {
    i1756.push( new pc.Mat4().setData(i1757[i + 0], i1757[i + 1], i1757[i + 2], i1757[i + 3],  i1757[i + 4], i1757[i + 5], i1757[i + 6], i1757[i + 7],  i1757[i + 8], i1757[i + 9], i1757[i + 10], i1757[i + 11],  i1757[i + 12], i1757[i + 13], i1757[i + 14], i1757[i + 15]) );
  }
  i1750.bindposes = i1756
  var i1759 = i1751[10]
  var i1758 = []
  for(var i = 0; i < i1759.length; i += 1) {
    i1758.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i1759[i + 0]) );
  }
  i1750.blendShapes = i1758
  return i1750
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i1764 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i1765 = data
  i1764.triangles = i1765[0]
  return i1764
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i1770 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i1771 = data
  i1770.name = i1771[0]
  var i1773 = i1771[1]
  var i1772 = []
  for(var i = 0; i < i1773.length; i += 1) {
    i1772.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i1773[i + 0]) );
  }
  i1770.frames = i1772
  return i1770
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i1774 = root || new pc.UnityMaterial()
  var i1775 = data
  i1774.name = i1775[0]
  request.r(i1775[1], i1775[2], 0, i1774, 'shader')
  i1774.renderQueue = i1775[3]
  i1774.enableInstancing = !!i1775[4]
  var i1777 = i1775[5]
  var i1776 = []
  for(var i = 0; i < i1777.length; i += 1) {
    i1776.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i1777[i + 0]) );
  }
  i1774.floatParameters = i1776
  var i1779 = i1775[6]
  var i1778 = []
  for(var i = 0; i < i1779.length; i += 1) {
    i1778.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i1779[i + 0]) );
  }
  i1774.colorParameters = i1778
  var i1781 = i1775[7]
  var i1780 = []
  for(var i = 0; i < i1781.length; i += 1) {
    i1780.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i1781[i + 0]) );
  }
  i1774.vectorParameters = i1780
  var i1783 = i1775[8]
  var i1782 = []
  for(var i = 0; i < i1783.length; i += 1) {
    i1782.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i1783[i + 0]) );
  }
  i1774.textureParameters = i1782
  var i1785 = i1775[9]
  var i1784 = []
  for(var i = 0; i < i1785.length; i += 1) {
    i1784.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i1785[i + 0]) );
  }
  i1774.materialFlags = i1784
  return i1774
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i1788 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i1789 = data
  i1788.name = i1789[0]
  i1788.value = i1789[1]
  return i1788
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i1792 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i1793 = data
  i1792.name = i1793[0]
  i1792.value = new pc.Color(i1793[1], i1793[2], i1793[3], i1793[4])
  return i1792
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i1796 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i1797 = data
  i1796.name = i1797[0]
  i1796.value = new pc.Vec4( i1797[1], i1797[2], i1797[3], i1797[4] )
  return i1796
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i1800 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i1801 = data
  i1800.name = i1801[0]
  request.r(i1801[1], i1801[2], 0, i1800, 'value')
  return i1800
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i1804 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i1805 = data
  i1804.name = i1805[0]
  i1804.enabled = !!i1805[1]
  return i1804
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i1806 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i1807 = data
  i1806.name = i1807[0]
  i1806.width = i1807[1]
  i1806.height = i1807[2]
  i1806.mipmapCount = i1807[3]
  i1806.anisoLevel = i1807[4]
  i1806.filterMode = i1807[5]
  i1806.hdr = !!i1807[6]
  i1806.format = i1807[7]
  i1806.wrapMode = i1807[8]
  i1806.alphaIsTransparency = !!i1807[9]
  i1806.alphaSource = i1807[10]
  i1806.graphicsFormat = i1807[11]
  i1806.sRGBTexture = !!i1807[12]
  i1806.desiredColorSpace = i1807[13]
  i1806.wrapU = i1807[14]
  i1806.wrapV = i1807[15]
  return i1806
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i1808 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i1809 = data
  i1808.name = i1809[0]
  i1808.index = i1809[1]
  i1808.startup = !!i1809[2]
  return i1808
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i1810 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i1811 = data
  i1810.aspect = i1811[0]
  i1810.orthographic = !!i1811[1]
  i1810.orthographicSize = i1811[2]
  i1810.backgroundColor = new pc.Color(i1811[3], i1811[4], i1811[5], i1811[6])
  i1810.nearClipPlane = i1811[7]
  i1810.farClipPlane = i1811[8]
  i1810.fieldOfView = i1811[9]
  i1810.depth = i1811[10]
  i1810.clearFlags = i1811[11]
  i1810.cullingMask = i1811[12]
  i1810.rect = i1811[13]
  request.r(i1811[14], i1811[15], 0, i1810, 'targetTexture')
  i1810.usePhysicalProperties = !!i1811[16]
  i1810.focalLength = i1811[17]
  i1810.sensorSize = new pc.Vec2( i1811[18], i1811[19] )
  i1810.lensShift = new pc.Vec2( i1811[20], i1811[21] )
  i1810.gateFit = i1811[22]
  i1810.commandBufferCount = i1811[23]
  i1810.cameraType = i1811[24]
  i1810.enabled = !!i1811[25]
  return i1810
}

Deserializers["UnityEngine.Rendering.Universal.UniversalAdditionalCameraData"] = function (request, data, root) {
  var i1812 = root || request.c( 'UnityEngine.Rendering.Universal.UniversalAdditionalCameraData' )
  var i1813 = data
  i1812.m_RenderShadows = !!i1813[0]
  i1812.m_RequiresDepthTextureOption = i1813[1]
  i1812.m_RequiresOpaqueTextureOption = i1813[2]
  i1812.m_CameraType = i1813[3]
  var i1815 = i1813[4]
  var i1814 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Camera')))
  for(var i = 0; i < i1815.length; i += 2) {
  request.r(i1815[i + 0], i1815[i + 1], 1, i1814, '')
  }
  i1812.m_Cameras = i1814
  i1812.m_RendererIndex = i1813[5]
  i1812.m_VolumeLayerMask = UnityEngine.LayerMask.FromIntegerValue( i1813[6] )
  request.r(i1813[7], i1813[8], 0, i1812, 'm_VolumeTrigger')
  i1812.m_VolumeFrameworkUpdateModeOption = i1813[9]
  i1812.m_RenderPostProcessing = !!i1813[10]
  i1812.m_Antialiasing = i1813[11]
  i1812.m_AntialiasingQuality = i1813[12]
  i1812.m_StopNaN = !!i1813[13]
  i1812.m_Dithering = !!i1813[14]
  i1812.m_ClearDepth = !!i1813[15]
  i1812.m_AllowXRRendering = !!i1813[16]
  i1812.m_AllowHDROutput = !!i1813[17]
  i1812.m_UseScreenCoordOverride = !!i1813[18]
  i1812.m_ScreenSizeOverride = new pc.Vec4( i1813[19], i1813[20], i1813[21], i1813[22] )
  i1812.m_ScreenCoordScaleBias = new pc.Vec4( i1813[23], i1813[24], i1813[25], i1813[26] )
  i1812.m_RequiresDepthTexture = !!i1813[27]
  i1812.m_RequiresColorTexture = !!i1813[28]
  i1812.m_Version = i1813[29]
  i1812.m_TaaSettings = request.d('UnityEngine.Rendering.Universal.TemporalAA+Settings', i1813[30], i1812.m_TaaSettings)
  return i1812
}

Deserializers["UnityEngine.Rendering.Universal.TemporalAA+Settings"] = function (request, data, root) {
  var i1818 = root || request.c( 'UnityEngine.Rendering.Universal.TemporalAA+Settings' )
  var i1819 = data
  i1818.m_Quality = i1819[0]
  i1818.m_FrameInfluence = i1819[1]
  i1818.m_JitterScale = i1819[2]
  i1818.m_MipBias = i1819[3]
  i1818.m_VarianceClampScale = i1819[4]
  i1818.m_ContrastAdaptiveSharpening = i1819[5]
  return i1818
}

Deserializers["Bluzzle.Art.PortraitCamera"] = function (request, data, root) {
  var i1820 = root || request.c( 'Bluzzle.Art.PortraitCamera' )
  var i1821 = data
  request.r(i1821[0], i1821[1], 0, i1820, 'profile')
  return i1820
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i1822 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i1823 = data
  i1822.name = i1823[0]
  i1822.tagId = i1823[1]
  i1822.enabled = !!i1823[2]
  i1822.isStatic = !!i1823[3]
  i1822.layer = i1823[4]
  return i1822
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i1824 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i1825 = data
  i1824.type = i1825[0]
  i1824.color = new pc.Color(i1825[1], i1825[2], i1825[3], i1825[4])
  i1824.cullingMask = i1825[5]
  i1824.intensity = i1825[6]
  i1824.range = i1825[7]
  i1824.spotAngle = i1825[8]
  i1824.shadows = i1825[9]
  i1824.shadowNormalBias = i1825[10]
  i1824.shadowBias = i1825[11]
  i1824.shadowStrength = i1825[12]
  i1824.shadowResolution = i1825[13]
  i1824.lightmapBakeType = i1825[14]
  i1824.renderMode = i1825[15]
  request.r(i1825[16], i1825[17], 0, i1824, 'cookie')
  i1824.cookieSize = i1825[18]
  i1824.shadowNearPlane = i1825[19]
  i1824.occlusionMaskChannel = i1825[20]
  i1824.enabled = !!i1825[21]
  return i1824
}

Deserializers["UnityEngine.Rendering.Universal.UniversalAdditionalLightData"] = function (request, data, root) {
  var i1826 = root || request.c( 'UnityEngine.Rendering.Universal.UniversalAdditionalLightData' )
  var i1827 = data
  i1826.m_Version = i1827[0]
  i1826.m_UsePipelineSettings = !!i1827[1]
  i1826.m_AdditionalLightsShadowResolutionTier = i1827[2]
  i1826.m_LightLayerMask = i1827[3]
  i1826.m_RenderingLayers = i1827[4]
  i1826.m_CustomShadowLayers = !!i1827[5]
  i1826.m_ShadowLayerMask = i1827[6]
  i1826.m_ShadowRenderingLayers = i1827[7]
  i1826.m_LightCookieSize = new pc.Vec2( i1827[8], i1827[9] )
  i1826.m_LightCookieOffset = new pc.Vec2( i1827[10], i1827[11] )
  i1826.m_SoftShadowQuality = i1827[12]
  return i1826
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i1828 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i1829 = data
  request.r(i1829[0], i1829[1], 0, i1828, 'sharedMesh')
  return i1828
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i1830 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i1831 = data
  request.r(i1831[0], i1831[1], 0, i1830, 'additionalVertexStreams')
  i1830.enabled = !!i1831[2]
  request.r(i1831[3], i1831[4], 0, i1830, 'sharedMaterial')
  var i1833 = i1831[5]
  var i1832 = []
  for(var i = 0; i < i1833.length; i += 2) {
  request.r(i1833[i + 0], i1833[i + 1], 2, i1832, '')
  }
  i1830.sharedMaterials = i1832
  i1830.receiveShadows = !!i1831[6]
  i1830.shadowCastingMode = i1831[7]
  i1830.sortingLayerID = i1831[8]
  i1830.sortingOrder = i1831[9]
  i1830.lightmapIndex = i1831[10]
  i1830.lightmapSceneIndex = i1831[11]
  i1830.lightmapScaleOffset = new pc.Vec4( i1831[12], i1831[13], i1831[14], i1831[15] )
  i1830.lightProbeUsage = i1831[16]
  i1830.reflectionProbeUsage = i1831[17]
  return i1830
}

Deserializers["Bluzzle.Presentation.BluzzleSession"] = function (request, data, root) {
  var i1836 = root || request.c( 'Bluzzle.Presentation.BluzzleSession' )
  var i1837 = data
  request.r(i1837[0], i1837[1], 0, i1836, 'tuning')
  request.r(i1837[2], i1837[3], 0, i1836, 'scenePresentation')
  request.r(i1837[4], i1837[5], 0, i1836, 'mainCamera')
  request.r(i1837[6], i1837[7], 0, i1836, 'floor')
  return i1836
}

Deserializers["Bluzzle.Presentation.ScenePresentation"] = function (request, data, root) {
  var i1838 = root || request.c( 'Bluzzle.Presentation.ScenePresentation' )
  var i1839 = data
  var i1841 = i1839[0]
  var i1840 = new (System.Collections.Generic.List$1(Bridge.ns('Bluzzle.Presentation.ScenePresentation+Template')))
  for(var i = 0; i < i1841.length; i += 1) {
    i1840.add(request.d('Bluzzle.Presentation.ScenePresentation+Template', i1841[i + 0]));
  }
  i1838.templates = i1840
  return i1838
}

Deserializers["Bluzzle.Presentation.ScenePresentation+Template"] = function (request, data, root) {
  var i1844 = root || request.c( 'Bluzzle.Presentation.ScenePresentation+Template' )
  var i1845 = data
  i1844.key = i1845[0]
  request.r(i1845[1], i1845[2], 0, i1844, 'root')
  var i1847 = i1845[3]
  var i1846 = new (System.Collections.Generic.List$1(Bridge.ns('Bluzzle.Presentation.ScenePresentation+Node')))
  for(var i = 0; i < i1847.length; i += 1) {
    i1846.add(request.d('Bluzzle.Presentation.ScenePresentation+Node', i1847[i + 0]));
  }
  i1844.nodes = i1846
  return i1844
}

Deserializers["Bluzzle.Presentation.ScenePresentation+Node"] = function (request, data, root) {
  var i1850 = root || request.c( 'Bluzzle.Presentation.ScenePresentation+Node' )
  var i1851 = data
  request.r(i1851[0], i1851[1], 0, i1850, 'source')
  i1850.path = i1851[2]
  i1850.position = new pc.Vec3( i1851[3], i1851[4], i1851[5] )
  i1850.scale = new pc.Vec3( i1851[6], i1851[7], i1851[8] )
  i1850.rotation = new pc.Quat(i1851[9], i1851[10], i1851[11], i1851[12])
  i1850.anchorMin = new pc.Vec2( i1851[13], i1851[14] )
  i1850.anchorMax = new pc.Vec2( i1851[15], i1851[16] )
  i1850.pivot = new pc.Vec2( i1851[17], i1851[18] )
  i1850.size = new pc.Vec2( i1851[19], i1851[20] )
  i1850.anchored = new pc.Vec2( i1851[21], i1851[22] )
  i1850.color = new pc.Color(i1851[23], i1851[24], i1851[25], i1851[26])
  i1850.bottom = new pc.Color(i1851[27], i1851[28], i1851[29], i1851[30])
  i1850.fontSize = i1851[31]
  i1850.radius = i1851[32]
  i1850.text = i1851[33]
  return i1850
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i1852 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i1853 = data
  i1852.pivot = new pc.Vec2( i1853[0], i1853[1] )
  i1852.anchorMin = new pc.Vec2( i1853[2], i1853[3] )
  i1852.anchorMax = new pc.Vec2( i1853[4], i1853[5] )
  i1852.sizeDelta = new pc.Vec2( i1853[6], i1853[7] )
  i1852.anchoredPosition3D = new pc.Vec3( i1853[8], i1853[9], i1853[10] )
  i1852.rotation = new pc.Quat(i1853[11], i1853[12], i1853[13], i1853[14])
  i1852.scale = new pc.Vec3( i1853[15], i1853[16], i1853[17] )
  return i1852
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i1854 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i1855 = data
  i1854.planeDistance = i1855[0]
  i1854.referencePixelsPerUnit = i1855[1]
  i1854.isFallbackOverlay = !!i1855[2]
  i1854.renderMode = i1855[3]
  i1854.renderOrder = i1855[4]
  i1854.sortingLayerName = i1855[5]
  i1854.sortingOrder = i1855[6]
  i1854.scaleFactor = i1855[7]
  request.r(i1855[8], i1855[9], 0, i1854, 'worldCamera')
  i1854.overrideSorting = !!i1855[10]
  i1854.pixelPerfect = !!i1855[11]
  i1854.targetDisplay = i1855[12]
  i1854.overridePixelPerfect = !!i1855[13]
  i1854.enabled = !!i1855[14]
  return i1854
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i1856 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i1857 = data
  i1856.m_UiScaleMode = i1857[0]
  i1856.m_ReferencePixelsPerUnit = i1857[1]
  i1856.m_ScaleFactor = i1857[2]
  i1856.m_ReferenceResolution = new pc.Vec2( i1857[3], i1857[4] )
  i1856.m_ScreenMatchMode = i1857[5]
  i1856.m_MatchWidthOrHeight = i1857[6]
  i1856.m_PhysicalUnit = i1857[7]
  i1856.m_FallbackScreenDPI = i1857[8]
  i1856.m_DefaultSpriteDPI = i1857[9]
  i1856.m_DynamicPixelsPerUnit = i1857[10]
  i1856.m_PresetInfoIsWorld = !!i1857[11]
  return i1856
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i1858 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i1859 = data
  i1858.cullTransparentMesh = !!i1859[0]
  return i1858
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i1860 = root || request.c( 'UnityEngine.UI.Button' )
  var i1861 = data
  i1860.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i1861[0], i1860.m_OnClick)
  i1860.m_Navigation = request.d('UnityEngine.UI.Navigation', i1861[1], i1860.m_Navigation)
  i1860.m_Transition = i1861[2]
  i1860.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1861[3], i1860.m_Colors)
  i1860.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1861[4], i1860.m_SpriteState)
  i1860.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1861[5], i1860.m_AnimationTriggers)
  i1860.m_Interactable = !!i1861[6]
  request.r(i1861[7], i1861[8], 0, i1860, 'm_TargetGraphic')
  return i1860
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i1862 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i1863 = data
  i1862.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1863[0], i1862.m_PersistentCalls)
  return i1862
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i1864 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i1865 = data
  var i1867 = i1865[0]
  var i1866 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i1867.length; i += 1) {
    i1866.add(request.d('UnityEngine.Events.PersistentCall', i1867[i + 0]));
  }
  i1864.m_Calls = i1866
  return i1864
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i1870 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i1871 = data
  request.r(i1871[0], i1871[1], 0, i1870, 'm_Target')
  i1870.m_TargetAssemblyTypeName = i1871[2]
  i1870.m_MethodName = i1871[3]
  i1870.m_Mode = i1871[4]
  i1870.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i1871[5], i1870.m_Arguments)
  i1870.m_CallState = i1871[6]
  return i1870
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i1872 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i1873 = data
  i1872.m_Mode = i1873[0]
  i1872.m_WrapAround = !!i1873[1]
  request.r(i1873[2], i1873[3], 0, i1872, 'm_SelectOnUp')
  request.r(i1873[4], i1873[5], 0, i1872, 'm_SelectOnDown')
  request.r(i1873[6], i1873[7], 0, i1872, 'm_SelectOnLeft')
  request.r(i1873[8], i1873[9], 0, i1872, 'm_SelectOnRight')
  return i1872
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i1874 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i1875 = data
  i1874.m_NormalColor = new pc.Color(i1875[0], i1875[1], i1875[2], i1875[3])
  i1874.m_HighlightedColor = new pc.Color(i1875[4], i1875[5], i1875[6], i1875[7])
  i1874.m_PressedColor = new pc.Color(i1875[8], i1875[9], i1875[10], i1875[11])
  i1874.m_SelectedColor = new pc.Color(i1875[12], i1875[13], i1875[14], i1875[15])
  i1874.m_DisabledColor = new pc.Color(i1875[16], i1875[17], i1875[18], i1875[19])
  i1874.m_ColorMultiplier = i1875[20]
  i1874.m_FadeDuration = i1875[21]
  return i1874
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i1876 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i1877 = data
  request.r(i1877[0], i1877[1], 0, i1876, 'm_HighlightedSprite')
  request.r(i1877[2], i1877[3], 0, i1876, 'm_PressedSprite')
  request.r(i1877[4], i1877[5], 0, i1876, 'm_SelectedSprite')
  request.r(i1877[6], i1877[7], 0, i1876, 'm_DisabledSprite')
  return i1876
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i1878 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i1879 = data
  i1878.m_NormalTrigger = i1879[0]
  i1878.m_HighlightedTrigger = i1879[1]
  i1878.m_PressedTrigger = i1879[2]
  i1878.m_SelectedTrigger = i1879[3]
  i1878.m_DisabledTrigger = i1879[4]
  return i1878
}

Deserializers["Bluzzle.Presentation.SoftGraphic"] = function (request, data, root) {
  var i1880 = root || request.c( 'Bluzzle.Presentation.SoftGraphic' )
  var i1881 = data
  i1880.radius = i1881[0]
  i1880.bottom = new pc.Color(i1881[1], i1881[2], i1881[3], i1881[4])
  request.r(i1881[5], i1881[6], 0, i1880, 'm_Material')
  i1880.m_Maskable = !!i1881[7]
  i1880.m_Color = new pc.Color(i1881[8], i1881[9], i1881[10], i1881[11])
  i1880.m_RaycastTarget = !!i1881[12]
  i1880.m_RaycastPadding = new pc.Vec4( i1881[13], i1881[14], i1881[15], i1881[16] )
  return i1880
}

Deserializers["Bluzzle.Presentation.SymbolGraphic"] = function (request, data, root) {
  var i1882 = root || request.c( 'Bluzzle.Presentation.SymbolGraphic' )
  var i1883 = data
  i1882.symbol = i1883[0]
  request.r(i1883[1], i1883[2], 0, i1882, 'm_Material')
  i1882.m_Maskable = !!i1883[3]
  i1882.m_Color = new pc.Color(i1883[4], i1883[5], i1883[6], i1883[7])
  i1882.m_RaycastTarget = !!i1883[8]
  i1882.m_RaycastPadding = new pc.Vec4( i1883[9], i1883[10], i1883[11], i1883[12] )
  return i1882
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i1884 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i1885 = data
  i1884.m_hasFontAssetChanged = !!i1885[0]
  request.r(i1885[1], i1885[2], 0, i1884, 'm_baseMaterial')
  i1884.m_maskOffset = new pc.Vec4( i1885[3], i1885[4], i1885[5], i1885[6] )
  i1884.m_text = i1885[7]
  i1884.m_isRightToLeft = !!i1885[8]
  request.r(i1885[9], i1885[10], 0, i1884, 'm_fontAsset')
  request.r(i1885[11], i1885[12], 0, i1884, 'm_sharedMaterial')
  var i1887 = i1885[13]
  var i1886 = []
  for(var i = 0; i < i1887.length; i += 2) {
  request.r(i1887[i + 0], i1887[i + 1], 2, i1886, '')
  }
  i1884.m_fontSharedMaterials = i1886
  request.r(i1885[14], i1885[15], 0, i1884, 'm_fontMaterial')
  var i1889 = i1885[16]
  var i1888 = []
  for(var i = 0; i < i1889.length; i += 2) {
  request.r(i1889[i + 0], i1889[i + 1], 2, i1888, '')
  }
  i1884.m_fontMaterials = i1888
  i1884.m_fontColor32 = UnityEngine.Color32.ConstructColor(i1885[17], i1885[18], i1885[19], i1885[20])
  i1884.m_fontColor = new pc.Color(i1885[21], i1885[22], i1885[23], i1885[24])
  i1884.m_enableVertexGradient = !!i1885[25]
  i1884.m_colorMode = i1885[26]
  i1884.m_fontColorGradient = request.d('TMPro.VertexGradient', i1885[27], i1884.m_fontColorGradient)
  request.r(i1885[28], i1885[29], 0, i1884, 'm_fontColorGradientPreset')
  request.r(i1885[30], i1885[31], 0, i1884, 'm_spriteAsset')
  i1884.m_tintAllSprites = !!i1885[32]
  request.r(i1885[33], i1885[34], 0, i1884, 'm_StyleSheet')
  i1884.m_TextStyleHashCode = i1885[35]
  i1884.m_overrideHtmlColors = !!i1885[36]
  i1884.m_faceColor = UnityEngine.Color32.ConstructColor(i1885[37], i1885[38], i1885[39], i1885[40])
  i1884.m_fontSize = i1885[41]
  i1884.m_fontSizeBase = i1885[42]
  i1884.m_fontWeight = i1885[43]
  i1884.m_enableAutoSizing = !!i1885[44]
  i1884.m_fontSizeMin = i1885[45]
  i1884.m_fontSizeMax = i1885[46]
  i1884.m_fontStyle = i1885[47]
  i1884.m_HorizontalAlignment = i1885[48]
  i1884.m_VerticalAlignment = i1885[49]
  i1884.m_textAlignment = i1885[50]
  i1884.m_characterSpacing = i1885[51]
  i1884.m_wordSpacing = i1885[52]
  i1884.m_lineSpacing = i1885[53]
  i1884.m_lineSpacingMax = i1885[54]
  i1884.m_paragraphSpacing = i1885[55]
  i1884.m_charWidthMaxAdj = i1885[56]
  i1884.m_enableWordWrapping = !!i1885[57]
  i1884.m_wordWrappingRatios = i1885[58]
  i1884.m_overflowMode = i1885[59]
  request.r(i1885[60], i1885[61], 0, i1884, 'm_linkedTextComponent')
  request.r(i1885[62], i1885[63], 0, i1884, 'parentLinkedComponent')
  i1884.m_enableKerning = !!i1885[64]
  i1884.m_enableExtraPadding = !!i1885[65]
  i1884.checkPaddingRequired = !!i1885[66]
  i1884.m_isRichText = !!i1885[67]
  i1884.m_parseCtrlCharacters = !!i1885[68]
  i1884.m_isOrthographic = !!i1885[69]
  i1884.m_isCullingEnabled = !!i1885[70]
  i1884.m_horizontalMapping = i1885[71]
  i1884.m_verticalMapping = i1885[72]
  i1884.m_uvLineOffset = i1885[73]
  i1884.m_geometrySortingOrder = i1885[74]
  i1884.m_IsTextObjectScaleStatic = !!i1885[75]
  i1884.m_VertexBufferAutoSizeReduction = !!i1885[76]
  i1884.m_useMaxVisibleDescender = !!i1885[77]
  i1884.m_pageToDisplay = i1885[78]
  i1884.m_margin = new pc.Vec4( i1885[79], i1885[80], i1885[81], i1885[82] )
  i1884.m_isUsingLegacyAnimationComponent = !!i1885[83]
  i1884.m_isVolumetricText = !!i1885[84]
  request.r(i1885[85], i1885[86], 0, i1884, 'm_Material')
  i1884.m_Maskable = !!i1885[87]
  i1884.m_Color = new pc.Color(i1885[88], i1885[89], i1885[90], i1885[91])
  i1884.m_RaycastTarget = !!i1885[92]
  i1884.m_RaycastPadding = new pc.Vec4( i1885[93], i1885[94], i1885[95], i1885[96] )
  return i1884
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i1890 = root || request.c( 'TMPro.VertexGradient' )
  var i1891 = data
  i1890.topLeft = new pc.Color(i1891[0], i1891[1], i1891[2], i1891[3])
  i1890.topRight = new pc.Color(i1891[4], i1891[5], i1891[6], i1891[7])
  i1890.bottomLeft = new pc.Color(i1891[8], i1891[9], i1891[10], i1891[11])
  i1890.bottomRight = new pc.Color(i1891[12], i1891[13], i1891[14], i1891[15])
  return i1890
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i1892 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i1893 = data
  request.r(i1893[0], i1893[1], 0, i1892, 'm_Texture')
  i1892.m_UVRect = UnityEngine.Rect.MinMaxRect(i1893[2], i1893[3], i1893[4], i1893[5])
  request.r(i1893[6], i1893[7], 0, i1892, 'm_Material')
  i1892.m_Maskable = !!i1893[8]
  i1892.m_Color = new pc.Color(i1893[9], i1893[10], i1893[11], i1893[12])
  i1892.m_RaycastTarget = !!i1893[13]
  i1892.m_RaycastPadding = new pc.Vec4( i1893[14], i1893[15], i1893[16], i1893[17] )
  return i1892
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i1894 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i1895 = data
  i1894.m_Alpha = i1895[0]
  i1894.m_Interactable = !!i1895[1]
  i1894.m_BlocksRaycasts = !!i1895[2]
  i1894.m_IgnoreParentGroups = !!i1895[3]
  i1894.enabled = !!i1895[4]
  return i1894
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i1896 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i1897 = data
  i1896.ambientIntensity = i1897[0]
  i1896.reflectionIntensity = i1897[1]
  i1896.ambientMode = i1897[2]
  i1896.ambientLight = new pc.Color(i1897[3], i1897[4], i1897[5], i1897[6])
  i1896.ambientSkyColor = new pc.Color(i1897[7], i1897[8], i1897[9], i1897[10])
  i1896.ambientGroundColor = new pc.Color(i1897[11], i1897[12], i1897[13], i1897[14])
  i1896.ambientEquatorColor = new pc.Color(i1897[15], i1897[16], i1897[17], i1897[18])
  i1896.fogColor = new pc.Color(i1897[19], i1897[20], i1897[21], i1897[22])
  i1896.fogEndDistance = i1897[23]
  i1896.fogStartDistance = i1897[24]
  i1896.fogDensity = i1897[25]
  i1896.fog = !!i1897[26]
  request.r(i1897[27], i1897[28], 0, i1896, 'skybox')
  i1896.fogMode = i1897[29]
  var i1899 = i1897[30]
  var i1898 = []
  for(var i = 0; i < i1899.length; i += 1) {
    i1898.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i1899[i + 0]) );
  }
  i1896.lightmaps = i1898
  i1896.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i1897[31], i1896.lightProbes)
  i1896.lightmapsMode = i1897[32]
  i1896.mixedBakeMode = i1897[33]
  i1896.environmentLightingMode = i1897[34]
  i1896.ambientProbe = new pc.SphericalHarmonicsL2(i1897[35])
  i1896.referenceAmbientProbe = new pc.SphericalHarmonicsL2(i1897[36])
  i1896.useReferenceAmbientProbe = !!i1897[37]
  request.r(i1897[38], i1897[39], 0, i1896, 'customReflection')
  request.r(i1897[40], i1897[41], 0, i1896, 'defaultReflection')
  i1896.defaultReflectionMode = i1897[42]
  i1896.defaultReflectionResolution = i1897[43]
  i1896.sunLightObjectId = i1897[44]
  i1896.pixelLightCount = i1897[45]
  i1896.defaultReflectionHDR = !!i1897[46]
  i1896.hasLightDataAsset = !!i1897[47]
  i1896.hasManualGenerate = !!i1897[48]
  return i1896
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i1902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i1903 = data
  request.r(i1903[0], i1903[1], 0, i1902, 'lightmapColor')
  request.r(i1903[2], i1903[3], 0, i1902, 'lightmapDirection')
  request.r(i1903[4], i1903[5], 0, i1902, 'shadowMask')
  return i1902
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i1904 = root || new UnityEngine.LightProbes()
  var i1905 = data
  return i1904
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i1912 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i1913 = data
  i1912.m_IgnoreReversedGraphics = !!i1913[0]
  i1912.m_BlockingObjects = i1913[1]
  i1912.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i1913[2] )
  return i1912
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerCanvas"] = function (request, data, root) {
  var i1914 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerCanvas' )
  var i1915 = data
  request.r(i1915[0], i1915[1], 0, i1914, 'panelPrefab')
  var i1917 = i1915[2]
  var i1916 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Rendering.UI.DebugUIPrefabBundle')))
  for(var i = 0; i < i1917.length; i += 1) {
    i1916.add(request.d('UnityEngine.Rendering.UI.DebugUIPrefabBundle', i1917[i + 0]));
  }
  i1914.prefabs = i1916
  return i1914
}

Deserializers["UnityEngine.Rendering.UI.DebugUIPrefabBundle"] = function (request, data, root) {
  var i1920 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIPrefabBundle' )
  var i1921 = data
  i1920.type = i1921[0]
  request.r(i1921[1], i1921[2], 0, i1920, 'prefab')
  return i1920
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i1922 = root || request.c( 'UnityEngine.UI.Image' )
  var i1923 = data
  request.r(i1923[0], i1923[1], 0, i1922, 'm_Sprite')
  i1922.m_Type = i1923[2]
  i1922.m_PreserveAspect = !!i1923[3]
  i1922.m_FillCenter = !!i1923[4]
  i1922.m_FillMethod = i1923[5]
  i1922.m_FillAmount = i1923[6]
  i1922.m_FillClockwise = !!i1923[7]
  i1922.m_FillOrigin = i1923[8]
  i1922.m_UseSpriteMesh = !!i1923[9]
  i1922.m_PixelsPerUnitMultiplier = i1923[10]
  request.r(i1923[11], i1923[12], 0, i1922, 'm_Material')
  i1922.m_Maskable = !!i1923[13]
  i1922.m_Color = new pc.Color(i1923[14], i1923[15], i1923[16], i1923[17])
  i1922.m_RaycastTarget = !!i1923[18]
  i1922.m_RaycastPadding = new pc.Vec4( i1923[19], i1923[20], i1923[21], i1923[22] )
  return i1922
}

Deserializers["UnityEngine.UI.VerticalLayoutGroup"] = function (request, data, root) {
  var i1924 = root || request.c( 'UnityEngine.UI.VerticalLayoutGroup' )
  var i1925 = data
  i1924.m_Spacing = i1925[0]
  i1924.m_ChildForceExpandWidth = !!i1925[1]
  i1924.m_ChildForceExpandHeight = !!i1925[2]
  i1924.m_ChildControlWidth = !!i1925[3]
  i1924.m_ChildControlHeight = !!i1925[4]
  i1924.m_ChildScaleWidth = !!i1925[5]
  i1924.m_ChildScaleHeight = !!i1925[6]
  i1924.m_ReverseArrangement = !!i1925[7]
  i1924.m_Padding = UnityEngine.RectOffset.FromPaddings(i1925[8], i1925[9], i1925[10], i1925[11])
  i1924.m_ChildAlignment = i1925[12]
  return i1924
}

Deserializers["UnityEngine.UI.ContentSizeFitter"] = function (request, data, root) {
  var i1926 = root || request.c( 'UnityEngine.UI.ContentSizeFitter' )
  var i1927 = data
  i1926.m_HorizontalFit = i1927[0]
  i1926.m_VerticalFit = i1927[1]
  return i1926
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerContainer"] = function (request, data, root) {
  var i1928 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerContainer' )
  var i1929 = data
  request.r(i1929[0], i1929[1], 0, i1928, 'contentHolder')
  return i1928
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerPanel"] = function (request, data, root) {
  var i1930 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerPanel' )
  var i1931 = data
  request.r(i1931[0], i1931[1], 0, i1930, 'nameLabel')
  request.r(i1931[2], i1931[3], 0, i1930, 'scrollRect')
  request.r(i1931[4], i1931[5], 0, i1930, 'viewport')
  request.r(i1931[6], i1931[7], 0, i1930, 'Canvas')
  return i1930
}

Deserializers["UnityEngine.UI.LayoutElement"] = function (request, data, root) {
  var i1932 = root || request.c( 'UnityEngine.UI.LayoutElement' )
  var i1933 = data
  i1932.m_IgnoreLayout = !!i1933[0]
  i1932.m_MinWidth = i1933[1]
  i1932.m_MinHeight = i1933[2]
  i1932.m_PreferredWidth = i1933[3]
  i1932.m_PreferredHeight = i1933[4]
  i1932.m_FlexibleWidth = i1933[5]
  i1932.m_FlexibleHeight = i1933[6]
  i1932.m_LayoutPriority = i1933[7]
  return i1932
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i1934 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i1935 = data
  request.r(i1935[0], i1935[1], 0, i1934, 'm_ObjectArgument')
  i1934.m_ObjectArgumentAssemblyTypeName = i1935[2]
  i1934.m_IntArgument = i1935[3]
  i1934.m_FloatArgument = i1935[4]
  i1934.m_StringArgument = i1935[5]
  i1934.m_BoolArgument = !!i1935[6]
  return i1934
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i1936 = root || request.c( 'UnityEngine.UI.Text' )
  var i1937 = data
  i1936.m_FontData = request.d('UnityEngine.UI.FontData', i1937[0], i1936.m_FontData)
  i1936.m_Text = i1937[1]
  request.r(i1937[2], i1937[3], 0, i1936, 'm_Material')
  i1936.m_Maskable = !!i1937[4]
  i1936.m_Color = new pc.Color(i1937[5], i1937[6], i1937[7], i1937[8])
  i1936.m_RaycastTarget = !!i1937[9]
  i1936.m_RaycastPadding = new pc.Vec4( i1937[10], i1937[11], i1937[12], i1937[13] )
  return i1936
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i1938 = root || request.c( 'UnityEngine.UI.FontData' )
  var i1939 = data
  request.r(i1939[0], i1939[1], 0, i1938, 'm_Font')
  i1938.m_FontSize = i1939[2]
  i1938.m_FontStyle = i1939[3]
  i1938.m_BestFit = !!i1939[4]
  i1938.m_MinSize = i1939[5]
  i1938.m_MaxSize = i1939[6]
  i1938.m_Alignment = i1939[7]
  i1938.m_AlignByGeometry = !!i1939[8]
  i1938.m_RichText = !!i1939[9]
  i1938.m_HorizontalOverflow = i1939[10]
  i1938.m_VerticalOverflow = i1939[11]
  i1938.m_LineSpacing = i1939[12]
  return i1938
}

Deserializers["UnityEngine.UI.ScrollRect"] = function (request, data, root) {
  var i1940 = root || request.c( 'UnityEngine.UI.ScrollRect' )
  var i1941 = data
  request.r(i1941[0], i1941[1], 0, i1940, 'm_Content')
  i1940.m_Horizontal = !!i1941[2]
  i1940.m_Vertical = !!i1941[3]
  i1940.m_MovementType = i1941[4]
  i1940.m_Elasticity = i1941[5]
  i1940.m_Inertia = !!i1941[6]
  i1940.m_DecelerationRate = i1941[7]
  i1940.m_ScrollSensitivity = i1941[8]
  request.r(i1941[9], i1941[10], 0, i1940, 'm_Viewport')
  request.r(i1941[11], i1941[12], 0, i1940, 'm_HorizontalScrollbar')
  request.r(i1941[13], i1941[14], 0, i1940, 'm_VerticalScrollbar')
  i1940.m_HorizontalScrollbarVisibility = i1941[15]
  i1940.m_VerticalScrollbarVisibility = i1941[16]
  i1940.m_HorizontalScrollbarSpacing = i1941[17]
  i1940.m_VerticalScrollbarSpacing = i1941[18]
  i1940.m_OnValueChanged = request.d('UnityEngine.UI.ScrollRect+ScrollRectEvent', i1941[19], i1940.m_OnValueChanged)
  return i1940
}

Deserializers["UnityEngine.UI.ScrollRect+ScrollRectEvent"] = function (request, data, root) {
  var i1942 = root || request.c( 'UnityEngine.UI.ScrollRect+ScrollRectEvent' )
  var i1943 = data
  i1942.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1943[0], i1942.m_PersistentCalls)
  return i1942
}

Deserializers["UnityEngine.UI.Mask"] = function (request, data, root) {
  var i1944 = root || request.c( 'UnityEngine.UI.Mask' )
  var i1945 = data
  i1944.m_ShowMaskGraphic = !!i1945[0]
  return i1944
}

Deserializers["UnityEngine.UI.Scrollbar"] = function (request, data, root) {
  var i1946 = root || request.c( 'UnityEngine.UI.Scrollbar' )
  var i1947 = data
  request.r(i1947[0], i1947[1], 0, i1946, 'm_HandleRect')
  i1946.m_Direction = i1947[2]
  i1946.m_Value = i1947[3]
  i1946.m_Size = i1947[4]
  i1946.m_NumberOfSteps = i1947[5]
  i1946.m_OnValueChanged = request.d('UnityEngine.UI.Scrollbar+ScrollEvent', i1947[6], i1946.m_OnValueChanged)
  i1946.m_Navigation = request.d('UnityEngine.UI.Navigation', i1947[7], i1946.m_Navigation)
  i1946.m_Transition = i1947[8]
  i1946.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1947[9], i1946.m_Colors)
  i1946.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1947[10], i1946.m_SpriteState)
  i1946.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1947[11], i1946.m_AnimationTriggers)
  i1946.m_Interactable = !!i1947[12]
  request.r(i1947[13], i1947[14], 0, i1946, 'm_TargetGraphic')
  return i1946
}

Deserializers["UnityEngine.UI.Scrollbar+ScrollEvent"] = function (request, data, root) {
  var i1948 = root || request.c( 'UnityEngine.UI.Scrollbar+ScrollEvent' )
  var i1949 = data
  i1948.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1949[0], i1948.m_PersistentCalls)
  return i1948
}

Deserializers["UnityEngine.EventSystems.EventTrigger"] = function (request, data, root) {
  var i1950 = root || request.c( 'UnityEngine.EventSystems.EventTrigger' )
  var i1951 = data
  var i1953 = i1951[0]
  var i1952 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.EventSystems.EventTrigger+Entry')))
  for(var i = 0; i < i1953.length; i += 1) {
    i1952.add(request.d('UnityEngine.EventSystems.EventTrigger+Entry', i1953[i + 0]));
  }
  i1950.m_Delegates = i1952
  return i1950
}

Deserializers["UnityEngine.EventSystems.EventTrigger+Entry"] = function (request, data, root) {
  var i1956 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+Entry' )
  var i1957 = data
  i1956.eventID = i1957[0]
  i1956.callback = request.d('UnityEngine.EventSystems.EventTrigger+TriggerEvent', i1957[1], i1956.callback)
  return i1956
}

Deserializers["UnityEngine.EventSystems.EventTrigger+TriggerEvent"] = function (request, data, root) {
  var i1958 = root || request.c( 'UnityEngine.EventSystems.EventTrigger+TriggerEvent' )
  var i1959 = data
  i1958.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1959[0], i1958.m_PersistentCalls)
  return i1958
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerValue"] = function (request, data, root) {
  var i1960 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerValue' )
  var i1961 = data
  request.r(i1961[0], i1961[1], 0, i1960, 'nameLabel')
  request.r(i1961[2], i1961[3], 0, i1960, 'valueLabel')
  i1960.colorDefault = new pc.Color(i1961[4], i1961[5], i1961[6], i1961[7])
  i1960.colorSelected = new pc.Color(i1961[8], i1961[9], i1961[10], i1961[11])
  return i1960
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerToggle"] = function (request, data, root) {
  var i1962 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerToggle' )
  var i1963 = data
  request.r(i1963[0], i1963[1], 0, i1962, 'nameLabel')
  request.r(i1963[2], i1963[3], 0, i1962, 'valueToggle')
  request.r(i1963[4], i1963[5], 0, i1962, 'checkmarkImage')
  i1962.colorDefault = new pc.Color(i1963[6], i1963[7], i1963[8], i1963[9])
  i1962.colorSelected = new pc.Color(i1963[10], i1963[11], i1963[12], i1963[13])
  return i1962
}

Deserializers["UnityEngine.UI.Toggle"] = function (request, data, root) {
  var i1964 = root || request.c( 'UnityEngine.UI.Toggle' )
  var i1965 = data
  i1964.toggleTransition = i1965[0]
  request.r(i1965[1], i1965[2], 0, i1964, 'graphic')
  i1964.onValueChanged = request.d('UnityEngine.UI.Toggle+ToggleEvent', i1965[3], i1964.onValueChanged)
  request.r(i1965[4], i1965[5], 0, i1964, 'm_Group')
  i1964.m_IsOn = !!i1965[6]
  i1964.m_Navigation = request.d('UnityEngine.UI.Navigation', i1965[7], i1964.m_Navigation)
  i1964.m_Transition = i1965[8]
  i1964.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1965[9], i1964.m_Colors)
  i1964.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1965[10], i1964.m_SpriteState)
  i1964.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1965[11], i1964.m_AnimationTriggers)
  i1964.m_Interactable = !!i1965[12]
  request.r(i1965[13], i1965[14], 0, i1964, 'm_TargetGraphic')
  return i1964
}

Deserializers["UnityEngine.UI.Toggle+ToggleEvent"] = function (request, data, root) {
  var i1966 = root || request.c( 'UnityEngine.UI.Toggle+ToggleEvent' )
  var i1967 = data
  i1966.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1967[0], i1966.m_PersistentCalls)
  return i1966
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerIntField"] = function (request, data, root) {
  var i1968 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerIntField' )
  var i1969 = data
  request.r(i1969[0], i1969[1], 0, i1968, 'nameLabel')
  request.r(i1969[2], i1969[3], 0, i1968, 'valueLabel')
  i1968.colorDefault = new pc.Color(i1969[4], i1969[5], i1969[6], i1969[7])
  i1968.colorSelected = new pc.Color(i1969[8], i1969[9], i1969[10], i1969[11])
  return i1968
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerUIntField"] = function (request, data, root) {
  var i1970 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerUIntField' )
  var i1971 = data
  request.r(i1971[0], i1971[1], 0, i1970, 'nameLabel')
  request.r(i1971[2], i1971[3], 0, i1970, 'valueLabel')
  i1970.colorDefault = new pc.Color(i1971[4], i1971[5], i1971[6], i1971[7])
  i1970.colorSelected = new pc.Color(i1971[8], i1971[9], i1971[10], i1971[11])
  return i1970
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerFloatField"] = function (request, data, root) {
  var i1972 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerFloatField' )
  var i1973 = data
  request.r(i1973[0], i1973[1], 0, i1972, 'nameLabel')
  request.r(i1973[2], i1973[3], 0, i1972, 'valueLabel')
  i1972.colorDefault = new pc.Color(i1973[4], i1973[5], i1973[6], i1973[7])
  i1972.colorSelected = new pc.Color(i1973[8], i1973[9], i1973[10], i1973[11])
  return i1972
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerEnumField"] = function (request, data, root) {
  var i1974 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerEnumField' )
  var i1975 = data
  request.r(i1975[0], i1975[1], 0, i1974, 'nextButtonText')
  request.r(i1975[2], i1975[3], 0, i1974, 'previousButtonText')
  request.r(i1975[4], i1975[5], 0, i1974, 'nameLabel')
  request.r(i1975[6], i1975[7], 0, i1974, 'valueLabel')
  i1974.colorDefault = new pc.Color(i1975[8], i1975[9], i1975[10], i1975[11])
  i1974.colorSelected = new pc.Color(i1975[12], i1975[13], i1975[14], i1975[15])
  return i1974
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerButton"] = function (request, data, root) {
  var i1976 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerButton' )
  var i1977 = data
  request.r(i1977[0], i1977[1], 0, i1976, 'nameLabel')
  i1976.colorDefault = new pc.Color(i1977[2], i1977[3], i1977[4], i1977[5])
  i1976.colorSelected = new pc.Color(i1977[6], i1977[7], i1977[8], i1977[9])
  return i1976
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerFoldout"] = function (request, data, root) {
  var i1978 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerFoldout' )
  var i1979 = data
  request.r(i1979[0], i1979[1], 0, i1978, 'nameLabel')
  request.r(i1979[2], i1979[3], 0, i1978, 'valueToggle')
  i1978.colorDefault = new pc.Color(i1979[4], i1979[5], i1979[6], i1979[7])
  i1978.colorSelected = new pc.Color(i1979[8], i1979[9], i1979[10], i1979[11])
  return i1978
}

Deserializers["UnityEngine.Rendering.UI.UIFoldout"] = function (request, data, root) {
  var i1980 = root || request.c( 'UnityEngine.Rendering.UI.UIFoldout' )
  var i1981 = data
  request.r(i1981[0], i1981[1], 0, i1980, 'content')
  request.r(i1981[2], i1981[3], 0, i1980, 'arrowOpened')
  request.r(i1981[4], i1981[5], 0, i1980, 'arrowClosed')
  i1980.toggleTransition = i1981[6]
  request.r(i1981[7], i1981[8], 0, i1980, 'graphic')
  i1980.onValueChanged = request.d('UnityEngine.UI.Toggle+ToggleEvent', i1981[9], i1980.onValueChanged)
  request.r(i1981[10], i1981[11], 0, i1980, 'm_Group')
  i1980.m_IsOn = !!i1981[12]
  i1980.m_Navigation = request.d('UnityEngine.UI.Navigation', i1981[13], i1980.m_Navigation)
  i1980.m_Transition = i1981[14]
  i1980.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1981[15], i1980.m_Colors)
  i1980.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1981[16], i1980.m_SpriteState)
  i1980.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1981[17], i1980.m_AnimationTriggers)
  i1980.m_Interactable = !!i1981[18]
  request.r(i1981[19], i1981[20], 0, i1980, 'm_TargetGraphic')
  return i1980
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerColor"] = function (request, data, root) {
  var i1982 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerColor' )
  var i1983 = data
  request.r(i1983[0], i1983[1], 0, i1982, 'nameLabel')
  request.r(i1983[2], i1983[3], 0, i1982, 'valueToggle')
  request.r(i1983[4], i1983[5], 0, i1982, 'colorImage')
  request.r(i1983[6], i1983[7], 0, i1982, 'fieldR')
  request.r(i1983[8], i1983[9], 0, i1982, 'fieldG')
  request.r(i1983[10], i1983[11], 0, i1982, 'fieldB')
  request.r(i1983[12], i1983[13], 0, i1982, 'fieldA')
  i1982.colorDefault = new pc.Color(i1983[14], i1983[15], i1983[16], i1983[17])
  i1982.colorSelected = new pc.Color(i1983[18], i1983[19], i1983[20], i1983[21])
  return i1982
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField"] = function (request, data, root) {
  var i1984 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerIndirectFloatField' )
  var i1985 = data
  request.r(i1985[0], i1985[1], 0, i1984, 'nameLabel')
  request.r(i1985[2], i1985[3], 0, i1984, 'valueLabel')
  i1984.colorDefault = new pc.Color(i1985[4], i1985[5], i1985[6], i1985[7])
  i1984.colorSelected = new pc.Color(i1985[8], i1985[9], i1985[10], i1985[11])
  return i1984
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVector2"] = function (request, data, root) {
  var i1986 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVector2' )
  var i1987 = data
  request.r(i1987[0], i1987[1], 0, i1986, 'nameLabel')
  request.r(i1987[2], i1987[3], 0, i1986, 'valueToggle')
  request.r(i1987[4], i1987[5], 0, i1986, 'fieldX')
  request.r(i1987[6], i1987[7], 0, i1986, 'fieldY')
  i1986.colorDefault = new pc.Color(i1987[8], i1987[9], i1987[10], i1987[11])
  i1986.colorSelected = new pc.Color(i1987[12], i1987[13], i1987[14], i1987[15])
  return i1986
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVector3"] = function (request, data, root) {
  var i1988 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVector3' )
  var i1989 = data
  request.r(i1989[0], i1989[1], 0, i1988, 'nameLabel')
  request.r(i1989[2], i1989[3], 0, i1988, 'valueToggle')
  request.r(i1989[4], i1989[5], 0, i1988, 'fieldX')
  request.r(i1989[6], i1989[7], 0, i1988, 'fieldY')
  request.r(i1989[8], i1989[9], 0, i1988, 'fieldZ')
  i1988.colorDefault = new pc.Color(i1989[10], i1989[11], i1989[12], i1989[13])
  i1988.colorSelected = new pc.Color(i1989[14], i1989[15], i1989[16], i1989[17])
  return i1988
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVector4"] = function (request, data, root) {
  var i1990 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVector4' )
  var i1991 = data
  request.r(i1991[0], i1991[1], 0, i1990, 'nameLabel')
  request.r(i1991[2], i1991[3], 0, i1990, 'valueToggle')
  request.r(i1991[4], i1991[5], 0, i1990, 'fieldX')
  request.r(i1991[6], i1991[7], 0, i1990, 'fieldY')
  request.r(i1991[8], i1991[9], 0, i1990, 'fieldZ')
  request.r(i1991[10], i1991[11], 0, i1990, 'fieldW')
  i1990.colorDefault = new pc.Color(i1991[12], i1991[13], i1991[14], i1991[15])
  i1990.colorSelected = new pc.Color(i1991[16], i1991[17], i1991[18], i1991[19])
  return i1990
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerVBox"] = function (request, data, root) {
  var i1992 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerVBox' )
  var i1993 = data
  i1992.colorDefault = new pc.Color(i1993[0], i1993[1], i1993[2], i1993[3])
  i1992.colorSelected = new pc.Color(i1993[4], i1993[5], i1993[6], i1993[7])
  return i1992
}

Deserializers["UnityEngine.UI.HorizontalLayoutGroup"] = function (request, data, root) {
  var i1994 = root || request.c( 'UnityEngine.UI.HorizontalLayoutGroup' )
  var i1995 = data
  i1994.m_Spacing = i1995[0]
  i1994.m_ChildForceExpandWidth = !!i1995[1]
  i1994.m_ChildForceExpandHeight = !!i1995[2]
  i1994.m_ChildControlWidth = !!i1995[3]
  i1994.m_ChildControlHeight = !!i1995[4]
  i1994.m_ChildScaleWidth = !!i1995[5]
  i1994.m_ChildScaleHeight = !!i1995[6]
  i1994.m_ReverseArrangement = !!i1995[7]
  i1994.m_Padding = UnityEngine.RectOffset.FromPaddings(i1995[8], i1995[9], i1995[10], i1995[11])
  i1994.m_ChildAlignment = i1995[12]
  return i1994
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerHBox"] = function (request, data, root) {
  var i1996 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerHBox' )
  var i1997 = data
  i1996.colorDefault = new pc.Color(i1997[0], i1997[1], i1997[2], i1997[3])
  i1996.colorSelected = new pc.Color(i1997[4], i1997[5], i1997[6], i1997[7])
  return i1996
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerGroup"] = function (request, data, root) {
  var i1998 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerGroup' )
  var i1999 = data
  request.r(i1999[0], i1999[1], 0, i1998, 'nameLabel')
  request.r(i1999[2], i1999[3], 0, i1998, 'header')
  i1998.colorDefault = new pc.Color(i1999[4], i1999[5], i1999[6], i1999[7])
  i1998.colorSelected = new pc.Color(i1999[8], i1999[9], i1999[10], i1999[11])
  return i1998
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerBitField"] = function (request, data, root) {
  var i2000 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerBitField' )
  var i2001 = data
  request.r(i2001[0], i2001[1], 0, i2000, 'nameLabel')
  request.r(i2001[2], i2001[3], 0, i2000, 'valueToggle')
  var i2003 = i2001[4]
  var i2002 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle')))
  for(var i = 0; i < i2003.length; i += 2) {
  request.r(i2003[i + 0], i2003[i + 1], 1, i2002, '')
  }
  i2000.toggles = i2002
  i2000.colorDefault = new pc.Color(i2001[5], i2001[6], i2001[7], i2001[8])
  i2000.colorSelected = new pc.Color(i2001[9], i2001[10], i2001[11], i2001[12])
  return i2000
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle"] = function (request, data, root) {
  var i2006 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerIndirectToggle' )
  var i2007 = data
  request.r(i2007[0], i2007[1], 0, i2006, 'nameLabel')
  request.r(i2007[2], i2007[3], 0, i2006, 'valueToggle')
  request.r(i2007[4], i2007[5], 0, i2006, 'checkmarkImage')
  i2006.colorDefault = new pc.Color(i2007[6], i2007[7], i2007[8], i2007[9])
  i2006.colorSelected = new pc.Color(i2007[10], i2007[11], i2007[12], i2007[13])
  return i2006
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory"] = function (request, data, root) {
  var i2008 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory' )
  var i2009 = data
  request.r(i2009[0], i2009[1], 0, i2008, 'nameLabel')
  request.r(i2009[2], i2009[3], 0, i2008, 'valueToggle')
  request.r(i2009[4], i2009[5], 0, i2008, 'checkmarkImage')
  i2008.colorDefault = new pc.Color(i2009[6], i2009[7], i2009[8], i2009[9])
  i2008.colorSelected = new pc.Color(i2009[10], i2009[11], i2009[12], i2009[13])
  return i2008
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory"] = function (request, data, root) {
  var i2010 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory' )
  var i2011 = data
  request.r(i2011[0], i2011[1], 0, i2010, 'nextButtonText')
  request.r(i2011[2], i2011[3], 0, i2010, 'previousButtonText')
  request.r(i2011[4], i2011[5], 0, i2010, 'nameLabel')
  request.r(i2011[6], i2011[7], 0, i2010, 'valueLabel')
  i2010.colorDefault = new pc.Color(i2011[8], i2011[9], i2011[10], i2011[11])
  i2010.colorSelected = new pc.Color(i2011[12], i2011[13], i2011[14], i2011[15])
  return i2010
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerRow"] = function (request, data, root) {
  var i2012 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerRow' )
  var i2013 = data
  request.r(i2013[0], i2013[1], 0, i2012, 'nameLabel')
  request.r(i2013[2], i2013[3], 0, i2012, 'valueToggle')
  i2012.colorDefault = new pc.Color(i2013[4], i2013[5], i2013[6], i2013[7])
  i2012.colorSelected = new pc.Color(i2013[8], i2013[9], i2013[10], i2013[11])
  return i2012
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerMessageBox"] = function (request, data, root) {
  var i2014 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerMessageBox' )
  var i2015 = data
  request.r(i2015[0], i2015[1], 0, i2014, 'nameLabel')
  i2014.colorDefault = new pc.Color(i2015[2], i2015[3], i2015[4], i2015[5])
  i2014.colorSelected = new pc.Color(i2015[6], i2015[7], i2015[8], i2015[9])
  return i2014
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerProgressBar"] = function (request, data, root) {
  var i2016 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerProgressBar' )
  var i2017 = data
  request.r(i2017[0], i2017[1], 0, i2016, 'nameLabel')
  request.r(i2017[2], i2017[3], 0, i2016, 'valueLabel')
  request.r(i2017[4], i2017[5], 0, i2016, 'progressBarRect')
  i2016.colorDefault = new pc.Color(i2017[6], i2017[7], i2017[8], i2017[9])
  i2016.colorSelected = new pc.Color(i2017[10], i2017[11], i2017[12], i2017[13])
  return i2016
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerValueTuple"] = function (request, data, root) {
  var i2018 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerValueTuple' )
  var i2019 = data
  request.r(i2019[0], i2019[1], 0, i2018, 'nameLabel')
  request.r(i2019[2], i2019[3], 0, i2018, 'valueLabel')
  i2018.colorDefault = new pc.Color(i2019[4], i2019[5], i2019[6], i2019[7])
  i2018.colorSelected = new pc.Color(i2019[8], i2019[9], i2019[10], i2019[11])
  return i2018
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerObject"] = function (request, data, root) {
  var i2020 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerObject' )
  var i2021 = data
  request.r(i2021[0], i2021[1], 0, i2020, 'nameLabel')
  request.r(i2021[2], i2021[3], 0, i2020, 'valueLabel')
  i2020.colorDefault = new pc.Color(i2021[4], i2021[5], i2021[6], i2021[7])
  i2020.colorSelected = new pc.Color(i2021[8], i2021[9], i2021[10], i2021[11])
  return i2020
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerObjectList"] = function (request, data, root) {
  var i2022 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerObjectList' )
  var i2023 = data
  request.r(i2023[0], i2023[1], 0, i2022, 'nextButtonText')
  request.r(i2023[2], i2023[3], 0, i2022, 'previousButtonText')
  request.r(i2023[4], i2023[5], 0, i2022, 'nameLabel')
  request.r(i2023[6], i2023[7], 0, i2022, 'valueLabel')
  i2022.colorDefault = new pc.Color(i2023[8], i2023[9], i2023[10], i2023[11])
  i2022.colorSelected = new pc.Color(i2023[12], i2023[13], i2023[14], i2023[15])
  return i2022
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerObjectPopupField"] = function (request, data, root) {
  var i2024 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerObjectPopupField' )
  var i2025 = data
  request.r(i2025[0], i2025[1], 0, i2024, 'nextButtonText')
  request.r(i2025[2], i2025[3], 0, i2024, 'previousButtonText')
  request.r(i2025[4], i2025[5], 0, i2024, 'nameLabel')
  request.r(i2025[6], i2025[7], 0, i2024, 'valueLabel')
  i2024.colorDefault = new pc.Color(i2025[8], i2025[9], i2025[10], i2025[11])
  i2024.colorSelected = new pc.Color(i2025[12], i2025[13], i2025[14], i2025[15])
  return i2024
}

Deserializers["UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas"] = function (request, data, root) {
  var i2026 = root || request.c( 'UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas' )
  var i2027 = data
  request.r(i2027[0], i2027[1], 0, i2026, 'panel')
  request.r(i2027[2], i2027[3], 0, i2026, 'valuePrefab')
  return i2026
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset"] = function (request, data, root) {
  var i2028 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.UniversalRenderPipelineAsset' )
  var i2029 = data
  i2028.AdditionalLightsRenderingMode = i2029[0]
  i2028.LightRenderingMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode', i2029[1], i2028.LightRenderingMode)
  i2028.MainLightRenderingModeValue = i2029[2]
  i2028.SupportsMainLightShadows = !!i2029[3]
  i2028.MainLightShadowmapResolutionValue = i2029[4]
  i2028.SupportsSoftShadows = !!i2029[5]
  i2028.SoftShadowQualityValue = i2029[6]
  i2028.ShadowDistance = i2029[7]
  i2028.ShadowCascadeCount = i2029[8]
  i2028.Cascade2Split = i2029[9]
  i2028.Cascade3Split = new pc.Vec2( i2029[10], i2029[11] )
  i2028.Cascade4Split = new pc.Vec3( i2029[12], i2029[13], i2029[14] )
  i2028.CascadeBorder = i2029[15]
  i2028.ShadowDepthBias = i2029[16]
  i2028.ShadowNormalBias = i2029[17]
  i2028.RequireDepthTexture = !!i2029[18]
  i2028.RequireOpaqueTexture = !!i2029[19]
  i2028.scriptableRendererData = request.d('Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData', i2029[20], i2028.scriptableRendererData)
  return i2028
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode"] = function (request, data, root) {
  var i2030 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.LightRenderingMode' )
  var i2031 = data
  i2030.Disabled = i2031[0]
  i2030.PerVertex = i2031[1]
  i2030.PerPixel = i2031[2]
  return i2030
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData"] = function (request, data, root) {
  var i2032 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ScriptableRendererData' )
  var i2033 = data
  i2032.opaqueLayerMask = i2033[0]
  i2032.transparentLayerMask = i2033[1]
  var i2035 = i2033[2]
  var i2034 = []
  for(var i = 0; i < i2035.length; i += 1) {
    i2034.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects', i2035[i + 0]) );
  }
  i2032.RenderObjectsFeatures = i2034
  i2032.name = i2033[3]
  return i2032
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects"] = function (request, data, root) {
  var i2038 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects' )
  var i2039 = data
  i2038.settings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings', i2039[0], i2038.settings)
  i2038.name = i2039[1]
  i2038.typeName = i2039[2]
  return i2038
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i2040 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i2041 = data
  var i2043 = i2041[0]
  var i2042 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i2043.length; i += 1) {
    i2042.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i2043[i + 0]));
  }
  i2040.ShaderCompilationErrors = i2042
  i2040.name = i2041[1]
  i2040.guid = i2041[2]
  var i2045 = i2041[3]
  var i2044 = []
  for(var i = 0; i < i2045.length; i += 1) {
    i2044.push( i2045[i + 0] );
  }
  i2040.shaderDefinedKeywords = i2044
  var i2047 = i2041[4]
  var i2046 = []
  for(var i = 0; i < i2047.length; i += 1) {
    i2046.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i2047[i + 0]) );
  }
  i2040.passes = i2046
  var i2049 = i2041[5]
  var i2048 = []
  for(var i = 0; i < i2049.length; i += 1) {
    i2048.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i2049[i + 0]) );
  }
  i2040.usePasses = i2048
  var i2051 = i2041[6]
  var i2050 = []
  for(var i = 0; i < i2051.length; i += 1) {
    i2050.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i2051[i + 0]) );
  }
  i2040.defaultParameterValues = i2050
  request.r(i2041[7], i2041[8], 0, i2040, 'unityFallbackShader')
  i2040.readDepth = !!i2041[9]
  i2040.hasDepthOnlyPass = !!i2041[10]
  i2040.isCreatedByShaderGraph = !!i2041[11]
  i2040.disableBatching = !!i2041[12]
  i2040.compiled = !!i2041[13]
  return i2040
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i2054 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i2055 = data
  i2054.shaderName = i2055[0]
  i2054.errorMessage = i2055[1]
  return i2054
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i2060 = root || new pc.UnityShaderPass()
  var i2061 = data
  i2060.id = i2061[0]
  i2060.subShaderIndex = i2061[1]
  i2060.name = i2061[2]
  i2060.passType = i2061[3]
  i2060.grabPassTextureName = i2061[4]
  i2060.usePass = !!i2061[5]
  i2060.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[6], i2060.zTest)
  i2060.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[7], i2060.zWrite)
  i2060.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[8], i2060.culling)
  i2060.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2061[9], i2060.blending)
  i2060.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2061[10], i2060.alphaBlending)
  i2060.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[11], i2060.colorWriteMask)
  i2060.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[12], i2060.offsetUnits)
  i2060.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[13], i2060.offsetFactor)
  i2060.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[14], i2060.stencilRef)
  i2060.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[15], i2060.stencilReadMask)
  i2060.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2061[16], i2060.stencilWriteMask)
  i2060.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2061[17], i2060.stencilOp)
  i2060.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2061[18], i2060.stencilOpFront)
  i2060.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2061[19], i2060.stencilOpBack)
  var i2063 = i2061[20]
  var i2062 = []
  for(var i = 0; i < i2063.length; i += 1) {
    i2062.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i2063[i + 0]) );
  }
  i2060.tags = i2062
  var i2065 = i2061[21]
  var i2064 = []
  for(var i = 0; i < i2065.length; i += 1) {
    i2064.push( i2065[i + 0] );
  }
  i2060.passDefinedKeywords = i2064
  var i2067 = i2061[22]
  var i2066 = []
  for(var i = 0; i < i2067.length; i += 1) {
    i2066.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i2067[i + 0]) );
  }
  i2060.passDefinedKeywordGroups = i2066
  var i2069 = i2061[23]
  var i2068 = []
  for(var i = 0; i < i2069.length; i += 1) {
    i2068.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2069[i + 0]) );
  }
  i2060.variants = i2068
  var i2071 = i2061[24]
  var i2070 = []
  for(var i = 0; i < i2071.length; i += 1) {
    i2070.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2071[i + 0]) );
  }
  i2060.excludedVariants = i2070
  i2060.hasDepthReader = !!i2061[25]
  return i2060
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i2072 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i2073 = data
  i2072.val = i2073[0]
  i2072.name = i2073[1]
  return i2072
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i2074 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i2075 = data
  i2074.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2075[0], i2074.src)
  i2074.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2075[1], i2074.dst)
  i2074.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2075[2], i2074.op)
  return i2074
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i2076 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i2077 = data
  i2076.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2077[0], i2076.pass)
  i2076.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2077[1], i2076.fail)
  i2076.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2077[2], i2076.zFail)
  i2076.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2077[3], i2076.comp)
  return i2076
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i2080 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i2081 = data
  i2080.name = i2081[0]
  i2080.value = i2081[1]
  return i2080
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i2084 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i2085 = data
  var i2087 = i2085[0]
  var i2086 = []
  for(var i = 0; i < i2087.length; i += 1) {
    i2086.push( i2087[i + 0] );
  }
  i2084.keywords = i2086
  i2084.hasDiscard = !!i2085[1]
  return i2084
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i2090 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i2091 = data
  i2090.passId = i2091[0]
  i2090.subShaderIndex = i2091[1]
  var i2093 = i2091[2]
  var i2092 = []
  for(var i = 0; i < i2093.length; i += 1) {
    i2092.push( i2093[i + 0] );
  }
  i2090.keywords = i2092
  i2090.vertexProgram = i2091[3]
  i2090.fragmentProgram = i2091[4]
  i2090.exportedForWebGl2 = !!i2091[5]
  i2090.readDepth = !!i2091[6]
  return i2090
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i2096 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i2097 = data
  request.r(i2097[0], i2097[1], 0, i2096, 'shader')
  i2096.pass = i2097[2]
  return i2096
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i2100 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i2101 = data
  i2100.name = i2101[0]
  i2100.type = i2101[1]
  i2100.value = new pc.Vec4( i2101[2], i2101[3], i2101[4], i2101[5] )
  i2100.textureValue = i2101[6]
  i2100.shaderPropertyFlag = i2101[7]
  return i2100
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i2102 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i2103 = data
  i2102.name = i2103[0]
  request.r(i2103[1], i2103[2], 0, i2102, 'texture')
  i2102.aabb = i2103[3]
  i2102.vertices = i2103[4]
  i2102.triangles = i2103[5]
  i2102.textureRect = UnityEngine.Rect.MinMaxRect(i2103[6], i2103[7], i2103[8], i2103[9])
  i2102.packedRect = UnityEngine.Rect.MinMaxRect(i2103[10], i2103[11], i2103[12], i2103[13])
  i2102.border = new pc.Vec4( i2103[14], i2103[15], i2103[16], i2103[17] )
  i2102.transparency = i2103[18]
  i2102.bounds = i2103[19]
  i2102.pixelsPerUnit = i2103[20]
  i2102.textureWidth = i2103[21]
  i2102.textureHeight = i2103[22]
  i2102.nativeSize = new pc.Vec2( i2103[23], i2103[24] )
  i2102.pivot = new pc.Vec2( i2103[25], i2103[26] )
  i2102.textureRectOffset = new pc.Vec2( i2103[27], i2103[28] )
  return i2102
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i2104 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i2105 = data
  i2104.name = i2105[0]
  return i2104
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i2106 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i2107 = data
  i2106.name = i2107[0]
  i2106.ascent = i2107[1]
  i2106.originalLineHeight = i2107[2]
  i2106.fontSize = i2107[3]
  var i2109 = i2107[4]
  var i2108 = []
  for(var i = 0; i < i2109.length; i += 1) {
    i2108.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i2109[i + 0]) );
  }
  i2106.characterInfo = i2108
  request.r(i2107[5], i2107[6], 0, i2106, 'texture')
  i2106.originalFontSize = i2107[7]
  return i2106
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i2112 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i2113 = data
  i2112.index = i2113[0]
  i2112.advance = i2113[1]
  i2112.bearing = i2113[2]
  i2112.glyphWidth = i2113[3]
  i2112.glyphHeight = i2113[4]
  i2112.minX = i2113[5]
  i2112.maxX = i2113[6]
  i2112.minY = i2113[7]
  i2112.maxY = i2113[8]
  i2112.uvBottomLeftX = i2113[9]
  i2112.uvBottomLeftY = i2113[10]
  i2112.uvBottomRightX = i2113[11]
  i2112.uvBottomRightY = i2113[12]
  i2112.uvTopLeftX = i2113[13]
  i2112.uvTopLeftY = i2113[14]
  i2112.uvTopRightX = i2113[15]
  i2112.uvTopRightY = i2113[16]
  return i2112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i2114 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i2115 = data
  i2114.name = i2115[0]
  i2114.bytes64 = i2115[1]
  i2114.data = i2115[2]
  return i2114
}

Deserializers["Bluzzle.Art.VisualProfile"] = function (request, data, root) {
  var i2116 = root || request.c( 'Bluzzle.Art.VisualProfile' )
  var i2117 = data
  i2116.boardSize = new pc.Vec2( i2117[0], i2117[1] )
  i2116.cameraTilt = i2117[2]
  i2116.referenceWidth = i2117[3]
  i2116.referenceAspect = i2117[4]
  i2116.blockSize = new pc.Vec3( i2117[5], i2117[6], i2117[7] )
  i2116.bevel = i2117[8]
  i2116.bevelSegments = i2117[9]
  i2116.top = new pc.Color(i2117[10], i2117[11], i2117[12], i2117[13])
  i2116.bottom = new pc.Color(i2117[14], i2117[15], i2117[16], i2117[17])
  i2116.glow = new pc.Color(i2117[18], i2117[19], i2117[20], i2117[21])
  i2116.board = new pc.Color(i2117[22], i2117[23], i2117[24], i2117[25])
  i2116.frame = new pc.Color(i2117[26], i2117[27], i2117[28], i2117[29])
  var i2119 = i2117[30]
  var i2118 = []
  for(var i = 0; i < i2119.length; i += 4) {
    i2118.push( new pc.Color(i2119[i + 0], i2119[i + 1], i2119[i + 2], i2119[i + 3]) );
  }
  i2116.palette = i2118
  i2116.gloss = i2117[31]
  i2116.rim = i2117[32]
  i2116.ambient = i2117[33]
  i2116.glossBand = new pc.Vec2( i2117[34], i2117[35] )
  i2116.poolRadii = new pc.Vec2( i2117[36], i2117[37] )
  return i2116
}

Deserializers["Bluzzle.Game.GameTuning"] = function (request, data, root) {
  var i2122 = root || request.c( 'Bluzzle.Game.GameTuning' )
  var i2123 = data
  request.r(i2123[0], i2123[1], 0, i2122, 'visuals')
  request.r(i2123[2], i2123[3], 0, i2122, 'blockMesh')
  request.r(i2123[4], i2123[5], 0, i2122, 'tileMesh')
  request.r(i2123[6], i2123[7], 0, i2122, 'frameMesh')
  request.r(i2123[8], i2123[9], 0, i2122, 'floorMesh')
  request.r(i2123[10], i2123[11], 0, i2122, 'blockMaterial')
  request.r(i2123[12], i2123[13], 0, i2122, 'backgroundMaterial')
  request.r(i2123[14], i2123[15], 0, i2122, 'glowMaterial')
  request.r(i2123[16], i2123[17], 0, i2122, 'font')
  var i2125 = i2123[18]
  var i2124 = []
  for(var i = 0; i < i2125.length; i += 2) {
  request.r(i2125[i + 0], i2125[i + 1], 2, i2124, '')
  }
  i2122.music = i2124
  var i2127 = i2123[19]
  var i2126 = []
  for(var i = 0; i < i2127.length; i += 2) {
  request.r(i2127[i + 0], i2127[i + 1], 2, i2126, '')
  }
  i2122.sounds = i2126
  request.r(i2123[20], i2123[21], 0, i2122, 'inlayAtlas')
  var i2129 = i2123[22]
  var i2128 = []
  for(var i = 0; i < i2129.length; i += 1) {
    i2128.push( request.d('Bluzzle.Game.GameTuning+Plate', i2129[i + 0]) );
  }
  i2122.plates = i2128
  i2122.puzzleClay = new pc.Color(i2123[23], i2123[24], i2123[25], i2123[26])
  i2122.puzzleGuideTint = new pc.Color(i2123[27], i2123[28], i2123[29], i2123[30])
  i2122.puzzleGuideInk = i2123[31]
  i2122.unfinishedInk = i2123[32]
  i2122.revealSeconds = i2123[33]
  i2122.predictionInk = i2123[34]
  i2122.rushAfterglow = i2123[35]
  i2122.flipTurnSeconds = i2123[36]
  i2122.mosaicGlaze = i2123[37]
  i2122.flipBloomSeconds = i2123[38]
  i2122.mosaicBloomSeconds = i2123[39]
  i2122.failureWiltSeconds = i2123[40]
  var i2131 = i2123[41]
  var i2130 = []
  for(var i = 0; i < i2131.length; i += 1) {
    i2130.push( request.d('Bluzzle.Game.GameTuning+RoundLimits', i2131[i + 0]) );
  }
  i2122.flipLimits = i2130
  var i2133 = i2123[42]
  var i2132 = []
  for(var i = 0; i < i2133.length; i += 1) {
    i2132.push( request.d('Bluzzle.Game.GameTuning+RoundLimits', i2133[i + 0]) );
  }
  i2122.mosaicLimits = i2132
  return i2122
}

Deserializers["Bluzzle.Game.GameTuning+Plate"] = function (request, data, root) {
  var i2138 = root || request.c( 'Bluzzle.Game.GameTuning+Plate' )
  var i2139 = data
  i2138.title = i2139[0]
  i2138.offsetInCells = new pc.Vec2( i2139[1], i2139[2] )
  i2138.scale = i2139[3]
  i2138.tint = new pc.Color(i2139[4], i2139[5], i2139[6], i2139[7])
  return i2138
}

Deserializers["Bluzzle.Game.GameTuning+RoundLimits"] = function (request, data, root) {
  var i2142 = root || request.c( 'Bluzzle.Game.GameTuning+RoundLimits' )
  var i2143 = data
  i2142.seconds = i2143[0]
  i2142.moves = i2143[1]
  return i2142
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i2144 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i2145 = data
  request.r(i2145[0], i2145[1], 0, i2144, 'atlas')
  i2144.normalStyle = i2145[2]
  i2144.normalSpacingOffset = i2145[3]
  i2144.boldStyle = i2145[4]
  i2144.boldSpacing = i2145[5]
  i2144.italicStyle = i2145[6]
  i2144.tabSize = i2145[7]
  i2144.hashCode = i2145[8]
  request.r(i2145[9], i2145[10], 0, i2144, 'material')
  i2144.materialHashCode = i2145[11]
  i2144.m_Version = i2145[12]
  i2144.m_SourceFontFileGUID = i2145[13]
  request.r(i2145[14], i2145[15], 0, i2144, 'm_SourceFontFile_EditorRef')
  request.r(i2145[16], i2145[17], 0, i2144, 'm_SourceFontFile')
  i2144.m_AtlasPopulationMode = i2145[18]
  i2144.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i2145[19], i2144.m_FaceInfo)
  var i2147 = i2145[20]
  var i2146 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i2147.length; i += 1) {
    i2146.add(request.d('UnityEngine.TextCore.Glyph', i2147[i + 0]));
  }
  i2144.m_GlyphTable = i2146
  var i2149 = i2145[21]
  var i2148 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i2149.length; i += 1) {
    i2148.add(request.d('TMPro.TMP_Character', i2149[i + 0]));
  }
  i2144.m_CharacterTable = i2148
  var i2151 = i2145[22]
  var i2150 = []
  for(var i = 0; i < i2151.length; i += 2) {
  request.r(i2151[i + 0], i2151[i + 1], 2, i2150, '')
  }
  i2144.m_AtlasTextures = i2150
  i2144.m_AtlasTextureIndex = i2145[23]
  i2144.m_IsMultiAtlasTexturesEnabled = !!i2145[24]
  i2144.m_ClearDynamicDataOnBuild = !!i2145[25]
  var i2153 = i2145[26]
  var i2152 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i2153.length; i += 1) {
    i2152.add(request.d('UnityEngine.TextCore.GlyphRect', i2153[i + 0]));
  }
  i2144.m_UsedGlyphRects = i2152
  var i2155 = i2145[27]
  var i2154 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i2155.length; i += 1) {
    i2154.add(request.d('UnityEngine.TextCore.GlyphRect', i2155[i + 0]));
  }
  i2144.m_FreeGlyphRects = i2154
  i2144.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i2145[28], i2144.m_fontInfo)
  i2144.m_AtlasWidth = i2145[29]
  i2144.m_AtlasHeight = i2145[30]
  i2144.m_AtlasPadding = i2145[31]
  i2144.m_AtlasRenderMode = i2145[32]
  var i2157 = i2145[33]
  var i2156 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i2157.length; i += 1) {
    i2156.add(request.d('TMPro.TMP_Glyph', i2157[i + 0]));
  }
  i2144.m_glyphInfoList = i2156
  i2144.m_KerningTable = request.d('TMPro.KerningTable', i2145[34], i2144.m_KerningTable)
  i2144.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i2145[35], i2144.m_FontFeatureTable)
  var i2159 = i2145[36]
  var i2158 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i2159.length; i += 2) {
  request.r(i2159[i + 0], i2159[i + 1], 1, i2158, '')
  }
  i2144.fallbackFontAssets = i2158
  var i2161 = i2145[37]
  var i2160 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i2161.length; i += 2) {
  request.r(i2161[i + 0], i2161[i + 1], 1, i2160, '')
  }
  i2144.m_FallbackFontAssetTable = i2160
  i2144.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i2145[38], i2144.m_CreationSettings)
  var i2163 = i2145[39]
  var i2162 = []
  for(var i = 0; i < i2163.length; i += 1) {
    i2162.push( request.d('TMPro.TMP_FontWeightPair', i2163[i + 0]) );
  }
  i2144.m_FontWeightTable = i2162
  var i2165 = i2145[40]
  var i2164 = []
  for(var i = 0; i < i2165.length; i += 1) {
    i2164.push( request.d('TMPro.TMP_FontWeightPair', i2165[i + 0]) );
  }
  i2144.fontWeights = i2164
  return i2144
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i2166 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i2167 = data
  i2166.m_FaceIndex = i2167[0]
  i2166.m_FamilyName = i2167[1]
  i2166.m_StyleName = i2167[2]
  i2166.m_PointSize = i2167[3]
  i2166.m_Scale = i2167[4]
  i2166.m_UnitsPerEM = i2167[5]
  i2166.m_LineHeight = i2167[6]
  i2166.m_AscentLine = i2167[7]
  i2166.m_CapLine = i2167[8]
  i2166.m_MeanLine = i2167[9]
  i2166.m_Baseline = i2167[10]
  i2166.m_DescentLine = i2167[11]
  i2166.m_SuperscriptOffset = i2167[12]
  i2166.m_SuperscriptSize = i2167[13]
  i2166.m_SubscriptOffset = i2167[14]
  i2166.m_SubscriptSize = i2167[15]
  i2166.m_UnderlineOffset = i2167[16]
  i2166.m_UnderlineThickness = i2167[17]
  i2166.m_StrikethroughOffset = i2167[18]
  i2166.m_StrikethroughThickness = i2167[19]
  i2166.m_TabWidth = i2167[20]
  return i2166
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i2170 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i2171 = data
  i2170.m_Index = i2171[0]
  i2170.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i2171[1], i2170.m_Metrics)
  i2170.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i2171[2], i2170.m_GlyphRect)
  i2170.m_Scale = i2171[3]
  i2170.m_AtlasIndex = i2171[4]
  i2170.m_ClassDefinitionType = i2171[5]
  return i2170
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i2172 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i2173 = data
  i2172.m_Width = i2173[0]
  i2172.m_Height = i2173[1]
  i2172.m_HorizontalBearingX = i2173[2]
  i2172.m_HorizontalBearingY = i2173[3]
  i2172.m_HorizontalAdvance = i2173[4]
  return i2172
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i2174 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i2175 = data
  i2174.m_X = i2175[0]
  i2174.m_Y = i2175[1]
  i2174.m_Width = i2175[2]
  i2174.m_Height = i2175[3]
  return i2174
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i2178 = root || request.c( 'TMPro.TMP_Character' )
  var i2179 = data
  i2178.m_ElementType = i2179[0]
  i2178.m_Unicode = i2179[1]
  i2178.m_GlyphIndex = i2179[2]
  i2178.m_Scale = i2179[3]
  return i2178
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i2184 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i2185 = data
  i2184.Name = i2185[0]
  i2184.PointSize = i2185[1]
  i2184.Scale = i2185[2]
  i2184.CharacterCount = i2185[3]
  i2184.LineHeight = i2185[4]
  i2184.Baseline = i2185[5]
  i2184.Ascender = i2185[6]
  i2184.CapHeight = i2185[7]
  i2184.Descender = i2185[8]
  i2184.CenterLine = i2185[9]
  i2184.SuperscriptOffset = i2185[10]
  i2184.SubscriptOffset = i2185[11]
  i2184.SubSize = i2185[12]
  i2184.Underline = i2185[13]
  i2184.UnderlineThickness = i2185[14]
  i2184.strikethrough = i2185[15]
  i2184.strikethroughThickness = i2185[16]
  i2184.TabWidth = i2185[17]
  i2184.Padding = i2185[18]
  i2184.AtlasWidth = i2185[19]
  i2184.AtlasHeight = i2185[20]
  return i2184
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i2188 = root || request.c( 'TMPro.TMP_Glyph' )
  var i2189 = data
  i2188.id = i2189[0]
  i2188.x = i2189[1]
  i2188.y = i2189[2]
  i2188.width = i2189[3]
  i2188.height = i2189[4]
  i2188.xOffset = i2189[5]
  i2188.yOffset = i2189[6]
  i2188.xAdvance = i2189[7]
  i2188.scale = i2189[8]
  return i2188
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i2190 = root || request.c( 'TMPro.KerningTable' )
  var i2191 = data
  var i2193 = i2191[0]
  var i2192 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i2193.length; i += 1) {
    i2192.add(request.d('TMPro.KerningPair', i2193[i + 0]));
  }
  i2190.kerningPairs = i2192
  return i2190
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i2196 = root || request.c( 'TMPro.KerningPair' )
  var i2197 = data
  i2196.xOffset = i2197[0]
  i2196.m_FirstGlyph = i2197[1]
  i2196.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i2197[2], i2196.m_FirstGlyphAdjustments)
  i2196.m_SecondGlyph = i2197[3]
  i2196.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i2197[4], i2196.m_SecondGlyphAdjustments)
  i2196.m_IgnoreSpacingAdjustments = !!i2197[5]
  return i2196
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i2198 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i2199 = data
  var i2201 = i2199[0]
  var i2200 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i2201.length; i += 1) {
    i2200.add(request.d('TMPro.TMP_GlyphPairAdjustmentRecord', i2201[i + 0]));
  }
  i2198.m_GlyphPairAdjustmentRecords = i2200
  return i2198
}

Deserializers["TMPro.TMP_GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i2204 = root || request.c( 'TMPro.TMP_GlyphPairAdjustmentRecord' )
  var i2205 = data
  i2204.m_FirstAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i2205[0], i2204.m_FirstAdjustmentRecord)
  i2204.m_SecondAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i2205[1], i2204.m_SecondAdjustmentRecord)
  i2204.m_FeatureLookupFlags = i2205[2]
  return i2204
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i2208 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i2209 = data
  i2208.sourceFontFileName = i2209[0]
  i2208.sourceFontFileGUID = i2209[1]
  i2208.pointSizeSamplingMode = i2209[2]
  i2208.pointSize = i2209[3]
  i2208.padding = i2209[4]
  i2208.packingMode = i2209[5]
  i2208.atlasWidth = i2209[6]
  i2208.atlasHeight = i2209[7]
  i2208.characterSetSelectionMode = i2209[8]
  i2208.characterSequence = i2209[9]
  i2208.referencedFontAssetGUID = i2209[10]
  i2208.referencedTextAssetGUID = i2209[11]
  i2208.fontStyle = i2209[12]
  i2208.fontStyleModifier = i2209[13]
  i2208.renderMode = i2209[14]
  i2208.includeFontFeatures = !!i2209[15]
  return i2208
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i2212 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i2213 = data
  request.r(i2213[0], i2213[1], 0, i2212, 'regularTypeface')
  request.r(i2213[2], i2213[3], 0, i2212, 'italicTypeface')
  return i2212
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i2214 = root || request.c( 'TMPro.TMP_Settings' )
  var i2215 = data
  i2214.m_enableWordWrapping = !!i2215[0]
  i2214.m_enableKerning = !!i2215[1]
  i2214.m_enableExtraPadding = !!i2215[2]
  i2214.m_enableTintAllSprites = !!i2215[3]
  i2214.m_enableParseEscapeCharacters = !!i2215[4]
  i2214.m_EnableRaycastTarget = !!i2215[5]
  i2214.m_GetFontFeaturesAtRuntime = !!i2215[6]
  i2214.m_missingGlyphCharacter = i2215[7]
  i2214.m_warningsDisabled = !!i2215[8]
  request.r(i2215[9], i2215[10], 0, i2214, 'm_defaultFontAsset')
  i2214.m_defaultFontAssetPath = i2215[11]
  i2214.m_defaultFontSize = i2215[12]
  i2214.m_defaultAutoSizeMinRatio = i2215[13]
  i2214.m_defaultAutoSizeMaxRatio = i2215[14]
  i2214.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i2215[15], i2215[16] )
  i2214.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i2215[17], i2215[18] )
  i2214.m_autoSizeTextContainer = !!i2215[19]
  i2214.m_IsTextObjectScaleStatic = !!i2215[20]
  var i2217 = i2215[21]
  var i2216 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i2217.length; i += 2) {
  request.r(i2217[i + 0], i2217[i + 1], 1, i2216, '')
  }
  i2214.m_fallbackFontAssets = i2216
  i2214.m_matchMaterialPreset = !!i2215[22]
  request.r(i2215[23], i2215[24], 0, i2214, 'm_defaultSpriteAsset')
  i2214.m_defaultSpriteAssetPath = i2215[25]
  i2214.m_enableEmojiSupport = !!i2215[26]
  i2214.m_MissingCharacterSpriteUnicode = i2215[27]
  i2214.m_defaultColorGradientPresetsPath = i2215[28]
  request.r(i2215[29], i2215[30], 0, i2214, 'm_defaultStyleSheet')
  i2214.m_StyleSheetsResourcePath = i2215[31]
  request.r(i2215[32], i2215[33], 0, i2214, 'm_leadingCharacters')
  request.r(i2215[34], i2215[35], 0, i2214, 'm_followingCharacters')
  i2214.m_UseModernHangulLineBreakingRules = !!i2215[36]
  return i2214
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i2218 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i2219 = data
  var i2221 = i2219[0]
  var i2220 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i2221.length; i += 1) {
    i2220.add(request.d('TMPro.TMP_Style', i2221[i + 0]));
  }
  i2218.m_StyleList = i2220
  return i2218
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i2224 = root || request.c( 'TMPro.TMP_Style' )
  var i2225 = data
  i2224.m_Name = i2225[0]
  i2224.m_HashCode = i2225[1]
  i2224.m_OpeningDefinition = i2225[2]
  i2224.m_ClosingDefinition = i2225[3]
  i2224.m_OpeningTagArray = i2225[4]
  i2224.m_ClosingTagArray = i2225[5]
  i2224.m_OpeningTagUnicodeArray = i2225[6]
  i2224.m_ClosingTagUnicodeArray = i2225[7]
  return i2224
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i2226 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i2227 = data
  var i2229 = i2227[0]
  var i2228 = []
  for(var i = 0; i < i2229.length; i += 1) {
    i2228.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i2229[i + 0]) );
  }
  i2226.files = i2228
  i2226.componentToPrefabIds = i2227[1]
  return i2226
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i2232 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i2233 = data
  i2232.path = i2233[0]
  request.r(i2233[1], i2233[2], 0, i2232, 'unityObject')
  return i2232
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i2234 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i2235 = data
  var i2237 = i2235[0]
  var i2236 = []
  for(var i = 0; i < i2237.length; i += 1) {
    i2236.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i2237[i + 0]) );
  }
  i2234.scriptsExecutionOrder = i2236
  var i2239 = i2235[1]
  var i2238 = []
  for(var i = 0; i < i2239.length; i += 1) {
    i2238.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i2239[i + 0]) );
  }
  i2234.sortingLayers = i2238
  var i2241 = i2235[2]
  var i2240 = []
  for(var i = 0; i < i2241.length; i += 1) {
    i2240.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i2241[i + 0]) );
  }
  i2234.cullingLayers = i2240
  i2234.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i2235[3], i2234.timeSettings)
  i2234.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i2235[4], i2234.physicsSettings)
  i2234.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i2235[5], i2234.physics2DSettings)
  i2234.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i2235[6], i2234.qualitySettings)
  i2234.enableRealtimeShadows = !!i2235[7]
  i2234.enableAutoInstancing = !!i2235[8]
  i2234.enableStaticBatching = !!i2235[9]
  i2234.enableDynamicBatching = !!i2235[10]
  i2234.lightmapEncodingQuality = i2235[11]
  i2234.desiredColorSpace = i2235[12]
  var i2243 = i2235[13]
  var i2242 = []
  for(var i = 0; i < i2243.length; i += 1) {
    i2242.push( i2243[i + 0] );
  }
  i2234.allTags = i2242
  return i2234
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i2246 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i2247 = data
  i2246.name = i2247[0]
  i2246.value = i2247[1]
  return i2246
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i2250 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i2251 = data
  i2250.id = i2251[0]
  i2250.name = i2251[1]
  i2250.value = i2251[2]
  return i2250
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i2254 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i2255 = data
  i2254.id = i2255[0]
  i2254.name = i2255[1]
  return i2254
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i2256 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i2257 = data
  i2256.fixedDeltaTime = i2257[0]
  i2256.maximumDeltaTime = i2257[1]
  i2256.timeScale = i2257[2]
  i2256.maximumParticleTimestep = i2257[3]
  return i2256
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i2258 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i2259 = data
  i2258.gravity = new pc.Vec3( i2259[0], i2259[1], i2259[2] )
  i2258.defaultSolverIterations = i2259[3]
  i2258.bounceThreshold = i2259[4]
  i2258.autoSyncTransforms = !!i2259[5]
  i2258.autoSimulation = !!i2259[6]
  var i2261 = i2259[7]
  var i2260 = []
  for(var i = 0; i < i2261.length; i += 1) {
    i2260.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i2261[i + 0]) );
  }
  i2258.collisionMatrix = i2260
  return i2258
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i2264 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i2265 = data
  i2264.enabled = !!i2265[0]
  i2264.layerId = i2265[1]
  i2264.otherLayerId = i2265[2]
  return i2264
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i2266 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i2267 = data
  request.r(i2267[0], i2267[1], 0, i2266, 'material')
  i2266.gravity = new pc.Vec2( i2267[2], i2267[3] )
  i2266.positionIterations = i2267[4]
  i2266.velocityIterations = i2267[5]
  i2266.velocityThreshold = i2267[6]
  i2266.maxLinearCorrection = i2267[7]
  i2266.maxAngularCorrection = i2267[8]
  i2266.maxTranslationSpeed = i2267[9]
  i2266.maxRotationSpeed = i2267[10]
  i2266.baumgarteScale = i2267[11]
  i2266.baumgarteTOIScale = i2267[12]
  i2266.timeToSleep = i2267[13]
  i2266.linearSleepTolerance = i2267[14]
  i2266.angularSleepTolerance = i2267[15]
  i2266.defaultContactOffset = i2267[16]
  i2266.autoSimulation = !!i2267[17]
  i2266.queriesHitTriggers = !!i2267[18]
  i2266.queriesStartInColliders = !!i2267[19]
  i2266.callbacksOnDisable = !!i2267[20]
  i2266.reuseCollisionCallbacks = !!i2267[21]
  i2266.autoSyncTransforms = !!i2267[22]
  var i2269 = i2267[23]
  var i2268 = []
  for(var i = 0; i < i2269.length; i += 1) {
    i2268.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i2269[i + 0]) );
  }
  i2266.collisionMatrix = i2268
  return i2266
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i2272 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i2273 = data
  i2272.enabled = !!i2273[0]
  i2272.layerId = i2273[1]
  i2272.otherLayerId = i2273[2]
  return i2272
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i2274 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i2275 = data
  var i2277 = i2275[0]
  var i2276 = []
  for(var i = 0; i < i2277.length; i += 1) {
    i2276.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i2277[i + 0]) );
  }
  i2274.qualityLevels = i2276
  var i2279 = i2275[1]
  var i2278 = []
  for(var i = 0; i < i2279.length; i += 1) {
    i2278.push( i2279[i + 0] );
  }
  i2274.names = i2278
  i2274.shadows = i2275[2]
  i2274.anisotropicFiltering = i2275[3]
  i2274.antiAliasing = i2275[4]
  i2274.lodBias = i2275[5]
  i2274.shadowCascades = i2275[6]
  i2274.shadowDistance = i2275[7]
  i2274.shadowmaskMode = i2275[8]
  i2274.shadowProjection = i2275[9]
  i2274.shadowResolution = i2275[10]
  i2274.softParticles = !!i2275[11]
  i2274.softVegetation = !!i2275[12]
  i2274.activeColorSpace = i2275[13]
  i2274.desiredColorSpace = i2275[14]
  i2274.masterTextureLimit = i2275[15]
  i2274.maxQueuedFrames = i2275[16]
  i2274.particleRaycastBudget = i2275[17]
  i2274.pixelLightCount = i2275[18]
  i2274.realtimeReflectionProbes = !!i2275[19]
  i2274.shadowCascade2Split = i2275[20]
  i2274.shadowCascade4Split = new pc.Vec3( i2275[21], i2275[22], i2275[23] )
  i2274.streamingMipmapsActive = !!i2275[24]
  i2274.vSyncCount = i2275[25]
  i2274.asyncUploadBufferSize = i2275[26]
  i2274.asyncUploadTimeSlice = i2275[27]
  i2274.billboardsFaceCameraPosition = !!i2275[28]
  i2274.shadowNearPlaneOffset = i2275[29]
  i2274.streamingMipmapsMemoryBudget = i2275[30]
  i2274.maximumLODLevel = i2275[31]
  i2274.streamingMipmapsAddAllCameras = !!i2275[32]
  i2274.streamingMipmapsMaxLevelReduction = i2275[33]
  i2274.streamingMipmapsRenderersPerFrame = i2275[34]
  i2274.resolutionScalingFixedDPIFactor = i2275[35]
  i2274.streamingMipmapsMaxFileIORequests = i2275[36]
  i2274.currentQualityLevel = i2275[37]
  return i2274
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i2284 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i2285 = data
  i2284.weight = i2285[0]
  i2284.vertices = i2285[1]
  i2284.normals = i2285[2]
  i2284.tangents = i2285[3]
  return i2284
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings"] = function (request, data, root) {
  var i2286 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+RenderObjectsSettings' )
  var i2287 = data
  i2286.Event = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2287[0], i2286.Event)
  i2286.filterSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings', i2287[1], i2286.filterSettings)
  i2286.overrideMaterialId = i2287[2]
  i2286.overrideMaterialPassIndex = i2287[3]
  i2286.overrideShaderId = i2287[4]
  i2286.overrideShaderPassIndex = i2287[5]
  i2286.overrideMode = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2287[6], i2286.overrideMode)
  i2286.overrideDepthState = !!i2287[7]
  i2286.depthCompareFunction = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2287[8], i2286.depthCompareFunction)
  i2286.enableWrite = !!i2287[9]
  i2286.stencilSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.StencilStateData', i2287[10], i2286.stencilSettings)
  i2286.cameraSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings', i2287[11], i2286.cameraSettings)
  return i2286
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i2288 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i2289 = data
  i2288.xPlacement = i2289[0]
  i2288.yPlacement = i2289[1]
  i2288.xAdvance = i2289[2]
  i2288.yAdvance = i2289[3]
  return i2288
}

Deserializers["TMPro.TMP_GlyphAdjustmentRecord"] = function (request, data, root) {
  var i2290 = root || request.c( 'TMPro.TMP_GlyphAdjustmentRecord' )
  var i2291 = data
  i2290.m_GlyphIndex = i2291[0]
  i2290.m_GlyphValueRecord = request.d('TMPro.TMP_GlyphValueRecord', i2291[1], i2290.m_GlyphValueRecord)
  return i2290
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.EnumDescription"] = function (request, data, root) {
  var i2292 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.EnumDescription' )
  var i2293 = data
  i2292.Value = i2293[0]
  return i2292
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings"] = function (request, data, root) {
  var i2294 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+FilterSettings' )
  var i2295 = data
  i2294.RenderQueueType = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2295[0], i2294.RenderQueueType)
  i2294.LayerMask = i2295[1]
  var i2297 = i2295[2]
  var i2296 = []
  for(var i = 0; i < i2297.length; i += 1) {
    i2296.push( i2297[i + 0] );
  }
  i2294.PassNames = i2296
  return i2294
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.StencilStateData"] = function (request, data, root) {
  var i2298 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.StencilStateData' )
  var i2299 = data
  i2298.overrideStencilState = !!i2299[0]
  i2298.stencilReference = i2299[1]
  i2298.stencilCompareFunctionValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2299[2], i2298.stencilCompareFunctionValue)
  i2298.passOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2299[3], i2298.passOperationValue)
  i2298.failOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2299[4], i2298.failOperationValue)
  i2298.zFailOperationValue = request.d('Luna.Unity.DTO.UnityEngine.Assets.EnumDescription', i2299[5], i2298.zFailOperationValue)
  return i2298
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings"] = function (request, data, root) {
  var i2300 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderObjects+CustomCameraSettings' )
  var i2301 = data
  i2300.overrideCamera = !!i2301[0]
  i2300.restoreCamera = !!i2301[1]
  i2300.offset = new pc.Vec4( i2301[2], i2301[3], i2301[4], i2301[5] )
  i2300.cameraFieldOfView = i2301[6]
  return i2300
}

Deserializers["TMPro.TMP_GlyphValueRecord"] = function (request, data, root) {
  var i2302 = root || request.c( 'TMPro.TMP_GlyphValueRecord' )
  var i2303 = data
  i2302.m_XPlacement = i2303[0]
  i2302.m_YPlacement = i2303[1]
  i2302.m_XAdvance = i2303[2]
  i2302.m_YAdvance = i2303[3]
  return i2302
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

Deserializers.creativeName = "10088";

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

Deserializers.runtimeAnalysisExcludedClassesCount = "1688";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4480";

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

Deserializers.buildID = "53169eea-3286-4bdf-bd65-67705f65fe6e";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Rendering","DebugUpdater","RuntimeInit"],["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["UnityEngine","InputSystem","InputSystem","RunInitialUpdate"]],[],[["UnityEngine","Experimental","Rendering","XRSystem","XRSystemInit"]],[["UnityEngine","InputSystem","InputSystem","RunInitializeInPlayer"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

