using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.GameBudgetBlueprintGroupConfig")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FGameBudgetBlueprintGroupConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameBudget.GameBudgetBlueprintGroupConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Group;

	internal static int __PropertyOffset_GameBudgetGroupName;

	internal static int __PropertyOffset_DisableCollisionRange;

	internal static int __PropertyOffset_DisablePhysicsSimulationRange;

	public unsafe EGameBudgetBlueprintGroup Group
	{
		get
		{
			return *(EGameBudgetBlueprintGroup*)(NativePtr + __PropertyOffset_Group);
		}
		set
		{
			*(EGameBudgetBlueprintGroup*)(NativePtr + __PropertyOffset_Group) = value;
		}
	}

	public unsafe FName GameBudgetGroupName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_GameBudgetGroupName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_GameBudgetGroupName) = value;
		}
	}

	public unsafe float DisableCollisionRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DisableCollisionRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DisableCollisionRange) = value;
		}
	}

	public unsafe float DisablePhysicsSimulationRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DisablePhysicsSimulationRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DisablePhysicsSimulationRange) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameBudget.GameBudgetBlueprintGroupConfig", ref _ScriptStructPtr);
	}

	public FGameBudgetBlueprintGroupConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameBudgetBlueprintGroupConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameBudgetBlueprintGroupConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameBudgetBlueprintGroupConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameBudgetBlueprintGroupConfig(Pointer, MemoryOwner);
	}
}
