using System;
using System.Collections.Generic;
using System.Diagnostics;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateRotate.TsAnimNotifyStateRotate_C")]
public class TsAnimNotifyStateRotate : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private const int DEBUG_DRAW_LENGTH = 500;

	private Dictionary<int, AnsRotateParam>? ParamsMap;

	private bool IsInitialize;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector1 = Vector.Create();

	public readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateRotate.TsAnimNotifyStateRotate_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_旋转速度;

	private static int __PropertyOffset_是否自动朝向目标;

	private static int __PropertyOffset_是否平滑旋转;

	private static int __PropertyOffset_Curve;

	private static int __PropertyOffset_是否应用旋转偏移;

	private static int __PropertyOffset_旋转偏移;

	private static int __PropertyOffset_设置为朝向黑板目标;

	private static int __PropertyOffset_黑板类型;

	private static int __PropertyOffset_朝向黑板目标名;

	private static int __PropertyOffset_停止旋转阈值;

	private static int __PropertyOffset_继续旋转阈值;

	private static int __PropertyOffset_在横板模式中禁用;

	private static int __PropertyOffset_只在横板模式中生效;

	private static int __PropertyOffset_定向旋转功能;

	private static int __PropertyOffset_定向旋转阈值最小值;

	private static int __PropertyOffset_定向旋转阈值最大值;

	private static int __PropertyOffset_定向旋转方式;

	private static int __PropertyOffset_调试定向旋转范围;

	private static int __PropertyOffset_屏蔽标签列表;

	private FGameplayTagContainer? _屏蔽标签列表;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 旋转速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转速度) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否自动朝向目标
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否自动朝向目标);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否自动朝向目标) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否平滑旋转
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否平滑旋转);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否平滑旋转) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? Curve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Curve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Curve), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 是否应用旋转偏移
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否应用旋转偏移);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否应用旋转偏移) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 旋转偏移
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转偏移);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_旋转偏移) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 设置为朝向黑板目标
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_设置为朝向黑板目标);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_设置为朝向黑板目标) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EAnsRotateBlackboardType 黑板类型
	{
		get
		{
			return *(EAnsRotateBlackboardType*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板类型);
		}
		set
		{
			*(EAnsRotateBlackboardType*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string 朝向黑板目标名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_朝向黑板目标名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_朝向黑板目标名), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 停止旋转阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停止旋转阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_停止旋转阈值) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 继续旋转阈值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_继续旋转阈值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_继续旋转阈值) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 在横板模式中禁用
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_在横板模式中禁用);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_在横板模式中禁用) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 只在横板模式中生效
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_只在横板模式中生效);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_只在横板模式中生效) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 定向旋转功能
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转功能);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转功能) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 定向旋转阈值最小值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转阈值最小值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转阈值最小值) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 定向旋转阈值最大值
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转阈值最大值);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转阈值最大值) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EAnsRotateDetectionType 定向旋转方式
	{
		get
		{
			return *(EAnsRotateDetectionType*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转方式);
		}
		set
		{
			*(EAnsRotateDetectionType*)(((UnrealObject)this).NativePtr + __PropertyOffset_定向旋转方式) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 调试定向旋转范围
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_调试定向旋转范围);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_调试定向旋转范围) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FGameplayTagContainer 屏蔽标签列表
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _屏蔽标签列表;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_屏蔽标签列表, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_屏蔽标签列表 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_屏蔽标签列表, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		Initialize();
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter)
		{
			UBaseAbilitySystemComponent abilitySystemComponent = ((ABaseCharacter)tsBaseCharacter).AbilitySystemComponent;
			if (abilitySystemComponent != null)
			{
				FGameplayTagContainer val = 屏蔽标签列表;
				if (abilitySystemComponent.HasAnyGameplayTag(ref val))
				{
					goto IL_0175;
				}
			}
			CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
			Entity val2 = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val2 == null || !((ObjectBase)val2).Valid)
			{
				return false;
			}
			if (!ParamsMap.ContainsKey(((ObjectBase)val2).Id))
			{
				ParamsMap.Add(((ObjectBase)val2).Id, new AnsRotateParam(totalDuration));
			}
			else
			{
				ParamsMap[((ObjectBase)val2).Id].Update(0f, totalDuration);
			}
			if (在横板模式中禁用)
			{
				CharacterSplineMoveComponent component = val2.GetComponent<CharacterSplineMoveComponent>();
				if (component != null && ((EntityComponent)component).Active)
				{
					return false;
				}
			}
			else if (只在横板模式中生效)
			{
				CharacterSplineMoveComponent component2 = val2.GetComponent<CharacterSplineMoveComponent>();
				if (component2 == null || !((EntityComponent)component2).Active)
				{
					return false;
				}
			}
			CharacterSkillComponent component3 = val2.GetComponent<CharacterSkillComponent>();
			if (component3 == null || !((EntityComponent)component3).Valid)
			{
				return false;
			}
			AnsRotateParam ansRotateParam = ParamsMap[((ObjectBase)val2).Id];
			if (定向旋转功能)
			{
				UpdateAnsBlackBoardTargetType(ansRotateParam);
				UpdateContinueDetection(ansRotateParam, component3, tsBaseCharacter.CharacterActorComponent);
			}
			else
			{
				UpdateBlackBoardTargetType(component3);
			}
			component3.SetSkillCanRotate(isRotate: true);
			component3.SetSkillRotateToTarget(是否自动朝向目标 || 设置为朝向黑板目标, 是否应用旋转偏移, 旋转偏移, 停止旋转阈值, 继续旋转阈值);
			return true;
		}
		goto IL_0175;
		IL_0175:
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter { CharacterActorComponent: var characterActorComponent } tsBaseCharacter)
		{
			Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
			if (val == null || !((ObjectBase)val).Valid)
			{
				return false;
			}
			AnsRotateParam valueOrDefault = ParamsMap.GetValueOrDefault(((ObjectBase)val).Id);
			if (valueOrDefault == null)
			{
				return false;
			}
			float nowTime = valueOrDefault.NowTime;
			valueOrDefault.NowTime += frameDeltaTime;
			if (在横板模式中禁用)
			{
				CharacterSplineMoveComponent component = val.GetComponent<CharacterSplineMoveComponent>();
				if (component != null && ((EntityComponent)component).Active)
				{
					return false;
				}
			}
			else if (只在横板模式中生效)
			{
				CharacterSplineMoveComponent component2 = val.GetComponent<CharacterSplineMoveComponent>();
				if (component2 == null || !((EntityComponent)component2).Active)
				{
					return false;
				}
			}
			CharacterSkillComponent component3 = val.GetComponent<CharacterSkillComponent>();
			if (component3 == null || !((EntityComponent)component3).Valid)
			{
				return false;
			}
			if (定向旋转功能)
			{
				UpdateContinueDetection(valueOrDefault, component3, tsBaseCharacter.CharacterActorComponent);
			}
			float num = 旋转速度;
			if (是否平滑旋转)
			{
				float num2 = nowTime * valueOrDefault.TotalDurationReciprocal;
				float num3 = valueOrDefault.NowTime * valueOrDefault.TotalDurationReciprocal;
				if (Curve != null)
				{
					num2 = Curve.GetFloatValue(MathUtils.Instance.Clamp(num2, 0f, 1f));
					num3 = Curve.GetFloatValue(MathUtils.Instance.Clamp(num3, 0f, 1f));
				}
				float num4 = Math.Abs(GetSkillRotateAngle(tsBaseCharacter.CharacterActorComponent, component3));
				float num5 = MathUtils.Instance.Clamp((num3 - num2) / (1f - num2), 0f, 1f);
				float num6 = num4 * num5 / frameDeltaTime;
				num = MathUtils.Instance.Clamp(num6, 0f, num);
			}
			component3.SetSkillRotateSpeed(num);
			return true;
		}
		return false;
	}

	private float GetSkillRotateAngle(CharacterActorComponent actorComp, CharacterSkillComponent skillComp)
	{
		Vector actorForwardProxy = actorComp.ActorForwardProxy;
		Vector skillRotateDirect = skillComp.GetSkillRotateDirect();
		if (actorForwardProxy.IsNearlyZero(9.999999747378752E-05) || skillRotateDirect.IsNearlyZero(9.999999747378752E-05))
		{
			return 180f;
		}
		return GravityUtils.Instance.GetAngleOffsetInGravityAbsForActor(actorComp, actorForwardProxy, skillRotateDirect);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		if (((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter)
		{
			Dictionary<int, AnsRotateParam>? paramsMap = ParamsMap;
			if (paramsMap != null)
			{
				CharacterActorComponent? characterActorComponent = tsBaseCharacter.CharacterActorComponent;
				paramsMap.Remove((characterActorComponent != null) ? ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id : 0);
			}
			CharacterActorComponent? characterActorComponent2 = tsBaseCharacter.CharacterActorComponent;
			object obj;
			if (characterActorComponent2 == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent2).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterSkillComponent>() : null);
			}
			CharacterSkillComponent characterSkillComponent = (CharacterSkillComponent)obj;
			if (characterSkillComponent != null && ((EntityComponent)characterSkillComponent).Valid)
			{
				characterSkillComponent.SetSkillCanRotate(isRotate: false);
				characterSkillComponent.SetRotateTarget((string?)null, ESkillRotateType.None);
			}
		}
		return false;
	}

	private void Initialize()
	{
		if (!IsInitialize)
		{
			IsInitialize = true;
			ParamsMap = new Dictionary<int, AnsRotateParam>();
		}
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
		if (((object)this).GetType() == typeof(TsAnimNotifyStateRotate) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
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
		return "旋转到黑板目标或技能目标或输入方向";
	}

	private void UpdateBlackBoardTargetType(BaseSkillComponent skillComp)
	{
		if (设置为朝向黑板目标)
		{
			switch (黑板类型)
			{
			case EAnsRotateBlackboardType.EntityId:
				skillComp.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardEntityId);
				break;
			case EAnsRotateBlackboardType.Location:
				skillComp.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardLocation);
				break;
			case EAnsRotateBlackboardType.Direct:
				skillComp.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardDirect);
				break;
			case EAnsRotateBlackboardType.Int:
				skillComp.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardInt);
				break;
			default:
				skillComp.SetRotateTarget((string?)null, ESkillRotateType.None);
				break;
			}
		}
	}

	private void UpdateAnsBlackBoardTargetType(AnsRotateParam ansRotateParam)
	{
		if (设置为朝向黑板目标)
		{
			switch (黑板类型)
			{
			case EAnsRotateBlackboardType.EntityId:
				ansRotateParam.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardEntityId);
				break;
			case EAnsRotateBlackboardType.Location:
				ansRotateParam.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardLocation);
				break;
			case EAnsRotateBlackboardType.Direct:
				ansRotateParam.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardDirect);
				break;
			case EAnsRotateBlackboardType.Int:
				ansRotateParam.SetRotateTarget(朝向黑板目标名, ESkillRotateType.BlackBoardInt);
				break;
			default:
				ansRotateParam.SetRotateTarget((string?)null, ESkillRotateType.None);
				break;
			}
		}
	}

	private bool IsInContinueDetectionAngle(float angle)
	{
		float num = (定向旋转阈值最大值 - 定向旋转阈值最小值) % 360f;
		if (!MathUtils.Instance.IsNearlyEqual((double)定向旋转阈值最大值, (double)定向旋转阈值最小值, (double?)null) && (MathUtils.Instance.IsNearlyZero((double)num, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)num, 360.0, (double?)null)))
		{
			return true;
		}
		float num2 = 180f + 定向旋转阈值最小值;
		float num3 = MathUtils.Instance.WrapAngle(angle - num2);
		float num4 = MathUtils.Instance.WrapAngle(定向旋转阈值最大值 - num2);
		if (-180f <= num3)
		{
			return num3 <= num4;
		}
		return false;
	}

	private void UpdateContinueDetection(AnsRotateParam ansRotateParam, BaseSkillComponent skillComp, CharacterActorComponent actorComp)
	{
		Vector tmpVector = TmpVector;
		SkillUtils.GetSkillRotateDirect(CharacterModel.Instance.GetHandleByEntity(((EntityComponent)actorComp).Entity), ansRotateParam.SkillRotateTarget, null, tmpVector);
		if (tmpVector.IsNearlyZero(9.999999747378752E-05))
		{
			ansRotateParam.RotateDetectionType = EAnsRotateDetectionTypeLocal.None;
			return;
		}
		float angleOffsetInGravityForActor = GravityUtils.Instance.GetAngleOffsetInGravityForActor(actorComp, actorComp.ActorForwardProxy, tmpVector);
		switch (定向旋转方式)
		{
		case EAnsRotateDetectionType.持续旋转:
			if (ansRotateParam.RotateDetectionType != EAnsRotateDetectionTypeLocal.持续旋转)
			{
				if (!IsInContinueDetectionAngle(angleOffsetInGravityForActor))
				{
					skillComp.SetRotateTarget((string?)null, ESkillRotateType.StandBy);
					break;
				}
				ansRotateParam.RotateDetectionType = EAnsRotateDetectionTypeLocal.持续旋转;
				UpdateBlackBoardTargetType(skillComp);
			}
			break;
		case EAnsRotateDetectionType.单次旋转:
			if (ansRotateParam.RotateDetectionType != EAnsRotateDetectionTypeLocal.单次旋转)
			{
				ansRotateParam.RotateDetectionType = EAnsRotateDetectionTypeLocal.单次旋转;
				if (!IsInContinueDetectionAngle(angleOffsetInGravityForActor))
				{
					skillComp.SetRotateTarget((string?)null, ESkillRotateType.StandBy);
				}
				else
				{
					skillComp.SetRotateTarget(Vector.Create((IVector)(object)tmpVector), ESkillRotateType.Direct);
				}
			}
			break;
		case EAnsRotateDetectionType.动态单次旋转:
			if (ansRotateParam.RotateDetectionType != EAnsRotateDetectionTypeLocal.动态单次旋转)
			{
				if (!IsInContinueDetectionAngle(angleOffsetInGravityForActor))
				{
					skillComp.SetRotateTarget((string?)null, ESkillRotateType.StandBy);
					break;
				}
				ansRotateParam.RotateDetectionType = EAnsRotateDetectionTypeLocal.动态单次旋转;
				skillComp.SetRotateTarget(Vector.Create((IVector)(object)tmpVector), ESkillRotateType.Direct);
			}
			break;
		}
	}

	[Conditional("DEBUG")]
	private void DebugDraw(AnsRotateParam ansRotateParam, CharacterActorComponent actorComp)
	{
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateRotate.TsAnimNotifyStateRotate_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateRotate()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateRotate(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateRotate(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
