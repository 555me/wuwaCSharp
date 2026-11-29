using System;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsExploreCameraTriggerVolume.TsExploreCameraTriggerVolume_C")]
public class TsExploreCameraTriggerVolume : TsTriggerVolume, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsExploreCameraTriggerVolume.TsExploreCameraTriggerVolume_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Id;

	private static int __PropertyOffset_LookAtActor1;

	private static int __PropertyOffset_LookAtActor2;

	private static int __PropertyOffset_PrepTime;

	private static int __PropertyOffset_FadeDistance;

	private static int __PropertyOffset_ArmLengthMin;

	private static int __PropertyOffset_ArmLengthMax;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Id) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? LookAtActor1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtActor1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtActor1), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe AActor? LookAtActor2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtActor2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtActor2), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float PrepTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrepTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FadeDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ArmLengthMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMin) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ArmLengthMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthMax) = value;
		}
	}

	protected override void OnCollisionEnterFunc(AActor? otherActor, AActor? overlapped)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (!(otherActor is TsBaseCharacter) || (object)Global.BaseCharacter != otherActor)
		{
			return;
		}
		AActor? lookAtActor = LookAtActor1;
		if (lookAtActor != null && ((UnrealObject)lookAtActor).IsValid())
		{
			AActor? lookAtActor2 = LookAtActor2;
			if (lookAtActor2 != null && ((UnrealObject)lookAtActor2).IsValid())
			{
				FVectorDouble value = LookAtActor1.D_K2_GetActorLocation();
				FVectorDouble value2 = LookAtActor2.D_K2_GetActorLocation();
				CameraController.Instance.EnterCameraExplore(Id, value, value2, PrepTime, FadeDistance, ArmLengthMin, ArmLengthMax);
				return;
			}
		}
		CameraController.Instance.EnterCameraExplore(Id, null, null, PrepTime, FadeDistance, ArmLengthMin, ArmLengthMax);
	}

	protected override void OnCollisionExitFunc(AActor? otherActor, AActor? overlapped)
	{
		if (otherActor is TsBaseCharacter && (object)Global.BaseCharacter == otherActor)
		{
			CameraController.Instance.ExitCameraExplore(Id);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/TriggerItems/TsExploreCameraTriggerVolume.TsExploreCameraTriggerVolume_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsExploreCameraTriggerVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsExploreCameraTriggerVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsExploreCameraTriggerVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
