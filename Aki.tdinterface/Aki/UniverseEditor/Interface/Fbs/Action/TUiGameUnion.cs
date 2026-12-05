using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TUiGameUnion
{
	public TUiGame Type { get; set; }

	public object Value { get; set; }

	public TUiGameUnion()
	{
		Type = TUiGame.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBrokenRockT AsIBrokenRock()
	{
		return As<IBrokenRockT>();
	}

	public static TUiGameUnion FromIBrokenRock(IBrokenRockT _ibrokenrock)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IBrokenRock,
			Value = _ibrokenrock
		};
	}

	public ICipherGameplayT AsICipherGameplay()
	{
		return As<ICipherGameplayT>();
	}

	public static TUiGameUnion FromICipherGameplay(ICipherGameplayT _iciphergameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ICipherGameplay,
			Value = _iciphergameplay
		};
	}

	public IDaemonHackT AsIDaemonHack()
	{
		return As<IDaemonHackT>();
	}

	public static TUiGameUnion FromIDaemonHack(IDaemonHackT _idaemonhack)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IDaemonHack,
			Value = _idaemonhack
		};
	}

	public IDaolingAuthenticationT AsIDaolingAuthentication()
	{
		return As<IDaolingAuthenticationT>();
	}

	public static TUiGameUnion FromIDaolingAuthentication(IDaolingAuthenticationT _idaolingauthentication)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IDaolingAuthentication,
			Value = _idaolingauthentication
		};
	}

	public IDartGameplayT AsIDartGameplay()
	{
		return As<IDartGameplayT>();
	}

	public static TUiGameUnion FromIDartGameplay(IDartGameplayT _idartgameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IDartGameplay,
			Value = _idartgameplay
		};
	}

	public IDollGrabT AsIDollGrab()
	{
		return As<IDollGrabT>();
	}

	public static TUiGameUnion FromIDollGrab(IDollGrabT _idollgrab)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IDollGrab,
			Value = _idollgrab
		};
	}

	public IDollGrabShowcaseT AsIDollGrabShowcase()
	{
		return As<IDollGrabShowcaseT>();
	}

	public static TUiGameUnion FromIDollGrabShowcase(IDollGrabShowcaseT _idollgrabshowcase)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IDollGrabShowcase,
			Value = _idollgrabshowcase
		};
	}

	public IDragActorT AsIDragActor()
	{
		return As<IDragActorT>();
	}

	public static TUiGameUnion FromIDragActor(IDragActorT _idragactor)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IDragActor,
			Value = _idragactor
		};
	}

	public IFindSunSpiritT AsIFindSunSpirit()
	{
		return As<IFindSunSpiritT>();
	}

	public static TUiGameUnion FromIFindSunSpirit(IFindSunSpiritT _ifindsunspirit)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IFindSunSpirit,
			Value = _ifindsunspirit
		};
	}

	public IFishingRouletteT AsIFishingRoulette()
	{
		return As<IFishingRouletteT>();
	}

	public static TUiGameUnion FromIFishingRoulette(IFishingRouletteT _ifishingroulette)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IFishingRoulette,
			Value = _ifishingroulette
		};
	}

	public IFlowerSeaEscapeT AsIFlowerSeaEscape()
	{
		return As<IFlowerSeaEscapeT>();
	}

	public static TUiGameUnion FromIFlowerSeaEscape(IFlowerSeaEscapeT _iflowerseaescape)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IFlowerSeaEscape,
			Value = _iflowerseaescape
		};
	}

	public IFrequencyDetectT AsIFrequencyDetect()
	{
		return As<IFrequencyDetectT>();
	}

	public static TUiGameUnion FromIFrequencyDetect(IFrequencyDetectT _ifrequencydetect)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IFrequencyDetect,
			Value = _ifrequencydetect
		};
	}

	public IFrequencyPaintT AsIFrequencyPaint()
	{
		return As<IFrequencyPaintT>();
	}

	public static TUiGameUnion FromIFrequencyPaint(IFrequencyPaintT _ifrequencypaint)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IFrequencyPaint,
			Value = _ifrequencypaint
		};
	}

	public IInstrumentQteGameplayT AsIInstrumentQteGameplay()
	{
		return As<IInstrumentQteGameplayT>();
	}

	public static TUiGameUnion FromIInstrumentQteGameplay(IInstrumentQteGameplayT _iinstrumentqtegameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IInstrumentQteGameplay,
			Value = _iinstrumentqtegameplay
		};
	}

	public IItemInspectionT AsIItemInspection()
	{
		return As<IItemInspectionT>();
	}

	public static TUiGameUnion FromIItemInspection(IItemInspectionT _iiteminspection)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IItemInspection,
			Value = _iiteminspection
		};
	}

	public ILifePointT AsILifePoint()
	{
		return As<ILifePointT>();
	}

	public static TUiGameUnion FromILifePoint(ILifePointT _ilifepoint)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ILifePoint,
			Value = _ilifepoint
		};
	}

	public IMorseCodeT AsIMorseCode()
	{
		return As<IMorseCodeT>();
	}

	public static TUiGameUnion FromIMorseCode(IMorseCodeT _imorsecode)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IMorseCode,
			Value = _imorsecode
		};
	}

	public IPlayPianoGameplayT AsIPlayPianoGameplay()
	{
		return As<IPlayPianoGameplayT>();
	}

	public static TUiGameUnion FromIPlayPianoGameplay(IPlayPianoGameplayT _iplaypianogameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IPlayPianoGameplay,
			Value = _iplaypianogameplay
		};
	}

	public IProjectionMachineT AsIProjectionMachine()
	{
		return As<IProjectionMachineT>();
	}

	public static TUiGameUnion FromIProjectionMachine(IProjectionMachineT _iprojectionmachine)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IProjectionMachine,
			Value = _iprojectionmachine
		};
	}

	public IProjectorPuzzleT AsIProjectorPuzzle()
	{
		return As<IProjectorPuzzleT>();
	}

	public static TUiGameUnion FromIProjectorPuzzle(IProjectorPuzzleT _iprojectorpuzzle)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IProjectorPuzzle,
			Value = _iprojectorpuzzle
		};
	}

	public IQteHourglassT AsIQteHourglass()
	{
		return As<IQteHourglassT>();
	}

	public static TUiGameUnion FromIQteHourglass(IQteHourglassT _iqtehourglass)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IQteHourglass,
			Value = _iqtehourglass
		};
	}

	public IReignsT AsIReigns()
	{
		return As<IReignsT>();
	}

	public static TUiGameUnion FromIReigns(IReignsT _ireigns)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IReigns,
			Value = _ireigns
		};
	}

	public IRenjuChessT AsIRenjuChess()
	{
		return As<IRenjuChessT>();
	}

	public static TUiGameUnion FromIRenjuChess(IRenjuChessT _irenjuchess)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IRenjuChess,
			Value = _irenjuchess
		};
	}

	public IRideFlyingCarT AsIRideFlyingCar()
	{
		return As<IRideFlyingCarT>();
	}

	public static TUiGameUnion FromIRideFlyingCar(IRideFlyingCarT _irideflyingcar)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IRideFlyingCar,
			Value = _irideflyingcar
		};
	}

	public ISceneInspectionT AsISceneInspection()
	{
		return As<ISceneInspectionT>();
	}

	public static TUiGameUnion FromISceneInspection(ISceneInspectionT _isceneinspection)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ISceneInspection,
			Value = _isceneinspection
		};
	}

	public ISheriffReasoningT AsISheriffReasoning()
	{
		return As<ISheriffReasoningT>();
	}

	public static TUiGameUnion FromISheriffReasoning(ISheriffReasoningT _isheriffreasoning)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ISheriffReasoning,
			Value = _isheriffreasoning
		};
	}

	public ISignalBreakGameplayT AsISignalBreakGameplay()
	{
		return As<ISignalBreakGameplayT>();
	}

	public static TUiGameUnion FromISignalBreakGameplay(ISignalBreakGameplayT _isignalbreakgameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ISignalBreakGameplay,
			Value = _isignalbreakgameplay
		};
	}

	public ISignalDeviceT AsISignalDevice()
	{
		return As<ISignalDeviceT>();
	}

	public static TUiGameUnion FromISignalDevice(ISignalDeviceT _isignaldevice)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ISignalDevice,
			Value = _isignaldevice
		};
	}

	public ISignalDevice2T AsISignalDevice2()
	{
		return As<ISignalDevice2T>();
	}

	public static TUiGameUnion FromISignalDevice2(ISignalDevice2T _isignaldevice2)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ISignalDevice2,
			Value = _isignaldevice2
		};
	}

	public ISundialPuzzleGameplayT AsISundialPuzzleGameplay()
	{
		return As<ISundialPuzzleGameplayT>();
	}

	public static TUiGameUnion FromISundialPuzzleGameplay(ISundialPuzzleGameplayT _isundialpuzzlegameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ISundialPuzzleGameplay,
			Value = _isundialpuzzlegameplay
		};
	}

	public ITraceTracingT AsITraceTracing()
	{
		return As<ITraceTracingT>();
	}

	public static TUiGameUnion FromITraceTracing(ITraceTracingT _itracetracing)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ITraceTracing,
			Value = _itracetracing
		};
	}

	public ITuningStandT AsITuningStand()
	{
		return As<ITuningStandT>();
	}

	public static TUiGameUnion FromITuningStand(ITuningStandT _ituningstand)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ITuningStand,
			Value = _ituningstand
		};
	}

	public ITurntableConnectorUiGameplayT AsITurntableConnectorUiGameplay()
	{
		return As<ITurntableConnectorUiGameplayT>();
	}

	public static TUiGameUnion FromITurntableConnectorUiGameplay(ITurntableConnectorUiGameplayT _iturntableconnectoruigameplay)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.ITurntableConnectorUiGameplay,
			Value = _iturntableconnectoruigameplay
		};
	}

	public IWriteLetterT AsIWriteLetter()
	{
		return As<IWriteLetterT>();
	}

	public static TUiGameUnion FromIWriteLetter(IWriteLetterT _iwriteletter)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IWriteLetter,
			Value = _iwriteletter
		};
	}

	public IWuWaGoGameT AsIWuWaGoGame()
	{
		return As<IWuWaGoGameT>();
	}

	public static TUiGameUnion FromIWuWaGoGame(IWuWaGoGameT _iwuwagogame)
	{
		return new TUiGameUnion
		{
			Type = TUiGame.IWuWaGoGame,
			Value = _iwuwagogame
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUiGameUnion _o)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUiGame.IBrokenRock => IBrokenRock.Pack(builder, _o.AsIBrokenRock()).Value, 
			TUiGame.ICipherGameplay => ICipherGameplay.Pack(builder, _o.AsICipherGameplay()).Value, 
			TUiGame.IDaemonHack => IDaemonHack.Pack(builder, _o.AsIDaemonHack()).Value, 
			TUiGame.IDaolingAuthentication => IDaolingAuthentication.Pack(builder, _o.AsIDaolingAuthentication()).Value, 
			TUiGame.IDartGameplay => IDartGameplay.Pack(builder, _o.AsIDartGameplay()).Value, 
			TUiGame.IDollGrab => IDollGrab.Pack(builder, _o.AsIDollGrab()).Value, 
			TUiGame.IDollGrabShowcase => IDollGrabShowcase.Pack(builder, _o.AsIDollGrabShowcase()).Value, 
			TUiGame.IDragActor => IDragActor.Pack(builder, _o.AsIDragActor()).Value, 
			TUiGame.IFindSunSpirit => IFindSunSpirit.Pack(builder, _o.AsIFindSunSpirit()).Value, 
			TUiGame.IFishingRoulette => IFishingRoulette.Pack(builder, _o.AsIFishingRoulette()).Value, 
			TUiGame.IFlowerSeaEscape => IFlowerSeaEscape.Pack(builder, _o.AsIFlowerSeaEscape()).Value, 
			TUiGame.IFrequencyDetect => IFrequencyDetect.Pack(builder, _o.AsIFrequencyDetect()).Value, 
			TUiGame.IFrequencyPaint => IFrequencyPaint.Pack(builder, _o.AsIFrequencyPaint()).Value, 
			TUiGame.IInstrumentQteGameplay => IInstrumentQteGameplay.Pack(builder, _o.AsIInstrumentQteGameplay()).Value, 
			TUiGame.IItemInspection => IItemInspection.Pack(builder, _o.AsIItemInspection()).Value, 
			TUiGame.ILifePoint => ILifePoint.Pack(builder, _o.AsILifePoint()).Value, 
			TUiGame.IMorseCode => IMorseCode.Pack(builder, _o.AsIMorseCode()).Value, 
			TUiGame.IPlayPianoGameplay => IPlayPianoGameplay.Pack(builder, _o.AsIPlayPianoGameplay()).Value, 
			TUiGame.IProjectionMachine => IProjectionMachine.Pack(builder, _o.AsIProjectionMachine()).Value, 
			TUiGame.IProjectorPuzzle => IProjectorPuzzle.Pack(builder, _o.AsIProjectorPuzzle()).Value, 
			TUiGame.IQteHourglass => IQteHourglass.Pack(builder, _o.AsIQteHourglass()).Value, 
			TUiGame.IReigns => IReigns.Pack(builder, _o.AsIReigns()).Value, 
			TUiGame.IRenjuChess => IRenjuChess.Pack(builder, _o.AsIRenjuChess()).Value, 
			TUiGame.IRideFlyingCar => IRideFlyingCar.Pack(builder, _o.AsIRideFlyingCar()).Value, 
			TUiGame.ISceneInspection => ISceneInspection.Pack(builder, _o.AsISceneInspection()).Value, 
			TUiGame.ISheriffReasoning => ISheriffReasoning.Pack(builder, _o.AsISheriffReasoning()).Value, 
			TUiGame.ISignalBreakGameplay => ISignalBreakGameplay.Pack(builder, _o.AsISignalBreakGameplay()).Value, 
			TUiGame.ISignalDevice => ISignalDevice.Pack(builder, _o.AsISignalDevice()).Value, 
			TUiGame.ISignalDevice2 => ISignalDevice2.Pack(builder, _o.AsISignalDevice2()).Value, 
			TUiGame.ISundialPuzzleGameplay => ISundialPuzzleGameplay.Pack(builder, _o.AsISundialPuzzleGameplay()).Value, 
			TUiGame.ITraceTracing => ITraceTracing.Pack(builder, _o.AsITraceTracing()).Value, 
			TUiGame.ITuningStand => ITuningStand.Pack(builder, _o.AsITuningStand()).Value, 
			TUiGame.ITurntableConnectorUiGameplay => ITurntableConnectorUiGameplay.Pack(builder, _o.AsITurntableConnectorUiGameplay()).Value, 
			TUiGame.IWriteLetter => IWriteLetter.Pack(builder, _o.AsIWriteLetter()).Value, 
			TUiGame.IWuWaGoGame => IWuWaGoGame.Pack(builder, _o.AsIWuWaGoGame()).Value, 
			_ => 0, 
		};
	}
}
