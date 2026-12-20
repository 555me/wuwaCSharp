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
}
