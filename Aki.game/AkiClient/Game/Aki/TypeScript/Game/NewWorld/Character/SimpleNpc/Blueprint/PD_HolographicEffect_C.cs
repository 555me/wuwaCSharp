using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.TypeScript.Game.NewWorld.Character.SimpleNpc.Blueprint;

[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Character/SimpleNpc/Blueprint/PD_HolographicEffect.PD_HolographicEffect_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PD_HolographicEffect_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Character/SimpleNpc/Blueprint/PD_HolographicEffect.PD_HolographicEffect_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Start;

	internal static int __PropertyOffset_Loop;

	internal static int __PropertyOffset_End;

	internal static int __PropertyOffset_CanSkipLoopUpdate;

	internal static int __PropertyOffset_ExtraUpdateOnStart;

	public unsafe float Start
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Start);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Start) = value;
		}
	}

	public unsafe float Loop
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Loop);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Loop) = value;
		}
	}

	public unsafe float End
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_End);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_End) = value;
		}
	}

	public unsafe bool CanSkipLoopUpdate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanSkipLoopUpdate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanSkipLoopUpdate) = value;
		}
	}

	public unsafe bool ExtraUpdateOnStart
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraUpdateOnStart);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraUpdateOnStart) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Character/SimpleNpc/Blueprint/PD_HolographicEffect.PD_HolographicEffect_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PD_HolographicEffect_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PD_HolographicEffect_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PD_HolographicEffect_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
