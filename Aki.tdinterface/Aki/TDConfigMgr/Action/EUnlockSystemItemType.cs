using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EUnlockSystemItemType
{
	CookSystem,
	AtlasSystem,
	AchievementSystem,
	[EnumStringMember("MemoirsSystem")]
	PhotoMemoryCollect,
	DangoCollect
}
