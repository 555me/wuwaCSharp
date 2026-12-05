using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Common.Struct;

[UnrealObjectPath("/Game/Aki/Data/Common/Struct/SVectorArray.SVectorArray")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SVectorArray : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Common/Struct/SVectorArray.SVectorArray";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Vectors;

	private TArray<FVectorDouble>? _Vectors;

	public TArray<FVectorDouble> Vectors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Vectors ?? (_Vectors = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_Vectors, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(Vectors, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Common/Struct/SVectorArray.SVectorArray", ref _ScriptStructPtr));
	}

	public SVectorArray()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SVectorArray(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SVectorArray(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SVectorArray(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SVectorArray(Pointer, MemoryOwner);
	}
}
