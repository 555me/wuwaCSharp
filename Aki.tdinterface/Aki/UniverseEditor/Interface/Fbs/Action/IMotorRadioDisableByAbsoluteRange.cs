using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioDisableByAbsoluteRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioDisableRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioDisableRangeType.ByAreaId;
			}
			return (EMotorRadioDisableRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRange RangeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRange.NONE;
			}
			return (TRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ExtraRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IMotorRadioDisableByAbsoluteRange GetRootAsIMotorRadioDisableByAbsoluteRange(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioDisableByAbsoluteRange(_bb, default);
	}

	public static IMotorRadioDisableByAbsoluteRange GetRootAsIMotorRadioDisableByAbsoluteRange(ByteBuffer _bb, IMotorRadioDisableByAbsoluteRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioDisableByAbsoluteRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxRange RangeAsIBoxRange()
	{
		return this.Range<IBoxRange>().Value;
	}

	public ICircleRange RangeAsICircleRange()
	{
		return this.Range<ICircleRange>().Value;
	}

	public ICylinder RangeAsICylinder()
	{
		return this.Range<ICylinder>().Value;
	}
}
