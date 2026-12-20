using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareAlertValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AreaId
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

	public ECompare CompareType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TComparedAlertValue CompareValueType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TComparedAlertValue.NONE;
			}
			return (TComparedAlertValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICompareAlertValue GetRootAsICompareAlertValue(ByteBuffer _bb)
	{
		return GetRootAsICompareAlertValue(_bb, default);
	}

	public static ICompareAlertValue GetRootAsICompareAlertValue(ByteBuffer _bb, ICompareAlertValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareAlertValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CompareValue<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICompareCustomAlertValue CompareValueAsICompareCustomAlertValue()
	{
		return this.CompareValue<ICompareCustomAlertValue>().Value;
	}

	public ICompareMaxAlertValue CompareValueAsICompareMaxAlertValue()
	{
		return this.CompareValue<ICompareMaxAlertValue>().Value;
	}

	public ICompareMinAlertValue CompareValueAsICompareMinAlertValue()
	{
		return this.CompareValue<ICompareMinAlertValue>().Value;
	}
}
