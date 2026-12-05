using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Define/CounterAttackCameraData.CounterAttackCameraData_C")]
public class CounterAttackCameraData : UKuroBpDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Define/CounterAttackCameraData.CounterAttackCameraData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CameraData;

	private SCounterAttackCamera? _CameraData;

	private static int __PropertyOffset_AttackerTimeScale;

	private STimeScale? _AttackerTimeScale;

	private static int __PropertyOffset_VictimTimeScale;

	private STimeScale? _VictimTimeScale;

	private static int __PropertyOffset_CameraShake;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SCounterAttackCamera CameraData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraData ?? (_CameraData = new SCounterAttackCamera(((UnrealObject)this).NativePtr + __PropertyOffset_CameraData, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCounterAttackCamera.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraData, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public STimeScale AttackerTimeScale
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AttackerTimeScale ?? (_AttackerTimeScale = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_AttackerTimeScale, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_AttackerTimeScale, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public STimeScale VictimTimeScale
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VictimTimeScale ?? (_VictimTimeScale = new STimeScale(((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeScale, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(STimeScale.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_VictimTimeScale, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe TSubclassOf<UCameraShakeBase> CameraShake
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UCameraShakeBase>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShake));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShake), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Define/CounterAttackCameraData.CounterAttackCameraData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public CounterAttackCameraData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public CounterAttackCameraData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected CounterAttackCameraData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
