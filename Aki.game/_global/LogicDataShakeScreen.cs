using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataShakeScreen.LogicDataShakeScreen_C")]
public class LogicDataShakeScreen : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataShakeScreen.LogicDataShakeScreen_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_Count;

	private static int __PropertyOffset_Epicenter;

	private static int __PropertyOffset_Falloff;

	private static int __PropertyOffset_InnerRadius;

	private static int __PropertyOffset_Interval;

	private static int __PropertyOffset_OrientShakeTowardsEpicenter;

	private static int __PropertyOffset_OuterRadius;

	private static int __PropertyOffset_AiControlEffective;

	private static int __PropertyOffset_Shake;

	private TSoftClassPtr<UMatineeCameraShake>? _Shake;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Count
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Count);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Count) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string Epicenter
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Epicenter));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Epicenter), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Falloff
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Falloff);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Falloff) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float InnerRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float Interval
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Interval);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Interval) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool OrientShakeTowardsEpicenter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrientShakeTowardsEpicenter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrientShakeTowardsEpicenter) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OuterRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool AiControlEffective
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiControlEffective);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AiControlEffective) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftClassPtr<UMatineeCameraShake> Shake
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Shake ?? (_Shake = new TSoftClassPtr<UMatineeCameraShake>(((UnrealObject)this).NativePtr + __PropertyOffset_Shake, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_Shake, 1);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataShakeScreen.LogicDataShakeScreen_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataShakeScreen()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataShakeScreen(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataShakeScreen(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
