using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Monster.Common;

[UnrealObjectPath("/Game/Aki/Character/Monster/Common/ABP_MonsterLevitationCommon.ABP_MonsterLevitationCommon_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_MonsterLevitationCommon_C : ABP_MonsterCommon_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RemoveOverrideLevitationConfig_FunctionParams
	{
		[FieldOffset(0)]
		public int SourceId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 68)]
	protected ref struct __SetOverrideLevitationConfig_FunctionParams
	{
		[FieldOffset(0)]
		public byte OverrideConfig;

		[FieldOffset(32)]
		public int SourceId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __更新目标转向_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/Monster/Common/ABP_MonsterLevitationCommon.ABP_MonsterLevitationCommon_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_开启浮空过渡;

	internal static int __PropertyOffset_开启落地过渡;

	internal static int __PropertyOffset_正在漂浮;

	internal static int __PropertyOffset_目标Pitch;

	internal static int __PropertyOffset_目标Yaw;

	internal static int __PropertyOffset_默认浮空配置;

	private SMonsterLevitationConfig? _默认浮空配置;

	internal static int __PropertyOffset_当前浮空配置;

	private SMonsterLevitationConfig? _当前浮空配置;

	internal static int __PropertyOffset_是否持有临时浮空配置;

	internal static int __PropertyOffset_临时浮空配置;

	private SMonsterLevitationConfig? _临时浮空配置;

	internal static int __PropertyOffset_临时浮空配置Id;

	internal static int __PropertyOffset_基础Yaw修正速度;

	internal static int __PropertyOffset_基础Pitch修正速度;

	internal static int __PropertyOffset_Pose旋转Alpha;

	internal static int __PropertyOffset_BS旋转Alpha;

	private static nint __RemoveOverrideLevitationConfig_NativeFunctionPtr;

	private static nint __SetOverrideLevitationConfig_NativeFunctionPtr;

	private static nint __更新当前运行时配置_NativeFunctionPtr;

	private static nint __更新目标转向_NativeFunctionPtr;

	private static nint __初始化绑定_Tag_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	public unsafe bool 开启浮空过渡
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启浮空过渡);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启浮空过渡) = value;
		}
	}

	public unsafe bool 开启落地过渡
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启落地过渡);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_开启落地过渡) = value;
		}
	}

	public unsafe bool 正在漂浮
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_正在漂浮);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_正在漂浮) = value;
		}
	}

	public unsafe float 目标Pitch
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标Pitch);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标Pitch) = value;
		}
	}

	public unsafe float 目标Yaw
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标Yaw);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标Yaw) = value;
		}
	}

	public SMonsterLevitationConfig 默认浮空配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _默认浮空配置 ?? (_默认浮空配置 = new SMonsterLevitationConfig(((UnrealObject)this).NativePtr + __PropertyOffset_默认浮空配置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMonsterLevitationConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_默认浮空配置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SMonsterLevitationConfig 当前浮空配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _当前浮空配置 ?? (_当前浮空配置 = new SMonsterLevitationConfig(((UnrealObject)this).NativePtr + __PropertyOffset_当前浮空配置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMonsterLevitationConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_当前浮空配置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool 是否持有临时浮空配置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否持有临时浮空配置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否持有临时浮空配置) = value;
		}
	}

	public SMonsterLevitationConfig 临时浮空配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _临时浮空配置 ?? (_临时浮空配置 = new SMonsterLevitationConfig(((UnrealObject)this).NativePtr + __PropertyOffset_临时浮空配置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMonsterLevitationConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_临时浮空配置, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe int 临时浮空配置Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_临时浮空配置Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_临时浮空配置Id) = value;
		}
	}

	public unsafe float 基础Yaw修正速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础Yaw修正速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础Yaw修正速度) = value;
		}
	}

	public unsafe float 基础Pitch修正速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础Pitch修正速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_基础Pitch修正速度) = value;
		}
	}

	public unsafe float Pose旋转Alpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pose旋转Alpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pose旋转Alpha) = value;
		}
	}

	public unsafe float BS旋转Alpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BS旋转Alpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BS旋转Alpha) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Monster/Common/ABP_MonsterLevitationCommon.ABP_MonsterLevitationCommon_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_MonsterLevitationCommon_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_MonsterLevitationCommon_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveOverrideLevitationConfig(int SourceId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__RemoveOverrideLevitationConfig_FunctionParams* ptr = (__RemoveOverrideLevitationConfig_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveOverrideLevitationConfig_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SourceId = SourceId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveOverrideLevitationConfig_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetOverrideLevitationConfig(SMonsterLevitationConfig? OverrideConfig, int SourceId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__SetOverrideLevitationConfig_FunctionParams* ptr = (__SetOverrideLevitationConfig_FunctionParams*)(((long)stackalloc byte[83] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetOverrideLevitationConfig_NativeFunctionPtr), (void*)ptr, 1);
		if ((UnrealScriptStructProxy)(object)OverrideConfig != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SMonsterLevitationConfig.StaticStruct(), (nint)(&ptr->OverrideConfig), ((UnrealObject)OverrideConfig).NativePtr, 1, false);
		}
		ptr->SourceId = SourceId;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetOverrideLevitationConfig_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新当前运行时配置()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新当前运行时配置_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新目标转向(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__更新目标转向_FunctionParams* ptr = (__更新目标转向_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__更新目标转向_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新目标转向_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void 初始化绑定_Tag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __初始化绑定_Tag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	protected ABP_MonsterLevitationCommon_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
