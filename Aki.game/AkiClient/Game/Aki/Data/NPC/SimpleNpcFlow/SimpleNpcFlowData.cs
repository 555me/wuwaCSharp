using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/NPC/SimpleNpcFlow/SimpleNpcFlowData.SimpleNpcFlowData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SimpleNpcFlowData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/NPC/SimpleNpcFlow/SimpleNpcFlowData.SimpleNpcFlowData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Pawn;

	internal static int __PropertyOffset_CheckType;

	internal static int __PropertyOffset_CheckValue;

	internal static int __PropertyOffset_FlowListName;

	internal static int __PropertyOffset_FlowSubTitle;

	internal static int __PropertyOffset_LoopTime;

	internal static int __PropertyOffset_WorldState;

	private SimplpNpcStateData? _WorldState;

	public unsafe TEnumAsByte<ESimpleNpcFlowIndex> Pawn
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESimpleNpcFlowIndex>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pawn));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Pawn), value);
		}
	}

	public unsafe TEnumAsByte<ESimpleNpcFlowCheckType> CheckType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESimpleNpcFlowCheckType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckType), value);
		}
	}

	public unsafe int CheckValue
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckValue);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckValue) = value;
		}
	}

	public unsafe string FlowListName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowListName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowListName), value);
		}
	}

	public unsafe string FlowSubTitle
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowSubTitle));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlowSubTitle), value);
		}
	}

	public unsafe float LoopTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopTime) = value;
		}
	}

	public SimplpNpcStateData WorldState
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _WorldState ?? (_WorldState = new SimplpNpcStateData(((UnrealObject)this).NativePtr + __PropertyOffset_WorldState, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SimplpNpcStateData.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_WorldState, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/NPC/SimpleNpcFlow/SimpleNpcFlowData.SimpleNpcFlowData", ref _ScriptStructPtr));
	}

	public SimpleNpcFlowData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SimpleNpcFlowData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SimpleNpcFlowData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SimpleNpcFlowData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SimpleNpcFlowData(Pointer, MemoryOwner);
	}
}
