using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFastReturnMapPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidTip
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ShowButtonConditionGroupLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TFastReturnPos DefaultPosType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TFastReturnPos.NONE;
			}
			return (TFastReturnPos)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionPositionGroupLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IFastReturnMapPos GetRootAsIFastReturnMapPos(ByteBuffer _bb)
	{
		return GetRootAsIFastReturnMapPos(_bb, default);
	}

	public static IFastReturnMapPos GetRootAsIFastReturnMapPos(ByteBuffer _bb, IFastReturnMapPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFastReturnMapPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionGroup? ShowButtonConditionGroup(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? DefaultPos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFastReturnEntityPos DefaultPosAsIFastReturnEntityPos()
	{
		return this.DefaultPos<IFastReturnEntityPos>().Value;
	}

	public IFastReturnGravityEntityPos DefaultPosAsIFastReturnGravityEntityPos()
	{
		return this.DefaultPos<IFastReturnGravityEntityPos>().Value;
	}

	public IConditionReturnPos? ConditionPositionGroup(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionReturnPos).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
