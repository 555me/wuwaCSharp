using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Quest;

[EnumExtensions]
public enum EUseSkillCheckType
{
	[EnumStringMember("CheckBySkillGenre")]
	CheckSkillGenre,
	[EnumStringMember("CheckBySkillId")]
	CheckSkillId,
	CheckVisionSummonId,
	CheckVisionShowId,
	CheckFollowShooterSkillId
}
