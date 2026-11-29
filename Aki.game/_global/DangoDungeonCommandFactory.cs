using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public static class DangoDungeonCommandFactory
{
	public static RacingBetsCommandBase CreateRacingBetsInitDungeonCommand(List<RacingBetsDungeonDangoInfo> dangoInfoList, IReadOnlyList<RacingBetMapPoint> mapPointList, int seasonId)
	{
		RacingBetsInitDungeonCommand racingBetsInitDungeonCommand = new RacingBetsInitDungeonCommand();
		racingBetsInitDungeonCommand.Init(dangoInfoList, mapPointList, seasonId);
		return racingBetsInitDungeonCommand;
	}

	public static RacingBetsCommandBase CreateOpenRacingBetsGameplayView()
	{
		return new OpenRacingBetsGamePlayViewCommand();
	}

	public static RacingBetsCommandBase CreateOpenRacingBetsGamePlayPreviewView(bool canCameraInput = false)
	{
		OpenRacingBetsGamePlayPreviewViewCommand openRacingBetsGamePlayPreviewViewCommand = new OpenRacingBetsGamePlayPreviewViewCommand();
		openRacingBetsGamePlayPreviewViewCommand.Init(canCameraInput);
		return openRacingBetsGamePlayPreviewViewCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsDungeonBeginCommand()
	{
		return new RacingBetsDungeonBeginCommand();
	}

	public static RacingBetsCommandBase CreateRacingBetsRoundStartCommand()
	{
		return new RacingBetsRoundStartCommand();
	}

	public static RacingBetsDangoRoundStartCommand CreateRacingBetsDangoRoundStartCommand(int dangoId)
	{
		RacingBetsDangoRoundStartCommand racingBetsDangoRoundStartCommand = new RacingBetsDangoRoundStartCommand();
		racingBetsDangoRoundStartCommand.Init(dangoId);
		return racingBetsDangoRoundStartCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsDiceCommand(int round, List<DangoIdToDiceNum> dangoDiceList)
	{
		RacingBetsDiceCommand racingBetsDiceCommand = new RacingBetsDiceCommand();
		racingBetsDiceCommand.Init(round, dangoDiceList);
		return racingBetsDiceCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsSkillCommand(RacingBetsDangoActionSkill skillAction)
	{
		RacingBetsSkillCommand racingBetsSkillCommand = new RacingBetsSkillCommand();
		racingBetsSkillCommand.Init(skillAction);
		return racingBetsSkillCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsDangoMoveCommand(RacingBetsDangoActionMove moveAction)
	{
		RacingBetsDangoMoveCommand racingBetsDangoMoveCommand = new RacingBetsDangoMoveCommand();
		racingBetsDangoMoveCommand.Init(moveAction);
		return racingBetsDangoMoveCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsDangoChangeHighCommand(RacingBetsDangoActionChangeHigh changeHighAction)
	{
		RacingBetsDangoChangeHighCommand racingBetsDangoChangeHighCommand = new RacingBetsDangoChangeHighCommand();
		racingBetsDangoChangeHighCommand.Init(changeHighAction);
		return racingBetsDangoChangeHighCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsChangeDangoCameraBlendCommand(int dangoId)
	{
		RacingBetsChangeDangoCameraBlendCommand racingBetsChangeDangoCameraBlendCommand = new RacingBetsChangeDangoCameraBlendCommand();
		racingBetsChangeDangoCameraBlendCommand.SetDangoId(dangoId);
		return racingBetsChangeDangoCameraBlendCommand;
	}

	public static RacingBetsNextRoundRequestCommand CreateRacingBetsNextRoundRequestCommand(int activityId, int legMatchId, int roundId)
	{
		RacingBetsNextRoundRequestCommand racingBetsNextRoundRequestCommand = new RacingBetsNextRoundRequestCommand();
		racingBetsNextRoundRequestCommand.Init(activityId, legMatchId, roundId);
		return racingBetsNextRoundRequestCommand;
	}

	public static OpenRacingBetsDungeonResultViewCommand CreateOpenRacingBetsDungeonResultView(RacingBetsLegMatchData legMatchData)
	{
		OpenRacingBetsDungeonResultViewCommand openRacingBetsDungeonResultViewCommand = new OpenRacingBetsDungeonResultViewCommand();
		openRacingBetsDungeonResultViewCommand.Init(legMatchData);
		return openRacingBetsDungeonResultViewCommand;
	}

	public static RacingBetsDangoDestinationCommand CreateRacingBetsDangoDestinationCommand(int dangoId)
	{
		RacingBetsDangoDestinationCommand racingBetsDangoDestinationCommand = new RacingBetsDangoDestinationCommand();
		racingBetsDangoDestinationCommand.Init(dangoId);
		return racingBetsDangoDestinationCommand;
	}

	public static RacingBetsDangoRankChangeCommand CreateRacingBetsDangoRankChangeCommand(List<int> rankList)
	{
		RacingBetsDangoRankChangeCommand racingBetsDangoRankChangeCommand = new RacingBetsDangoRankChangeCommand();
		racingBetsDangoRankChangeCommand.Init(rankList);
		return racingBetsDangoRankChangeCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsDangoTransmitCommand(RacingBetsDangoActionTransmit transmitAction)
	{
		RacingBetsDangoTransmitCommand racingBetsDangoTransmitCommand = new RacingBetsDangoTransmitCommand();
		racingBetsDangoTransmitCommand.Init(transmitAction);
		return racingBetsDangoTransmitCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsBlackHoleTransmitCommand(RacingBetsDangoActionBlackHoleTransmit transmitAction)
	{
		RacingBetsBlackHoleTransmitCommand racingBetsBlackHoleTransmitCommand = new RacingBetsBlackHoleTransmitCommand();
		racingBetsBlackHoleTransmitCommand.Init(transmitAction);
		return racingBetsBlackHoleTransmitCommand;
	}

	public static RacingBetsCommandBase CreateRacingBetsOrganEffectCommand(RacingBetsOrganEffect organEffectAction)
	{
		RacingBetsOrganEffectCommand racingBetsOrganEffectCommand = new RacingBetsOrganEffectCommand();
		racingBetsOrganEffectCommand.Init(organEffectAction);
		return racingBetsOrganEffectCommand;
	}
}
