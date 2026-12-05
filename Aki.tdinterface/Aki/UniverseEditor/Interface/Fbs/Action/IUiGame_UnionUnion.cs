using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiGame_UnionUnion
{
	public IUiGame_Union Type { get; set; }

	public object Value { get; set; }

	public IUiGame_UnionUnion()
	{
		Type = IUiGame_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUiGameT AsIUiGame()
	{
		return As<IUiGameT>();
	}

	public static IUiGame_UnionUnion FromIUiGame(IUiGameT _iuigame)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IUiGame,
			Value = _iuigame
		};
	}

	public IReignsT AsIReigns()
	{
		return As<IReignsT>();
	}

	public static IUiGame_UnionUnion FromIReigns(IReignsT _ireigns)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IReigns,
			Value = _ireigns
		};
	}

	public IFindSunSpiritT AsIFindSunSpirit()
	{
		return As<IFindSunSpiritT>();
	}

	public static IUiGame_UnionUnion FromIFindSunSpirit(IFindSunSpiritT _ifindsunspirit)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IFindSunSpirit,
			Value = _ifindsunspirit
		};
	}

	public IDollGrabT AsIDollGrab()
	{
		return As<IDollGrabT>();
	}

	public static IUiGame_UnionUnion FromIDollGrab(IDollGrabT _idollgrab)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IDollGrab,
			Value = _idollgrab
		};
	}

	public IDollGrabShowcaseT AsIDollGrabShowcase()
	{
		return As<IDollGrabShowcaseT>();
	}

	public static IUiGame_UnionUnion FromIDollGrabShowcase(IDollGrabShowcaseT _idollgrabshowcase)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IDollGrabShowcase,
			Value = _idollgrabshowcase
		};
	}

	public IDaemonHackT AsIDaemonHack()
	{
		return As<IDaemonHackT>();
	}

	public static IUiGame_UnionUnion FromIDaemonHack(IDaemonHackT _idaemonhack)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IDaemonHack,
			Value = _idaemonhack
		};
	}

	public IProjectionMachineT AsIProjectionMachine()
	{
		return As<IProjectionMachineT>();
	}

	public static IUiGame_UnionUnion FromIProjectionMachine(IProjectionMachineT _iprojectionmachine)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IProjectionMachine,
			Value = _iprojectionmachine
		};
	}

	public IItemInspectionT AsIItemInspection()
	{
		return As<IItemInspectionT>();
	}

	public static IUiGame_UnionUnion FromIItemInspection(IItemInspectionT _iiteminspection)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IItemInspection,
			Value = _iiteminspection
		};
	}

	public ICipherGameplayT AsICipherGameplay()
	{
		return As<ICipherGameplayT>();
	}

	public static IUiGame_UnionUnion FromICipherGameplay(ICipherGameplayT _iciphergameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ICipherGameplay,
			Value = _iciphergameplay
		};
	}

	public ISignalBreakGameplayT AsISignalBreakGameplay()
	{
		return As<ISignalBreakGameplayT>();
	}

	public static IUiGame_UnionUnion FromISignalBreakGameplay(ISignalBreakGameplayT _isignalbreakgameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ISignalBreakGameplay,
			Value = _isignalbreakgameplay
		};
	}

	public ISundialPuzzleGameplayT AsISundialPuzzleGameplay()
	{
		return As<ISundialPuzzleGameplayT>();
	}

	public static IUiGame_UnionUnion FromISundialPuzzleGameplay(ISundialPuzzleGameplayT _isundialpuzzlegameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ISundialPuzzleGameplay,
			Value = _isundialpuzzlegameplay
		};
	}

	public ISignalDeviceT AsISignalDevice()
	{
		return As<ISignalDeviceT>();
	}

	public static IUiGame_UnionUnion FromISignalDevice(ISignalDeviceT _isignaldevice)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ISignalDevice,
			Value = _isignaldevice
		};
	}

	public ISignalDevice2T AsISignalDevice2()
	{
		return As<ISignalDevice2T>();
	}

	public static IUiGame_UnionUnion FromISignalDevice2(ISignalDevice2T _isignaldevice2)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ISignalDevice2,
			Value = _isignaldevice2
		};
	}

	public IMorseCodeT AsIMorseCode()
	{
		return As<IMorseCodeT>();
	}

	public static IUiGame_UnionUnion FromIMorseCode(IMorseCodeT _imorsecode)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IMorseCode,
			Value = _imorsecode
		};
	}

	public IRenjuChessT AsIRenjuChess()
	{
		return As<IRenjuChessT>();
	}

	public static IUiGame_UnionUnion FromIRenjuChess(IRenjuChessT _irenjuchess)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IRenjuChess,
			Value = _irenjuchess
		};
	}

	public IProjectorPuzzleT AsIProjectorPuzzle()
	{
		return As<IProjectorPuzzleT>();
	}

	public static IUiGame_UnionUnion FromIProjectorPuzzle(IProjectorPuzzleT _iprojectorpuzzle)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IProjectorPuzzle,
			Value = _iprojectorpuzzle
		};
	}

	public ILifePointT AsILifePoint()
	{
		return As<ILifePointT>();
	}

	public static IUiGame_UnionUnion FromILifePoint(ILifePointT _ilifepoint)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ILifePoint,
			Value = _ilifepoint
		};
	}

	public IBrokenRockT AsIBrokenRock()
	{
		return As<IBrokenRockT>();
	}

	public static IUiGame_UnionUnion FromIBrokenRock(IBrokenRockT _ibrokenrock)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IBrokenRock,
			Value = _ibrokenrock
		};
	}

	public IFlowerSeaEscapeT AsIFlowerSeaEscape()
	{
		return As<IFlowerSeaEscapeT>();
	}

	public static IUiGame_UnionUnion FromIFlowerSeaEscape(IFlowerSeaEscapeT _iflowerseaescape)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IFlowerSeaEscape,
			Value = _iflowerseaescape
		};
	}

	public IRideFlyingCarT AsIRideFlyingCar()
	{
		return As<IRideFlyingCarT>();
	}

	public static IUiGame_UnionUnion FromIRideFlyingCar(IRideFlyingCarT _irideflyingcar)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IRideFlyingCar,
			Value = _irideflyingcar
		};
	}

	public IFrequencyPaintT AsIFrequencyPaint()
	{
		return As<IFrequencyPaintT>();
	}

	public static IUiGame_UnionUnion FromIFrequencyPaint(IFrequencyPaintT _ifrequencypaint)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IFrequencyPaint,
			Value = _ifrequencypaint
		};
	}

	public IFrequencyDetectT AsIFrequencyDetect()
	{
		return As<IFrequencyDetectT>();
	}

	public static IUiGame_UnionUnion FromIFrequencyDetect(IFrequencyDetectT _ifrequencydetect)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IFrequencyDetect,
			Value = _ifrequencydetect
		};
	}

	public ITurntableConnectorUiGameplayT AsITurntableConnectorUiGameplay()
	{
		return As<ITurntableConnectorUiGameplayT>();
	}

	public static IUiGame_UnionUnion FromITurntableConnectorUiGameplay(ITurntableConnectorUiGameplayT _iturntableconnectoruigameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ITurntableConnectorUiGameplay,
			Value = _iturntableconnectoruigameplay
		};
	}

	public IFishingRouletteT AsIFishingRoulette()
	{
		return As<IFishingRouletteT>();
	}

	public static IUiGame_UnionUnion FromIFishingRoulette(IFishingRouletteT _ifishingroulette)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IFishingRoulette,
			Value = _ifishingroulette
		};
	}

	public IDaolingAuthenticationT AsIDaolingAuthentication()
	{
		return As<IDaolingAuthenticationT>();
	}

	public static IUiGame_UnionUnion FromIDaolingAuthentication(IDaolingAuthenticationT _idaolingauthentication)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IDaolingAuthentication,
			Value = _idaolingauthentication
		};
	}

	public IDragActorT AsIDragActor()
	{
		return As<IDragActorT>();
	}

	public static IUiGame_UnionUnion FromIDragActor(IDragActorT _idragactor)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IDragActor,
			Value = _idragactor
		};
	}

	public IWuWaGoGameT AsIWuWaGoGame()
	{
		return As<IWuWaGoGameT>();
	}

	public static IUiGame_UnionUnion FromIWuWaGoGame(IWuWaGoGameT _iwuwagogame)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IWuWaGoGame,
			Value = _iwuwagogame
		};
	}

	public IWriteLetterT AsIWriteLetter()
	{
		return As<IWriteLetterT>();
	}

	public static IUiGame_UnionUnion FromIWriteLetter(IWriteLetterT _iwriteletter)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IWriteLetter,
			Value = _iwriteletter
		};
	}

	public IQteHourglassT AsIQteHourglass()
	{
		return As<IQteHourglassT>();
	}

	public static IUiGame_UnionUnion FromIQteHourglass(IQteHourglassT _iqtehourglass)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IQteHourglass,
			Value = _iqtehourglass
		};
	}

	public IInstrumentQteGameplayT AsIInstrumentQteGameplay()
	{
		return As<IInstrumentQteGameplayT>();
	}

	public static IUiGame_UnionUnion FromIInstrumentQteGameplay(IInstrumentQteGameplayT _iinstrumentqtegameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IInstrumentQteGameplay,
			Value = _iinstrumentqtegameplay
		};
	}

	public IPlayPianoGameplayT AsIPlayPianoGameplay()
	{
		return As<IPlayPianoGameplayT>();
	}

	public static IUiGame_UnionUnion FromIPlayPianoGameplay(IPlayPianoGameplayT _iplaypianogameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IPlayPianoGameplay,
			Value = _iplaypianogameplay
		};
	}

	public IDartGameplayT AsIDartGameplay()
	{
		return As<IDartGameplayT>();
	}

	public static IUiGame_UnionUnion FromIDartGameplay(IDartGameplayT _idartgameplay)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.IDartGameplay,
			Value = _idartgameplay
		};
	}

	public ISceneInspectionT AsISceneInspection()
	{
		return As<ISceneInspectionT>();
	}

	public static IUiGame_UnionUnion FromISceneInspection(ISceneInspectionT _isceneinspection)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ISceneInspection,
			Value = _isceneinspection
		};
	}

	public ITuningStandT AsITuningStand()
	{
		return As<ITuningStandT>();
	}

	public static IUiGame_UnionUnion FromITuningStand(ITuningStandT _ituningstand)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ITuningStand,
			Value = _ituningstand
		};
	}

	public ITraceTracingT AsITraceTracing()
	{
		return As<ITraceTracingT>();
	}

	public static IUiGame_UnionUnion FromITraceTracing(ITraceTracingT _itracetracing)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ITraceTracing,
			Value = _itracetracing
		};
	}

	public ISheriffReasoningT AsISheriffReasoning()
	{
		return As<ISheriffReasoningT>();
	}

	public static IUiGame_UnionUnion FromISheriffReasoning(ISheriffReasoningT _isheriffreasoning)
	{
		return new IUiGame_UnionUnion
		{
			Type = IUiGame_Union.ISheriffReasoning,
			Value = _isheriffreasoning
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUiGame_UnionUnion _o)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUiGame_Union.IUiGame => IUiGame.Pack(builder, _o.AsIUiGame()).Value, 
			IUiGame_Union.IReigns => IReigns.Pack(builder, _o.AsIReigns()).Value, 
			IUiGame_Union.IFindSunSpirit => IFindSunSpirit.Pack(builder, _o.AsIFindSunSpirit()).Value, 
			IUiGame_Union.IDollGrab => IDollGrab.Pack(builder, _o.AsIDollGrab()).Value, 
			IUiGame_Union.IDollGrabShowcase => IDollGrabShowcase.Pack(builder, _o.AsIDollGrabShowcase()).Value, 
			IUiGame_Union.IDaemonHack => IDaemonHack.Pack(builder, _o.AsIDaemonHack()).Value, 
			IUiGame_Union.IProjectionMachine => IProjectionMachine.Pack(builder, _o.AsIProjectionMachine()).Value, 
			IUiGame_Union.IItemInspection => IItemInspection.Pack(builder, _o.AsIItemInspection()).Value, 
			IUiGame_Union.ICipherGameplay => ICipherGameplay.Pack(builder, _o.AsICipherGameplay()).Value, 
			IUiGame_Union.ISignalBreakGameplay => ISignalBreakGameplay.Pack(builder, _o.AsISignalBreakGameplay()).Value, 
			IUiGame_Union.ISundialPuzzleGameplay => ISundialPuzzleGameplay.Pack(builder, _o.AsISundialPuzzleGameplay()).Value, 
			IUiGame_Union.ISignalDevice => ISignalDevice.Pack(builder, _o.AsISignalDevice()).Value, 
			IUiGame_Union.ISignalDevice2 => ISignalDevice2.Pack(builder, _o.AsISignalDevice2()).Value, 
			IUiGame_Union.IMorseCode => IMorseCode.Pack(builder, _o.AsIMorseCode()).Value, 
			IUiGame_Union.IRenjuChess => IRenjuChess.Pack(builder, _o.AsIRenjuChess()).Value, 
			IUiGame_Union.IProjectorPuzzle => IProjectorPuzzle.Pack(builder, _o.AsIProjectorPuzzle()).Value, 
			IUiGame_Union.ILifePoint => ILifePoint.Pack(builder, _o.AsILifePoint()).Value, 
			IUiGame_Union.IBrokenRock => IBrokenRock.Pack(builder, _o.AsIBrokenRock()).Value, 
			IUiGame_Union.IFlowerSeaEscape => IFlowerSeaEscape.Pack(builder, _o.AsIFlowerSeaEscape()).Value, 
			IUiGame_Union.IRideFlyingCar => IRideFlyingCar.Pack(builder, _o.AsIRideFlyingCar()).Value, 
			IUiGame_Union.IFrequencyPaint => IFrequencyPaint.Pack(builder, _o.AsIFrequencyPaint()).Value, 
			IUiGame_Union.IFrequencyDetect => IFrequencyDetect.Pack(builder, _o.AsIFrequencyDetect()).Value, 
			IUiGame_Union.ITurntableConnectorUiGameplay => ITurntableConnectorUiGameplay.Pack(builder, _o.AsITurntableConnectorUiGameplay()).Value, 
			IUiGame_Union.IFishingRoulette => IFishingRoulette.Pack(builder, _o.AsIFishingRoulette()).Value, 
			IUiGame_Union.IDaolingAuthentication => IDaolingAuthentication.Pack(builder, _o.AsIDaolingAuthentication()).Value, 
			IUiGame_Union.IDragActor => IDragActor.Pack(builder, _o.AsIDragActor()).Value, 
			IUiGame_Union.IWuWaGoGame => IWuWaGoGame.Pack(builder, _o.AsIWuWaGoGame()).Value, 
			IUiGame_Union.IWriteLetter => IWriteLetter.Pack(builder, _o.AsIWriteLetter()).Value, 
			IUiGame_Union.IQteHourglass => IQteHourglass.Pack(builder, _o.AsIQteHourglass()).Value, 
			IUiGame_Union.IInstrumentQteGameplay => IInstrumentQteGameplay.Pack(builder, _o.AsIInstrumentQteGameplay()).Value, 
			IUiGame_Union.IPlayPianoGameplay => IPlayPianoGameplay.Pack(builder, _o.AsIPlayPianoGameplay()).Value, 
			IUiGame_Union.IDartGameplay => IDartGameplay.Pack(builder, _o.AsIDartGameplay()).Value, 
			IUiGame_Union.ISceneInspection => ISceneInspection.Pack(builder, _o.AsISceneInspection()).Value, 
			IUiGame_Union.ITuningStand => ITuningStand.Pack(builder, _o.AsITuningStand()).Value, 
			IUiGame_Union.ITraceTracing => ITraceTracing.Pack(builder, _o.AsITraceTracing()).Value, 
			IUiGame_Union.ISheriffReasoning => ISheriffReasoning.Pack(builder, _o.AsISheriffReasoning()).Value, 
			_ => 0, 
		};
	}
}
