using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Input;
using UnrealEngine;

public class SkillBehaviorCondition
{
	public static bool SatisfyGroup(TArray<SSkillBehaviorCondition> skillBehaviorConditionGroup, string skillBehaviorConditionFormula, IBeginSkillBehaviorConditionParam param)
	{
		List<bool> list = new List<bool>();
		bool flag = false;
		for (int i = 0; i < skillBehaviorConditionGroup.Num(); i++)
		{
			flag = Satisfy(skillBehaviorConditionGroup.Get(i), param);
			if (!string.IsNullOrEmpty(skillBehaviorConditionFormula))
			{
				list.Add(flag);
			}
			else if (!flag)
			{
				return false;
			}
		}
		if (list.Count > 0)
		{
			try
			{
				ILogicalStructure structure = new Parser(skillBehaviorConditionFormula).Parse();
				return new ConditionArray(list.ToArray(), structure).Evaluate();
			}
			catch (Exception e)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = param.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("技能Id", param.Skill?.SkillId ?? 0);
				buffer[1] = ("技能名", param.Skill?.SkillName ?? string.Empty);
				buffer[2] = ("formula", skillBehaviorConditionFormula);
				instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity, "SkillBehaviorCondition.SatisfyGroup技能行为条件公式解析异常", e, buffer);
				return false;
			}
		}
		return true;
	}

	public static bool Satisfy(SSkillBehaviorCondition skillBehaviorCondition, IBeginSkillBehaviorConditionParam param)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		string item = "未知条件类型";
		switch (TEnumAsByte<ESkillBehaviorConditionType>.op_Implicit(skillBehaviorCondition.ConditionType))
		{
		case ESkillBehaviorConditionType.是否有技能目标:
			item = "是否有技能目标";
			flag = ConditionTarget(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.与技能目标锁定点距离:
			item = "与技能目标锁定点距离";
			flag = ConditionDistance(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.与技能目标锁定点角度:
			item = "与技能目标锁定点角度";
			flag = ConditionAngle(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.施法者标签检测:
			item = "施法者标签检测";
			flag = ConditionTag(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.施法者属性检测:
			item = "施法者属性检测";
			flag = ConditionAttribute(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.空中高度检测:
			item = "空中高度检测";
			flag = ConditionHeightAboveGround(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.与技能目标锁定点高度:
			item = "与技能目标锁定点高度";
			flag = ConditionHeight(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.是否有技能目标和是否战斗单位:
			item = "是否有技能目标和是否战斗单位";
			flag = ConditionTargetOnlyCombat(skillBehaviorCondition, param);
			break;
		case ESkillBehaviorConditionType.是否有摇杆输入:
			item = "是否有摇杆输入";
			flag = ConditionHasAxisInput(skillBehaviorCondition, param);
			break;
		}
		Entity entity = param.Entity;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("技能Id", param.Skill?.SkillId ?? 0);
		buffer[1] = ("技能名", param.Skill?.SkillName ?? string.Empty);
		buffer[2] = ("条件", item);
		buffer[3] = ("结果", flag);
		SkillUtils.Log(CombatLog.ELogType.Debug, ESkillLogType.SkillBehavior, entity, "SkillBehaviorCondition.Satisfy技能行为条件判断", buffer);
		return flag;
	}

	private static bool ConditionTarget(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		bool flag = false;
		if (param.SkillComponent?.SkillTarget != null)
		{
			flag = true;
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionDistance(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (param.SkillComponent?.SkillTarget != null)
		{
			Vector actorLocationProxy = param.Entity.GetComponent<BaseActorComponent>().ActorLocationProxy;
			FTransformDouble targetTransform = param.SkillComponent.GetTargetTransform();
			Vector val = Vector.Create((IVector)(object)targetTransform.GetLocation());
			float lValue = (condition.IgnoreZ ? ((float)Vector.Dist2D(actorLocationProxy, val)) : ((float)Vector.Distance(actorLocationProxy, val)));
			flag = SkillBehaviorMisc.Compare(TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic), lValue, condition.Value, condition.RangeL, condition.RangeR);
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionAngle(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (param.SkillComponent?.SkillTarget != null)
		{
			BaseActorComponent component = param.Entity.GetComponent<BaseActorComponent>();
			Vector actorLocationProxy = component.ActorLocationProxy;
			FTransformDouble targetTransform = param.SkillComponent.GetTargetTransform();
			Vector val = Vector.Create((IVector)(object)targetTransform.GetLocation());
			Vector val2 = Vector.Create();
			val.Subtraction(actorLocationProxy, val2);
			if (condition.IgnoreZ)
			{
				val2.Z = 0.0;
			}
			val2.Normalize(9.99999993922529E-09);
			float lValue = (condition.Sign ? ((float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)component.ActorForwardProxy, (IVector)(object)val2, (IVector)(object)Vector.UpVectorDouble)) : ((float)MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(component.ActorForwardProxy), Vector.op_Implicit(val2))));
			flag = SkillBehaviorMisc.Compare(TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic), lValue, condition.Value, condition.RangeL, condition.RangeR);
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionTag(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		bool flag = false;
		BaseTagComponent component = param.Entity.GetComponent<BaseTagComponent>();
		flag = (condition.AnyTag ? component.HasAnyTag(GameplayTagUtils.ConvertFromUeContainer(condition.TagToCheck)) : component.HasAllTag(GameplayTagUtils.ConvertFromUeContainer(condition.TagToCheck)));
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionAttribute(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		BaseAttributeComponent component = param.Entity.GetComponent<BaseAttributeComponent>();
		float currentValue = component.GetCurrentValue((EAttributeType)condition.AttributeId1);
		float num = ((condition.AttributeId2 > 0) ? component.GetCurrentValue((EAttributeType)condition.AttributeId2) : 0f);
		flag = SkillBehaviorMisc.Compare(TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic), currentValue, condition.Value + num * (float)condition.AttributeRate * 0.0001f, condition.RangeL, condition.RangeR);
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionHeightAboveGround(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		float heightAboveGround = param.Entity.GetComponent<CharacterMoveComponent>().GetHeightAboveGround();
		flag = SkillBehaviorMisc.Compare(TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic), heightAboveGround, condition.Value, condition.RangeL, condition.RangeR);
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionHeight(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (param.SkillComponent?.SkillTarget != null)
		{
			Vector actorLocationProxy = param.Entity.GetComponent<BaseActorComponent>().ActorLocationProxy;
			FTransformDouble targetTransform = param.SkillComponent.GetTargetTransform();
			Vector val = Vector.Create((IVector)(object)targetTransform.GetLocation());
			float lValue = (float)(actorLocationProxy.Z - val.Z);
			flag = SkillBehaviorMisc.Compare(TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic), lValue, condition.Value, condition.RangeL, condition.RangeR);
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionTargetOnlyCombat(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		bool flag = false;
		if (SkillUtils.IsTsActor(param.SkillComponent?.SkillTarget))
		{
			flag = true;
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionHasAxisInput(SSkillBehaviorCondition condition, IBeginSkillBehaviorConditionParam param)
	{
		bool flag = false;
		Dictionary<EInputAxis, float> axisValues = InputModel.Instance.GetAxisValues();
		if (axisValues != null)
		{
			bool flag2 = axisValues.TryGetValue(EInputAxis.MoveForward, out var value);
			bool flag3 = axisValues.TryGetValue(EInputAxis.MoveRight, out var value2);
			if ((flag2 && value != 0f) || (flag3 && value2 != 0f))
			{
				flag = true;
			}
		}
		if (!condition.Reverse)
		{
			return flag;
		}
		return !flag;
	}
}
