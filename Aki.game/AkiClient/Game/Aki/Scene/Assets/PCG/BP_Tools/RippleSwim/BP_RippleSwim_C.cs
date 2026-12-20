using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.UI.Manager;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Scene.Assets.PCG.BP_Tools.RippleSwim;

[UnrealObjectPath("/Game/Aki/Scene/Assets/PCG/BP_Tools/RippleSwim/BP_RippleSwim.BP_RippleSwim_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RippleSwim_C : AKuroWaterRippleInteraction, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected ref struct __DrawRipplePlayerDebug_FunctionParams
	{
		[FieldOffset(0)]
		public nint Player;
	}

	[StructLayout(LayoutKind.Explicit, Size = 240)]
	protected ref struct __DrawRippleCatmullDebug_FunctionParams
	{
		[FieldOffset(0)]
		public byte PointList;

		[FieldOffset(16)]
		public FLinearColor DebugColor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __UpdateOptimizedRipple_FunctionParams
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

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __OnBulletHitPos_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble ImpactPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public FVectorDouble OriginPoint;

		[FieldOffset(56)]
		public int Id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Scene/Assets/PCG/BP_Tools/RippleSwim/BP_RippleSwim.BP_RippleSwim_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Plane;

	internal static int __PropertyOffset_Tag_Container;

	private FGameplayTagContainer? _Tag_Container;

	internal static int __PropertyOffset_tempRTRef;

	internal static int __PropertyOffset_TestActor;

	internal static int __PropertyOffset_PositionOffset;

	internal static int __PropertyOffset_FinalRT;

	internal static int __PropertyOffset_bCustomRippleState;

	internal static int __PropertyOffset_BulletConfig;

	internal static int __PropertyOffset_BulletUV;

	internal static int __PropertyOffset_LastBulletUV;

	internal static int __PropertyOffset_bShowDebugData;

	internal static int __PropertyOffset_AvailblePoint;

	internal static int __PropertyOffset_LastAvailblePoint;

	internal static int __PropertyOffset_AvailblePointList;

	private TArray<FVectorDouble>? _AvailblePointList;

	internal static int __PropertyOffset_Fly_Ray_Debug_Type;

	internal static int __PropertyOffset_Weapon_0_Debug_Color;

	internal static int __PropertyOffset_Weapon_1_Debug_Color;

	internal static int __PropertyOffset_Weapon_2_Debug_Color;

	internal static int __PropertyOffset_RippleGameUserSettings;

	internal static int __PropertyOffset_bPureRippleAllowed;

	internal static int __PropertyOffset_bPureRippleLogicEnabled;

	internal static int __PropertyOffset_bPureRippleWeaponBound;

	internal static int __PropertyOffset_PureRippleEventManager;

	internal static int __PropertyOffset_DebugAvailablePoint;

	internal static int __PropertyOffset_DebugCapsuleStart;

	private static nint __DrawRipplePlayerDebug_NativeFunctionPtr;

	private static nint __DrawRippleRuntimeDebug_NativeFunctionPtr;

	private static nint __DrawRippleCatmullDebug_NativeFunctionPtr;

	private static nint __UpdateOptimizedRipple_NativeFunctionPtr;

	private static nint __Clear_RT_NativeFunctionPtr;

	private static nint __ConfigureRippleFromBlueprint_NativeFunctionPtr;

	private static nint __SetCloseSwimRipple_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __Refresh_NativeFunctionPtr;

	private static nint __OnBulletHitPos_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	private static nint __UpdateQualitySwitch_NativeFunctionPtr;

	private static nint __EvaluateRippleResumeState_NativeFunctionPtr;

	private static nint __RefreshPureRippleDebug_NativeFunctionPtr;

	private static nint __BindPureRippleWeaponEvents_NativeFunctionPtr;

	private static nint __UnbindPureRippleWeaponEvents_NativeFunctionPtr;

	private static nint __SyncNativeRippleSources_NativeFunctionPtr;

	private static nint __OnLogicEnable_NativeFunctionPtr;

	private static nint __OnLogicDisable_NativeFunctionPtr;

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

	public unsafe AActor? Plane
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane), (IUnrealUObject)(object)value);
		}
	}

	public FGameplayTagContainer Tag_Container
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _Tag_Container;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_Tag_Container, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_Tag_Container = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Tag_Container, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe UTextureRenderTarget2D? tempRTRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_tempRTRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_tempRTRef), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? TestActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TestActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TestActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector2D PositionOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset), value);
		}
	}

	public unsafe UTextureRenderTarget2D? FinalRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bCustomRippleState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bCustomRippleState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bCustomRippleState) = value;
		}
	}

	public unsafe BP_SceneBattleInteract_C? BulletConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_SceneBattleInteract_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletConfig), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector2D BulletUV
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletUV));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletUV), value);
		}
	}

	public unsafe FVector2D LastBulletUV
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastBulletUV));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastBulletUV), value);
		}
	}

	public unsafe bool bShowDebugData
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bShowDebugData);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bShowDebugData) = value;
		}
	}

	public unsafe FVectorDouble AvailblePoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AvailblePoint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AvailblePoint), value);
		}
	}

	public unsafe FVectorDouble LastAvailblePoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastAvailblePoint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastAvailblePoint), value);
		}
	}

	public TArray<FVectorDouble> AvailblePointList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AvailblePointList ?? (_AvailblePointList = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_AvailblePointList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(AvailblePointList, value);
		}
	}

	public unsafe TEnumAsByte<EDrawDebugTrace> Fly_Ray_Debug_Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDrawDebugTrace>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fly_Ray_Debug_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fly_Ray_Debug_Type), value);
		}
	}

	public unsafe FLinearColor Weapon_0_Debug_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_0_Debug_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_0_Debug_Color), value);
		}
	}

	public unsafe FLinearColor Weapon_1_Debug_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_1_Debug_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_1_Debug_Color), value);
		}
	}

	public unsafe FLinearColor Weapon_2_Debug_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_2_Debug_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_2_Debug_Color), value);
		}
	}

	public unsafe UGameUserSettings? RippleGameUserSettings
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGameUserSettings>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleGameUserSettings));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleGameUserSettings), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bPureRippleAllowed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPureRippleAllowed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPureRippleAllowed) = value;
		}
	}

	public unsafe bool bPureRippleLogicEnabled
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPureRippleLogicEnabled);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPureRippleLogicEnabled) = value;
		}
	}

	public unsafe bool bPureRippleWeaponBound
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPureRippleWeaponBound);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPureRippleWeaponBound) = value;
		}
	}

	public unsafe BP_EventManager_C? PureRippleEventManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_EventManager_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PureRippleEventManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PureRippleEventManager), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVectorDouble DebugAvailablePoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugAvailablePoint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugAvailablePoint), value);
		}
	}

	public unsafe FVectorDouble DebugCapsuleStart
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugCapsuleStart));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugCapsuleStart), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Scene/Assets/PCG/BP_Tools/RippleSwim/BP_RippleSwim.BP_RippleSwim_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RippleSwim_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RippleSwim_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void DrawRipplePlayerDebug(ACharacter? Player)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__DrawRipplePlayerDebug_FunctionParams* ptr = (__DrawRipplePlayerDebug_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DrawRipplePlayerDebug_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Player = ((Player != null) ? ((UnrealObject)Player).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DrawRipplePlayerDebug_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void DrawRippleRuntimeDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DrawRippleRuntimeDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DrawRippleCatmullDebug(ref TArray<FVectorDouble>? PointList, FLinearColor DebugColor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__DrawRippleCatmullDebug_FunctionParams* ptr = (__DrawRippleCatmullDebug_FunctionParams*)(((long)stackalloc byte[255] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DrawRippleCatmullDebug_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FVectorDouble>? obj = PointList;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVectorDouble>(obj, (nint)(&ptr->PointList));
		}
		Unsafe.Write(&ptr->DebugColor, DebugColor);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DrawRippleCatmullDebug_NativeFunctionPtr, (void*)ptr);
		TArray<FVectorDouble>? obj2 = PointList;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->PointList));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__DrawRippleCatmullDebug_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateOptimizedRipple(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateOptimizedRipple_FunctionParams* ptr = (__UpdateOptimizedRipple_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateOptimizedRipple_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateOptimizedRipple_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Clear_RT()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Clear_RT_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ConfigureRippleFromBlueprint()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ConfigureRippleFromBlueprint_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetCloseSwimRipple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetCloseSwimRipple_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void Refresh()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Refresh_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBulletHitPos(FVectorDouble ImpactPoint, BP_SceneBattleInteract_C? Config, FVectorDouble OriginPoint, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHitPos_FunctionParams* ptr = (__OnBulletHitPos_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHitPos_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ImpactPoint, ImpactPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Id = Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBulletHitPos_NativeFunctionPtr, (void*)ptr);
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

	[SkipLocalsInit]
	public unsafe virtual void UpdateQualitySwitch()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateQualitySwitch_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EvaluateRippleResumeState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EvaluateRippleResumeState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EvaluateRippleResumeState_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EvaluateRippleResumeState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RefreshPureRippleDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshPureRippleDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void BindPureRippleWeaponEvents()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BindPureRippleWeaponEvents_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UnbindPureRippleWeaponEvents()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UnbindPureRippleWeaponEvents_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncNativeRippleSources()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncNativeRippleSources_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnLogicEnable()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnLogicEnable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnLogicEnable_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnLogicEnable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnLogicDisable()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnLogicDisable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnLogicDisable_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnLogicDisable_NativeFunctionPtr, (void*)null);
	}

	protected BP_RippleSwim_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
