using System;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BP_PartHitEffect.BP_PartHitEffect_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PartHitEffect_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BP_PartHitEffect.BP_PartHitEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PartCollision;

	private TArray<SPartHitEffect>? _PartCollision;

	internal static int __PropertyOffset_AimParts;

	private TArray<SAimPart>? _AimParts;

	internal static int __PropertyOffset_LockOnParts;

	private TArray<SLockOnPart>? _LockOnParts;

	internal static int __PropertyOffset_StartHideDistance;

	internal static int __PropertyOffset_CompleteHideDistance;

	internal static int __PropertyOffset_StartDitherValue;

	internal static int __PropertyOffset_LockOnConfig;

	private SLockOnConfig? _LockOnConfig;

	internal static int __PropertyOffset_CameraLockOnConfig;

	private SCameraLockOnConfig? _CameraLockOnConfig;

	internal static int __PropertyOffset_OcclusionDitherConfig;

	private SOcclusionDitherConfig? _OcclusionDitherConfig;

	public TArray<SPartHitEffect> PartCollision
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PartCollision ?? (_PartCollision = new TArray<SPartHitEffect>(((UnrealObject)this).NativePtr + __PropertyOffset_PartCollision, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SPartHitEffect>(PartCollision, value);
		}
	}

	public TArray<SAimPart> AimParts
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AimParts ?? (_AimParts = new TArray<SAimPart>(((UnrealObject)this).NativePtr + __PropertyOffset_AimParts, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SAimPart>(AimParts, value);
		}
	}

	public TArray<SLockOnPart> LockOnParts
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LockOnParts ?? (_LockOnParts = new TArray<SLockOnPart>(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnParts, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SLockOnPart>(LockOnParts, value);
		}
	}

	public unsafe float StartHideDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartHideDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartHideDistance) = value;
		}
	}

	public unsafe float CompleteHideDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompleteHideDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompleteHideDistance) = value;
		}
	}

	public unsafe float StartDitherValue
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartDitherValue);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartDitherValue) = value;
		}
	}

	public SLockOnConfig LockOnConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LockOnConfig ?? (_LockOnConfig = new SLockOnConfig(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SLockOnConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_LockOnConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraLockOnConfig CameraLockOnConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraLockOnConfig ?? (_CameraLockOnConfig = new SCameraLockOnConfig(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLockOnConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraLockOnConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraLockOnConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SOcclusionDitherConfig OcclusionDitherConfig
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OcclusionDitherConfig ?? (_OcclusionDitherConfig = new SOcclusionDitherConfig(((UnrealObject)this).NativePtr + __PropertyOffset_OcclusionDitherConfig, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SOcclusionDitherConfig.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OcclusionDitherConfig, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/BP_PartHitEffect.BP_PartHitEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PartHitEffect_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PartHitEffect_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_PartHitEffect_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
