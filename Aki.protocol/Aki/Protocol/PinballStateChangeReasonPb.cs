using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PinballStateChangeReasonPb
{
	[OriginalName("SettlePreSubmit_AllTeamDeadNoRevive")]
	SettlePreSubmitAllTeamDeadNoRevive = 0,
	[OriginalName("SettlePreSubmit_AllTeamDeadHaveRevive")]
	SettlePreSubmitAllTeamDeadHaveRevive = 1,
	[OriginalName("SettlePreSubmit_TimeZero")]
	SettlePreSubmitTimeZero = 2,
	[OriginalName("SettlePreSubmit_WaveClear")]
	SettlePreSubmitWaveClear = 3,
	[OriginalName("InProgress_FirstStart")]
	InProgressFirstStart = 10,
	[OriginalName("InProgress_AllTeamRevive")]
	InProgressAllTeamRevive = 11,
	[OriginalName("SettleFinish_Quit")]
	SettleFinishQuit = 21,
	[OriginalName("SettleFinish_LeaveScene")]
	SettleFinishLeaveScene = 22,
	[OriginalName("SettleFinish_BonusFullWin")]
	SettleFinishBonusFullWin = 23,
	[OriginalName("Gm")]
	Gm = 15
}
