using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetHorizontalVerticalSpeedImmediately : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetVehicleSpeedImmediatelyType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetVehicleSpeedImmediatelyType.TotalSpeed;
			}
			return (ESetVehicleSpeedImmediatelyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TProcessedValue HorizontalSpeedType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TProcessedValue.NONE;
			}
			return (TProcessedValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TProcessedValue VerticalSpeedType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TProcessedValue.NONE;
			}
			return (TProcessedValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISetHorizontalVerticalSpeedImmediately GetRootAsISetHorizontalVerticalSpeedImmediately(ByteBuffer _bb)
	{
		return GetRootAsISetHorizontalVerticalSpeedImmediately(_bb, default);
	}

	public static ISetHorizontalVerticalSpeedImmediately GetRootAsISetHorizontalVerticalSpeedImmediately(ByteBuffer _bb, ISetHorizontalVerticalSpeedImmediately obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetHorizontalVerticalSpeedImmediately __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HorizontalSpeed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IProcessedValueConstant HorizontalSpeedAsIProcessedValueConstant()
	{
		return this.HorizontalSpeed<IProcessedValueConstant>().Value;
	}

	public IProcessedValueConstraint HorizontalSpeedAsIProcessedValueConstraint()
	{
		return this.HorizontalSpeed<IProcessedValueConstraint>().Value;
	}

	public TTable? VerticalSpeed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IProcessedValueConstant VerticalSpeedAsIProcessedValueConstant()
	{
		return this.VerticalSpeed<IProcessedValueConstant>().Value;
	}

	public IProcessedValueConstraint VerticalSpeedAsIProcessedValueConstraint()
	{
		return this.VerticalSpeed<IProcessedValueConstraint>().Value;
	}
}
