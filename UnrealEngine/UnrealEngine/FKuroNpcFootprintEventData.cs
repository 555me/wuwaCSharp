using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroNpcFootprintEventData")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FKuroNpcFootprintEventData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.KuroNpcFootprintEventData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BonePartIndex;

	internal static int __PropertyOffset_BoneLocation;

	internal static int __PropertyOffset_GroundHeight;

	public unsafe int BonePartIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BonePartIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BonePartIndex) = value;
		}
	}

	public unsafe FVectorDouble BoneLocation
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_BoneLocation);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_BoneLocation) = value;
		}
	}

	public unsafe float GroundHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundHeight) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.KuroNpcFootprintEventData", ref _ScriptStructPtr);
	}

	public FKuroNpcFootprintEventData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNpcFootprintEventData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNpcFootprintEventData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNpcFootprintEventData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNpcFootprintEventData(Pointer, MemoryOwner);
	}
}
