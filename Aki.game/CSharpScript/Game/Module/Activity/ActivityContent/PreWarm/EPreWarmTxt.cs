using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

[EnumExtensions]
public enum EPreWarmTxt
{
	[EnumStringMember("RestoreFrequency_Reward_0")]
	RewardTxtUnFinish,
	[EnumStringMember("RestoreFrequency_Reward_1")]
	RewardTxtFinished,
	[EnumStringMember("RestoreFrequency_Unlock_0")]
	BtnLockTimeTxt,
	[EnumStringMember("RestoreFrequency_Unlock_1")]
	BtnLockQuestTxt,
	[EnumStringMember("RestoreFrequency_Title_0")]
	TitleUnlock
}
