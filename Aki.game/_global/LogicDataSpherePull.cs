using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataSpherePull.LogicDataSpherePull_C")]
public class LogicDataSpherePull : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataSpherePull.LogicDataSpherePull_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveTime;

	private static int __PropertyOffset_SphereRadius;

	private static int __PropertyOffset_GroundHeightOffset;

	private static int __PropertyOffset_VelocityCurve;

	private SBaseCurve? _VelocityCurve;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MoveTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SphereRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SphereRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float GroundHeightOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundHeightOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundHeightOffset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SBaseCurve VelocityCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _VelocityCurve ?? (_VelocityCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_VelocityCurve, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_VelocityCurve, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataSpherePull.LogicDataSpherePull_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataSpherePull()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataSpherePull(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataSpherePull(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
