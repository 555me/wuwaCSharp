using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;

[UnrealObjectPath("/Game/Aki/Data/NPC/SimpleNpcFlow/SimplpNpcStateData.SimplpNpcStateData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SimplpNpcStateData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/NPC/SimpleNpcFlow/SimplpNpcStateData.SimplpNpcStateData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MeetAllConditions;

	internal static int __PropertyOffset_WorldStateMap;

	private TMap<TEnumAsByte<ESimpleNpcWorldState>, int>? _WorldStateMap;

	public unsafe bool MeetAllConditions
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MeetAllConditions);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MeetAllConditions) = value;
		}
	}

	public TMap<TEnumAsByte<ESimpleNpcWorldState>, int> WorldStateMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WorldStateMap ?? (_WorldStateMap = new TMap<TEnumAsByte<ESimpleNpcWorldState>, int>(((UnrealObject)this).NativePtr + __PropertyOffset_WorldStateMap, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<ESimpleNpcWorldState>, int>(WorldStateMap, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/NPC/SimpleNpcFlow/SimplpNpcStateData.SimplpNpcStateData", ref _ScriptStructPtr));
	}

	public SimplpNpcStateData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SimplpNpcStateData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SimplpNpcStateData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SimplpNpcStateData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SimplpNpcStateData(Pointer, MemoryOwner);
	}
}
