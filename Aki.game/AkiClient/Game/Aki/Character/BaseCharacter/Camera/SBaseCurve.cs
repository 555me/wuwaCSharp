using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SBaseCurve.SBaseCurve")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBaseCurve : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SBaseCurve.SBaseCurve";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CurveType;

	internal static int __PropertyOffset_N;

	internal static int __PropertyOffset_FloatCurve;

	public unsafe TEnumAsByte<EBaseCurveType> CurveType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EBaseCurveType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurveType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurveType), value);
		}
	}

	public unsafe float N
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_N);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_N) = value;
		}
	}

	public unsafe UCurveFloat? FloatCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatCurve), (IUnrealUObject)(object)value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SBaseCurve.SBaseCurve", ref _ScriptStructPtr));
	}

	public SBaseCurve()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBaseCurve(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBaseCurve(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBaseCurve(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBaseCurve(Pointer, MemoryOwner);
	}
}
