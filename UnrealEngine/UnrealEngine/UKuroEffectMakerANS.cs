using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerANS")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroEffectMakerANS : UKuroAnimNotifyState, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerANS";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_Scale;

	internal static int __PropertyOffset_Attached;

	internal static int __PropertyOffset_AttachLocationOnly;

	internal static int __PropertyOffset_SocketName;

	internal static int __PropertyOffset_AttachLocationTime;

	internal static int __PropertyOffset_AttachRotationTime;

	internal static int __PropertyOffset_EndInnerAnimNotifyStatesOnStop;

	internal static int __PropertyOffset_EndInnerAnimNotifyStatesOnStopInUi;

	internal static int __PropertyOffset_HasBranchingPointEndTime;

	internal static int __PropertyOffset_DelayedEndStartFrame;

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public unsafe FVector Scale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Scale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Scale) = value;
		}
	}

	public unsafe bool Attached
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Attached);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Attached) = value;
		}
	}

	public unsafe bool AttachLocationOnly
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AttachLocationOnly);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AttachLocationOnly) = value;
		}
	}

	public unsafe FName SocketName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SocketName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SocketName) = value;
		}
	}

	public unsafe float AttachLocationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttachLocationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttachLocationTime) = value;
		}
	}

	public unsafe float AttachRotationTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttachRotationTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttachRotationTime) = value;
		}
	}

	public unsafe bool EndInnerAnimNotifyStatesOnStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EndInnerAnimNotifyStatesOnStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EndInnerAnimNotifyStatesOnStop) = value;
		}
	}

	public unsafe bool EndInnerAnimNotifyStatesOnStopInUi
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EndInnerAnimNotifyStatesOnStopInUi);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EndInnerAnimNotifyStatesOnStopInUi) = value;
		}
	}

	public unsafe bool HasBranchingPointEndTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HasBranchingPointEndTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HasBranchingPointEndTime) = value;
		}
	}

	public unsafe int DelayedEndStartFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DelayedEndStartFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DelayedEndStartFrame) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectMakerANS()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectMakerANS(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroEffectMakerANS()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectMakerANS");
	}

	protected UKuroEffectMakerANS(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
