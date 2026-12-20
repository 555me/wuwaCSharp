using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSimpleGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TUiGame GameplayConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TUiGame.NONE;
			}
			return (TUiGame)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string FinishSendSelfEvent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FailSendSelfEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static IOpenSimpleGameplay GetRootAsIOpenSimpleGameplay(ByteBuffer _bb)
	{
		return GetRootAsIOpenSimpleGameplay(_bb, default);
	}

	public static IOpenSimpleGameplay GetRootAsIOpenSimpleGameplay(ByteBuffer _bb, IOpenSimpleGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSimpleGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GameplayConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBrokenRock GameplayConfigAsIBrokenRock()
	{
		return this.GameplayConfig<IBrokenRock>().Value;
	}

	public ICipherGameplay GameplayConfigAsICipherGameplay()
	{
		return this.GameplayConfig<ICipherGameplay>().Value;
	}

	public IDaemonHack GameplayConfigAsIDaemonHack()
	{
		return this.GameplayConfig<IDaemonHack>().Value;
	}

	public IDaolingAuthentication GameplayConfigAsIDaolingAuthentication()
	{
		return this.GameplayConfig<IDaolingAuthentication>().Value;
	}

	public IDartGameplay GameplayConfigAsIDartGameplay()
	{
		return this.GameplayConfig<IDartGameplay>().Value;
	}

	public IDollGrab GameplayConfigAsIDollGrab()
	{
		return this.GameplayConfig<IDollGrab>().Value;
	}

	public IDollGrabShowcase GameplayConfigAsIDollGrabShowcase()
	{
		return this.GameplayConfig<IDollGrabShowcase>().Value;
	}

	public IDragActor GameplayConfigAsIDragActor()
	{
		return this.GameplayConfig<IDragActor>().Value;
	}

	public IFindSunSpirit GameplayConfigAsIFindSunSpirit()
	{
		return this.GameplayConfig<IFindSunSpirit>().Value;
	}

	public IFishingRoulette GameplayConfigAsIFishingRoulette()
	{
		return this.GameplayConfig<IFishingRoulette>().Value;
	}

	public IFlowerSeaEscape GameplayConfigAsIFlowerSeaEscape()
	{
		return this.GameplayConfig<IFlowerSeaEscape>().Value;
	}

	public IFrequencyDetect GameplayConfigAsIFrequencyDetect()
	{
		return this.GameplayConfig<IFrequencyDetect>().Value;
	}

	public IFrequencyPaint GameplayConfigAsIFrequencyPaint()
	{
		return this.GameplayConfig<IFrequencyPaint>().Value;
	}

	public IFrequencyPaintPhoto GameplayConfigAsIFrequencyPaintPhoto()
	{
		return this.GameplayConfig<IFrequencyPaintPhoto>().Value;
	}

	public IGridPaintingGameplay GameplayConfigAsIGridPaintingGameplay()
	{
		return this.GameplayConfig<IGridPaintingGameplay>().Value;
	}

	public IInstrumentQteGameplay GameplayConfigAsIInstrumentQteGameplay()
	{
		return this.GameplayConfig<IInstrumentQteGameplay>().Value;
	}

	public IItemInspection GameplayConfigAsIItemInspection()
	{
		return this.GameplayConfig<IItemInspection>().Value;
	}

	public ILifePoint GameplayConfigAsILifePoint()
	{
		return this.GameplayConfig<ILifePoint>().Value;
	}

	public IMechaRailParkourGameplay GameplayConfigAsIMechaRailParkourGameplay()
	{
		return this.GameplayConfig<IMechaRailParkourGameplay>().Value;
	}

	public IMorseCode GameplayConfigAsIMorseCode()
	{
		return this.GameplayConfig<IMorseCode>().Value;
	}

	public IPlayPianoGameplay GameplayConfigAsIPlayPianoGameplay()
	{
		return this.GameplayConfig<IPlayPianoGameplay>().Value;
	}

	public IProjectionMachine GameplayConfigAsIProjectionMachine()
	{
		return this.GameplayConfig<IProjectionMachine>().Value;
	}

	public IProjectorPuzzle GameplayConfigAsIProjectorPuzzle()
	{
		return this.GameplayConfig<IProjectorPuzzle>().Value;
	}

	public IQteHourglass GameplayConfigAsIQteHourglass()
	{
		return this.GameplayConfig<IQteHourglass>().Value;
	}

	public IReigns GameplayConfigAsIReigns()
	{
		return this.GameplayConfig<IReigns>().Value;
	}

	public IRenjuChess GameplayConfigAsIRenjuChess()
	{
		return this.GameplayConfig<IRenjuChess>().Value;
	}

	public IRideFlyingCar GameplayConfigAsIRideFlyingCar()
	{
		return this.GameplayConfig<IRideFlyingCar>().Value;
	}

	public ISceneInspection GameplayConfigAsISceneInspection()
	{
		return this.GameplayConfig<ISceneInspection>().Value;
	}

	public ISheriffReasoning GameplayConfigAsISheriffReasoning()
	{
		return this.GameplayConfig<ISheriffReasoning>().Value;
	}

	public ISignalBreakGameplay GameplayConfigAsISignalBreakGameplay()
	{
		return this.GameplayConfig<ISignalBreakGameplay>().Value;
	}

	public ISignalDevice GameplayConfigAsISignalDevice()
	{
		return this.GameplayConfig<ISignalDevice>().Value;
	}

	public ISignalDevice2 GameplayConfigAsISignalDevice2()
	{
		return this.GameplayConfig<ISignalDevice2>().Value;
	}

	public ISundialPuzzleGameplay GameplayConfigAsISundialPuzzleGameplay()
	{
		return this.GameplayConfig<ISundialPuzzleGameplay>().Value;
	}

	public ITraceTracing GameplayConfigAsITraceTracing()
	{
		return this.GameplayConfig<ITraceTracing>().Value;
	}

	public ITuningStand GameplayConfigAsITuningStand()
	{
		return this.GameplayConfig<ITuningStand>().Value;
	}

	public ITurntableConnectorUiGameplay GameplayConfigAsITurntableConnectorUiGameplay()
	{
		return this.GameplayConfig<ITurntableConnectorUiGameplay>().Value;
	}

	public IWriteLetter GameplayConfigAsIWriteLetter()
	{
		return this.GameplayConfig<IWriteLetter>().Value;
	}

	public IWuWaGoGame GameplayConfigAsIWuWaGoGame()
	{
		return this.GameplayConfig<IWuWaGoGame>().Value;
	}
}
