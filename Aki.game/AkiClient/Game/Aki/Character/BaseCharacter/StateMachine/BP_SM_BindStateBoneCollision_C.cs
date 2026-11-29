using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateBoneCollision.BP_SM_BindStateBoneCollision_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_BindStateBoneCollision_C : UASMBindState, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateBoneCollision.BP_SM_BindStateBoneCollision_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_骨骼名;

	internal static int __PropertyOffset_阻挡角色;

	internal static int __PropertyOffset_阻挡子弹;

	internal static int __PropertyOffset_阻挡镜头;

	internal static int __PropertyOffset_退出节点时阻挡角色;

	internal static int __PropertyOffset_退出节点时阻挡子弹;

	internal static int __PropertyOffset_退出节点时阻挡镜头;

	internal static int __PropertyOffset_激活部位半透;

	internal static int __PropertyOffset_退出节点时激活部位半透;

	public unsafe string 骨骼名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名), value);
		}
	}

	public unsafe bool 阻挡角色
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡角色);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡角色) = value;
		}
	}

	public unsafe bool 阻挡子弹
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡子弹);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡子弹) = value;
		}
	}

	public unsafe bool 阻挡镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_阻挡镜头) = value;
		}
	}

	public unsafe bool 退出节点时阻挡角色
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时阻挡角色);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时阻挡角色) = value;
		}
	}

	public unsafe bool 退出节点时阻挡子弹
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时阻挡子弹);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时阻挡子弹) = value;
		}
	}

	public unsafe bool 退出节点时阻挡镜头
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时阻挡镜头);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时阻挡镜头) = value;
		}
	}

	public unsafe bool 激活部位半透
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_激活部位半透);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_激活部位半透) = value;
		}
	}

	public unsafe bool 退出节点时激活部位半透
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时激活部位半透);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_退出节点时激活部位半透) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateBoneCollision.BP_SM_BindStateBoneCollision_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_BindStateBoneCollision_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_BindStateBoneCollision_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SM_BindStateBoneCollision_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
