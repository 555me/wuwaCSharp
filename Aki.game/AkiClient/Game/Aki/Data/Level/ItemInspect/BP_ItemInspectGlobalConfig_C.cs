using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.ItemInspect;

[UnrealObjectPath("/Game/Aki/Data/Level/ItemInspect/BP_ItemInspectGlobalConfig.BP_ItemInspectGlobalConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ItemInspectGlobalConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/ItemInspect/BP_ItemInspectGlobalConfig.BP_ItemInspectGlobalConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_输入速度限制;

	internal static int __PropertyOffset_平滑插值旋转速度;

	internal static int __PropertyOffset_重置旋转速度;

	internal static int __PropertyOffset_压暗网格体;

	internal static int __PropertyOffset_压暗材质;

	internal static int __PropertyOffset_压暗不透明度;

	internal static int __PropertyOffset_压暗过渡时间;

	internal static int __PropertyOffset_压暗过渡间隔;

	internal static int __PropertyOffset_压暗屏幕深度;

	public unsafe float 输入速度限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_输入速度限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_输入速度限制) = value;
		}
	}

	public unsafe float 平滑插值旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平滑插值旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_平滑插值旋转速度) = value;
		}
	}

	public unsafe float 重置旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置旋转速度) = value;
		}
	}

	public TSoftObjectPtr<UStaticMesh> 压暗网格体
	{
		get
		{
			return new TSoftObjectPtr<UStaticMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_压暗网格体, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_压暗网格体, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> 压暗材质
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_压暗材质, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_压暗材质, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float 压暗不透明度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗不透明度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗不透明度) = value;
		}
	}

	public unsafe float 压暗过渡时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗过渡时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗过渡时间) = value;
		}
	}

	public unsafe float 压暗过渡间隔
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗过渡间隔);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗过渡间隔) = value;
		}
	}

	public unsafe float 压暗屏幕深度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗屏幕深度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_压暗屏幕深度) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/ItemInspect/BP_ItemInspectGlobalConfig.BP_ItemInspectGlobalConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ItemInspectGlobalConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ItemInspectGlobalConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_ItemInspectGlobalConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
