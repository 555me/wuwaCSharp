using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.SplineClimb;

[UnrealObjectPath("/Game/Aki/Data/Level/SplineClimb/BP_SplineClimbConfig.BP_SplineClimbConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SplineClimbConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/SplineClimb/BP_SplineClimbConfig.BP_SplineClimbConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_期间Tag;

	private FGameplayTagContainer? _期间Tag;

	internal static int __PropertyOffset_打断技能;

	private TArray<int>? _打断技能;

	internal static int __PropertyOffset_DebugDraw;

	internal static int __PropertyOffset_采样长度;

	internal static int __PropertyOffset_采样间隔;

	internal static int __PropertyOffset_检测距离;

	internal static int __PropertyOffset_检测起始偏移;

	internal static int __PropertyOffset_离墙额外距离;

	public FGameplayTagContainer 期间Tag
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _期间Tag;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_期间Tag, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_期间Tag = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_期间Tag, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TArray<int> 打断技能
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _打断技能 ?? (_打断技能 = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_打断技能, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(打断技能, value);
		}
	}

	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	public unsafe float 采样长度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_采样长度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_采样长度) = value;
		}
	}

	public unsafe float 采样间隔
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_采样间隔);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_采样间隔) = value;
		}
	}

	public unsafe float 检测距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_检测距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_检测距离) = value;
		}
	}

	public unsafe float 检测起始偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_检测起始偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_检测起始偏移) = value;
		}
	}

	public unsafe float 离墙额外距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_离墙额外距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_离墙额外距离) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/SplineClimb/BP_SplineClimbConfig.BP_SplineClimbConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SplineClimbConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SplineClimbConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SplineClimbConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
