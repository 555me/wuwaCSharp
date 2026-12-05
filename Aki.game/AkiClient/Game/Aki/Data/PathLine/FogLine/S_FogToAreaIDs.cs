using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.PathLine.FogLine;

[UnrealObjectPath("/Game/Aki/Data/PathLine/FogLine/S_FogToAreaIDs.S_FogToAreaIDs")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class S_FogToAreaIDs : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/PathLine/FogLine/S_FogToAreaIDs.S_FogToAreaIDs";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AreaFogIDs;

	private TArray<int>? _AreaFogIDs;

	internal static int __PropertyOffset_IsFogP1;

	internal static int __PropertyOffset_IsFogP2;

	public TArray<int> AreaFogIDs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AreaFogIDs ?? (_AreaFogIDs = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_AreaFogIDs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(AreaFogIDs, value);
		}
	}

	public unsafe bool IsFogP1
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFogP1);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFogP1) = value;
		}
	}

	public unsafe bool IsFogP2
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFogP2);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFogP2) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/PathLine/FogLine/S_FogToAreaIDs.S_FogToAreaIDs", ref _ScriptStructPtr));
	}

	public S_FogToAreaIDs()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public S_FogToAreaIDs(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public S_FogToAreaIDs(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new S_FogToAreaIDs(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new S_FogToAreaIDs(Pointer, MemoryOwner);
	}
}
