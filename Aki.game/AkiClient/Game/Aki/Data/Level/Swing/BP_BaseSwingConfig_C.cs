using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Level.Swing;

[UnrealObjectPath("/Game/Aki/Data/Level/Swing/BP_BaseSwingConfig.BP_BaseSwingConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_BaseSwingConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Level/Swing/BP_BaseSwingConfig.BP_BaseSwingConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AttachLocation;

	internal static int __PropertyOffset_SitOnModelBufferTime;

	internal static int __PropertyOffset_StandUpModelBufferTime;

	internal static int __PropertyOffset_AttachSocket;

	internal static int __PropertyOffset_AttachRotator;

	internal static int __PropertyOffset_ReferenceActor;

	internal static int __PropertyOffset_StandUpMoveAwayDist;

	internal static int __PropertyOffset_ExitImmediately;

	public unsafe FVector AttachLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachLocation), value);
		}
	}

	public unsafe int SitOnModelBufferTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SitOnModelBufferTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SitOnModelBufferTime) = value;
		}
	}

	public unsafe int StandUpModelBufferTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandUpModelBufferTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandUpModelBufferTime) = value;
		}
	}

	public unsafe string AttachSocket
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocket));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachSocket), value);
		}
	}

	public unsafe FVector AttachRotator
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachRotator));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachRotator), value);
		}
	}

	public unsafe string ReferenceActor
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReferenceActor));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ReferenceActor), value);
		}
	}

	public unsafe int StandUpMoveAwayDist
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandUpMoveAwayDist);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandUpMoveAwayDist) = value;
		}
	}

	public unsafe bool ExitImmediately
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitImmediately);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExitImmediately) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Level/Swing/BP_BaseSwingConfig.BP_BaseSwingConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_BaseSwingConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_BaseSwingConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_BaseSwingConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
