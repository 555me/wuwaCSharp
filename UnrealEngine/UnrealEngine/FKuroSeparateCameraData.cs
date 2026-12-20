using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroSeparateCameraData")]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 20)]
public class FKuroSeparateCameraData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.KuroSeparateCameraData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bEnabled;

	internal static int __PropertyOffset_bEnableScissorOffset;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Size;

	public unsafe bool bEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnabled) = value;
		}
	}

	public unsafe bool bEnableScissorOffset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableScissorOffset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableScissorOffset) = value;
		}
	}

	public unsafe FVector2D Location
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FVector2D Size
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.KuroSeparateCameraData", ref _ScriptStructPtr);
	}

	public FKuroSeparateCameraData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroSeparateCameraData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroSeparateCameraData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroSeparateCameraData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroSeparateCameraData(Pointer, MemoryOwner);
	}
}
