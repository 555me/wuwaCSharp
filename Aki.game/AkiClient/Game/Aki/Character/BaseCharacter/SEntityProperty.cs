using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SEntityProperty.SEntityProperty")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SEntityProperty : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SEntityProperty.SEntityProperty";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_备注;

	internal static int __PropertyOffset_碰撞优先级;

	internal static int __PropertyOffset_穿透优先级;

	internal static int __PropertyOffset_受击映射索引ID;

	internal static int __PropertyOffset_重量;

	internal static int __PropertyOffset_CaughtLevel;

	internal static int __PropertyOffset_子弹受击顿帧时长比例;

	public unsafe string 备注
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_备注));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_备注), value);
		}
	}

	public unsafe int 碰撞优先级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞优先级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_碰撞优先级) = value;
		}
	}

	public unsafe int 穿透优先级
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_穿透优先级);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_穿透优先级) = value;
		}
	}

	public unsafe int 受击映射索引ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击映射索引ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_受击映射索引ID) = value;
		}
	}

	public unsafe int 重量
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_重量);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_重量) = value;
		}
	}

	public unsafe int CaughtLevel
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtLevel);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtLevel) = value;
		}
	}

	public unsafe int 子弹受击顿帧时长比例
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹受击顿帧时长比例);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹受击顿帧时长比例) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SEntityProperty.SEntityProperty", ref _ScriptStructPtr));
	}

	public SEntityProperty()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SEntityProperty(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SEntityProperty(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SEntityProperty(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SEntityProperty(Pointer, MemoryOwner);
	}
}
