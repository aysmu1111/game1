Shader "UnityGLTF/PBRGraph" {
	Properties {
		thicknessFactor ("Thickness", Float) = 0
		alphaCutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		ior ("Index of Refraction", Range(1, 2.5)) = 1.5
		roughnessFactor ("Roughness", Range(0, 1)) = 1
		baseColorFactor ("Base Color", Vector) = (1,1,1,1)
		metallicFactor ("Metallic", Range(0, 1)) = 0
		transmissionFactor ("Transmission", Range(0, 1)) = 0
		attenuationDistance ("Attenuation Distance", Float) = 0.001
		attenuationColor ("Attenuation Color", Vector) = (1,1,1,0)
		baseColorTexture ("Base Color Map", 2D) = "white" {}
		baseColorTexture_ST ("Base Color Map Tiling/Offset", Vector) = (1,1,0,0)
		baseColorTextureRotation ("Base Color Map Rotation", Float) = 0
		baseColorTextureTexCoord ("Base Color Map UV", Float) = 0
		metallicRoughnessTexture ("Roughness-Metallic Map", 2D) = "white" {}
		metallicRoughnessTexture_ST ("Roughness-Metallic Map Tilling/Offset", Vector) = (1,1,0,0)
		metallicRoughnessTextureRotation ("Roughness-Metallic Map Rotation", Float) = 0
		metallicRoughnessTextureTexCoord ("Roughness-Metallic Map UV", Float) = 0
		transmissionTexture ("Transmission Map", 2D) = "white" {}
		transmissionTexture_ST ("Transmission Map Tiling/Offset", Vector) = (1,1,0,0)
		transmissionTextureRotation ("Transmission Map Rotation", Float) = 0
		transmissionTextureTexCoord ("Transmission Map UV", Float) = 0
		thicknessTexture ("Thickness Map", 2D) = "white" {}
		thicknessTexture_ST ("Thickness Map Tiling/Offset", Vector) = (1,1,0,0)
		thicknessTextureRotation ("Thickness Map Rotation", Float) = 0
		thicknessTextureTexCoord ("Thickness Map UV", Float) = 0
		[HDR] emissiveFactor ("Emissive", Vector) = (0,0,0,0)
		emissiveTexture ("Emissive Map", 2D) = "white" {}
		emissiveTexture_ST ("Emissive Map Tiling/Rotation", Vector) = (1,1,0,0)
		emissiveTextureRotation ("Emissive Map Rotation", Float) = 0
		emissiveTextureTexCoord ("Emissive Map UV", Float) = 0
		[Normal] normalTexture ("Normal Map", 2D) = "bump" {}
		normalTexture_ST ("Normal Map Tiling/Offset", Vector) = (1,1,0,0)
		normalTextureRotation ("Normal Map Rotation", Float) = 0
		normalTextureTexCoord ("Normal Map UV", Float) = 0
		normalScale ("Normal Scale", Range(0, 1)) = 1
		occlusionTexture ("Occlusion Map", 2D) = "white" {}
		occlusionStrength ("Occlusion Strength", Range(0, 1)) = 1
		occlusionTexture_ST ("Occlusion Map Tiling/Offset", Vector) = (1,1,0,0)
		occlusionTextureRotation ("Occlusion Map Rotation", Float) = 0
		occlusionTextureTexCoord ("Occlusion Map UV", Float) = 0
		iridescenceFactor ("Iridescence", Range(0, 1)) = 0
		iridescenceTexture ("Iridescence Map", 2D) = "white" {}
		iridescenceIor ("Iridescence IOR", Range(1, 2.5)) = 1.3
		iridescenceTexture_ST ("Iridescence Map Tiling/Offset", Vector) = (1,1,0,0)
		iridescenceTextureRotation ("Iridescence Map Rotation", Float) = 0
		iridescenceTextureTexCoord ("Iridescence Map UV", Float) = 0
		iridescenceThicknessTexture ("Iridescence Thickness Map", 2D) = "white" {}
		iridescenceThicknessMinimum ("Iridescence Thickness Min", Float) = 100
		iridescenceThicknessMaximum ("Iridescence Thickness Max", Float) = 400
		iridescenceThicknessTexture_ST ("Iridescence Thickness Map Tiling/Offset", Vector) = (1,1,0,0)
		iridescenceThicknessTextureRotation ("Iridescence Thickness Map Rotation", Float) = 0
		iridescenceThicknessTextureTexCoord ("Iridescence Thickness Map UV", Float) = 0
		specularFactor ("Specular", Range(0, 1)) = 1
		specularColorFactor ("Specular Color", Vector) = (1,1,1,1)
		specularTexture ("Specular Map", 2D) = "white" {}
		specularTexture_ST ("Specular Map Tiling/Offset", Vector) = (1,1,0,0)
		specularTextureRotation ("Specular Map Rotation", Float) = 0
		specularTextureTexCoord ("Specular Map UV", Float) = 0
		specularColorTexture ("Specular Color Map", 2D) = "white" {}
		specularColorTexture_ST ("Specular Color Map TIling/Scale", Vector) = (1,1,0,0)
		specularColorTextureRotation ("Specular Color Map Rotation", Float) = 0
		specularColorTextureTexCoord ("Specular Color Map UV", Float) = 0
		clearcoatFactor ("Clearcoat", Range(0, 1)) = 0
		clearcoatRoughnessFactor ("Clearcoat Roughness", Range(0, 1)) = 0
		clearcoatTexture ("Clearcoat Mask Map", 2D) = "white" {}
		clearcoatTexture_ST ("Clearcoat Mask Map Tiling/Offset", Vector) = (1,1,0,0)
		clearcoatTextureRotation ("Clearcoat Mask Map Rotation", Float) = 0
		clearcoatTextureTexCoord ("Clearcoat Mask Map UV", Float) = 0
		clearcoatRoughnessTexture ("Clearcoat Roughness Map", 2D) = "white" {}
		clearcoatRoughnessTexture_ST ("Clearcoat Roughness Map Tiling/Offset", Vector) = (0,0,0,0)
		clearcoatRoughnessTextureRotation ("Clearcoat Roughness Map Rotation", Float) = 0
		clearcoatRoughnessTextureTexCoord ("Clearcoat Roughness Map UV", Float) = 0
		dispersion ("Dispersion", Float) = 0
		sheenColorFactor ("Sheen Color", Vector) = (0,0,0,0)
		sheenRoughnessFactor ("Sheen Roughness", Range(0, 1)) = 0
		sheenColorTexture ("Sheen Color Map", 2D) = "white" {}
		sheenColorTextureRotation ("Sheen Color Map Rotation", Float) = 0
		sheenColorTexture_ST ("Sheen Color Map Tiling/Scale", Vector) = (1,1,0,0)
		sheenColorTextureTexCoord ("Sheen Color Map UV", Float) = 0
		sheenRoughnessTexture ("Sheen Roughness Map", 2D) = "white" {}
		sheenRoughnessTexture_ST ("Sheen Roughness Map TIling/Scale", Vector) = (1,1,0,0)
		sheenRoughnessTextureRotation ("Sheen Roughness Map Rotation", Float) = 0
		sheenRoughnessTextureTexCoord ("Sheen Roughness Map UV", Float) = 0
		anisotropyStrength ("Anisotropy Strength", Range(0, 1)) = 0
		anisotropyRotation ("Anisotropy Rotation", Float) = 0
		[NoScaleOffset] anisotropyTexture ("Anisotropy Map", 2D) = "white" {}
		anisotropyTexture_ST ("Anisotropy Map Tiling/Scale", Vector) = (0,0,0,0)
		anisotropyTextureRotation ("Anisotropy Map Rotation", Float) = 0
		anisotropyTextureTexCoord ("Anisotropy Map UV", Float) = 0
		[ToggleUI] _VOLUME_ON ("Enable Volume", Float) = 0
		[Toggle] _CLEARCOAT ("Enable Clearcoat", Float) = 0
		[Toggle] _IRIDESCENCE ("Enable Iridescence", Float) = 0
		[Toggle] _SPECULAR ("Enable Specular", Float) = 0
		[Toggle] _SHEEN ("Enable Sheen", Float) = 0
		[KeywordEnum(Off, On, AndDispersion)] _VOLUME_TRANSMISSION ("EnableTransmissionDispersion", Float) = 0
		[Toggle] _TEXTURE_TRANSFORM ("Enable Texture Transforms", Float) = 0
		[ToggleUI] _ANISOTROPY ("Enable Anisotropy", Float) = 0
		[ToggleUI] _OverrideSurfaceMode ("Override Surface Type and Queue", Float) = 0
		[ToggleUI] _NormalMapFormatXYZ ("Override Normal Map is XYZ", Float) = 0
		[HideInInspector] _WorkflowMode ("_WorkflowMode", Float) = 1
		[HideInInspector] _CastShadows ("_CastShadows", Float) = 1
		[HideInInspector] _ReceiveShadows ("_ReceiveShadows", Float) = 1
		[HideInInspector] _Surface ("_Surface", Float) = 0
		[HideInInspector] _Blend ("_Blend", Float) = 0
		[HideInInspector] _AlphaClip ("_AlphaClip", Float) = 1
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _SrcBlend ("_SrcBlend", Float) = 1
		[HideInInspector] _DstBlend ("_DstBlend", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("_SrcBlendAlpha", Float) = 1
		[HideInInspector] _DstBlendAlpha ("_DstBlendAlpha", Float) = 0
		[ToggleUI] [HideInInspector] _ZWrite ("_ZWrite", Float) = 1
		[HideInInspector] _ZWriteControl ("_ZWriteControl", Float) = 0
		[HideInInspector] _ZTest ("_ZTest", Float) = 4
		[HideInInspector] _Cull ("_Cull", Float) = 2
		[HideInInspector] _AlphaToMask ("_AlphaToMask", Float) = 1
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[HideInInspector] _BUILTIN_Surface ("Float", Float) = 0
		[HideInInspector] _BUILTIN_Blend ("Float", Float) = 0
		[HideInInspector] _BUILTIN_AlphaClip ("Float", Float) = 0
		[HideInInspector] _BUILTIN_SrcBlend ("Float", Float) = 1
		[HideInInspector] _BUILTIN_DstBlend ("Float", Float) = 0
		[HideInInspector] _BUILTIN_ZWrite ("Float", Float) = 1
		[HideInInspector] _BUILTIN_ZWriteControl ("Float", Float) = 0
		[HideInInspector] _BUILTIN_ZTest ("Float", Float) = 4
		[HideInInspector] _BUILTIN_CullMode ("Float", Float) = 2
		[HideInInspector] _BUILTIN_QueueOffset ("Float", Float) = 0
		[HideInInspector] _BUILTIN_QueueControl ("Float", Float) = -1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}