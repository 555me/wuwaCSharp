using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.DiceGameBoardDieInfo")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FDiceGameBoardDieInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMagicDice.DiceGameBoardDieInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IncId;

	internal static int __PropertyOffset_GlobalIndex;

	internal static int __PropertyOffset_LocalIndex;

	internal static int __PropertyOffset_SideDisplayIndex;

	internal static int __PropertyOffset_bPlayer1;

	internal static int __PropertyOffset_Value;

	public unsafe long IncId
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_IncId);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_IncId) = value;
		}
	}

	public unsafe int GlobalIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GlobalIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GlobalIndex) = value;
		}
	}

	public unsafe int LocalIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LocalIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LocalIndex) = value;
		}
	}

	public unsafe int SideDisplayIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SideDisplayIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SideDisplayIndex) = value;
		}
	}

	public unsafe bool bPlayer1
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayer1);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayer1) = value;
		}
	}

	public unsafe int Value
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Value);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Value) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMagicDice.DiceGameBoardDieInfo", ref _ScriptStructPtr);
	}

	public FDiceGameBoardDieInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FDiceGameBoardDieInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDiceGameBoardDieInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FDiceGameBoardDieInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FDiceGameBoardDieInfo(Pointer, MemoryOwner);
	}
}
