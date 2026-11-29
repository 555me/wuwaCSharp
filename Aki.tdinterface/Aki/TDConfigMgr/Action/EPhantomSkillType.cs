using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EPhantomSkillType
{
	[EnumStringMember("幻象.声骸角色.通用.成功表现")]
	ChallengeSuccess,
	[EnumStringMember("幻象.声骸角色.通用.失败表现")]
	ChallengeFailed
}
