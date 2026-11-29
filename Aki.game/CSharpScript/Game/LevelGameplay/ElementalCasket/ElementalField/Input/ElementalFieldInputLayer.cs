using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField.Input;

public class ElementalFieldInputLayer : InputLayer
{
	private const int ELEMENTAL_FIELD_SKILL_ID = 210060;

	private const int ELEMENTAL_BURST_SKILL_ID = 210064;

	private readonly HashSet<EInputAction> BlockActions = new HashSet<EInputAction>
	{
		EInputAction.幻象2,
		EInputAction.大招
	};

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.ElementalField;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (BlockActions.Contains(action))
		{
			return InputLayer.GetSwallowCommand();
		}
		if (action != EInputAction.技能1)
		{
			return null;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		CharacterSkillComponent characterSkillComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null)
		{
			return null;
		}
		BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		int skillId = ((component != null && component.HasTag(ElementalCasketDefine.bossCustomElementalFieldTag)) ? 210064 : 210060);
		characterSkillComponent.BeginSkillAsync(skillId, new SkillParam
		{
			Reason = "ElementalFieldInputLayer, Toggle Skill"
		});
		return InputLayer.GetSwallowCommand();
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if (BlockActions.Contains(action) || action == EInputAction.技能1)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if (BlockActions.Contains(action) || action == EInputAction.技能1)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}
}
