using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/KuroSimpleCombat/KSCDataClass/KscBulletData.KscBulletData_C")]
public class KscBulletData : KscBpDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/KuroSimpleCombat/KSCDataClass/KscBulletData.KscBulletData_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BulletConfigId;

	private static int __PropertyOffset_LaunchMeshComponentName;

	private static int __PropertyOffset_LaunchBoneOrSocketName;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int BulletConfigId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletConfigId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletConfigId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LaunchMeshComponentName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LaunchMeshComponentName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LaunchMeshComponentName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LaunchBoneOrSocketName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LaunchBoneOrSocketName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LaunchBoneOrSocketName), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/KuroSimpleCombat/KSCDataClass/KscBulletData.KscBulletData_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public KscBulletData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public KscBulletData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected KscBulletData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
