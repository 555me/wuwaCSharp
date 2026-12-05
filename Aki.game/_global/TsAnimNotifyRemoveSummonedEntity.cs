using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyRemoveSummonedEntity.TsAnimNotifyRemoveSummonedEntity_C")]
public class TsAnimNotifyRemoveSummonedEntity : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyRemoveSummonedEntity.TsAnimNotifyRemoveSummonedEntity_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_技能ID;

	private static int __PropertyOffset_是否用当前Montage对应的技能ID;

	private static int __PropertyOffset_召唤者实体ID;

	private static int __PropertyOffset_是否把当前播放动画的角色实体作为召唤者;

	private static int __PropertyOffset_要删除的实体ID;

	private static int __PropertyOffset_删除所有召唤者通过SkillId生成的实体;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int 技能ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能ID) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否用当前Montage对应的技能ID
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否用当前Montage对应的技能ID);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否用当前Montage对应的技能ID) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int 召唤者实体ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤者实体ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_召唤者实体ID) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否把当前播放动画的角色实体作为召唤者
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否把当前播放动画的角色实体作为召唤者);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否把当前播放动画的角色实体作为召唤者) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int 要删除的实体ID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_要删除的实体ID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_要删除的实体ID) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 删除所有召唤者通过SkillId生成的实体
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_删除所有召唤者通过SkillId生成的实体);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_删除所有召唤者通过SkillId生成的实体) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyRemoveSummonedEntity) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(meshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		int currentMontageCorrespondingSkillId = 技能ID;
		int id = 召唤者实体ID;
		if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
		{
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val != null && ((ObjectBase)val).Valid)
			{
				if (是否把当前播放动画的角色实体作为召唤者)
				{
					id = ((ObjectBase)val).Id;
				}
				if (是否用当前Montage对应的技能ID)
				{
					CharacterSkillComponent characterSkillComponent = val.CheckGetComponent<CharacterSkillComponent>();
					if (characterSkillComponent != null)
					{
						currentMontageCorrespondingSkillId = characterSkillComponent.GetCurrentMontageCorrespondingSkillId();
					}
				}
			}
		}
		if (CreatureModel.Instance.GetServerEntityId(id) == 0L)
		{
			LogInternal($"不存在召唤者实体{id}");
			return false;
		}
		IReadOnlyList<int> readOnlyList = ((!删除所有召唤者通过SkillId生成的实体) ? ((IReadOnlyList<int>)new _003C_003Ez__ReadOnlySingleElementList<int>(要删除的实体ID)) : ((IReadOnlyList<int>)BulletModel.Instance.GetSummonEntityIds(id)));
		foreach (int item in readOnlyList)
		{
			if (CreatureModel.Instance.GetServerEntityId(item) == 0L)
			{
				LogInternal("不存在要删除的实体");
			}
			else
			{
				UniTaskExtensions.Forget<bool>(CreatureController.Instance.RemoveSummonEntityRequest(currentMontageCorrespondingSkillId, id, item));
			}
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyRemoveSummonedEntity) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotify)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "删除技能召唤的实体";
	}

	private void LogInternal(string message)
	{
		Log instance = Log.Instance;
		string text = "[TsAnimNotifyRemoveSummonEntity]" + message;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("this.技能ID", 技能ID);
		buffer[1] = ("this.召唤者实体ID", 召唤者实体ID);
		buffer[2] = ("this.要删除的实体ID", 要删除的实体ID);
		instance.Warn((ELogModule)9, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyRemoveSummonedEntity.TsAnimNotifyRemoveSummonedEntity_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyRemoveSummonedEntity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyRemoveSummonedEntity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyRemoveSummonedEntity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_Notify_Implementation(__K2_Notify_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_Notify_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_Notify_FunctionParams)__Params).Animation);
		((__K2_Notify_FunctionParams)__Params).__Result = K2_Notify_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotify)this).GetNotifyName_Implementation());
	}
}
