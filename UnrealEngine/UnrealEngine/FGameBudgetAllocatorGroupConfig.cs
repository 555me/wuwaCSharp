using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.GameBudgetAllocatorGroupConfig")]
[UnrealStructLayout(208, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 208)]
public class FGameBudgetAllocatorGroupConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameBudget.GameBudgetAllocatorGroupConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GroupName;

	internal static int __PropertyOffset_SignificanceGroup;

	internal static int __PropertyOffset_TickPriority;

	internal static int __PropertyOffset_DisableActorTickStrategy;

	internal static int __PropertyOffset_DisableActorTickDistance;

	public unsafe FName GroupName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_GroupName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_GroupName) = value;
		}
	}

	public unsafe ESignificanceGroup SignificanceGroup
	{
		get
		{
			return *(ESignificanceGroup*)(NativePtr + __PropertyOffset_SignificanceGroup);
		}
		set
		{
			*(ESignificanceGroup*)(NativePtr + __PropertyOffset_SignificanceGroup) = value;
		}
	}

	public unsafe uint TickPriority
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_TickPriority);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_TickPriority) = value;
		}
	}

	public unsafe EDisableActorTickStrategy DisableActorTickStrategy
	{
		get
		{
			return *(EDisableActorTickStrategy*)(NativePtr + __PropertyOffset_DisableActorTickStrategy);
		}
		set
		{
			*(EDisableActorTickStrategy*)(NativePtr + __PropertyOffset_DisableActorTickStrategy) = value;
		}
	}

	public unsafe uint DisableActorTickDistance
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_DisableActorTickDistance);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_DisableActorTickDistance) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameBudget.GameBudgetAllocatorGroupConfig", ref _ScriptStructPtr);
	}

	public FGameBudgetAllocatorGroupConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameBudgetAllocatorGroupConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameBudgetAllocatorGroupConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameBudgetAllocatorGroupConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameBudgetAllocatorGroupConfig(Pointer, MemoryOwner);
	}
}
