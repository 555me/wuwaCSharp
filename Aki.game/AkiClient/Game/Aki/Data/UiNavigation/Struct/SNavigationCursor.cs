using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiNavigation.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiNavigation.Struct;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/UiNavigation/Struct/SNavigationCursor.SNavigationCursor")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SNavigationCursor : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/UiNavigation/Struct/SNavigationCursor.SNavigationCursor";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_OffsetType;

	internal static int __PropertyOffset_BoundOffset;

	internal static int __PropertyOffset_Switch;

	public unsafe TEnumAsByte<ECursorOffsetType> OffsetType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECursorOffsetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetType), value);
		}
	}

	public unsafe int BoundOffset
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundOffset);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundOffset) = value;
		}
	}

	public unsafe bool Switch
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Switch);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Switch) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/UiNavigation/Struct/SNavigationCursor.SNavigationCursor", ref _ScriptStructPtr));
	}

	public SNavigationCursor()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SNavigationCursor(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SNavigationCursor(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationCursor(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SNavigationCursor(Pointer, MemoryOwner);
	}
}
