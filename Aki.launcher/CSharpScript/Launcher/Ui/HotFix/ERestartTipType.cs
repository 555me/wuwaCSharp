using CSharpScript.Core.Common;

namespace CSharpScript.Launcher.Ui.HotFix;

[EnumExtensions]
public enum ERestartTipType
{
	[EnumStringMember("HotFixRestartToCompleteHotFix")]
	HotFixComplete,
	[EnumStringMember("HotFixRestartToRepairFiles")]
	RepairFilesComplete,
	[EnumStringMember("HotFixRestartToCompleteHotFixWin")]
	HotFixCompleteWin,
	[EnumStringMember("HotFixRestartToRepairFilesWin")]
	RepairFilesCompleteWin
}
