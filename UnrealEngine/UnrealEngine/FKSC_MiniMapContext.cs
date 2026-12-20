using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_MiniMapContext")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FKSC_MiniMapContext : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_MiniMapContext";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EnemyType;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Distance;

	public unsafe int EnemyType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EnemyType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EnemyType) = value;
		}
	}

	public unsafe FVectorDouble Location
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe float Distance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_MiniMapContext", ref _ScriptStructPtr);
	}

	public FKSC_MiniMapContext()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_MiniMapContext(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_MiniMapContext(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_MiniMapContext(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_MiniMapContext(Pointer, MemoryOwner);
	}
}
