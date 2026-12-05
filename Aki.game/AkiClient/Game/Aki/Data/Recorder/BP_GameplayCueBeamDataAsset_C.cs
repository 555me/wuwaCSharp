using System;
using AkiClient.Game.Aki.Data.Common.Struct;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Recorder;

[UnrealObjectPath("/Game/Aki/Data/Recorder/BP_GameplayCueBeamDataAsset.BP_GameplayCueBeamDataAsset_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_GameplayCueBeamDataAsset_C : UKuroBpDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Recorder/BP_GameplayCueBeamDataAsset.BP_GameplayCueBeamDataAsset_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TimeLine;

	private TArray<float>? _TimeLine;

	internal static int __PropertyOffset_PointPositions;

	private TArray<SVectorArray>? _PointPositions;

	public TArray<float> TimeLine
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TimeLine ?? (_TimeLine = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_TimeLine, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(TimeLine, value);
		}
	}

	public TArray<SVectorArray> PointPositions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PointPositions ?? (_PointPositions = new TArray<SVectorArray>(((UnrealObject)this).NativePtr + __PropertyOffset_PointPositions, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SVectorArray>(PointPositions, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Recorder/BP_GameplayCueBeamDataAsset.BP_GameplayCueBeamDataAsset_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_GameplayCueBeamDataAsset_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_GameplayCueBeamDataAsset_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_GameplayCueBeamDataAsset_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
