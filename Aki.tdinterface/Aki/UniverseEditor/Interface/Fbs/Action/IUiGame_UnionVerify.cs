using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IUiGame_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUiGame_Union)typeId switch
		{
			IUiGame_Union.IUiGame => IUiGameVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IReigns => IReignsVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IFindSunSpirit => IFindSunSpiritVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IDollGrab => IDollGrabVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IDollGrabShowcase => IDollGrabShowcaseVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IDaemonHack => IDaemonHackVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IProjectionMachine => IProjectionMachineVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IItemInspection => IItemInspectionVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ICipherGameplay => ICipherGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ISignalBreakGameplay => ISignalBreakGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ISundialPuzzleGameplay => ISundialPuzzleGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ISignalDevice => ISignalDeviceVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ISignalDevice2 => ISignalDevice2Verify.Verify(verifier, tablePos), 
			IUiGame_Union.IMorseCode => IMorseCodeVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IRenjuChess => IRenjuChessVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IProjectorPuzzle => IProjectorPuzzleVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ILifePoint => ILifePointVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IBrokenRock => IBrokenRockVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IFlowerSeaEscape => IFlowerSeaEscapeVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IRideFlyingCar => IRideFlyingCarVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IFrequencyPaint => IFrequencyPaintVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IFrequencyDetect => IFrequencyDetectVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ITurntableConnectorUiGameplay => ITurntableConnectorUiGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IFishingRoulette => IFishingRouletteVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IDaolingAuthentication => IDaolingAuthenticationVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IDragActor => IDragActorVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IWuWaGoGame => IWuWaGoGameVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IWriteLetter => IWriteLetterVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IQteHourglass => IQteHourglassVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IInstrumentQteGameplay => IInstrumentQteGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IPlayPianoGameplay => IPlayPianoGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.IDartGameplay => IDartGameplayVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ISceneInspection => ISceneInspectionVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ITuningStand => ITuningStandVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ITraceTracing => ITraceTracingVerify.Verify(verifier, tablePos), 
			IUiGame_Union.ISheriffReasoning => ISheriffReasoningVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
