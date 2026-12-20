using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class RenderConfig : IStaticVariableResetter
{
	public const int INVALID_SECTION_INDEX = 99999;

	public static bool UseMaterialContainerV2;

	public static bool UseCharUnrealCacheObject;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlAllCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlBodyCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlWeaponCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlHuluCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlWeaponAndHuluCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlOtherCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly string[] MaterialControlExtraBodyCaseArray;

	[StaticVariableRuleIgnore]
	public static readonly EKuroCharMeshPart[] MeshPartsHeadArray;

	private static Dictionary<string, ECharacterBodyType>? MaterialControlBodyTypes;

	private static Dictionary<EEntityType, EEntityTypePriority>? EntityTypeToRenderPriorityMap;

	private static Dictionary<ECharacterBodySpecifiedType, string[]>? SpecifiedTypeBodyNames;

	public const string CharMaterialContainerDataPath = "/Game/Aki/Render/RuntimeBP/Character/MaterialContainer/DA_CharacterMaterialContainerData.DA_CharacterMaterialContainerData";

	public const string HolographicPath = "/Game/Aki/Effect/EffectGroup/Sequence/Common/DA_Fx_Group_Seq_Communicate.DA_Fx_Group_Seq_Communicate";

	public const int RefErrorCount = 20;

	public static readonly FName UseRim;

	public static readonly FName RimUseTex;

	public static readonly FName RimChannel;

	public static readonly FName RimRange;

	public static readonly FName RimColor;

	public static readonly FName RimIntensity;

	public static readonly FName UseDissolve;

	public static readonly FName DissolveChannelSwitch;

	public static readonly FName DissolveProgress;

	public static readonly FName DissolveSmooth;

	public static readonly FName DissolveMulti;

	public static readonly FName DissolveEmission;

	public static readonly FName OutlineUseTex;

	public static readonly FName OutlineWidth;

	public static readonly FName OutlineColor;

	public static readonly FName OutlineColorIntensity;

	public static readonly FName UseTexture;

	public static readonly FName TextureUseMask;

	public static readonly FName TextureMaskRange;

	public static readonly FName NoiseTexture;

	public static readonly FName TextureUvSwitch;

	public static readonly FName TextureUseScreenUv;

	public static readonly FName TextureScaleAndOffset;

	public static readonly FName TextureSpeed;

	public static readonly FName TextureColor;

	public static readonly FName TextureRotation;

	public static readonly FName BaseUseTex;

	public static readonly FName BaseColor;

	public static readonly FName BaseColorIntensity;

	public static readonly FName EmissionUseTex;

	public static readonly FName EmissionColor;

	public static readonly FName EmissionIntensity;

	public static readonly FName UseHeadMaskHideEffect;

	public static readonly FName DitherUseInRayTracing;

	public static readonly FName UseDitherEffect;

	public static readonly FName DitherValue;

	public static readonly FName DitherValueMainPass;

	public static readonly FName UseDitherEffect2;

	public static readonly FName DitherValue2;

	public static readonly FName CharacterAmbientColor;

	public static readonly FName CharacterSkinAmbientColor;

	public static readonly FName EnableTransfer;

	public static readonly FName TransferDensity;

	public static readonly FName TransferHardness;

	public static readonly FName TransferDirection;

	public static readonly FName TransferHeight;

	public static readonly FName TransferOutlineColor;

	public static readonly FName MotionRange;

	public static readonly FName MotionOffset;

	public static readonly FName MotionNoiseSpeed;

	public static readonly FName StarScarEnergyControl;

	public static readonly FName TexMipOffset;

	public static readonly FName RootName;

	public static readonly FName UIName;

	public static readonly FName GlobalRainIntensity;

	public static readonly FName GlobalSnowIntensity;

	public static readonly FName GlobalWindSpeed;

	public static readonly FName GlobalGrassAO;

	public static readonly FName GlobalMainLightVector;

	public static readonly FName GlobalLensFlareColorTint;

	public static readonly FName GlobalCharacterPreviousWP;

	public static readonly FName GlobalCharacterWorldPosition;

	public static readonly FName GlobalCharacterWeaponPosition;

	public static readonly FName GlobalCharacterWorldForwardDirection;

	public static readonly FName GlobalCharacterOnGround;

	public static readonly FName GlobalCameraPosAndRadius;

	public static readonly FName UseSocketTransform;

	public static readonly FName UseClipboardTransform;

	public static readonly FName UseSocketTransform2;

	public static readonly FName UseClipboardTransform2;

	public static readonly FName PhysicsActor;

	public static readonly FName WaterCollisionProfileName;

	public static readonly FName UIShowBrightness;

	public static readonly FName UIShowSaturation;

	public static readonly FName UIShowContrast;

	public static readonly FName GlobalTimeHour;

	public static readonly FName GlobalTimeMinutes;

	public static readonly FName GravityDirection;

	public static readonly FName IsPlayerMale;

	public const int IdMaterialContainer = 1;

	public const int IdMaterialController = 2;

	public const int IdDitherEffect = 3;

	public const int IdBadSignal = 4;

	public const int IdSceneInteraction = 5;

	public const int IdPropertyModifier = 6;

	public const int IdComplexBroken = 7;

	public const int IdNpcDitherEffect = 8;

	public const int IdBodyEffect = 9;

	public const int IdDecalShadow = 10;

	public const int IdGrassInteraction = 11;

	public const int IdExtraMesh = 12;

	public const int IdMaterialContainerV2 = 13;

	public const int IdMaterialControllerV2 = 14;

	public const int IdEnviInteractionEffect = 15;

	public const int IdJaegerParameterModify = 16;

	public const string EmptyMaterialPath = "/Game/Aki/Render/Shaders/Character/MI_Empty";

	public static readonly FName E_Action_UseBaseColorScale;

	public static readonly FName E_Action_BaseColorScale;

	public static readonly FName E_Action_UseEmissionColor;

	public static readonly FName E_Action_EmissionColor;

	public static readonly FName E_Action_UseRimLight;

	public static readonly FName E_Action_RimLightColor;

	public static readonly FName E_Action_RimPower;

	public static readonly FName E_Action_UseEmissionChange;

	public static readonly FName E_Action_EmissionLightColorChangeColor;

	public static readonly FName E_Action_EmissionLightColorChangeStrength;

	public static readonly FName E_Action_EmissionLightColorChangeProgress;

	public static readonly FName E_Action_UseDissolve;

	public static readonly FName E_Action_DissolveProgress;

	public static readonly FName E_Action_DissolveAdjustment;

	public static readonly FName E_Action_DissolveEdageWidth;

	public static readonly FName E_Action_DissolveEdageColor;

	public static readonly FName E_Action_DissolveEdageStrength;

	public static readonly FName E_Action_DissolveTex_S_O;

	public static readonly FName E_Action_DissolveTexSpeed;

	public static readonly FName E_Tex_DissolveTexUVSwitch;

	public static readonly FName E_Action_ScanningOutlineMixNoiseStrength;

	public static readonly FName E_Action_GlobalBaseColorScale;

	public static readonly FName E_Action_GlobalAddEmissionColor;

	public static readonly FName E_Action_ScanningOutline;

	public static readonly FName E_Action_GlobalRimLight;

	public static readonly FName E_Action_UseScanning;

	public static readonly FName E_Action_RimMix;

	public static readonly FName E_Action_ScanningOutlineStrength;

	public static readonly FName E_Action_ScanningTex_S_O;

	public static readonly FName E_Action_ScanningOutlineColor;

	public static readonly FName E_Action_RimWidth;

	public static readonly FName BrokenTex_S_O;

	public static readonly FName OutlineTex_S_O;

	public static readonly FName E_Action_VertexAnim_TimeDebug;

	public static readonly FName E_Action_VertexAnim_Frame;

	public static readonly FName E_Action_PivotPainterTransform;

	public static readonly FName E_Action_PivotPainter_FloatingThreshold;

	public static readonly FName E_Action_UsePivotPainterWorldPositionOffset;

	public static readonly FName E_Action_UseWPO;

	public static readonly FName E_Action_DisableFoliageEffect;

	public static readonly FName E_Action_EnableFoliageEffect;

	public static readonly FName E_Action_RimLightColorSpecil;

	public static readonly FName E_Action_UseRimlightColorSpecil;

	public static readonly FName E_Action_RimlightColorStrength;

	public static readonly FName E_Action_SimpleWPO_Normal;

	public static readonly FName E_Action_SimpleWPO_Offset;

	public static readonly FName E_Action_UseEmissionTex;

	public static readonly FName E_Action_EmissionTexStrength;

	public static readonly FName E_Action_Simple_Uspeed;

	public static readonly FName E_Action_Simple_Vspeed;

	public static readonly FName E_Action_Simple_UseFlow;

	public static readonly FName E_Action_UseQuanXiPinTu;

	public static readonly FName E_Action_TransparencyQuanXiPinTu;

	public static readonly FName E_Action_TransparentColorQuanXiPinTu;

	public static readonly FName E_Action_OpaqueColorQuanXiPinTu;

	public static readonly FName E_Action_UseQuanXiFengSuo;

	public static readonly FName E_Action_TransparencyQuanXiFengSuo;

	public static readonly FName E_Action_TransparentColorQuanXiFengSuo;

	static RenderConfig()
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0793: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0838: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0905: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0964: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		MaterialControlAllCaseArray = new string[17]
		{
			"CharacterMesh0", "WeaponCase0", "WeaponCase1", "WeaponCase2", "WeaponCase3", "WeaponCase4", "HuluCase", "OtherCase0", "OtherCase1", "OtherCase2",
			"OtherCase3", "OtherCase4", "GenericCase0", "GenericCase1", "GenericCase2", "GenericCase3", "GenericCase4"
		};
		MaterialControlBodyCaseArray = new string[1] { "CharacterMesh0" };
		MaterialControlWeaponCaseArray = new string[5] { "WeaponCase0", "WeaponCase1", "WeaponCase2", "WeaponCase3", "WeaponCase4" };
		MaterialControlHuluCaseArray = new string[1] { "HuluCase" };
		MaterialControlWeaponAndHuluCaseArray = new string[6] { "WeaponCase0", "WeaponCase1", "WeaponCase2", "WeaponCase3", "WeaponCase4", "HuluCase" };
		MaterialControlOtherCaseArray = new string[5] { "OtherCase0", "OtherCase1", "OtherCase2", "OtherCase3", "OtherCase4" };
		MaterialControlExtraBodyCaseArray = new string[1] { "CharacterMesh0_ExtraMesh" };
		EKuroCharMeshPart[] array = new EKuroCharMeshPart[5];
		RuntimeHelpers.InitializeArray(array, __ldtoken(_003CPrivateImplementationDetails_003E._08BB5E5D6EAAC1049EDE0893D30ED022B1A4D9B5B48DB414871F51C9CB35283D));
		MeshPartsHeadArray = array;
		MaterialControlBodyTypes = null;
		EntityTypeToRenderPriorityMap = null;
		SpecifiedTypeBodyNames = null;
		UseRim = new FName("E_Rim_UseRim");
		RimUseTex = new FName("E_Rim_UseTex");
		RimChannel = new FName("E_Rim_Channel");
		RimRange = new FName("E_Rim_RimRange");
		RimColor = new FName("E_Rim_RimColor");
		RimIntensity = new FName("E_Rim_Intensity");
		UseDissolve = new FName("E_Dissolve_UseDissolve");
		DissolveChannelSwitch = new FName("E_Dissolve_Channel");
		DissolveProgress = new FName("E_Dissolve_Progress");
		DissolveSmooth = new FName("E_Dissolve_Smooth");
		DissolveMulti = new FName("E_Dissolve_Multi");
		DissolveEmission = new FName("E_Dissolve_Emission");
		OutlineUseTex = new FName("E_Outline_UseTex");
		OutlineWidth = new FName("MaxOutlineWidth");
		OutlineColor = new FName("E_Outline_EmissionColor");
		OutlineColorIntensity = new FName("E_Outline_EmissionIntensity");
		UseTexture = new FName("E_Tex_UseTex");
		TextureUseMask = new FName("E_Tex_UseMask");
		TextureMaskRange = new FName("E_Tex_MaskRange");
		NoiseTexture = new FName("E_Tex_NoiseTex");
		TextureUvSwitch = new FName("E_Tex_UVSwitch");
		TextureUseScreenUv = new FName("E_Tex_UseScreenUV");
		TextureScaleAndOffset = new FName("E_Tex_ScaleAndOffset");
		TextureSpeed = new FName("E_Tex_Speed");
		TextureColor = new FName("E_Tex_Color");
		TextureRotation = new FName("E_Tex_Rotation");
		BaseUseTex = new FName("E_Base_UseTex");
		BaseColor = new FName("E_Base_Color");
		BaseColorIntensity = new FName("E_Base_Intensity");
		EmissionUseTex = new FName("E_Emission_UseTex");
		EmissionColor = new FName("E_Emission_Color");
		EmissionIntensity = new FName("E_Emission_Intensity");
		UseHeadMaskHideEffect = new FName("E_UseHeadMaskHide");
		DitherUseInRayTracing = new FName("E_UseInRayTracing");
		UseDitherEffect = new FName("E_Dither_UseDither");
		DitherValue = new FName("E_Dither_DitherValue");
		DitherValueMainPass = new FName("E_Dither_DitherValue_MainPass");
		UseDitherEffect2 = new FName("E_Dither_UseDither2");
		DitherValue2 = new FName("E_Dither_DitherValue2");
		CharacterAmbientColor = new FName("CharacterAmbientColor");
		CharacterSkinAmbientColor = new FName("CharacterSkinAmbientColor");
		EnableTransfer = new FName("E_Transfer_Enable");
		TransferDensity = new FName("E_Transfer_Density");
		TransferHardness = new FName("E_Transfer_Hardness");
		TransferDirection = new FName("E_Transfer_Direction");
		TransferHeight = new FName("E_Transfer_Height");
		TransferOutlineColor = new FName("E_Transfer_OutlineColor");
		MotionRange = new FName("E_MotionRange");
		MotionOffset = new FName("E_Motion_Offset");
		MotionNoiseSpeed = new FName("E_Motion_NoiseSpeed");
		StarScarEnergyControl = new FName("XingHenControl");
		TexMipOffset = new FName("Tex_Mip_Offset");
		RootName = new FName("Root");
		UIName = new FName("UI");
		GlobalRainIntensity = new FName("GlobalRainIntensity");
		GlobalSnowIntensity = new FName("GlobalSnowIntensity");
		GlobalWindSpeed = new FName("GlobalWindSpeed");
		GlobalGrassAO = new FName("GlobalGrassAO");
		GlobalMainLightVector = new FName("GlobalSceneMainLightDirection");
		GlobalLensFlareColorTint = new FName("GlobalLensFlareColorTint");
		GlobalCharacterPreviousWP = new FName("GlobalCharacterPreviousWP");
		GlobalCharacterWorldPosition = new FName("GlobalCharacterWorldPosition");
		GlobalCharacterWeaponPosition = new FName("GlobalCharacterWeaponPosition");
		GlobalCharacterWorldForwardDirection = new FName("GlobalCharacterWorldForwardDirection");
		GlobalCharacterOnGround = new FName("GlobalCharacterOnGround");
		GlobalCameraPosAndRadius = new FName("GlobalCameraPosAndRadius");
		UseSocketTransform = new FName("UseSocketTransform");
		UseClipboardTransform = new FName("UseClipboardTransform");
		UseSocketTransform2 = new FName("使用插槽变换信息");
		UseClipboardTransform2 = new FName("使用剪切板变换信息");
		PhysicsActor = new FName("PhysicsActor");
		WaterCollisionProfileName = new FName("水体");
		UIShowBrightness = new FName("Lumin");
		UIShowSaturation = new FName("Saturation");
		UIShowContrast = new FName("Contrast");
		GlobalTimeHour = new FName("GlobalTimeHour");
		GlobalTimeMinutes = new FName("GlobalTimeMinutes");
		GravityDirection = new FName("GravityDirection");
		IsPlayerMale = new FName("IsPlayerMale");
		E_Action_UseBaseColorScale = new FName("E_Action_UseBaseColorScale");
		E_Action_BaseColorScale = new FName("E_Action_BaseColorScale");
		E_Action_UseEmissionColor = new FName("E_Action_UseEmissionColor");
		E_Action_EmissionColor = new FName("E_Action_EmissionColor");
		E_Action_UseRimLight = new FName("E_Action_UseRimLight");
		E_Action_RimLightColor = new FName("E_Action_RimLightColor");
		E_Action_RimPower = new FName("E_Action_RimPower");
		E_Action_UseEmissionChange = new FName("E_Action_UseEmissionChange");
		E_Action_EmissionLightColorChangeColor = new FName("E_Action_EmissionLightColorChangeColor");
		E_Action_EmissionLightColorChangeStrength = new FName("E_Action_EmissionLightColorChangeStrength");
		E_Action_EmissionLightColorChangeProgress = new FName("E_Action_EmissionLightColorChangeProgress");
		E_Action_UseDissolve = new FName("E_Action_UseDissolve");
		E_Action_DissolveProgress = new FName("E_Action_DissolveProgress");
		E_Action_DissolveAdjustment = new FName("E_Action_DissolveAdjustment");
		E_Action_DissolveEdageWidth = new FName("E_Action_DissolveEdageWidth");
		E_Action_DissolveEdageColor = new FName("E_Action_DissolveEdageColor");
		E_Action_DissolveEdageStrength = new FName("E_Action_DissolveEdageStrength");
		E_Action_DissolveTex_S_O = new FName("E_Action_DissolveTex_S_O");
		E_Action_DissolveTexSpeed = new FName("E_Action_DissolveTexSpeed");
		E_Tex_DissolveTexUVSwitch = new FName("E_Tex_DissolveTexUVSwitch");
		E_Action_ScanningOutlineMixNoiseStrength = new FName("E_Action_ScanningOutlineMixNoiseStrength");
		E_Action_GlobalBaseColorScale = new FName("E_Action_GlobalBaseColorScale");
		E_Action_GlobalAddEmissionColor = new FName("E_Action_GlobalAddEmissionColor");
		E_Action_ScanningOutline = new FName("E_Action_ScanningOutline");
		E_Action_GlobalRimLight = new FName("E_Action_GlobalRimLight");
		E_Action_UseScanning = new FName("E_Action_UseScanning");
		E_Action_RimMix = new FName("E_Action_RimMix");
		E_Action_ScanningOutlineStrength = new FName("E_Action_ScanningOutlineStrength");
		E_Action_ScanningTex_S_O = new FName("E_Action_ScanningTex_S_O");
		E_Action_ScanningOutlineColor = new FName("E_Action_ScanningOutlineColor");
		E_Action_RimWidth = new FName("E_Action_RimWidth");
		BrokenTex_S_O = new FName("BrokenTex_S_O");
		OutlineTex_S_O = new FName("OutlineTex_S_O");
		E_Action_VertexAnim_TimeDebug = new FName("E_Action_VertexAnim_TimeDebug");
		E_Action_VertexAnim_Frame = new FName("E_Action_VertexAnim_Frame");
		E_Action_PivotPainterTransform = new FName("E_Action_PivotPainterTransform");
		E_Action_PivotPainter_FloatingThreshold = new FName("E_Action_PivotPainter_FloatingThreshold");
		E_Action_UsePivotPainterWorldPositionOffset = new FName("E_Action_UsePivotPainterWorldPositionOffset");
		E_Action_UseWPO = new FName("E_Action_UseWPO");
		E_Action_DisableFoliageEffect = new FName("E_Action_DisableFoliageEffect");
		E_Action_EnableFoliageEffect = new FName("E_Action_EnableFoliageEffect");
		E_Action_RimLightColorSpecil = new FName("E_Action_RimLightColorSpecil");
		E_Action_UseRimlightColorSpecil = new FName("E_Action_UseRimlightColorSpecil");
		E_Action_RimlightColorStrength = new FName("E_Action_RimlightColorStrength");
		E_Action_SimpleWPO_Normal = new FName("E_Action_SimpleWPO_Normal");
		E_Action_SimpleWPO_Offset = new FName("E_Action_SimpleWPO_Offset");
		E_Action_UseEmissionTex = new FName("E_Action_UseEmissionTex");
		E_Action_EmissionTexStrength = new FName("E_Action_EmissionTexStrength");
		E_Action_Simple_Uspeed = new FName("E_Action_Simple_Uspeed");
		E_Action_Simple_Vspeed = new FName("E_Action_Simple_Vspeed");
		E_Action_Simple_UseFlow = new FName("E_Action_Simple_UseFlow");
		E_Action_UseQuanXiPinTu = new FName("E_Action_UseQuanXiPinTu");
		E_Action_TransparencyQuanXiPinTu = new FName("E_Action_TransparencyQuanXiPinTu");
		E_Action_TransparentColorQuanXiPinTu = new FName("E_Action_TransparentColorQuanXiPinTu");
		E_Action_OpaqueColorQuanXiPinTu = new FName("E_Action_OpaqueColorQuanXiPinTu");
		E_Action_UseQuanXiFengSuo = new FName("E_Action_UseQuanXiFengSuo");
		E_Action_TransparencyQuanXiFengSuo = new FName("E_Action_TransparencyQuanXiFengSuo");
		E_Action_TransparentColorQuanXiFengSuo = new FName("E_Action_TransparentColorQuanXiFengSuo");
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static string GenerateExtraMeshName(string sourceSkeletalName)
	{
		return sourceSkeletalName + "_ExtraMesh";
	}

	public static ECharacterBodyType GetBodyTypeByName(string bodyName)
	{
		if (MaterialControlBodyTypes == null)
		{
			MaterialControlBodyTypes = new Dictionary<string, ECharacterBodyType>
			{
				{
					"CharacterMesh0",
					ECharacterBodyType.Body
				},
				{
					"WeaponCase0",
					ECharacterBodyType.Weapon
				},
				{
					"WeaponCase1",
					ECharacterBodyType.Weapon
				},
				{
					"WeaponCase2",
					ECharacterBodyType.Weapon
				},
				{
					"WeaponCase3",
					ECharacterBodyType.Weapon
				},
				{
					"WeaponCase4",
					ECharacterBodyType.Weapon
				},
				{
					"HuluCase",
					ECharacterBodyType.Hulu
				},
				{
					"OtherCase0",
					ECharacterBodyType.Other
				},
				{
					"OtherCase1",
					ECharacterBodyType.Other
				},
				{
					"OtherCase2",
					ECharacterBodyType.Other
				},
				{
					"OtherCase3",
					ECharacterBodyType.Other
				},
				{
					"OtherCase4",
					ECharacterBodyType.Other
				}
			};
		}
		if (!MaterialControlBodyTypes.TryGetValue(bodyName, out var value))
		{
			return ECharacterBodyType.Body;
		}
		return value;
	}

	public static EEntityTypePriority GetEntityRenderPriority(bool isBoss, EEntityType entityType)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (isBoss)
		{
			return EEntityTypePriority.Boss;
		}
		if (EntityTypeToRenderPriorityMap == null)
		{
			EntityTypeToRenderPriorityMap = new Dictionary<EEntityType, EEntityTypePriority>
			{
				{
					(EEntityType)0,
					EEntityTypePriority.Player
				},
				{
					(EEntityType)1,
					EEntityTypePriority.NPC
				},
				{
					(EEntityType)2,
					EEntityTypePriority.Monster
				},
				{
					(EEntityType)7,
					EEntityTypePriority.Vision
				},
				{
					(EEntityType)8,
					EEntityTypePriority.Animal
				},
				{
					(EEntityType)5,
					EEntityTypePriority.SceneItem
				},
				{
					(EEntityType)6,
					EEntityTypePriority.Custom
				}
			};
		}
		if (!EntityTypeToRenderPriorityMap.TryGetValue(entityType, out var value))
		{
			return EEntityTypePriority.None;
		}
		return value;
	}

	public static string[]? GetBodyNamesByBodyType(ECharacterBodySpecifiedType bodyType)
	{
		if (SpecifiedTypeBodyNames == null)
		{
			SpecifiedTypeBodyNames = new Dictionary<ECharacterBodySpecifiedType, string[]>
			{
				{
					ECharacterBodySpecifiedType.All,
					(string[])MaterialControlAllCaseArray.Clone()
				},
				{
					ECharacterBodySpecifiedType.Body,
					(string[])MaterialControlBodyCaseArray.Clone()
				},
				{
					ECharacterBodySpecifiedType.Weapon,
					(string[])MaterialControlWeaponCaseArray.Clone()
				},
				{
					ECharacterBodySpecifiedType.Hulu,
					(string[])MaterialControlHuluCaseArray.Clone()
				},
				{
					ECharacterBodySpecifiedType.Other,
					(string[])MaterialControlOtherCaseArray.Clone()
				},
				{
					ECharacterBodySpecifiedType.WeaponAndHulu,
					(string[])MaterialControlWeaponAndHuluCaseArray.Clone()
				},
				{
					ECharacterBodySpecifiedType.ExtraBody,
					(string[])MaterialControlExtraBodyCaseArray.Clone()
				}
			};
		}
		if (!SpecifiedTypeBodyNames.TryGetValue(bodyType, out string[] value))
		{
			return null;
		}
		return value;
	}

	public static ECharacterSlotType GetMaterialSlotType(string slotName)
	{
		if (slotName.StartsWith("MI_"))
		{
			return ECharacterSlotType.Body;
		}
		if (slotName.StartsWith("OL_"))
		{
			return ECharacterSlotType.Outline;
		}
		if (slotName.StartsWith("HETA_"))
		{
			return ECharacterSlotType.HairEyeTransparent;
		}
		if (slotName.StartsWith("HET_"))
		{
			return ECharacterSlotType.EyeMask;
		}
		if (slotName.StartsWith("FS_"))
		{
			return ECharacterSlotType.FaceShadow;
		}
		return ECharacterSlotType.Error;
	}

	public static ECharacterMeshPart GetMaterialPartType(string slotName)
	{
		string text = slotName.ToLower();
		if (text.Contains("bang"))
		{
			return ECharacterMeshPart.Bangs;
		}
		if (text.Contains("hair") || text.Contains("fur"))
		{
			return ECharacterMeshPart.Hair;
		}
		if (text.Contains("head"))
		{
			return ECharacterMeshPart.Head;
		}
		if (text.Contains("face"))
		{
			return ECharacterMeshPart.Face;
		}
		if (text.Contains("eye"))
		{
			return ECharacterMeshPart.Eye;
		}
		if (text.Contains("body"))
		{
			return ECharacterMeshPart.Body;
		}
		if (text.Contains("up"))
		{
			return ECharacterMeshPart.Up;
		}
		if (text.Contains("down"))
		{
			return ECharacterMeshPart.Down;
		}
		if (text.Contains("leg"))
		{
			return ECharacterMeshPart.Leg;
		}
		if (text.Contains("cloth"))
		{
			return ECharacterMeshPart.Cloth;
		}
		if (text.Contains("skirt"))
		{
			return ECharacterMeshPart.Skirt;
		}
		if (text.Contains("star"))
		{
			return ECharacterMeshPart.Star;
		}
		if (text.Contains("core"))
		{
			return ECharacterMeshPart.Core;
		}
		if (text.Contains("hand"))
		{
			return ECharacterMeshPart.Hand;
		}
		if (text.Contains("wing"))
		{
			return ECharacterMeshPart.Wings;
		}
		if (text.Contains("prop"))
		{
			return ECharacterMeshPart.Prop;
		}
		if (text.Contains("weapon"))
		{
			return ECharacterMeshPart.Weapon;
		}
		return ECharacterMeshPart.Error;
	}

	public static void CreateStaticDefaultValue()
	{
		UseMaterialContainerV2 = true;
		UseCharUnrealCacheObject = true;
	}

	public static void ResetStaticDefaultValue()
	{
		UseMaterialContainerV2 = true;
		UseCharUnrealCacheObject = true;
		MaterialControlBodyTypes = null;
		EntityTypeToRenderPriorityMap = null;
		SpecifiedTypeBodyNames = null;
	}
}
