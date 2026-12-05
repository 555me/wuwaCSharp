using System;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataCreateBullet.LogicDataCreateBullet_C")]
public class LogicDataCreateBullet : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataCreateBullet.LogicDataCreateBullet_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BulletOwner;

	private static int __PropertyOffset_CreateBulletRowName;

	private static int __PropertyOffset_BulletTransform;

	private static int __PropertyOffset_AttachToActor;

	private static int __PropertyOffset_AttachToBoneName;

	private static int __PropertyOffset_FlashBulletRowName;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EBulletObject BulletOwner
	{
		get
		{
			return *(EBulletObject*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletOwner);
		}
		set
		{
			*(EBulletObject*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletOwner) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string CreateBulletRowName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateBulletRowName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateBulletRowName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EBulletObject BulletTransform
	{
		get
		{
			return *(EBulletObject*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletTransform);
		}
		set
		{
			*(EBulletObject*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletTransform) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EBulletObject AttachToActor
	{
		get
		{
			return *(EBulletObject*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachToActor);
		}
		set
		{
			*(EBulletObject*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachToActor) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string AttachToBoneName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachToBoneName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AttachToBoneName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string FlashBulletRowName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlashBulletRowName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlashBulletRowName), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataCreateBullet.LogicDataCreateBullet_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataCreateBullet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataCreateBullet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataCreateBullet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
