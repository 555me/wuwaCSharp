using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Scene.NewGacha.BP;

[UnrealObjectPath("/Game/Aki/Scene/NewGacha/BP/BP_GachaInteract.BP_GachaInteract_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_GachaInteract_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_Gacha_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __IntroStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsNewWorkFlow_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsNew;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SelectLevelSeq_FunctionParams
	{
		[FieldOffset(0)]
		public int Num;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __TSInitParameters_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<E_GachaResultNew> GachaResult;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InteractStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __OutroStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowroomStart_FunctionParams
	{
		[FieldOffset(0)]
		public int Frame;

		[FieldOffset(4)]
		public float Subtime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Scene/NewGacha/BP/BP_GachaInteract.BP_GachaInteract_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Sequence02;

	internal static int __PropertyOffset_Plane;

	internal static int __PropertyOffset_Cube;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Timeline_0;

	internal static int __PropertyOffset_Gacha_Result;

	internal static int __PropertyOffset_SpotLightInteract;

	internal static int __PropertyOffset_CameraShow;

	internal static int __PropertyOffset_Purple;

	internal static int __PropertyOffset_Gold;

	internal static int __PropertyOffset_Normal;

	internal static int __PropertyOffset_AwardColor;

	internal static int __PropertyOffset_Spot_Light_Seq;

	internal static int __PropertyOffset_UpdateInteract;

	internal static int __PropertyOffset_CameraShowRoom;

	internal static int __PropertyOffset_WhiteScreenWeight;

	internal static int __PropertyOffset_WhiteScreen;

	internal static int __PropertyOffset_LevelSequenceShow;

	internal static int __PropertyOffset_LevelSequenceInteract;

	internal static int __PropertyOffset_LevelSeqAll;

	private TArray<ULevelSequence>? _LevelSeqAll;

	internal static int __PropertyOffset_Root;

	internal static int __PropertyOffset_FinishedInitGachaResults;

	internal static int __PropertyOffset_ShowUpdaterOn;

	internal static int __PropertyOffset_IsSkip;

	internal static int __PropertyOffset_SkyBoxShow;

	internal static int __PropertyOffset__string;

	internal static int __PropertyOffset_tickable;

	private static nint __IntroStart_NativeFunctionPtr;

	private static nint __TSGachaShowroomStart_NativeFunctionPtr;

	private static nint __IsNewWorkFlow_NativeFunctionPtr;

	private static nint __SelectLevelSeq_NativeFunctionPtr;

	private static nint ___5SSTenShotGold_NativeFunctionPtr;

	private static nint ___4SSTenShotPurple_NativeFunctionPtr;

	private static nint ___3SSOneShotGold_NativeFunctionPtr;

	private static nint ___2SSOneShotPurple_NativeFunctionPtr;

	private static nint ___1SSOneShotNormal_NativeFunctionPtr;

	private static nint __TSInitParameters_NativeFunctionPtr;

	private static nint __Init_Award_Parameters_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __Timeline_0__FinishedFunc_NativeFunctionPtr;

	private static nint __Timeline_0__UpdateFunc_NativeFunctionPtr;

	private static nint __InteractStart_NativeFunctionPtr;

	private static nint __OutroStart_NativeFunctionPtr;

	private static nint __ShowroomStart_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EndGachaSequence_NativeFunctionPtr;

	private static nint __InitGachaResults_NativeFunctionPtr;

	private static nint __WhiteScreenStart_NativeFunctionPtr;

	private static nint __WhiteScreenOff_NativeFunctionPtr;

	private static nint __Sequence_finshed_NativeFunctionPtr;

	private static nint __New_Outro_NativeFunctionPtr;

	private static nint __SetGachaShowSeq_NativeFunctionPtr;

	private static nint __Updater_NativeFunctionPtr;

	private static nint __Finished_NativeFunctionPtr;

	private static nint __ReceiveDestroyed_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe UChildActorComponent? Sequence02
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UChildActorComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence02));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sequence02), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Plane
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? Cube
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cube));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cube), (IUnrealUObject)(object)value);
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

	public unsafe UTimelineComponent? Timeline_0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTimelineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Timeline_0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Timeline_0), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<E_GachaResultNew> Gacha_Result
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<E_GachaResultNew>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gacha_Result));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gacha_Result), value);
		}
	}

	public unsafe ASpotLight? SpotLightInteract
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASpotLight>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SpotLightInteract));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SpotLightInteract), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ACameraActor? CameraShow
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACameraActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShow));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShow), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor Purple
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Purple));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Purple), value);
		}
	}

	public unsafe FLinearColor Gold
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gold));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gold), value);
		}
	}

	public unsafe FLinearColor Normal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Normal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Normal), value);
		}
	}

	public unsafe FLinearColor AwardColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwardColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwardColor), value);
		}
	}

	public unsafe ASpotLight? Spot_Light_Seq
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ASpotLight>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spot_Light_Seq));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spot_Light_Seq), (IUnrealUObject)(object)value);
		}
	}

	public unsafe BP_UpdateInteract_C? UpdateInteract
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_UpdateInteract_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateInteract));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateInteract), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ACameraActor? CameraShowRoom
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACameraActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShowRoom));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShowRoom), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float WhiteScreenWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhiteScreenWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhiteScreenWeight) = value;
		}
	}

	public unsafe bool WhiteScreen
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhiteScreen);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WhiteScreen) = value;
		}
	}

	public unsafe ALevelSequenceActor? LevelSequenceShow
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ALevelSequenceActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSequenceShow));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSequenceShow), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ALevelSequenceActor? LevelSequenceInteract
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ALevelSequenceActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSequenceInteract));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSequenceInteract), (IUnrealUObject)(object)value);
		}
	}

	public TArray<ULevelSequence> LevelSeqAll
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LevelSeqAll ?? (_LevelSeqAll = new TArray<ULevelSequence>(((UnrealObject)this).NativePtr + __PropertyOffset_LevelSeqAll, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<ULevelSequence>(LevelSeqAll, value);
		}
	}

	public unsafe AActor? Root
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Root));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Root), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool FinishedInitGachaResults
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinishedInitGachaResults);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinishedInitGachaResults) = value;
		}
	}

	public unsafe bool ShowUpdaterOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowUpdaterOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowUpdaterOn) = value;
		}
	}

	public unsafe bool IsSkip
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSkip);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSkip) = value;
		}
	}

	public unsafe AStaticMeshActor? SkyBoxShow
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AStaticMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkyBoxShow));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkyBoxShow), (IUnrealUObject)(object)value);
		}
	}

	public unsafe string _string
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset__string));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset__string), value);
		}
	}

	public unsafe bool tickable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_tickable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_tickable) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Scene/NewGacha/BP/BP_GachaInteract.BP_GachaInteract_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_GachaInteract_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_GachaInteract_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void IntroStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IntroStart_FunctionParams* ptr = (__IntroStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IntroStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IntroStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TSGachaShowroomStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TSGachaShowroomStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void IsNewWorkFlow(ref bool IsNew)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsNewWorkFlow_FunctionParams* ptr = (__IsNewWorkFlow_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsNewWorkFlow_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsNew = IsNew;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsNewWorkFlow_NativeFunctionPtr, (void*)ptr);
		IsNew = ptr->IsNew;
	}

	[SkipLocalsInit]
	public unsafe virtual void SelectLevelSeq(int Num)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SelectLevelSeq_FunctionParams* ptr = (__SelectLevelSeq_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SelectLevelSeq_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Num = Num;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SelectLevelSeq_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void _5SSTenShotGold()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___5SSTenShotGold_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _4SSTenShotPurple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___4SSTenShotPurple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _3SSOneShotGold()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___3SSOneShotGold_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _2SSOneShotPurple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___2SSOneShotPurple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void _1SSOneShotNormal()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, ___1SSOneShotNormal_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TSInitParameters(E_GachaResultNew GachaResult)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__TSInitParameters_FunctionParams* ptr = (__TSInitParameters_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TSInitParameters_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->GachaResult, TEnumAsByte<E_GachaResultNew>.op_Implicit(GachaResult));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TSInitParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_Award_Parameters()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_Award_Parameters_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void Timeline_0__FinishedFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timeline_0__FinishedFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Timeline_0__UpdateFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timeline_0__UpdateFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InteractStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InteractStart_FunctionParams* ptr = (__InteractStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InteractStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InteractStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OutroStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OutroStart_FunctionParams* ptr = (__OutroStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OutroStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OutroStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ShowroomStart(int Frame, float Subtime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShowroomStart_FunctionParams* ptr = (__ShowroomStart_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShowroomStart_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Frame = Frame;
		ptr->Subtime = Subtime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ShowroomStart_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void EndGachaSequence()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndGachaSequence_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitGachaResults()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitGachaResults_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void WhiteScreenStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __WhiteScreenStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void WhiteScreenOff()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __WhiteScreenOff_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Sequence_finshed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Sequence_finshed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void New_Outro()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __New_Outro_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetGachaShowSeq()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetGachaShowSeq_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Updater()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Updater_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Finished()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Finished_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveDestroyed()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveDestroyed_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveDestroyed_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_GachaInteract_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
