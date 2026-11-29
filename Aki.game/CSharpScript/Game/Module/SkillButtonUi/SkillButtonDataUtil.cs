using System.Collections.Generic;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonDataUtil
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESkillButtonType, int> DisableTagMap = new Dictionary<ESkillButtonType, int>
	{
		[ESkillButtonType.攻击] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"],
		[ESkillButtonType.技能1] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"],
		[ESkillButtonType.大招] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"],
		[ESkillButtonType.闪避] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"],
		[ESkillButtonType.幻象1] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"],
		[ESkillButtonType.跳跃] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"],
		[ESkillButtonType.攀爬] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"],
		[ESkillButtonType.幻象2] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"],
		[ESkillButtonType.副闪避] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"],
		[ESkillButtonType.副开火] = GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESkillButtonType, int> HiddenTagMap = new Dictionary<ESkillButtonType, int>
	{
		[ESkillButtonType.攻击] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏普攻按键"],
		[ESkillButtonType.技能1] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏技能按键"],
		[ESkillButtonType.大招] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏大招按键"],
		[ESkillButtonType.闪避] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏冲刺按键"],
		[ESkillButtonType.幻象1] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏探索幻象按键"],
		[ESkillButtonType.跳跃] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏跳跃按键"],
		[ESkillButtonType.幻象2] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏攻击幻象按键"],
		[ESkillButtonType.副闪避] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏冲刺按键"],
		[ESkillButtonType.副开火] = GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏按钮功能.隐藏普攻按键"]
	};
}
