using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Tools;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Extension;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyReSkillEvent.TsAnimNotifyReSkillEvent_C")]
public class TsAnimNotifyReSkillEvent : TsAnimNotifyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyReSkillEvent.TsAnimNotifyReSkillEvent_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_子弹数据名;

	private static int __PropertyOffset_子弹出生位置偏移;

	private static int __PropertyOffset_子弹初速度偏移;

	private static int __PropertyOffset_子弹id数组;

	private TArray<string>? _子弹id数组;

	private static int __PropertyOffset_子弹出生位置偏移数组;

	private TArray<FVector>? _子弹出生位置偏移数组;

	private static int __PropertyOffset_子弹初速度偏移数组;

	private TArray<FRotator>? _子弹初速度偏移数组;

	private static int __PropertyOffset_使用子弹id数组;

	private static int __PropertyOffset_使用召唤者子弹;

	private static int __PropertyOffset_随机子弹权重数组;

	private TArray<float>? _随机子弹权重数组;

	private static int __PropertyOffset_传入当前实体位置;

	private static int __PropertyOffset_骨骼名字;

	private static int __PropertyOffset_指定Tag的Component;

	private static int __PropertyOffset_通知实体子弹动画帧事件;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 子弹数据名
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹数据名));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹数据名), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector 子弹出生位置偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹出生位置偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹出生位置偏移), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FRotator 子弹初速度偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹初速度偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_子弹初速度偏移), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<string> 子弹id数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹id数组 ?? (_子弹id数组 = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_子弹id数组, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FVector> 子弹出生位置偏移数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹出生位置偏移数组 ?? (_子弹出生位置偏移数组 = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_子弹出生位置偏移数组, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FRotator> 子弹初速度偏移数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _子弹初速度偏移数组 ?? (_子弹初速度偏移数组 = new TArray<FRotator>(((UnrealObject)this).NativePtr + __PropertyOffset_子弹初速度偏移数组, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 使用子弹id数组
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用子弹id数组);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用子弹id数组) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 使用召唤者子弹
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用召唤者子弹);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用召唤者子弹) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<float> 随机子弹权重数组
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _随机子弹权重数组 ?? (_随机子弹权重数组 = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_随机子弹权重数组, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 传入当前实体位置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_传入当前实体位置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_传入当前实体位置) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 骨骼名字
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名字));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_骨骼名字), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 指定Tag的Component
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_指定Tag的Component));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_指定Tag的Component), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 通知实体子弹动画帧事件
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通知实体子弹动画帧事件);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_通知实体子弹动画帧事件) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_Notify(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyReSkillEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_Notify"), StaticClass(), ref num, ref num2))
		{
			return K2_Notify_Implementation(MeshComp, animation);
		}
		__K2_Notify_FunctionParams* ptr = (__K2_Notify_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_Notify_FunctionParams)ptr).MeshComp = ((MeshComp != null) ? ((UnrealObject)MeshComp).NativePtr : 0);
		((__K2_Notify_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_Notify_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_Notify_Implementation(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? animation)
	{
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Invalid comparison between Unknown and I4
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)MeshComp).GetOwner();
		if (owner is TsBaseCharacter || owner is TsBaseVehicle)
		{
			Entity val = (owner as TsBaseCharacter)?.GetEntityNoBlueprint() ?? (owner as TsBaseVehicle)?.GetEntityNoBlueprint();
			if (val == null || !((ObjectBase)val).Valid)
			{
				return false;
			}
			long? preContextId = val.GetComponent<BaseBuffComponent>()?.CreateAnimNotifyContent(((UnrealUObject)animation).GetName(), ((UKuroAnimNotify)this).exportIndex);
			FTransformDouble initTransform = GetInitTransform(owner);
			if (使用召唤者子弹)
			{
				long summonerId = val.GetComponent<CreatureDataComponent>().GetSummonerId();
				if (summonerId <= 0)
				{
					return false;
				}
				val = (Entity)(object)CreatureModel.Instance.GetEntity(summonerId)?.Entity;
				owner = (AActor)(object)val.GetComponent<CharacterActorComponent>().Actor;
				if (val == null || !((ObjectBase)val).Valid)
				{
					return false;
				}
				if (!(owner is TsBaseCharacter))
				{
					return false;
				}
			}
			BaseSkillComponent component = val.GetComponent<BaseSkillComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				return false;
			}
			int currentMontageCorrespondingSkillId = component.GetCurrentMontageCorrespondingSkillId();
			int skillId = ((currentMontageCorrespondingSkillId != 0) ? currentMontageCorrespondingSkillId : component.GetSkillIdWithGroupId(1));
			Nullable extraTargetLocation = component.GetExtraTargetLocation(skillId);
			if (使用子弹id数组)
			{
				int num = 子弹id数组.Num();
				int randomIndex = GetRandomIndex();
				int num2 = 子弹出生位置偏移数组.Num();
				int num3 = 子弹初速度偏移数组.Num();
				if (randomIndex >= 0 && randomIndex < num)
				{
					if (!CanCreateBullet(owner, animation, randomIndex))
					{
						return false;
					}
					Nullable locationOffset = null;
					Nullable beginRotatorOffset = null;
					if (num2 > randomIndex)
					{
						locationOffset = 子弹出生位置偏移数组.Get(randomIndex);
					}
					if (num3 > randomIndex)
					{
						beginRotatorOffset = 子弹初速度偏移数组.Get(randomIndex);
					}
					if (通知实体子弹动画帧事件)
					{
						EventSystem.Instance.EmitWithTarget(val, EEventName.PreBulletCreateFromAnimNotify);
					}
					int p = CreateBulletFromAN(val, 子弹id数组.Get(randomIndex), initTransform, skillId, needSync: false, preContextId, extraTargetLocation, locationOffset, beginRotatorOffset);
					if (通知实体子弹动画帧事件)
					{
						EventSystem.Instance.EmitWithTarget(val, EEventName.PostBulletCreateFromAnimNotify, p);
					}
				}
				else
				{
					for (int i = 0; i < num; i++)
					{
						if (CanCreateBullet(owner, animation, i))
						{
							Nullable locationOffset2 = null;
							Nullable beginRotatorOffset2 = null;
							if (num2 > i)
							{
								locationOffset2 = 子弹出生位置偏移数组.Get(i);
							}
							if (num3 > i)
							{
								beginRotatorOffset2 = 子弹初速度偏移数组.Get(i);
							}
							if (通知实体子弹动画帧事件)
							{
								EventSystem.Instance.EmitWithTarget(val, EEventName.PreBulletCreateFromAnimNotify);
							}
							int p2 = CreateBulletFromAN(val, 子弹id数组.Get(i), initTransform, skillId, needSync: false, preContextId, extraTargetLocation, locationOffset2, beginRotatorOffset2);
							if (通知实体子弹动画帧事件)
							{
								EventSystem.Instance.EmitWithTarget(val, EEventName.PostBulletCreateFromAnimNotify, p2);
							}
						}
					}
				}
			}
			else
			{
				if (!CanCreateBullet(owner, animation, 0))
				{
					return false;
				}
				if (通知实体子弹动画帧事件)
				{
					EventSystem.Instance.EmitWithTarget(val, EEventName.PreBulletCreateFromAnimNotify);
				}
				int p3 = CreateBulletFromAN(val, ((object)子弹数据名/*cast due to constrained. prefix*/).ToString(), initTransform, skillId, needSync: false, preContextId, extraTargetLocation, 子弹出生位置偏移, 子弹初速度偏移);
				if (通知实体子弹动画帧事件)
				{
					EventSystem.Instance.EmitWithTarget(val, EEventName.PostBulletCreateFromAnimNotify, p3);
				}
			}
			return true;
		}
		if (使用子弹id数组 ? (子弹id数组.Num() <= 0) : FNameUtil.IsNothing(子弹数据名))
		{
			return false;
		}
		BP_EWorldType worldType = UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldType((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)owner));
		if ((int)worldType != 2 && (int)worldType != 4)
		{
			return false;
		}
		UObject outerObject = UKismetSystemLibrary.GetOuterObject((UObject)(object)this);
		string path = UKismetSystemLibrary.GetPathName(outerObject);
		ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)8), (Action)(() =>
		{
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			if (使用子弹id数组)
			{
				TArray<string> val2 = 子弹id数组;
				int num4 = val2.Num();
				int randomIndex2 = GetRandomIndex();
				if (randomIndex2 >= 0 && randomIndex2 < num4)
				{
					AActor Ret = null;
					BPL_BulletPreview_C.ShowBulletPreview(path, new FName(val2.Get(randomIndex2)), owner, MeshComp, (UObject?)(object)UObjectExtensions.GetWorld((UObject)(object)owner), ref Ret);
				}
				else
				{
					for (int j = 0; j < num4; j++)
					{
						AActor Ret2 = null;
						BPL_BulletPreview_C.ShowBulletPreview(path, new FName(val2.Get(j)), owner, MeshComp, (UObject?)(object)UObjectExtensions.GetWorld((UObject)(object)owner), ref Ret2);
					}
				}
			}
			else
			{
				AActor Ret3 = null;
				BPL_BulletPreview_C.ShowBulletPreview(path, 子弹数据名, owner, MeshComp, (UObject?)(object)UObjectExtensions.GetWorld((UObject)(object)owner), ref Ret3);
			}
		}), "js_undefined");
		return false;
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
		if (((object)this).GetType() == typeof(TsAnimNotifyReSkillEvent) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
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
		return "添加子弹";
	}

	private FTransformDouble GetInitTransform(AActor actor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (!传入当前实体位置)
		{
			return new FTransformDouble();
		}
		USceneComponent val = null;
		bool flag = !FNameUtil.IsNothing(指定Tag的Component);
		if (flag)
		{
			TArray<UActorComponent> componentsByTag = actor.GetComponentsByTag(TSubclassOf<UActorComponent>.op_Implicit(USceneComponent.StaticClass()), 指定Tag的Component);
			if (componentsByTag.Num() > 0)
			{
				UActorComponent val2 = componentsByTag.Get(0);
				val = (USceneComponent)(object)((val2 is USceneComponent) ? val2 : null);
			}
		}
		else
		{
			TsBaseCharacter obj = actor as TsBaseCharacter;
			object obj2 = ((obj != null) ? ((ACharacter)obj).Mesh : null);
			if (obj2 == null)
			{
				TsBaseVehicle obj3 = actor as TsBaseVehicle;
				obj2 = ((obj3 != null) ? ((ACharacter)obj3).Mesh : null);
			}
			val = (USceneComponent)obj2;
		}
		if (val != null && ((UnrealObject)val).IsValid())
		{
			if (!FNameUtil.IsNothing(骨骼名字))
			{
				if (val.DoesSocketExist(骨骼名字))
				{
					return val.D_GetSocketTransform(骨骼名字, (ERelativeTransformSpace)0);
				}
			}
			else if (flag)
			{
				return val.D_K2_GetComponentToWorld();
			}
		}
		TsBaseCharacter obj4 = actor as TsBaseCharacter;
		if (obj4 == null)
		{
			return ((AActor)(actor as TsBaseVehicle)).D_GetTransform();
		}
		return ((AActor)obj4).D_GetTransform();
	}

	private int GetRandomIndex()
	{
		int num = 随机子弹权重数组.Num();
		if (num <= 0)
		{
			return -1;
		}
		if (num != 子弹id数组.Num())
		{
			Log.Instance.Error((ELogModule)72, (ELogAuthor)29, "随机子弹权重数量对不上！", default(ReadOnlySpan<(string, object)>));
			return -1;
		}
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			float num3 = 随机子弹权重数组.Get(i);
			if (num3 > 0f)
			{
				num2 += num3;
			}
		}
		float num4 = (float)(new Random().NextDouble() * (double)num2);
		for (int j = 0; j < num; j++)
		{
			float num5 = 随机子弹权重数组.Get(j);
			if (!(num5 <= 0f))
			{
				num4 -= num5;
				if (num4 <= 0f)
				{
					return j;
				}
			}
		}
		return -1;
	}

	protected virtual bool CanCreateBullet(AActor owner, UAnimSequenceBase animation, int index)
	{
		return true;
	}

	protected virtual int CreateBulletFromAN(Entity ownerEntity, string bulletRowName, Nullable initialTransform, int skillId, bool needSync, long? preContextId, Nullable targetLocation = null, Nullable locationOffset = null, Nullable beginRotatorOffset = null)
	{
		long? skillContextId = BulletUtil.GetSkillContextId(ownerEntity, skillId);
		BulletController.BulletCreateParams bulletCreateParams = new BulletController.BulletCreateParams
		{
			SkillId = skillId,
			SkillContextId = skillContextId.GetValueOrDefault(),
			SyncType = (needSync ? EBulletSyncType.SyncCreate : EBulletSyncType.Local),
			InitTargetLocation = targetLocation,
			LocationOffset = locationOffset,
			BeginRotatorOffset = beginRotatorOffset,
			BattleContext = ownerEntity.GetComponent<BaseSkillComponent>()?.GetSkill(skillId)?.BattleContext
		};
		return ((ObjectBase)(BulletController.Instance.CreateBulletCustomTarget(ownerEntity, bulletRowName, initialTransform, bulletCreateParams, preContextId, EBulletCreateSource.Skill)?)).Id ?? 0;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotify/TsAnimNotifyReSkillEvent.TsAnimNotifyReSkillEvent_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyReSkillEvent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyReSkillEvent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyReSkillEvent(nint NativeObjectPtr)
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
