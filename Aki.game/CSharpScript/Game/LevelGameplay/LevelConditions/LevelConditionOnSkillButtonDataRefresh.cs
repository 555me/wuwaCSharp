using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnSkillButtonDataRefresh : LevelConditionBase
{
	[EnumExtensions]
	public enum EArgsType
	{
		[EnumStringMember("skillId")]
		ActionType
	}

	private int LastIndex = -1;

	private int LastSkillId = -1;

	private int LastViewId = -1;

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		string limitParams = inConditionInfo.GetLimitParams(EArgsType.ActionType.ToEnumString());
		if (limitParams == null)
		{
			return false;
		}
		if (eventArgs.Length == 0)
		{
			return false;
		}
		int num = (int)eventArgs[0];
		if (LastViewId != num)
		{
			LastViewId = num;
			LastIndex = -1;
			LastSkillId = -1;
		}
		int num2 = int.Parse(limitParams);
		int skillButtonIndexByButton = instance.GetSkillButtonIndexByButton(num2);
		int? num3 = instance.GetSkillButtonDataByButton((ESkillButtonType)num2)?.GetSkillId();
		if (LastIndex == -1 && LastSkillId == -1)
		{
			LastIndex = skillButtonIndexByButton;
			LastSkillId = num3 ?? (-1);
			return true;
		}
		if (LastIndex == skillButtonIndexByButton)
		{
			return LastSkillId == num3;
		}
		return false;
	}
}
