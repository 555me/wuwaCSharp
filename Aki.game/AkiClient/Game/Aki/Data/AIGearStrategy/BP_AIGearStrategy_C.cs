using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.AIGearStrategy;

[UnrealObjectPath("/Game/Aki/Data/AIGearStrategy/BP_AiGearStrategy.BP_AIGearStrategy_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_AIGearStrategy_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/AIGearStrategy/BP_AiGearStrategy.BP_AIGearStrategy_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LostWeight;

	internal static int __PropertyOffset_RoundDecay;

	internal static int __PropertyOffset_IterationCount;

	internal static int __PropertyOffset_PlayerIterationCount;

	internal static int __PropertyOffset_IterationDecay;

	public unsafe float LostWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LostWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LostWeight) = value;
		}
	}

	public unsafe float RoundDecay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoundDecay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RoundDecay) = value;
		}
	}

	public unsafe int IterationCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IterationCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IterationCount) = value;
		}
	}

	public unsafe int PlayerIterationCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerIterationCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerIterationCount) = value;
		}
	}

	public unsafe float IterationDecay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IterationDecay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_IterationDecay) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/AIGearStrategy/BP_AiGearStrategy.BP_AIGearStrategy_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_AIGearStrategy_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_AIGearStrategy_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_AIGearStrategy_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
