using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IConditionReturnPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TFastReturnPos PosType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFastReturnPos.NONE;
			}
			return (TFastReturnPos)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IConditionReturnPos GetRootAsIConditionReturnPos(ByteBuffer _bb)
	{
		return GetRootAsIConditionReturnPos(_bb, default);
	}

	public static IConditionReturnPos GetRootAsIConditionReturnPos(ByteBuffer _bb, IConditionReturnPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionReturnPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFastReturnEntityPos PosAsIFastReturnEntityPos()
	{
		return this.Pos<IFastReturnEntityPos>().Value;
	}

	public IFastReturnGravityEntityPos PosAsIFastReturnGravityEntityPos()
	{
		return this.Pos<IFastReturnGravityEntityPos>().Value;
	}
}
