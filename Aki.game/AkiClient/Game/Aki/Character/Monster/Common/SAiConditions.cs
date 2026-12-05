using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Condition.Enum;
using AkiClient.Game.Aki.Protocol;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Monster.Common;

[UnrealObjectPath("/Game/Aki/Character/Monster/Common/SAiConditions.SAiConditions")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAiConditions : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Monster/Common/SAiConditions.SAiConditions";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tags;

	private TMap<FGameplayTag, FFloatRange>? _Tags;

	internal static int __PropertyOffset_Attributes;

	private TMap<TEnumAsByte<EAttributeType>, FFloatRange>? _Attributes;

	internal static int __PropertyOffset_AttributeRates;

	private TArray<SAiAttributeRate>? _AttributeRates;

	internal static int __PropertyOffset_Logic;

	public TMap<FGameplayTag, FFloatRange> Tags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Tags ?? (_Tags = new TMap<FGameplayTag, FFloatRange>(((UnrealObject)this).NativePtr + __PropertyOffset_Tags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<FGameplayTag, FFloatRange>(Tags, value);
		}
	}

	public TMap<TEnumAsByte<EAttributeType>, FFloatRange> Attributes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Attributes ?? (_Attributes = new TMap<TEnumAsByte<EAttributeType>, FFloatRange>(((UnrealObject)this).NativePtr + __PropertyOffset_Attributes, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<EAttributeType>, FFloatRange>(Attributes, value);
		}
	}

	public TArray<SAiAttributeRate> AttributeRates
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AttributeRates ?? (_AttributeRates = new TArray<SAiAttributeRate>(((UnrealObject)this).NativePtr + __PropertyOffset_AttributeRates, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAiAttributeRate>(AttributeRates, value);
		}
	}

	public unsafe TEnumAsByte<SConditionGroupType> Logic
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<SConditionGroupType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Logic));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Logic), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Monster/Common/SAiConditions.SAiConditions", ref _ScriptStructPtr));
	}

	public SAiConditions()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAiConditions(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAiConditions(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAiConditions(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAiConditions(Pointer, MemoryOwner);
	}
}
