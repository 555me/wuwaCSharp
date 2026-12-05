using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckUiGameQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GameplayConfigsTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GameplayConfigsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckUiGameQuestCondition GetRootAsICheckUiGameQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckUiGameQuestCondition(_bb, default);
	}

	public static ICheckUiGameQuestCondition GetRootAsICheckUiGameQuestCondition(ByteBuffer _bb, ICheckUiGameQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckUiGameQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TUiGame GameplayConfigsType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TUiGame.NONE;
		}
		return (TUiGame)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TUiGame> GetGameplayConfigsTypeBytes()
	{
		return __p.__vector_as_span<TUiGame>(8, 1);
	}

	public TUiGame[] GetGameplayConfigsTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TUiGame[] array = new TUiGame[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TUiGame)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? GameplayConfigs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICheckUiGameQuestCondition> CreateICheckUiGameQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), VectorOffset GameplayConfigs_typeOffset = default(VectorOffset), VectorOffset GameplayConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGameplayConfigs(builder, GameplayConfigsOffset);
		AddGameplayConfigsType(builder, GameplayConfigs_typeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndICheckUiGameQuestCondition(builder);
	}

	public static void StartICheckUiGameQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddGameplayConfigsType(FlatBufferBuilder builder, VectorOffset gameplayConfigsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gameplayConfigsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateGameplayConfigsTypeVector(FlatBufferBuilder builder, TUiGame[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayConfigsTypeVectorBlock(FlatBufferBuilder builder, TUiGame[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TUiGame>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayConfigsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TUiGame> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TUiGame>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayConfigsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TUiGame>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGameplayConfigsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddGameplayConfigs(FlatBufferBuilder builder, VectorOffset gameplayConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, gameplayConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateGameplayConfigsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayConfigsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGameplayConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckUiGameQuestCondition> EndICheckUiGameQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckUiGameQuestCondition>(builder.EndTable());
	}

	public ICheckUiGameQuestConditionT UnPack()
	{
		ICheckUiGameQuestConditionT checkUiGameQuestConditionT = new ICheckUiGameQuestConditionT();
		UnPackTo(checkUiGameQuestConditionT);
		return checkUiGameQuestConditionT;
	}

	public void UnPackTo(ICheckUiGameQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.GameplayConfigs = new List<TUiGameUnion>();
		for (int i = 0; i < GameplayConfigsLength; i++)
		{
			TUiGameUnion tUiGameUnion = new TUiGameUnion();
			tUiGameUnion.Type = GameplayConfigsType(i);
			switch (GameplayConfigsType(i))
			{
			case TUiGame.IBrokenRock:
				tUiGameUnion.Value = (this.GameplayConfigs<IBrokenRock>(i).HasValue ? this.GameplayConfigs<IBrokenRock>(i).Value.UnPack() : null);
				break;
			case TUiGame.ICipherGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<ICipherGameplay>(i).HasValue ? this.GameplayConfigs<ICipherGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.IDaemonHack:
				tUiGameUnion.Value = (this.GameplayConfigs<IDaemonHack>(i).HasValue ? this.GameplayConfigs<IDaemonHack>(i).Value.UnPack() : null);
				break;
			case TUiGame.IDaolingAuthentication:
				tUiGameUnion.Value = (this.GameplayConfigs<IDaolingAuthentication>(i).HasValue ? this.GameplayConfigs<IDaolingAuthentication>(i).Value.UnPack() : null);
				break;
			case TUiGame.IDartGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<IDartGameplay>(i).HasValue ? this.GameplayConfigs<IDartGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.IDollGrab:
				tUiGameUnion.Value = (this.GameplayConfigs<IDollGrab>(i).HasValue ? this.GameplayConfigs<IDollGrab>(i).Value.UnPack() : null);
				break;
			case TUiGame.IDollGrabShowcase:
				tUiGameUnion.Value = (this.GameplayConfigs<IDollGrabShowcase>(i).HasValue ? this.GameplayConfigs<IDollGrabShowcase>(i).Value.UnPack() : null);
				break;
			case TUiGame.IDragActor:
				tUiGameUnion.Value = (this.GameplayConfigs<IDragActor>(i).HasValue ? this.GameplayConfigs<IDragActor>(i).Value.UnPack() : null);
				break;
			case TUiGame.IFindSunSpirit:
				tUiGameUnion.Value = (this.GameplayConfigs<IFindSunSpirit>(i).HasValue ? this.GameplayConfigs<IFindSunSpirit>(i).Value.UnPack() : null);
				break;
			case TUiGame.IFishingRoulette:
				tUiGameUnion.Value = (this.GameplayConfigs<IFishingRoulette>(i).HasValue ? this.GameplayConfigs<IFishingRoulette>(i).Value.UnPack() : null);
				break;
			case TUiGame.IFlowerSeaEscape:
				tUiGameUnion.Value = (this.GameplayConfigs<IFlowerSeaEscape>(i).HasValue ? this.GameplayConfigs<IFlowerSeaEscape>(i).Value.UnPack() : null);
				break;
			case TUiGame.IFrequencyDetect:
				tUiGameUnion.Value = (this.GameplayConfigs<IFrequencyDetect>(i).HasValue ? this.GameplayConfigs<IFrequencyDetect>(i).Value.UnPack() : null);
				break;
			case TUiGame.IFrequencyPaint:
				tUiGameUnion.Value = (this.GameplayConfigs<IFrequencyPaint>(i).HasValue ? this.GameplayConfigs<IFrequencyPaint>(i).Value.UnPack() : null);
				break;
			case TUiGame.IInstrumentQteGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<IInstrumentQteGameplay>(i).HasValue ? this.GameplayConfigs<IInstrumentQteGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.IItemInspection:
				tUiGameUnion.Value = (this.GameplayConfigs<IItemInspection>(i).HasValue ? this.GameplayConfigs<IItemInspection>(i).Value.UnPack() : null);
				break;
			case TUiGame.ILifePoint:
				tUiGameUnion.Value = (this.GameplayConfigs<ILifePoint>(i).HasValue ? this.GameplayConfigs<ILifePoint>(i).Value.UnPack() : null);
				break;
			case TUiGame.IMorseCode:
				tUiGameUnion.Value = (this.GameplayConfigs<IMorseCode>(i).HasValue ? this.GameplayConfigs<IMorseCode>(i).Value.UnPack() : null);
				break;
			case TUiGame.IPlayPianoGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<IPlayPianoGameplay>(i).HasValue ? this.GameplayConfigs<IPlayPianoGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.IProjectionMachine:
				tUiGameUnion.Value = (this.GameplayConfigs<IProjectionMachine>(i).HasValue ? this.GameplayConfigs<IProjectionMachine>(i).Value.UnPack() : null);
				break;
			case TUiGame.IProjectorPuzzle:
				tUiGameUnion.Value = (this.GameplayConfigs<IProjectorPuzzle>(i).HasValue ? this.GameplayConfigs<IProjectorPuzzle>(i).Value.UnPack() : null);
				break;
			case TUiGame.IQteHourglass:
				tUiGameUnion.Value = (this.GameplayConfigs<IQteHourglass>(i).HasValue ? this.GameplayConfigs<IQteHourglass>(i).Value.UnPack() : null);
				break;
			case TUiGame.IReigns:
				tUiGameUnion.Value = (this.GameplayConfigs<IReigns>(i).HasValue ? this.GameplayConfigs<IReigns>(i).Value.UnPack() : null);
				break;
			case TUiGame.IRenjuChess:
				tUiGameUnion.Value = (this.GameplayConfigs<IRenjuChess>(i).HasValue ? this.GameplayConfigs<IRenjuChess>(i).Value.UnPack() : null);
				break;
			case TUiGame.IRideFlyingCar:
				tUiGameUnion.Value = (this.GameplayConfigs<IRideFlyingCar>(i).HasValue ? this.GameplayConfigs<IRideFlyingCar>(i).Value.UnPack() : null);
				break;
			case TUiGame.ISceneInspection:
				tUiGameUnion.Value = (this.GameplayConfigs<ISceneInspection>(i).HasValue ? this.GameplayConfigs<ISceneInspection>(i).Value.UnPack() : null);
				break;
			case TUiGame.ISheriffReasoning:
				tUiGameUnion.Value = (this.GameplayConfigs<ISheriffReasoning>(i).HasValue ? this.GameplayConfigs<ISheriffReasoning>(i).Value.UnPack() : null);
				break;
			case TUiGame.ISignalBreakGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<ISignalBreakGameplay>(i).HasValue ? this.GameplayConfigs<ISignalBreakGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.ISignalDevice:
				tUiGameUnion.Value = (this.GameplayConfigs<ISignalDevice>(i).HasValue ? this.GameplayConfigs<ISignalDevice>(i).Value.UnPack() : null);
				break;
			case TUiGame.ISignalDevice2:
				tUiGameUnion.Value = (this.GameplayConfigs<ISignalDevice2>(i).HasValue ? this.GameplayConfigs<ISignalDevice2>(i).Value.UnPack() : null);
				break;
			case TUiGame.ISundialPuzzleGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<ISundialPuzzleGameplay>(i).HasValue ? this.GameplayConfigs<ISundialPuzzleGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.ITraceTracing:
				tUiGameUnion.Value = (this.GameplayConfigs<ITraceTracing>(i).HasValue ? this.GameplayConfigs<ITraceTracing>(i).Value.UnPack() : null);
				break;
			case TUiGame.ITuningStand:
				tUiGameUnion.Value = (this.GameplayConfigs<ITuningStand>(i).HasValue ? this.GameplayConfigs<ITuningStand>(i).Value.UnPack() : null);
				break;
			case TUiGame.ITurntableConnectorUiGameplay:
				tUiGameUnion.Value = (this.GameplayConfigs<ITurntableConnectorUiGameplay>(i).HasValue ? this.GameplayConfigs<ITurntableConnectorUiGameplay>(i).Value.UnPack() : null);
				break;
			case TUiGame.IWriteLetter:
				tUiGameUnion.Value = (this.GameplayConfigs<IWriteLetter>(i).HasValue ? this.GameplayConfigs<IWriteLetter>(i).Value.UnPack() : null);
				break;
			case TUiGame.IWuWaGoGame:
				tUiGameUnion.Value = (this.GameplayConfigs<IWuWaGoGame>(i).HasValue ? this.GameplayConfigs<IWuWaGoGame>(i).Value.UnPack() : null);
				break;
			}
			_o.GameplayConfigs.Add(tUiGameUnion);
		}
	}

	public static Offset<ICheckUiGameQuestCondition> Pack(FlatBufferBuilder builder, ICheckUiGameQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		VectorOffset gameplayConfigs_typeOffset = default;
		if (_o.GameplayConfigs != null)
		{
			TUiGame[] array = new TUiGame[_o.GameplayConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.GameplayConfigs[i].Type;
			}
			gameplayConfigs_typeOffset = CreateGameplayConfigsTypeVector(builder, array);
		}
		VectorOffset gameplayConfigsOffset = default;
		if (_o.GameplayConfigs != null)
		{
			int[] array2 = new int[_o.GameplayConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TUiGameUnion.Pack(builder, _o.GameplayConfigs[j]);
			}
			gameplayConfigsOffset = CreateGameplayConfigsVector(builder, array2);
		}
		return CreateICheckUiGameQuestCondition(builder, _o.Type, preConditionsOffset, gameplayConfigs_typeOffset, gameplayConfigsOffset);
	}
}
