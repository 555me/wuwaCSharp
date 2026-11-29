using System.Collections.Generic;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game;
using UnrealEngine;

public static class InputFunctionVisionSkill2
{
	private static SInputCommand? VisionSkill2Function(float time)
	{
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return null;
		}
		CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
		Entity val = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity : null);
		if (val == null)
		{
			return null;
		}
		BaseTagComponent component = val.GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return null;
		}
		if (!InputFunctionCommon.CanResponseInput(val))
		{
			return null;
		}
		InputFunctionCommon.IInputCommandTransformResult inputCommandTransformResult = InputFunctionCommon.CreateInputCommandFromDataTable(((ObjectBase)val).Id, EInputAction.幻象2, EInputState.Press);
		if (inputCommandTransformResult != null)
		{
			return inputCommandTransformResult.Command;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["Rogue.Vision.Common.Demo测试_可变身操控"]))
		{
			if (InputFunctionCommon.HasEnoughEnergy(val))
			{
				return InputFunctionCommon.CreateSkillCommand(val, 200010);
			}
			return null;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["幻象.声骸角色.团子.团子声骸已装备"]) && !InputFunctionCommon.HasEnoughEnergy(val))
		{
			return null;
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["系统.肉鸽.声骸BD.无妄者.解锁领域词条"]))
		{
			if (component.HasTag(GameplayTagDefine.EGameplayTagId["系统.肉鸽.声骸BD.无妄者.解锁领域词条.激活二段Q"]))
			{
				return InputFunctionCommon.CreateSkillCommand(val, 23000201);
			}
			return InputFunctionCommon.CreateSkillCommand(val, 230002);
		}
		if (component.HasTag(GameplayTagDefine.EGameplayTagId["系统.肉鸽.3_4肉鸽.鳞人"]))
		{
			if (component.HasTag(GameplayTagDefine.EGameplayTagId["系统.肉鸽.3_4肉鸽.鳞人.允许变身"]))
			{
				return InputFunctionCommon.CreateSkillCommand(val, 280001116);
			}
			return InputFunctionCommon.CreateSkillCommand(val, 280001110);
		}
		CharacterVisionComponent component2 = val.GetComponent<CharacterVisionComponent>();
		if (component2 == null)
		{
			return null;
		}
		int visionId = component2.GetVisionId();
		if (visionId != 0)
		{
			SVisionData visionData = PhantomUtil.GetVisionData(visionId);
			if ((UnrealScriptStructProxy)(object)visionData == (UnrealScriptStructProxy)null)
			{
				return null;
			}
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity(val, (ESummonType)1);
			if (summonedEntity == null || !summonedEntity.Valid)
			{
				return null;
			}
			if (((Entity)summonedEntity.Entity).Active && visionData.类型 != TEnumAsByte<EVisionType>.op_Implicit(EVisionType.驻场))
			{
				return null;
			}
			bool 空中能否释放 = visionData.空中能否释放;
			if (!空中能否释放 && component.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
			{
				return null;
			}
			int entityVisionSkillId = PhantomUtil.GetEntityVisionSkillId(((ObjectBase)val).Id, visionId);
			if (entityVisionSkillId == 0)
			{
				return null;
			}
			int visionLevel = component2.GetVisionLevel();
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)val).Id, "VisionLevel", visionLevel);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)val).Id, "VisionID", visionId);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)val).Id, "VisionAirSkill", 空中能否释放 ? 1 : 0);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)val).Id, "VisionLink", component.HasAnyTag((IEnumerable<int>)new int[4]
			{
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.普攻"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.技能"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.蓄力"],
				GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.核心"]
			}) ? 1 : 0);
			return InputFunctionCommon.CreateSkillCommand(val, entityVisionSkillId);
		}
		return null;
	}

	public static SInputCommand? VisionSkill2OnPress(float time)
	{
		return VisionSkill2Function(time);
	}

	public static SInputCommand? VisionSkill2OnRelease(float time)
	{
		return null;
	}
}
