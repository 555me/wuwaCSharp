#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimNotifyEvent")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 224)]
public class FAnimNotifyEvent : FAnimLinkableElement, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimNotifyEvent";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DisplayTime_DEPRECATED;

	internal static int __PropertyOffset_TriggerTimeOffset;

	internal static int __PropertyOffset_EndTriggerTimeOffset;

	internal static int __PropertyOffset_TriggerWeightThreshold;

	internal static int __PropertyOffset_NotifyName;

	internal static int __PropertyOffset_Notify;

	internal static int __PropertyOffset_NotifyStateClass;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_EndLink;

	private FAnimLinkableElement? _EndLink;

	internal static int __PropertyOffset_bConvertedFromBranchingPoint;

	internal static int __PropertyOffset_bEnabled;

	internal static int __PropertyOffset_NotifyTriggerChance;

	internal static int __PropertyOffset_NotifyFilterLOD;

	internal static int __PropertyOffset_bTriggerOnDedicatedServer;

	internal static int __PropertyOffset_bTriggerOnFollower;

	internal static int __PropertyOffset_bForceTriggerOnState;

	internal static int __PropertyOffset_TrackIndex;

	public unsafe float DisplayTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DisplayTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DisplayTime_DEPRECATED) = value;
		}
	}

	public unsafe float TriggerTimeOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TriggerTimeOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TriggerTimeOffset) = value;
		}
	}

	public unsafe float EndTriggerTimeOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EndTriggerTimeOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EndTriggerTimeOffset) = value;
		}
	}

	public unsafe float TriggerWeightThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TriggerWeightThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TriggerWeightThreshold) = value;
		}
	}

	public unsafe FName NotifyName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_NotifyName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_NotifyName) = value;
		}
	}

	public unsafe UAnimNotify? Notify
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimNotify>((void**)(NativePtr + __PropertyOffset_Notify));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Notify), value);
		}
	}

	public unsafe UAnimNotifyState? NotifyStateClass
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimNotifyState>((void**)(NativePtr + __PropertyOffset_NotifyStateClass));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NotifyStateClass), value);
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public FAnimLinkableElement EndLink
	{
		get
		{
			FastCheckIsValid();
			return _EndLink ?? (_EndLink = new FAnimLinkableElement(NativePtr + __PropertyOffset_EndLink, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FAnimLinkableElement.StaticStruct(), NativePtr + __PropertyOffset_EndLink, value.NativePtr);
		}
	}

	public unsafe bool bConvertedFromBranchingPoint
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bConvertedFromBranchingPoint);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bConvertedFromBranchingPoint) = value;
		}
	}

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

	public unsafe float NotifyTriggerChance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NotifyTriggerChance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NotifyTriggerChance) = value;
		}
	}

	public unsafe int NotifyFilterLOD
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NotifyFilterLOD);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NotifyFilterLOD) = value;
		}
	}

	public unsafe bool bTriggerOnDedicatedServer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTriggerOnDedicatedServer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTriggerOnDedicatedServer) = value;
		}
	}

	public unsafe bool bTriggerOnFollower
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTriggerOnFollower);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTriggerOnFollower) = value;
		}
	}

	public unsafe bool bForceTriggerOnState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceTriggerOnState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceTriggerOnState) = value;
		}
	}

	public unsafe int TrackIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TrackIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TrackIndex) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.AnimNotifyEvent", ref _ScriptStructPtr);
	}

	public FAnimNotifyEvent()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnimNotifyEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnimNotifyEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnimNotifyEvent(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnimNotifyEvent(Pointer, MemoryOwner);
	}
}
