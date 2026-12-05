using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Core/Fight/SReBulletDataChildren.SReBulletDataChildren")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SReBulletDataChildren : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/SReBulletDataChildren.SReBulletDataChildren";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_召唤子弹ID;

	internal static int __PropertyOffset_召唤子弹延迟;

	internal static int __PropertyOffset_召唤子弹数量;

	internal static int __PropertyOffset_召唤子弹间隔;

	internal static int __PropertyOffset_召唤触发;

	internal static int __PropertyOffset_失败是否停止;

	public unsafe long 召唤子弹ID
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹ID);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹ID) = value;
		}
	}

	public unsafe float 召唤子弹延迟
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹延迟);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹延迟) = value;
		}
	}

	public unsafe int 召唤子弹数量
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹数量);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹数量) = value;
		}
	}

	public unsafe float 召唤子弹间隔
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹间隔);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤子弹间隔) = value;
		}
	}

	public unsafe TEnumAsByte<EBulletChildrenType> 召唤触发
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBulletChildrenType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤触发));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤触发), value);
		}
	}

	public unsafe bool 失败是否停止
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_失败是否停止);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_失败是否停止) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Core/Fight/SReBulletDataChildren.SReBulletDataChildren", ref _ScriptStructPtr));
	}

	public SReBulletDataChildren()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SReBulletDataChildren(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SReBulletDataChildren(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataChildren(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SReBulletDataChildren(Pointer, MemoryOwner);
	}
}
