using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.AssestStruct;

[UnrealObjectPath("/Game/Aki/Data/Fight/AssestStruct/BP_KiteConfig.BP_KiteConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KiteConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/AssestStruct/BP_KiteConfig.BP_KiteConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_收缩速度;

	internal static int __PropertyOffset_最短收缩距离;

	internal static int __PropertyOffset_重力强度;

	internal static int __PropertyOffset_速度衰减系数_每秒保留比例_;

	public unsafe float 收缩速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_收缩速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_收缩速度) = value;
		}
	}

	public unsafe float 最短收缩距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最短收缩距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最短收缩距离) = value;
		}
	}

	public unsafe float 重力强度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重力强度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重力强度) = value;
		}
	}

	public unsafe float 速度衰减系数_每秒保留比例_
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度衰减系数_每秒保留比例_);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_速度衰减系数_每秒保留比例_) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Fight/AssestStruct/BP_KiteConfig.BP_KiteConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KiteConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KiteConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_KiteConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
