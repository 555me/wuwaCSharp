using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGamePartition.GamePartitionObject")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FGamePartitionObject : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGamePartition.GamePartitionObject";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Actor;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Bounds;

	internal static int __PropertyOffset_ObjectID;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_SubType;

	public unsafe TWeakObjectPtr<AActor> Actor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_Actor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_Actor) = value;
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

	public unsafe FBox Bounds
	{
		get
		{
			return *(FBox*)(NativePtr + __PropertyOffset_Bounds);
		}
		set
		{
			*(FBox*)(NativePtr + __PropertyOffset_Bounds) = value;
		}
	}

	public unsafe int ObjectID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ObjectID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ObjectID) = value;
		}
	}

	public unsafe int Type
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Type);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Type) = value;
		}
	}

	public unsafe int SubType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGamePartition.GamePartitionObject", ref _ScriptStructPtr);
	}

	public FGamePartitionObject()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGamePartitionObject(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGamePartitionObject(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGamePartitionObject(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGamePartitionObject(Pointer, MemoryOwner);
	}
}
