using System;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataManipulatableCreateBullet.LogicDataManipulatableCreateBullet_C")]
public class LogicDataManipulatableCreateBullet : LogicDataBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataManipulatableCreateBullet.LogicDataManipulatableCreateBullet_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ExistTagsCondition;

	private FGameplayTagContainer? _ExistTagsCondition;

	private static int __PropertyOffset_UnExistTagsCondition;

	private FGameplayTagContainer? _UnExistTagsCondition;

	private static int __PropertyOffset_BulletOwner;

	private static int __PropertyOffset_CreateBulletRowName;

	private TArray<string>? _CreateBulletRowName;

	private static int __PropertyOffset_BulletTransform;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer ExistTagsCondition
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _ExistTagsCondition;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_ExistTagsCondition, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_ExistTagsCondition = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ExistTagsCondition, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer UnExistTagsCondition
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _UnExistTagsCondition;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_UnExistTagsCondition, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_UnExistTagsCondition = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_UnExistTagsCondition, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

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
	public TArray<string> CreateBulletRowName
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CreateBulletRowName ?? (_CreateBulletRowName = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CreateBulletRowName, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(CreateBulletRowName, value);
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/NewWorld/Bullet/LogicDataClass/LogicDataManipulatableCreateBullet.LogicDataManipulatableCreateBullet_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public LogicDataManipulatableCreateBullet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public LogicDataManipulatableCreateBullet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected LogicDataManipulatableCreateBullet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
