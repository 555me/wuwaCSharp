using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game;
using CSharpScript.Game.Input;
using UnrealEngine;

public class InputFunctionCommon : IStaticVariableResetter
{
	public interface IInputCommandTransformResult
	{
		SInputCommand Command { get; set; }

		SInputCommandTransform TransformData { get; set; }
	}

	public class InputCommandTransformResult : IInputCommandTransformResult
	{
		public required SInputCommand Command { get; set; }

		public required SInputCommandTransform TransformData { get; set; }
	}

	private static Skill? _tempSkill;

	private static Skill TempSkill => _tempSkill;

	static InputFunctionCommon()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static SInputCommand? CreateSkillCommand(Entity entity, int skillId)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (skillId == 0)
		{
			return null;
		}
		BaseSkillComponent component = entity.GetComponent<BaseSkillComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		SSkillInfo skillInfo = component.GetSkillInfo(skillId);
		int priority = component.GetPriority(skillId);
		int skillIdWithGroupId = component.GetSkillIdWithGroupId(1);
		int activePriority = component.GetActivePriority(skillIdWithGroupId);
		if (priority > activePriority || component.IsMainSkillReadyEnd || (priority == activePriority && component.SkillAcceptInput) || ((UnrealScriptStructProxy)(object)skillInfo != (UnrealScriptStructProxy)null && skillInfo.GroupId != 1))
		{
			return new SInputCommand
			{
				CommandType = TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Skill),
				IntValue = skillId
			};
		}
		return null;
	}

	public static bool CanResponseInput(Entity entity)
	{
		BaseMoveComponent component = entity.GetComponent<BaseMoveComponent>();
		if (component == null || !component.CanResponseInput())
		{
			return false;
		}
		BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
		if (component2 != null && component2.HasAnyTag((IEnumerable<int>)new int[6]
		{
			GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"],
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"],
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.滑坡"],
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"],
			GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.输入硬直"]
		}))
		{
			return false;
		}
		if (component2 != null && component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]) && (component2 == null || !component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中.可输入"])))
		{
			return false;
		}
		return true;
	}

	public static bool CanCharacterResponseInput()
	{
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object obj;
		if (baseCharacter == null)
		{
			obj = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
			obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		}
		Entity val = (Entity)obj;
		if (val == null)
		{
			return false;
		}
		if (!CanResponseInput(val))
		{
			return false;
		}
		return true;
	}

	public static bool CanVehicleResponseInput(Entity entity)
	{
		VehicleMoveComponent component = entity.GetComponent<VehicleMoveComponent>();
		if (component == null || !component.CanResponseInput())
		{
			return false;
		}
		BaseTagComponent component2 = entity.GetComponent<BaseTagComponent>();
		if (component2 != null && component2.HasTag(GameplayTagDefine.EGameplayTagId["载具.行为状态.动作状态.冲刺"]))
		{
			return false;
		}
		return true;
	}

	public static IInputCommandTransformResult? CreateInputCommandFromDataTable(int entityId, AkiClient.Game.Aki.Character.Input.Enum.EInputAction action, EInputState state)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return null;
		}
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(entityId);
		BaseSkillComponent component2 = EntitySystem.Instance.GetComponent<BaseSkillComponent>(entityId);
		if (component == null || component2 == null)
		{
			return null;
		}
		SInputCommandTransform[] inputCommandTransformData = InputModel.Instance.GetInputCommandTransformData(action, state);
		if (inputCommandTransformData == null)
		{
			return null;
		}
		SInputCommandTransform[] array = inputCommandTransformData;
		foreach (SInputCommandTransform sInputCommandTransform in array)
		{
			if (!component.HasTag(GameplayTagExtensions.TagId(sInputCommandTransform.Tag)))
			{
				continue;
			}
			bool flag = false;
			if (sInputCommandTransform.BehaviorConditionGroup.Num() == 0)
			{
				flag = true;
			}
			else if (SkillBehaviorCondition.SatisfyGroup(sInputCommandTransform.BehaviorConditionGroup, sInputCommandTransform.BehaviorConditionFormula, new BeginSkillBehaviorConditionParam
			{
				Entity = val,
				SkillComponent = component2,
				Skill = TempSkill
			}))
			{
				flag = true;
			}
			if (flag)
			{
				SInputCommand sInputCommand = null;
				sInputCommand = ((!(sInputCommandTransform.Command.CommandType == TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Skill))) ? new SInputCommand
				{
					CommandType = sInputCommandTransform.Command.CommandType,
					IntValue = sInputCommandTransform.Command.IntValue,
					TagValue = sInputCommandTransform.Command.TagValue
				} : CreateSkillCommand(val, sInputCommandTransform.Command.IntValue));
				if ((UnrealScriptStructProxy)(object)sInputCommand == (UnrealScriptStructProxy)null)
				{
					return null;
				}
				return new InputCommandTransformResult
				{
					Command = sInputCommand,
					TransformData = sInputCommandTransform
				};
			}
		}
		return null;
	}

	public static bool HasEnoughEnergy(Entity entity)
	{
		BaseAttributeComponent component = entity.GetComponent<BaseAttributeComponent>();
		if (component.GetCurrentValue((EAttributeType)68) >= component.GetCurrentValue((EAttributeType)67))
		{
			return true;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
		_tempSkill = new Skill();
	}

	public static void ResetStaticDefaultValue()
	{
		_tempSkill = null;
	}
}
