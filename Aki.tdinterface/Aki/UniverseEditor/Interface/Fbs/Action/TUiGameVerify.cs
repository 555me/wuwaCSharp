using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TUiGameVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUiGame)typeId switch
		{
			TUiGame.IBrokenRock => IBrokenRockVerify.Verify(verifier, tablePos), 
			TUiGame.ICipherGameplay => ICipherGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.IDaemonHack => IDaemonHackVerify.Verify(verifier, tablePos), 
			TUiGame.IDaolingAuthentication => IDaolingAuthenticationVerify.Verify(verifier, tablePos), 
			TUiGame.IDartGameplay => IDartGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.IDollGrab => IDollGrabVerify.Verify(verifier, tablePos), 
			TUiGame.IDollGrabShowcase => IDollGrabShowcaseVerify.Verify(verifier, tablePos), 
			TUiGame.IDragActor => IDragActorVerify.Verify(verifier, tablePos), 
			TUiGame.IFindSunSpirit => IFindSunSpiritVerify.Verify(verifier, tablePos), 
			TUiGame.IFishingRoulette => IFishingRouletteVerify.Verify(verifier, tablePos), 
			TUiGame.IFlowerSeaEscape => IFlowerSeaEscapeVerify.Verify(verifier, tablePos), 
			TUiGame.IFrequencyDetect => IFrequencyDetectVerify.Verify(verifier, tablePos), 
			TUiGame.IFrequencyPaint => IFrequencyPaintVerify.Verify(verifier, tablePos), 
			TUiGame.IInstrumentQteGameplay => IInstrumentQteGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.IItemInspection => IItemInspectionVerify.Verify(verifier, tablePos), 
			TUiGame.ILifePoint => ILifePointVerify.Verify(verifier, tablePos), 
			TUiGame.IMorseCode => IMorseCodeVerify.Verify(verifier, tablePos), 
			TUiGame.IPlayPianoGameplay => IPlayPianoGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.IProjectionMachine => IProjectionMachineVerify.Verify(verifier, tablePos), 
			TUiGame.IProjectorPuzzle => IProjectorPuzzleVerify.Verify(verifier, tablePos), 
			TUiGame.IQteHourglass => IQteHourglassVerify.Verify(verifier, tablePos), 
			TUiGame.IReigns => IReignsVerify.Verify(verifier, tablePos), 
			TUiGame.IRenjuChess => IRenjuChessVerify.Verify(verifier, tablePos), 
			TUiGame.IRideFlyingCar => IRideFlyingCarVerify.Verify(verifier, tablePos), 
			TUiGame.ISceneInspection => ISceneInspectionVerify.Verify(verifier, tablePos), 
			TUiGame.ISheriffReasoning => ISheriffReasoningVerify.Verify(verifier, tablePos), 
			TUiGame.ISignalBreakGameplay => ISignalBreakGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.ISignalDevice => ISignalDeviceVerify.Verify(verifier, tablePos), 
			TUiGame.ISignalDevice2 => ISignalDevice2Verify.Verify(verifier, tablePos), 
			TUiGame.ISundialPuzzleGameplay => ISundialPuzzleGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.ITraceTracing => ITraceTracingVerify.Verify(verifier, tablePos), 
			TUiGame.ITuningStand => ITuningStandVerify.Verify(verifier, tablePos), 
			TUiGame.ITurntableConnectorUiGameplay => ITurntableConnectorUiGameplayVerify.Verify(verifier, tablePos), 
			TUiGame.IWriteLetter => IWriteLetterVerify.Verify(verifier, tablePos), 
			TUiGame.IWuWaGoGame => IWuWaGoGameVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
