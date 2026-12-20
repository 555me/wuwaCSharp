using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCompareCardType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IBvbCardFilterCompareCardType GetRootAsIBvbCardFilterCompareCardType(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCompareCardType(_bb, default);
	}

	public static IBvbCardFilterCompareCardType GetRootAsIBvbCardFilterCompareCardType(ByteBuffer _bb, IBvbCardFilterCompareCardType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCompareCardType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
