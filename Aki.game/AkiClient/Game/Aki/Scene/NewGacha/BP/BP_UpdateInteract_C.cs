using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Scene.NewGacha.BP;

[UnrealObjectPath("/Game/Aki/Scene/NewGacha/BP/BP_UpdateInteract.BP_UpdateInteract_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_UpdateInteract_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __QualityColorModification_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<E_GachaResultFinal> GachaResult;

		[FieldOffset(4)]
		public int ID;

		[FieldOffset(8)]
		public bool IsCharacter;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __IsNewWorkFlow_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsNew;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __TSUpdateGachaResult_deprecated__FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<E_GachaResultNew> GachaResults;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __UpdateGachaShowItem_FunctionParams
	{
		[FieldOffset(0)]
		public int ID;

		[FieldOffset(4)]
		public byte GachaResults;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __HiddenShowDownParticles_FunctionParams
	{
		[FieldOffset(0)]
		public bool Show_;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __HiddenShowUpParticles_FunctionParams
	{
		[FieldOffset(0)]
		public bool Show_;
	}

	public const string __ObjectPath = "/Game/Aki/Scene/NewGacha/BP/BP_UpdateInteract.BP_UpdateInteract_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __ResultMain__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultChangli__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultJinxi__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultYuanwu__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultYangyang__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultTaoqi__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultSanhua__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultQiushui__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultMicai__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultMaxiaofang__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultJianxin__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultBailian__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultBaer__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultJueyuan__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultJiyan__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultChun__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultKakaluo__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultAwu__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultAnke__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultYinlin__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultCharacterGolden__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultCharacterPurple__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultWeaponGolden__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultWeaponPurple__DelegateSignature_NativeFunctionPtr;

	public static nint __ResultWeaponNormal__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_KuroPostProcess;

	internal static int __PropertyOffset_Box;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_GachaResults;

	internal static int __PropertyOffset_NormalColor;

	internal static int __PropertyOffset_PurpleColor;

	internal static int __PropertyOffset_AwardParticles;

	private TArray<ANiagaraActor>? _AwardParticles;

	internal static int __PropertyOffset_GoldColor;

	internal static int __PropertyOffset_ResultWeaponNormal;

	private ResultWeaponNormal? _ResultWeaponNormal;

	internal static int __PropertyOffset_ResultWeaponPurple;

	private ResultWeaponPurple? _ResultWeaponPurple;

	internal static int __PropertyOffset_ResultWeaponGolden;

	private ResultWeaponGolden? _ResultWeaponGolden;

	internal static int __PropertyOffset_ParticleColor;

	private TMap<int, FLinearColor>? _ParticleColor;

	internal static int __PropertyOffset_DataAsset;

	private TMap<int, UKuroWeatherDataAsset>? _DataAsset;

	internal static int __PropertyOffset_ParticleColorFinal;

	internal static int __PropertyOffset_GachaResultForShow;

	internal static int __PropertyOffset_ResultCharacterPurple;

	private ResultCharacterPurple? _ResultCharacterPurple;

	internal static int __PropertyOffset_ResultCharacterGolden;

	private ResultCharacterGolden? _ResultCharacterGolden;

	internal static int __PropertyOffset_ResultYinlin;

	private ResultYinlin? _ResultYinlin;

	internal static int __PropertyOffset_ResultAnke;

	private ResultAnke? _ResultAnke;

	internal static int __PropertyOffset_ResultAwu;

	private ResultAwu? _ResultAwu;

	internal static int __PropertyOffset_ResultKakaluo;

	private ResultKakaluo? _ResultKakaluo;

	internal static int __PropertyOffset_ResultChun;

	private ResultChun? _ResultChun;

	internal static int __PropertyOffset_ResultJiyan;

	private ResultJiyan? _ResultJiyan;

	internal static int __PropertyOffset_ResultJueyuan;

	private ResultJueyuan? _ResultJueyuan;

	internal static int __PropertyOffset_ChangeHiddenObject;

	private TArray<AActor>? _ChangeHiddenObject;

	internal static int __PropertyOffset_MeshHidden;

	private TMap<int, bool>? _MeshHidden;

	internal static int __PropertyOffset_SceneObjectVisibility;

	internal static int __PropertyOffset_CharacterHiddenParticles;

	private TArray<ANiagaraActor>? _CharacterHiddenParticles;

	internal static int __PropertyOffset_IsCharacter_;

	internal static int __PropertyOffset_UpParticles;

	private TArray<ANiagaraActor>? _UpParticles;

	internal static int __PropertyOffset_DownParticles;

	private TArray<ANiagaraActor>? _DownParticles;

	internal static int __PropertyOffset_IsEditor;

	internal static int __PropertyOffset_ResultBaer;

	private ResultBaer? _ResultBaer;

	internal static int __PropertyOffset_ResultBailian;

	private ResultBailian? _ResultBailian;

	internal static int __PropertyOffset_ResultJianxin;

	private ResultJianxin? _ResultJianxin;

	internal static int __PropertyOffset_ResultMaxiaofang;

	private ResultMaxiaofang? _ResultMaxiaofang;

	internal static int __PropertyOffset_ResultMicai;

	private ResultMicai? _ResultMicai;

	internal static int __PropertyOffset_ResultQiushui;

	private ResultQiushui? _ResultQiushui;

	internal static int __PropertyOffset_ResultSanhua;

	private ResultSanhua? _ResultSanhua;

	internal static int __PropertyOffset_ResultTaoqi;

	private ResultTaoqi? _ResultTaoqi;

	internal static int __PropertyOffset_ResultYangyang;

	private ResultYangyang? _ResultYangyang;

	internal static int __PropertyOffset_ResultYuanwu;

	private ResultYuanwu? _ResultYuanwu;

	internal static int __PropertyOffset_IsCallable;

	internal static int __PropertyOffset_OriMotionBlur;

	internal static int __PropertyOffset_ResultJinxi;

	private ResultJinxi? _ResultJinxi;

	internal static int __PropertyOffset_ResultChangli;

	private ResultChangli? _ResultChangli;

	internal static int __PropertyOffset_ResultMain;

	private ResultMain? _ResultMain;

	internal static int __PropertyOffset_OpenLerPerFrame;

	private static nint __QualityColorModification_NativeFunctionPtr;

	private static nint __IsNewWorkFlow_NativeFunctionPtr;

	private static nint __TSUpdateGachaResult_deprecated__NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __Sanhua_NativeFunctionPtr;

	private static nint __Taoqi_NativeFunctionPtr;

	private static nint __Yangyang_NativeFunctionPtr;

	private static nint __Yuanwu_NativeFunctionPtr;

	private static nint __Kakaluo_NativeFunctionPtr;

	private static nint __Awu_NativeFunctionPtr;

	private static nint __Yinlin_NativeFunctionPtr;

	private static nint __Anke_NativeFunctionPtr;

	private static nint __CharacterGolden_NativeFunctionPtr;

	private static nint __CharacterPurple_NativeFunctionPtr;

	private static nint __WeaponGolden_NativeFunctionPtr;

	private static nint __WeaponPurple_NativeFunctionPtr;

	private static nint __WeaponNormal_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __Qiushui_NativeFunctionPtr;

	private static nint __Micai_NativeFunctionPtr;

	private static nint __Maxiaofang_NativeFunctionPtr;

	private static nint __Jianxin_NativeFunctionPtr;

	private static nint __Bailian_NativeFunctionPtr;

	private static nint __Baer_NativeFunctionPtr;

	private static nint __UpdateGachaShowItem_NativeFunctionPtr;

	private static nint __HiddenShowDownParticles_NativeFunctionPtr;

	private static nint __HiddenShowUpParticles_NativeFunctionPtr;

	private static nint __EndGachaScene_NativeFunctionPtr;

	private static nint __Jiyan_NativeFunctionPtr;

	private static nint __Chun_NativeFunctionPtr;

	private static nint __UpdateGacha_NativeFunctionPtr;

	private static nint __Jueyuan_NativeFunctionPtr;

	private static nint __Jinxi_NativeFunctionPtr;

	private static nint __Changli_NativeFunctionPtr;

	public unsafe UKuroPostProcessComponent? KuroPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UBoxComponent? Box
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<E_GachaResultNew> GachaResults
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<E_GachaResultNew>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GachaResults));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GachaResults), value);
		}
	}

	public unsafe FLinearColor NormalColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NormalColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NormalColor), value);
		}
	}

	public unsafe FLinearColor PurpleColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PurpleColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PurpleColor), value);
		}
	}

	public TArray<ANiagaraActor> AwardParticles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AwardParticles ?? (_AwardParticles = new TArray<ANiagaraActor>(((UnrealObject)this).NativePtr + __PropertyOffset_AwardParticles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ANiagaraActor>(AwardParticles, value);
		}
	}

	public unsafe FLinearColor GoldColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GoldColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GoldColor), value);
		}
	}

	public ResultWeaponNormal ResultWeaponNormal
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultWeaponNormal ?? (_ResultWeaponNormal = new ResultWeaponNormal(((UnrealObject)this).NativePtr + __PropertyOffset_ResultWeaponNormal, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultWeaponNormal, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultWeaponPurple ResultWeaponPurple
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultWeaponPurple ?? (_ResultWeaponPurple = new ResultWeaponPurple(((UnrealObject)this).NativePtr + __PropertyOffset_ResultWeaponPurple, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultWeaponPurple, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultWeaponGolden ResultWeaponGolden
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultWeaponGolden ?? (_ResultWeaponGolden = new ResultWeaponGolden(((UnrealObject)this).NativePtr + __PropertyOffset_ResultWeaponGolden, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultWeaponGolden, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public TMap<int, FLinearColor> ParticleColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ParticleColor ?? (_ParticleColor = new TMap<int, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_ParticleColor, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FLinearColor>(ParticleColor, value);
		}
	}

	public TMap<int, UKuroWeatherDataAsset> DataAsset
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DataAsset ?? (_DataAsset = new TMap<int, UKuroWeatherDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_DataAsset, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, UKuroWeatherDataAsset>(DataAsset, value);
		}
	}

	public unsafe FLinearColor ParticleColorFinal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParticleColorFinal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParticleColorFinal), value);
		}
	}

	public unsafe TEnumAsByte<E_GachaResultFinal> GachaResultForShow
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<E_GachaResultFinal>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GachaResultForShow));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GachaResultForShow), value);
		}
	}

	public ResultCharacterPurple ResultCharacterPurple
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultCharacterPurple ?? (_ResultCharacterPurple = new ResultCharacterPurple(((UnrealObject)this).NativePtr + __PropertyOffset_ResultCharacterPurple, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultCharacterPurple, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultCharacterGolden ResultCharacterGolden
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultCharacterGolden ?? (_ResultCharacterGolden = new ResultCharacterGolden(((UnrealObject)this).NativePtr + __PropertyOffset_ResultCharacterGolden, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultCharacterGolden, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultYinlin ResultYinlin
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultYinlin ?? (_ResultYinlin = new ResultYinlin(((UnrealObject)this).NativePtr + __PropertyOffset_ResultYinlin, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultYinlin, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultAnke ResultAnke
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultAnke ?? (_ResultAnke = new ResultAnke(((UnrealObject)this).NativePtr + __PropertyOffset_ResultAnke, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultAnke, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultAwu ResultAwu
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultAwu ?? (_ResultAwu = new ResultAwu(((UnrealObject)this).NativePtr + __PropertyOffset_ResultAwu, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultAwu, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultKakaluo ResultKakaluo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultKakaluo ?? (_ResultKakaluo = new ResultKakaluo(((UnrealObject)this).NativePtr + __PropertyOffset_ResultKakaluo, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultKakaluo, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultChun ResultChun
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultChun ?? (_ResultChun = new ResultChun(((UnrealObject)this).NativePtr + __PropertyOffset_ResultChun, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultChun, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultJiyan ResultJiyan
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultJiyan ?? (_ResultJiyan = new ResultJiyan(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJiyan, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJiyan, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultJueyuan ResultJueyuan
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultJueyuan ?? (_ResultJueyuan = new ResultJueyuan(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJueyuan, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJueyuan, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public TArray<AActor> ChangeHiddenObject
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ChangeHiddenObject ?? (_ChangeHiddenObject = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeHiddenObject, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(ChangeHiddenObject, value);
		}
	}

	public TMap<int, bool> MeshHidden
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MeshHidden ?? (_MeshHidden = new TMap<int, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_MeshHidden, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, bool>(MeshHidden, value);
		}
	}

	public unsafe bool SceneObjectVisibility
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneObjectVisibility);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneObjectVisibility) = value;
		}
	}

	public TArray<ANiagaraActor> CharacterHiddenParticles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CharacterHiddenParticles ?? (_CharacterHiddenParticles = new TArray<ANiagaraActor>(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterHiddenParticles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ANiagaraActor>(CharacterHiddenParticles, value);
		}
	}

	public unsafe bool IsCharacter_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCharacter_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCharacter_) = value;
		}
	}

	public TArray<ANiagaraActor> UpParticles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UpParticles ?? (_UpParticles = new TArray<ANiagaraActor>(((UnrealObject)this).NativePtr + __PropertyOffset_UpParticles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ANiagaraActor>(UpParticles, value);
		}
	}

	public TArray<ANiagaraActor> DownParticles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DownParticles ?? (_DownParticles = new TArray<ANiagaraActor>(((UnrealObject)this).NativePtr + __PropertyOffset_DownParticles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ANiagaraActor>(DownParticles, value);
		}
	}

	public unsafe bool IsEditor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEditor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEditor) = value;
		}
	}

	public ResultBaer ResultBaer
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultBaer ?? (_ResultBaer = new ResultBaer(((UnrealObject)this).NativePtr + __PropertyOffset_ResultBaer, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultBaer, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultBailian ResultBailian
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultBailian ?? (_ResultBailian = new ResultBailian(((UnrealObject)this).NativePtr + __PropertyOffset_ResultBailian, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultBailian, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultJianxin ResultJianxin
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultJianxin ?? (_ResultJianxin = new ResultJianxin(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJianxin, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJianxin, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultMaxiaofang ResultMaxiaofang
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultMaxiaofang ?? (_ResultMaxiaofang = new ResultMaxiaofang(((UnrealObject)this).NativePtr + __PropertyOffset_ResultMaxiaofang, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultMaxiaofang, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultMicai ResultMicai
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultMicai ?? (_ResultMicai = new ResultMicai(((UnrealObject)this).NativePtr + __PropertyOffset_ResultMicai, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultMicai, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultQiushui ResultQiushui
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultQiushui ?? (_ResultQiushui = new ResultQiushui(((UnrealObject)this).NativePtr + __PropertyOffset_ResultQiushui, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultQiushui, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultSanhua ResultSanhua
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultSanhua ?? (_ResultSanhua = new ResultSanhua(((UnrealObject)this).NativePtr + __PropertyOffset_ResultSanhua, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultSanhua, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultTaoqi ResultTaoqi
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultTaoqi ?? (_ResultTaoqi = new ResultTaoqi(((UnrealObject)this).NativePtr + __PropertyOffset_ResultTaoqi, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultTaoqi, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultYangyang ResultYangyang
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultYangyang ?? (_ResultYangyang = new ResultYangyang(((UnrealObject)this).NativePtr + __PropertyOffset_ResultYangyang, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultYangyang, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultYuanwu ResultYuanwu
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultYuanwu ?? (_ResultYuanwu = new ResultYuanwu(((UnrealObject)this).NativePtr + __PropertyOffset_ResultYuanwu, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultYuanwu, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe bool IsCallable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCallable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCallable) = value;
		}
	}

	public unsafe float OriMotionBlur
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriMotionBlur);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriMotionBlur) = value;
		}
	}

	public ResultJinxi ResultJinxi
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultJinxi ?? (_ResultJinxi = new ResultJinxi(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJinxi, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultJinxi, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultChangli ResultChangli
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultChangli ?? (_ResultChangli = new ResultChangli(((UnrealObject)this).NativePtr + __PropertyOffset_ResultChangli, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultChangli, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public ResultMain ResultMain
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ResultMain ?? (_ResultMain = new ResultMain(((UnrealObject)this).NativePtr + __PropertyOffset_ResultMain, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ResultMain, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe bool OpenLerPerFrame
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenLerPerFrame);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenLerPerFrame) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Scene/NewGacha/BP/BP_UpdateInteract.BP_UpdateInteract_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_UpdateInteract_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_UpdateInteract_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void QualityColorModification(E_GachaResultFinal GachaResult, int ID, bool IsCharacter)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		__QualityColorModification_FunctionParams* ptr = (__QualityColorModification_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QualityColorModification_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->GachaResult, TEnumAsByte<E_GachaResultFinal>.op_Implicit(GachaResult));
		ptr->ID = ID;
		ptr->IsCharacter = IsCharacter;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __QualityColorModification_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void IsNewWorkFlow(ref bool IsNew)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsNewWorkFlow_FunctionParams* ptr = (__IsNewWorkFlow_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsNewWorkFlow_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsNew = IsNew;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsNewWorkFlow_NativeFunctionPtr, (void*)ptr);
		IsNew = ptr->IsNew;
	}

	[SkipLocalsInit]
	public unsafe virtual void TSUpdateGachaResult_deprecated_(E_GachaResultNew GachaResults)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__TSUpdateGachaResult_deprecated__FunctionParams* ptr = (__TSUpdateGachaResult_deprecated__FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TSUpdateGachaResult_deprecated__NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->GachaResults, TEnumAsByte<E_GachaResultNew>.op_Implicit(GachaResults));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TSUpdateGachaResult_deprecated__NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Sanhua()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Sanhua_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Taoqi()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Taoqi_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Yangyang()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Yangyang_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Yuanwu()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Yuanwu_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Kakaluo()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Kakaluo_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Awu()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Awu_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Yinlin()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Yinlin_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Anke()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Anke_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CharacterGolden()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CharacterGolden_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CharacterPurple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CharacterPurple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void WeaponGolden()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __WeaponGolden_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void WeaponPurple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __WeaponPurple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void WeaponNormal()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __WeaponNormal_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Qiushui()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Qiushui_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Micai()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Micai_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Maxiaofang()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Maxiaofang_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Jianxin()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Jianxin_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Bailian()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Bailian_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Baer()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Baer_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateGachaShowItem(int ID, byte GachaResults)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateGachaShowItem_FunctionParams* ptr = (__UpdateGachaShowItem_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateGachaShowItem_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ID = ID;
		ptr->GachaResults = GachaResults;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateGachaShowItem_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void HiddenShowDownParticles(bool Show_)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HiddenShowDownParticles_FunctionParams* ptr = (__HiddenShowDownParticles_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HiddenShowDownParticles_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Show_ = Show_;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HiddenShowDownParticles_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void HiddenShowUpParticles(bool Show_)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HiddenShowUpParticles_FunctionParams* ptr = (__HiddenShowUpParticles_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HiddenShowUpParticles_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Show_ = Show_;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HiddenShowUpParticles_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndGachaScene()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndGachaScene_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Jiyan()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Jiyan_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Chun()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Chun_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateGacha()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateGacha_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Jueyuan()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Jueyuan_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Jinxi()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Jinxi_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Changli()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Changli_NativeFunctionPtr, (void*)null);
	}

	protected BP_UpdateInteract_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
