using System;

namespace Aki.Game.Module.MainLineProgress;

[Flags]
public enum EMainLineProgressRecord
{
	None = 0,
	ChapterTips = 1,
	RegionBadgeTips = 2,
	PhotoRead = 4,
	ChapterRead = 8,
	RegionBadgeRead = 0x10,
	RegionBadgeSwitchPlayed = 0x20
}
