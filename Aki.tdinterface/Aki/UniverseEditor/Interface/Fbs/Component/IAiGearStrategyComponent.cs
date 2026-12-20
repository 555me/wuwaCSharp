using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAiGearStrategyComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TAiGearStrategy StrategyTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAiGearStrategy.NONE;
			}
			return (TAiGearStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IAiGearStrategyComponent GetRootAsIAiGearStrategyComponent(ByteBuffer _bb)
	{
		return GetRootAsIAiGearStrategyComponent(_bb, default);
	}

	public static IAiGearStrategyComponent GetRootAsIAiGearStrategyComponent(ByteBuffer _bb, IAiGearStrategyComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiGearStrategyComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StrategyType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRaceStrategy StrategyTypeAsIRaceStrategy()
	{
		return this.StrategyType<IRaceStrategy>().Value;
	}

	public IRenjuStrategy StrategyTypeAsIRenjuStrategy()
	{
		return this.StrategyType<IRenjuStrategy>().Value;
	}
}
