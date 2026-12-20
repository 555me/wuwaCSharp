using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisableInRangeMotorRadioOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioOperationType.EnableAll;
			}
			return (EMotorRadioOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string RangeKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TMotorRadioDisableRange DisableRangeTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMotorRadioDisableRange.NONE;
			}
			return (TMotorRadioDisableRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDisableInRangeMotorRadioOperation GetRootAsIDisableInRangeMotorRadioOperation(ByteBuffer _bb)
	{
		return GetRootAsIDisableInRangeMotorRadioOperation(_bb, default);
	}

	public static IDisableInRangeMotorRadioOperation GetRootAsIDisableInRangeMotorRadioOperation(ByteBuffer _bb, IDisableInRangeMotorRadioOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisableInRangeMotorRadioOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DisableRangeType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMotorRadioDisableByAbsoluteRange DisableRangeTypeAsIMotorRadioDisableByAbsoluteRange()
	{
		return this.DisableRangeType<IMotorRadioDisableByAbsoluteRange>().Value;
	}

	public IMotorRadioDisableByAreaId DisableRangeTypeAsIMotorRadioDisableByAreaId()
	{
		return this.DisableRangeType<IMotorRadioDisableByAreaId>().Value;
	}

	public IMotorRadioDisableByRangeEntities DisableRangeTypeAsIMotorRadioDisableByRangeEntities()
	{
		return this.DisableRangeType<IMotorRadioDisableByRangeEntities>().Value;
	}
}
