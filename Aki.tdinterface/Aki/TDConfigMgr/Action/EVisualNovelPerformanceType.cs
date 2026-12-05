using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EVisualNovelPerformanceType
{
	Enter,
	Exit,
	Move,
	ModifyRole,
	PortraitEffect,
	BackgroundMove,
	CgMove,
	EnterBlackScreen,
	LeaveBlackScreen,
	PlayScreenEffect,
	StopScreenEffect,
	SendAudioEvent,
	SwitchAudioState,
	Transition,
	RoleIntroduction,
	ActivityAction
}
