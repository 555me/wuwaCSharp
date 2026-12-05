using System;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetFinishSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetFinishSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetFailSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetFailSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IOpenSimpleGameplay> CreateIOpenSimpleGameplay(FlatBufferBuilder builder, TUiGame GameplayConfig_type = TUiGame.NONE, int GameplayConfigOffset = 0, StringOffset FinishSendSelfEventOffset = default(StringOffset), StringOffset FailSendSelfEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFailSendSelfEvent(builder, FailSendSelfEventOffset);
		AddFinishSendSelfEvent(builder, FinishSendSelfEventOffset);
		AddGameplayConfig(builder, GameplayConfigOffset);
		AddGameplayConfigType(builder, GameplayConfig_type);
		return EndIOpenSimpleGameplay(builder);
	}

	public static void StartIOpenSimpleGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddGameplayConfigType(FlatBufferBuilder builder, TUiGame gameplayConfigType)
	{
		builder.AddByte(0, (byte)gameplayConfigType, (byte)0);
	}

	public static void AddGameplayConfig(FlatBufferBuilder builder, int gameplayConfigOffset)
	{
		builder.AddOffset(1, gameplayConfigOffset, 0);
	}

	public static void AddFinishSendSelfEvent(FlatBufferBuilder builder, StringOffset finishSendSelfEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, finishSendSelfEventOffset.Value, 0);
	}

	public static void AddFailSendSelfEvent(FlatBufferBuilder builder, StringOffset failSendSelfEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, failSendSelfEventOffset.Value, 0);
	}

	public static Offset<IOpenSimpleGameplay> EndIOpenSimpleGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenSimpleGameplay>(builder.EndTable());
	}

	public IOpenSimpleGameplayT UnPack()
	{
		IOpenSimpleGameplayT openSimpleGameplayT = new IOpenSimpleGameplayT();
		UnPackTo(openSimpleGameplayT);
		return openSimpleGameplayT;
	}

	public void UnPackTo(IOpenSimpleGameplayT _o)
	{
		_o.GameplayConfig = new TUiGameUnion();
		_o.GameplayConfig.Type = GameplayConfigType;
		switch (GameplayConfigType)
		{
		case TUiGame.IBrokenRock:
			_o.GameplayConfig.Value = (this.GameplayConfig<IBrokenRock>().HasValue ? this.GameplayConfig<IBrokenRock>().Value.UnPack() : null);
			break;
		case TUiGame.ICipherGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<ICipherGameplay>().HasValue ? this.GameplayConfig<ICipherGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.IDaemonHack:
			_o.GameplayConfig.Value = (this.GameplayConfig<IDaemonHack>().HasValue ? this.GameplayConfig<IDaemonHack>().Value.UnPack() : null);
			break;
		case TUiGame.IDaolingAuthentication:
			_o.GameplayConfig.Value = (this.GameplayConfig<IDaolingAuthentication>().HasValue ? this.GameplayConfig<IDaolingAuthentication>().Value.UnPack() : null);
			break;
		case TUiGame.IDartGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<IDartGameplay>().HasValue ? this.GameplayConfig<IDartGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.IDollGrab:
			_o.GameplayConfig.Value = (this.GameplayConfig<IDollGrab>().HasValue ? this.GameplayConfig<IDollGrab>().Value.UnPack() : null);
			break;
		case TUiGame.IDollGrabShowcase:
			_o.GameplayConfig.Value = (this.GameplayConfig<IDollGrabShowcase>().HasValue ? this.GameplayConfig<IDollGrabShowcase>().Value.UnPack() : null);
			break;
		case TUiGame.IDragActor:
			_o.GameplayConfig.Value = (this.GameplayConfig<IDragActor>().HasValue ? this.GameplayConfig<IDragActor>().Value.UnPack() : null);
			break;
		case TUiGame.IFindSunSpirit:
			_o.GameplayConfig.Value = (this.GameplayConfig<IFindSunSpirit>().HasValue ? this.GameplayConfig<IFindSunSpirit>().Value.UnPack() : null);
			break;
		case TUiGame.IFishingRoulette:
			_o.GameplayConfig.Value = (this.GameplayConfig<IFishingRoulette>().HasValue ? this.GameplayConfig<IFishingRoulette>().Value.UnPack() : null);
			break;
		case TUiGame.IFlowerSeaEscape:
			_o.GameplayConfig.Value = (this.GameplayConfig<IFlowerSeaEscape>().HasValue ? this.GameplayConfig<IFlowerSeaEscape>().Value.UnPack() : null);
			break;
		case TUiGame.IFrequencyDetect:
			_o.GameplayConfig.Value = (this.GameplayConfig<IFrequencyDetect>().HasValue ? this.GameplayConfig<IFrequencyDetect>().Value.UnPack() : null);
			break;
		case TUiGame.IFrequencyPaint:
			_o.GameplayConfig.Value = (this.GameplayConfig<IFrequencyPaint>().HasValue ? this.GameplayConfig<IFrequencyPaint>().Value.UnPack() : null);
			break;
		case TUiGame.IInstrumentQteGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<IInstrumentQteGameplay>().HasValue ? this.GameplayConfig<IInstrumentQteGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.IItemInspection:
			_o.GameplayConfig.Value = (this.GameplayConfig<IItemInspection>().HasValue ? this.GameplayConfig<IItemInspection>().Value.UnPack() : null);
			break;
		case TUiGame.ILifePoint:
			_o.GameplayConfig.Value = (this.GameplayConfig<ILifePoint>().HasValue ? this.GameplayConfig<ILifePoint>().Value.UnPack() : null);
			break;
		case TUiGame.IMorseCode:
			_o.GameplayConfig.Value = (this.GameplayConfig<IMorseCode>().HasValue ? this.GameplayConfig<IMorseCode>().Value.UnPack() : null);
			break;
		case TUiGame.IPlayPianoGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<IPlayPianoGameplay>().HasValue ? this.GameplayConfig<IPlayPianoGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.IProjectionMachine:
			_o.GameplayConfig.Value = (this.GameplayConfig<IProjectionMachine>().HasValue ? this.GameplayConfig<IProjectionMachine>().Value.UnPack() : null);
			break;
		case TUiGame.IProjectorPuzzle:
			_o.GameplayConfig.Value = (this.GameplayConfig<IProjectorPuzzle>().HasValue ? this.GameplayConfig<IProjectorPuzzle>().Value.UnPack() : null);
			break;
		case TUiGame.IQteHourglass:
			_o.GameplayConfig.Value = (this.GameplayConfig<IQteHourglass>().HasValue ? this.GameplayConfig<IQteHourglass>().Value.UnPack() : null);
			break;
		case TUiGame.IReigns:
			_o.GameplayConfig.Value = (this.GameplayConfig<IReigns>().HasValue ? this.GameplayConfig<IReigns>().Value.UnPack() : null);
			break;
		case TUiGame.IRenjuChess:
			_o.GameplayConfig.Value = (this.GameplayConfig<IRenjuChess>().HasValue ? this.GameplayConfig<IRenjuChess>().Value.UnPack() : null);
			break;
		case TUiGame.IRideFlyingCar:
			_o.GameplayConfig.Value = (this.GameplayConfig<IRideFlyingCar>().HasValue ? this.GameplayConfig<IRideFlyingCar>().Value.UnPack() : null);
			break;
		case TUiGame.ISceneInspection:
			_o.GameplayConfig.Value = (this.GameplayConfig<ISceneInspection>().HasValue ? this.GameplayConfig<ISceneInspection>().Value.UnPack() : null);
			break;
		case TUiGame.ISheriffReasoning:
			_o.GameplayConfig.Value = (this.GameplayConfig<ISheriffReasoning>().HasValue ? this.GameplayConfig<ISheriffReasoning>().Value.UnPack() : null);
			break;
		case TUiGame.ISignalBreakGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<ISignalBreakGameplay>().HasValue ? this.GameplayConfig<ISignalBreakGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.ISignalDevice:
			_o.GameplayConfig.Value = (this.GameplayConfig<ISignalDevice>().HasValue ? this.GameplayConfig<ISignalDevice>().Value.UnPack() : null);
			break;
		case TUiGame.ISignalDevice2:
			_o.GameplayConfig.Value = (this.GameplayConfig<ISignalDevice2>().HasValue ? this.GameplayConfig<ISignalDevice2>().Value.UnPack() : null);
			break;
		case TUiGame.ISundialPuzzleGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<ISundialPuzzleGameplay>().HasValue ? this.GameplayConfig<ISundialPuzzleGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.ITraceTracing:
			_o.GameplayConfig.Value = (this.GameplayConfig<ITraceTracing>().HasValue ? this.GameplayConfig<ITraceTracing>().Value.UnPack() : null);
			break;
		case TUiGame.ITuningStand:
			_o.GameplayConfig.Value = (this.GameplayConfig<ITuningStand>().HasValue ? this.GameplayConfig<ITuningStand>().Value.UnPack() : null);
			break;
		case TUiGame.ITurntableConnectorUiGameplay:
			_o.GameplayConfig.Value = (this.GameplayConfig<ITurntableConnectorUiGameplay>().HasValue ? this.GameplayConfig<ITurntableConnectorUiGameplay>().Value.UnPack() : null);
			break;
		case TUiGame.IWriteLetter:
			_o.GameplayConfig.Value = (this.GameplayConfig<IWriteLetter>().HasValue ? this.GameplayConfig<IWriteLetter>().Value.UnPack() : null);
			break;
		case TUiGame.IWuWaGoGame:
			_o.GameplayConfig.Value = (this.GameplayConfig<IWuWaGoGame>().HasValue ? this.GameplayConfig<IWuWaGoGame>().Value.UnPack() : null);
			break;
		}
		_o.FinishSendSelfEvent = FinishSendSelfEvent;
		_o.FailSendSelfEvent = FailSendSelfEvent;
	}

	public static Offset<IOpenSimpleGameplay> Pack(FlatBufferBuilder builder, IOpenSimpleGameplayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TUiGame gameplayConfig_type = ((_o.GameplayConfig != null) ? _o.GameplayConfig.Type : TUiGame.NONE);
		int gameplayConfigOffset = ((_o.GameplayConfig != null) ? TUiGameUnion.Pack(builder, _o.GameplayConfig) : 0);
		StringOffset finishSendSelfEventOffset = ((_o.FinishSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.FinishSendSelfEvent));
		StringOffset failSendSelfEventOffset = ((_o.FailSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.FailSendSelfEvent));
		return CreateIOpenSimpleGameplay(builder, gameplayConfig_type, gameplayConfigOffset, finishSendSelfEventOffset, failSendSelfEventOffset);
	}
}
