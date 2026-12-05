using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IBvbAiDiscardForEnergyAndActData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbEventName Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbEventName.AIEvolution;
			}
			return (EBvbEventName)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TGoalActData GoalActType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TGoalActData.NONE;
			}
			return (TGoalActData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDiscardForEnergyAndActStrategy Strategy
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDiscardForEnergyAndActStrategy.Default;
			}
			return (EDiscardForEnergyAndActStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbAiDiscardForEnergyAndActData GetRootAsIBvbAiDiscardForEnergyAndActData(ByteBuffer _bb)
	{
		return GetRootAsIBvbAiDiscardForEnergyAndActData(_bb, default);
	}

	public static IBvbAiDiscardForEnergyAndActData GetRootAsIBvbAiDiscardForEnergyAndActData(ByteBuffer _bb, IBvbAiDiscardForEnergyAndActData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbAiDiscardForEnergyAndActData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? GoalAct<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDiscardForEnergyToDeployType GoalActAsIDiscardForEnergyToDeployType()
	{
		return this.GoalAct<IDiscardForEnergyToDeployType>().Value;
	}

	public IDiscardForEnergyToEvolutionType GoalActAsIDiscardForEnergyToEvolutionType()
	{
		return this.GoalAct<IDiscardForEnergyToEvolutionType>().Value;
	}

	public static Offset<IBvbAiDiscardForEnergyAndActData> CreateIBvbAiDiscardForEnergyAndActData(FlatBufferBuilder builder, EBvbEventName Type = EBvbEventName.AIEvolution, TGoalActData GoalAct_type = TGoalActData.NONE, int GoalActOffset = 0, EDiscardForEnergyAndActStrategy Strategy = EDiscardForEnergyAndActStrategy.Default)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddGoalAct(builder, GoalActOffset);
		AddStrategy(builder, Strategy);
		AddGoalActType(builder, GoalAct_type);
		AddType(builder, Type);
		return EndIBvbAiDiscardForEnergyAndActData(builder);
	}

	public static void StartIBvbAiDiscardForEnergyAndActData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbEventName type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGoalActType(FlatBufferBuilder builder, TGoalActData goalActType)
	{
		builder.AddByte(1, (byte)goalActType, (byte)0);
	}

	public static void AddGoalAct(FlatBufferBuilder builder, int goalActOffset)
	{
		builder.AddOffset(2, goalActOffset, 0);
	}

	public static void AddStrategy(FlatBufferBuilder builder, EDiscardForEnergyAndActStrategy strategy)
	{
		builder.AddByte(3, (byte)strategy, (byte)0);
	}

	public static Offset<IBvbAiDiscardForEnergyAndActData> EndIBvbAiDiscardForEnergyAndActData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbAiDiscardForEnergyAndActData>(builder.EndTable());
	}

	public IBvbAiDiscardForEnergyAndActDataT UnPack()
	{
		IBvbAiDiscardForEnergyAndActDataT bvbAiDiscardForEnergyAndActDataT = new IBvbAiDiscardForEnergyAndActDataT();
		UnPackTo(bvbAiDiscardForEnergyAndActDataT);
		return bvbAiDiscardForEnergyAndActDataT;
	}

	public void UnPackTo(IBvbAiDiscardForEnergyAndActDataT _o)
	{
		_o.Type = Type;
		_o.GoalAct = new TGoalActDataUnion();
		_o.GoalAct.Type = GoalActType;
		switch (GoalActType)
		{
		case TGoalActData.IDiscardForEnergyToDeployType:
			_o.GoalAct.Value = (this.GoalAct<IDiscardForEnergyToDeployType>().HasValue ? this.GoalAct<IDiscardForEnergyToDeployType>().Value.UnPack() : null);
			break;
		case TGoalActData.IDiscardForEnergyToEvolutionType:
			_o.GoalAct.Value = (this.GoalAct<IDiscardForEnergyToEvolutionType>().HasValue ? this.GoalAct<IDiscardForEnergyToEvolutionType>().Value.UnPack() : null);
			break;
		}
		_o.Strategy = Strategy;
	}

	public static Offset<IBvbAiDiscardForEnergyAndActData> Pack(FlatBufferBuilder builder, IBvbAiDiscardForEnergyAndActDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGoalActData goalAct_type = ((_o.GoalAct != null) ? _o.GoalAct.Type : TGoalActData.NONE);
		int goalActOffset = ((_o.GoalAct != null) ? TGoalActDataUnion.Pack(builder, _o.GoalAct) : 0);
		return CreateIBvbAiDiscardForEnergyAndActData(builder, _o.Type, goalAct_type, goalActOffset, _o.Strategy);
	}
}
