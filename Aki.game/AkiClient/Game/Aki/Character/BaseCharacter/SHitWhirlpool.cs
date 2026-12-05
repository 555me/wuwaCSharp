using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SHitWhirlpool.SHitWhirlpool")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SHitWhirlpool : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SHitWhirlpool.SHitWhirlpool";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_滞空相对位置;

	internal static int __PropertyOffset_滞空时间;

	internal static int __PropertyOffset_到滞空点时间;

	internal static int __PropertyOffset_滞空高度限制;

	internal static int __PropertyOffset_到滞空点曲线;

	public unsafe FVector 滞空相对位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_滞空相对位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_滞空相对位置), value);
		}
	}

	public unsafe float 滞空时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滞空时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滞空时间) = value;
		}
	}

	public unsafe float 到滞空点时间
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_到滞空点时间);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_到滞空点时间) = value;
		}
	}

	public unsafe float 滞空高度限制
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滞空高度限制);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_滞空高度限制) = value;
		}
	}

	public unsafe TEnumAsByte<EVelocityCurveType> 到滞空点曲线
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EVelocityCurveType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_到滞空点曲线));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_到滞空点曲线), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SHitWhirlpool.SHitWhirlpool", ref _ScriptStructPtr));
	}

	public SHitWhirlpool()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SHitWhirlpool(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SHitWhirlpool(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SHitWhirlpool(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SHitWhirlpool(Pointer, MemoryOwner);
	}
}
