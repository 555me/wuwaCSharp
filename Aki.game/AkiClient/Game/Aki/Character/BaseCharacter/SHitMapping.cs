using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SHitMapping.SHitMapping")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SHitMapping : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SHitMapping.SHitMapping";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ID;

	internal static int __PropertyOffset_映射表;

	private TArray<TEnumAsByte<EHitAnim>>? _映射表;

	internal static int __PropertyOffset_备注;

	public unsafe int ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ID) = value;
		}
	}

	public TArray<TEnumAsByte<EHitAnim>> 映射表
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _映射表 ?? (_映射表 = new TArray<TEnumAsByte<EHitAnim>>(((UnrealObject)this).NativePtr + __PropertyOffset_映射表, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EHitAnim>>(映射表, value);
		}
	}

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

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SHitMapping.SHitMapping", ref _ScriptStructPtr));
	}

	public SHitMapping()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SHitMapping(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SHitMapping(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SHitMapping(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SHitMapping(Pointer, MemoryOwner);
	}
}
