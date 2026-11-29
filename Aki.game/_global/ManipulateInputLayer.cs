using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;
using CSharpScript.Game.NewWorld.Character.Common.Component;

public class ManipulateInputLayer : InputLayer
{
	private const int MANIPULATE_ROTATE_SKILL = 210009;

	private const int MANIPULATE_PARABOLA_SKILL = 240001;

	[StaticVariableRuleIgnore]
	private static readonly List<EInputAction> actionsForbid = new List<EInputAction>
	{
		EInputAction.攻击,
		EInputAction.幻象1,
		EInputAction.幻象2,
		EInputAction.技能1,
		EInputAction.瞄准,
		EInputAction.大招
	};

	private RoleTagComponent? TagComp;

	private CharacterSkillComponent? SkillComp;

	private CreatureDataComponent? CreatureDataComp;

	private readonly int[] ThrowForbidTags = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.新版控物.输入.控物投掷禁止"],
		GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.控物投掷不可用"],
		GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]
	};

	private readonly int[] ManipulatingTags = new int[3]
	{
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.控物中"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.控物选取"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.进入投掷"]
	};

	public void Init(EntityHandle entityHandle)
	{
		WorldEntity entity = entityHandle.Entity;
		TagComp = ((Entity)entity).GetComponent<RoleTagComponent>();
		SkillComp = ((Entity)entity).GetComponent<CharacterSkillComponent>();
		CreatureDataComp = ((Entity)entity).GetComponent<CreatureDataComponent>();
	}

	public override void Clear()
	{
		TagComp = null;
		SkillComp = null;
		CreatureDataComp = null;
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Manipulate;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		ManipulateSkillConfigData manipulateSkillConfig = GetManipulateSkillConfig();
		switch (action)
		{
		case 4:
			if (manipulateSkillConfig.CastSkillId != 0 && !TagComp.HasAnyTag((IEnumerable<int>)ThrowForbidTags))
			{
				SkillComp.BeginSkill(manipulateSkillConfig.CastSkillId, new SkillParam
				{
					Reason = "Manipulate InputLayer, Item Throw"
				});
			}
			return InputLayer.GetSwallowCommand();
		case 7:
			if (!Info.Instance.IsInTouch())
			{
				if (manipulateSkillConfig.CancelSkillId != 0 && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.新版控物.输入.控物放下禁止"]))
				{
					SkillComp.BeginSkill(manipulateSkillConfig.CancelSkillId, new SkillParam
					{
						Reason = "Manipulate InputLayer, Item Release"
					});
				}
				return InputLayer.GetSwallowCommand();
			}
			break;
		case 6:
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.控物拼图旋转.可用"]))
			{
				SkillComp.BeginSkill(210009, new SkillParam
				{
					Reason = "Manipulate InputLayer, Item Rotate"
				});
				return InputLayer.GetSwallowCommand();
			}
			break;
		case 14:
			SkillComp.BeginSkill(240001, new SkillParam
			{
				Reason = "Manipulate InputLayer, Item Rotate"
			});
			return InputLayer.GetSwallowCommand();
		}
		if (actionsForbid.Contains(action) && IsManipulating())
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if ((byte)action == 7 && Info.Instance.IsInTouch())
		{
			int cancelSkillId = GetManipulateSkillConfig().CancelSkillId;
			if (cancelSkillId != 0 && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.新版控物.输入.控物放下禁止"]))
			{
				SkillComp.BeginSkill(cancelSkillId, new SkillParam
				{
					Reason = "Manipulate InputLayer, Item Release"
				});
			}
			return InputLayer.GetSwallowCommand();
		}
		if (IsManipulating())
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if (IsManipulating())
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	private ManipulateSkillConfigData GetManipulateSkillConfig()
	{
		return ManipulateSkillConfig.GetSkillConfig(CreatureDataComp?.GetRoleId() ?? 0);
	}

	private bool IsManipulating()
	{
		if (TagComp.HasAnyTag((IEnumerable<int>)ManipulatingTags))
		{
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.控物.可释放技能"]))
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
