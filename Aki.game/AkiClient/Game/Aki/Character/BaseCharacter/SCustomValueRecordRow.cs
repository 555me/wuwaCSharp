using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCustomValueRecordRow.SCustomValueRecordRow")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCustomValueRecordRow : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCustomValueRecordRow.SCustomValueRecordRow";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ReturnType;

	internal static int __PropertyOffset_NumSource;

	internal static int __PropertyOffset_VecSource;

	internal static int __PropertyOffset_RotSource;

	internal static int __PropertyOffset_NumberValue;

	private TArray<float>? _NumberValue;

	internal static int __PropertyOffset_VectorValue;

	private TArray<FVectorDouble>? _VectorValue;

	internal static int __PropertyOffset_RotatorValue;

	private TArray<FRotator>? _RotatorValue;

	internal static int __PropertyOffset_FormulaList;

	private TArray<SCustomValueFormula>? _FormulaList;

	internal static int __PropertyOffset_Notes;

	public unsafe TEnumAsByte<ECustomValueReturn> ReturnType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECustomValueReturn>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReturnType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReturnType), value);
		}
	}

	public unsafe TEnumAsByte<ECustomValueSourceNum> NumSource
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECustomValueSourceNum>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NumSource));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_NumSource), value);
		}
	}

	public unsafe TEnumAsByte<ECustomValueSourceVector> VecSource
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECustomValueSourceVector>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VecSource));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_VecSource), value);
		}
	}

	public unsafe TEnumAsByte<ECustomValueSourceRotator> RotSource
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECustomValueSourceRotator>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotSource));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotSource), value);
		}
	}

	public TArray<float> NumberValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NumberValue ?? (_NumberValue = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_NumberValue, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(NumberValue, value);
		}
	}

	public TArray<FVectorDouble> VectorValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VectorValue ?? (_VectorValue = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_VectorValue, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(VectorValue, value);
		}
	}

	public TArray<FRotator> RotatorValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RotatorValue ?? (_RotatorValue = new TArray<FRotator>(((UnrealObject)this).NativePtr + __PropertyOffset_RotatorValue, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FRotator>(RotatorValue, value);
		}
	}

	public TArray<SCustomValueFormula> FormulaList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FormulaList ?? (_FormulaList = new TArray<SCustomValueFormula>(((UnrealObject)this).NativePtr + __PropertyOffset_FormulaList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCustomValueFormula>(FormulaList, value);
		}
	}

	public unsafe string Notes
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Notes));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Notes), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCustomValueRecordRow.SCustomValueRecordRow", ref _ScriptStructPtr));
	}

	public SCustomValueRecordRow()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCustomValueRecordRow(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCustomValueRecordRow(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCustomValueRecordRow(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCustomValueRecordRow(Pointer, MemoryOwner);
	}
}
