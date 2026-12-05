using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.SpineMouthAnimation.Struct;

[UnrealObjectPath("/Game/Aki/Data/SpineMouthAnimation/Struct/BP_SpineMouthAnimation.BP_SpineMouthAnimation_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SpineMouthAnimation_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/SpineMouthAnimation/Struct/BP_SpineMouthAnimation.BP_SpineMouthAnimation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DurationMs;

	internal static int __PropertyOffset_Keys;

	private TArray<SSpineMouthKey>? _Keys;

	public unsafe int DurationMs
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DurationMs);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DurationMs) = value;
		}
	}

	public TArray<SSpineMouthKey> Keys
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Keys ?? (_Keys = new TArray<SSpineMouthKey>(((UnrealObject)this).NativePtr + __PropertyOffset_Keys, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSpineMouthKey>(Keys, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/SpineMouthAnimation/Struct/BP_SpineMouthAnimation.BP_SpineMouthAnimation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SpineMouthAnimation_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SpineMouthAnimation_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SpineMouthAnimation_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
