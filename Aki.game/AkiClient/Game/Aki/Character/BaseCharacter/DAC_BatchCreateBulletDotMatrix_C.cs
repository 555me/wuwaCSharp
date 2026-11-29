using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/DAC_BatchCreateBulletDotMatrix.DAC_BatchCreateBulletDotMatrix_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class DAC_BatchCreateBulletDotMatrix_C : DAC_BatchCreateBullet_C, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/DAC_BatchCreateBulletDotMatrix.DAC_BatchCreateBulletDotMatrix_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Shape;

	private SBatchBulletPositionPointMatrix? _Shape;

	public SBatchBulletPositionPointMatrix Shape
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Shape ?? (_Shape = new SBatchBulletPositionPointMatrix(((UnrealObject)this).NativePtr + __PropertyOffset_Shape, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBatchBulletPositionPointMatrix.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Shape, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/DAC_BatchCreateBulletDotMatrix.DAC_BatchCreateBulletDotMatrix_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public DAC_BatchCreateBulletDotMatrix_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public DAC_BatchCreateBulletDotMatrix_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected DAC_BatchCreateBulletDotMatrix_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
