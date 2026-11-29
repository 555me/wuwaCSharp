using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.RailSlideFollower;

[UnrealObjectPath("/Game/Aki/Data/Level/RailSlideFollower/BP_RailSlideFollowerConfig.BP_RailSlideFollowerConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RailSlideFollowerConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/RailSlideFollower/BP_RailSlideFollowerConfig.BP_RailSlideFollowerConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FollowOnRight;

	internal static int __PropertyOffset_DelayStartFollow;

	internal static int __PropertyOffset_FrontDistance;

	internal static int __PropertyOffset_AutoChangeSide;

	internal static int __PropertyOffset_ToleranceDistance;

	internal static int __PropertyOffset_SideDistance;

	internal static int __PropertyOffset_DynamicDistance;

	internal static int __PropertyOffset_FollowerLerpSpeed;

	internal static int __PropertyOffset_FollowSpeedStepRate;

	public unsafe bool FollowOnRight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOnRight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOnRight) = value;
		}
	}

	public unsafe int DelayStartFollow
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DelayStartFollow);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DelayStartFollow) = value;
		}
	}

	public unsafe int FrontDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrontDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FrontDistance) = value;
		}
	}

	public unsafe bool AutoChangeSide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoChangeSide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoChangeSide) = value;
		}
	}

	public unsafe int ToleranceDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ToleranceDistance) = value;
		}
	}

	public unsafe FVector2D SideDistance
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SideDistance));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SideDistance), value);
		}
	}

	public unsafe int DynamicDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DynamicDistance) = value;
		}
	}

	public unsafe int FollowerLerpSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowerLerpSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowerLerpSpeed) = value;
		}
	}

	public unsafe float FollowSpeedStepRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSpeedStepRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowSpeedStepRate) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/RailSlideFollower/BP_RailSlideFollowerConfig.BP_RailSlideFollowerConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RailSlideFollowerConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RailSlideFollowerConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_RailSlideFollowerConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
