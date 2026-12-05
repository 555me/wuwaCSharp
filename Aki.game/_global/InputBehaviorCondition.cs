using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Input;
using UnrealEngine;

public class InputBehaviorCondition
{
	public static InputBehaviorConditionContext? CreateContext(SInputBehavior behavior, IInputBehaviorParam param)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		TArray<SInputBehaviorCondition> behaviorConditionArray = behavior.BehaviorConditionArray;
		if (behaviorConditionArray.Num() == 0)
		{
			return null;
		}
		bool[] array = new bool[behaviorConditionArray.Num()];
		ConditionArray formulaSolver = null;
		if (!string.IsNullOrEmpty(behavior.ConditionFormula))
		{
			try
			{
				Parser parser = new Parser(behavior.ConditionFormula);
				formulaSolver = new ConditionArray(array, parser.Parse());
			}
			catch (Exception e)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = param.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("技能Id", param.Skill.SkillId);
				buffer[1] = ("技能名", param.Skill.SkillName);
				buffer[2] = ("formula", behavior.ConditionFormula);
				instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity, "InputBehaviorCondition条件公式解析异常", e, buffer);
				return null;
			}
		}
		InputBehaviorConditionContext inputBehaviorConditionContext = new InputBehaviorConditionContext(behavior, array, formulaSolver);
		for (int i = 0; i < behaviorConditionArray.Num(); i++)
		{
			SInputBehaviorCondition sInputBehaviorCondition = behaviorConditionArray.Get(i);
			if (TEnumAsByte<EInputBehaviorConditionType>.op_Implicit(sInputBehaviorCondition.ConditionType) == EInputBehaviorConditionType.按键未按下)
			{
				inputBehaviorConditionContext.Results[i] = ConditionInputNotDown(sInputBehaviorCondition, param);
			}
		}
		return inputBehaviorConditionContext;
	}

	public static bool SatisfyGroup(InputBehaviorConditionContext context, IInputBehaviorParam param, IInputBehaviorInputFrame? inputFrame = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		TArray<SInputBehaviorCondition> behaviorConditionArray = context.Behavior.BehaviorConditionArray;
		bool flag = !string.IsNullOrEmpty(context.Behavior.ConditionFormula);
		context.PendingHoldConsumptions.Clear();
		bool flag2 = true;
		for (int i = 0; i < behaviorConditionArray.Num(); i++)
		{
			SInputBehaviorCondition sInputBehaviorCondition = behaviorConditionArray.Get(i);
			bool flag3 = ((TEnumAsByte<EInputBehaviorConditionType>.op_Implicit(sInputBehaviorCondition.ConditionType) != EInputBehaviorConditionType.按键未按下) ? Satisfy(sInputBehaviorCondition, param, inputFrame, context, i) : context.Results[i]);
			if (flag)
			{
				context.Results[i] = flag3;
			}
			else if (!flag3)
			{
				flag2 = false;
			}
		}
		bool flag4 = ((!flag) ? flag2 : (context.FormulaSolver?.EvaluateByConditions(context.Results) ?? false));
		if (flag4)
		{
			foreach (IPendingHoldConsumption pendingHoldConsumption in context.PendingHoldConsumptions)
			{
				context.HoldTriggeredPressIds[pendingHoldConsumption.ConditionIndex] = pendingHoldConsumption.PressId;
			}
		}
		context.PendingHoldConsumptions.Clear();
		return flag4;
	}

	private static bool Satisfy(SInputBehaviorCondition condition, IInputBehaviorParam param, IInputBehaviorInputFrame? inputFrame = null, InputBehaviorConditionContext? context = null, int conditionIndex = 0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return TEnumAsByte<EInputBehaviorConditionType>.op_Implicit(condition.ConditionType) switch
		{
			EInputBehaviorConditionType.按键按下 => ConditionInputPress(condition, inputFrame), 
			EInputBehaviorConditionType.按键抬起 => ConditionInputRelease(condition, inputFrame), 
			EInputBehaviorConditionType.按键持续按住 => ConditionInputHold(condition, inputFrame, context, conditionIndex), 
			EInputBehaviorConditionType.施法者Tag检测 => ConditionTag(condition, param), 
			EInputBehaviorConditionType.施法者属性检测 => ConditionAttribute(condition, param), 
			EInputBehaviorConditionType.是否有技能目标 => ConditionTarget(condition, param), 
			_ => false, 
		};
	}

	private static bool ConditionInputNotDown(SInputBehaviorCondition condition, IInputBehaviorParam param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		EInputAction? inputAction = InputBehaviorInputHandler.GetInputAction(TEnumAsByte<EInputBehaviorInputAction>.op_Implicit(condition.InputType));
		if (!inputAction.HasValue)
		{
			return false;
		}
		BattleInputModel instance = BattleInputModel.Instance;
		if (instance == null || !instance.GetInputEnable(inputAction.Value))
		{
			return false;
		}
		CharacterInputComponent component = param.Entity.GetComponent<CharacterInputComponent>();
		if (component == null || component.GetInputFilter().BlockAction(inputAction.Value))
		{
			return false;
		}
		return !InputController.Instance.IsKeyDown(inputAction.Value);
	}

	private static bool ConditionInputPress(SInputBehaviorCondition condition, IInputBehaviorInputFrame? inputFrame = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		EInputAction? inputAction = InputBehaviorInputHandler.GetInputAction(TEnumAsByte<EInputBehaviorInputAction>.op_Implicit(condition.InputType));
		if (inputAction.HasValue)
		{
			return inputFrame?.PressedActions.Contains(inputAction.Value) ?? false;
		}
		return false;
	}

	private static bool ConditionInputRelease(SInputBehaviorCondition condition, IInputBehaviorInputFrame? inputFrame = null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EInputAction? action = InputBehaviorInputHandler.GetInputAction(TEnumAsByte<EInputBehaviorInputAction>.op_Implicit(condition.InputType));
		if (!action.HasValue || inputFrame == null)
		{
			return false;
		}
		return inputFrame.ReleaseEvents.Exists((IInputBehaviorReleaseEvent inputEvent) => inputEvent.Action == action.Value && IsReleaseTimeValid(condition, inputEvent.ElapsedSinceAnsBegin));
	}

	private static bool ConditionInputHold(SInputBehaviorCondition condition, IInputBehaviorInputFrame? inputFrame = null, InputBehaviorConditionContext? context = null, int conditionIndex = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EInputAction? action = InputBehaviorInputHandler.GetInputAction(TEnumAsByte<EInputBehaviorInputAction>.op_Implicit(condition.InputType));
		if (!action.HasValue || inputFrame == null || context == null)
		{
			return false;
		}
		IInputBehaviorHoldState inputBehaviorHoldState = inputFrame.HoldStates.Find((IInputBehaviorHoldState state) => state.Action == action.Value);
		int num;
		if (inputBehaviorHoldState != null && (!condition.bRequirePressInNotify || inputBehaviorHoldState.PressedInNotify) && (condition.HoldDuration <= 0f || inputBehaviorHoldState.HoldDuration >= (double)condition.HoldDuration))
		{
			num = ((context.HoldTriggeredPressIds[conditionIndex] != inputBehaviorHoldState.PressId) ? 1 : 0);
			if (num != 0)
			{
				context.PendingHoldConsumptions.Add(new IPendingHoldConsumption
				{
					ConditionIndex = conditionIndex,
					PressId = inputBehaviorHoldState.PressId
				});
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	private static bool IsReleaseTimeValid(SInputBehaviorCondition condition, double elapsedTime)
	{
		bool num = condition.MinReleaseTime <= 0f || elapsedTime >= (double)condition.MinReleaseTime;
		bool flag = condition.MaxReleaseTime <= condition.MinReleaseTime || elapsedTime <= (double)condition.MaxReleaseTime;
		return num & flag;
	}

	private static bool ConditionTag(SInputBehaviorCondition condition, IInputBehaviorParam param)
	{
		BaseTagComponent component = param.Entity.GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return false;
		}
		List<int> tagIds = GameplayTagUtils.ConvertFromUeContainer(condition.TagsToCheck);
		bool flag = (condition.bAnyTag ? component.HasAnyTag(tagIds) : component.HasAllTag(tagIds));
		if (!condition.bReverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionAttribute(SInputBehaviorCondition condition, IInputBehaviorParam param)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		BaseAttributeComponent component = param.Entity.GetComponent<BaseAttributeComponent>();
		if (component == null || TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic) == ESkillBehaviorComparisonLogic.Range)
		{
			return false;
		}
		float currentValue = component.GetCurrentValue((EAttributeType)condition.AttributeId1);
		float num = ((condition.AttributeId2 > 0) ? component.GetCurrentValue((EAttributeType)condition.AttributeId2) : 0f);
		bool flag = SkillBehaviorMisc.Compare(TEnumAsByte<ESkillBehaviorComparisonLogic>.op_Implicit(condition.ComparisonLogic), currentValue, condition.ComparisonValue + num * (float)condition.AttributeRate * 0.0001f, 0f, 0f);
		if (!condition.bReverse)
		{
			return flag;
		}
		return !flag;
	}

	private static bool ConditionTarget(SInputBehaviorCondition condition, IInputBehaviorParam param)
	{
		bool flag = param.SkillComponent.SkillTarget != null;
		if (!condition.bReverse)
		{
			return flag;
		}
		return !flag;
	}
}
