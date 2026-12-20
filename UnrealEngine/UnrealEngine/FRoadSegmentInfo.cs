using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.RoadSegmentInfo")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FRoadSegmentInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.RoadSegmentInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StartKey;

	internal static int __PropertyOffset_RoadInfo;

	public unsafe float StartKey
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartKey);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartKey) = value;
		}
	}

	public unsafe UKuroRoadway? RoadInfo
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroRoadway>((void**)(NativePtr + __PropertyOffset_RoadInfo));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RoadInfo), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.RoadSegmentInfo", ref _ScriptStructPtr);
	}

	public FRoadSegmentInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FRoadSegmentInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRoadSegmentInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FRoadSegmentInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FRoadSegmentInfo(Pointer, MemoryOwner);
	}
}
