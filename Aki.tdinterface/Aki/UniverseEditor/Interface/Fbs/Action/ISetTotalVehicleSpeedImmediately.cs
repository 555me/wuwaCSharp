using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetTotalVehicleSpeedImmediately : IFlatbufferObject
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

	public TProcessedValue SpeedType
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

	public static ISetTotalVehicleSpeedImmediately GetRootAsISetTotalVehicleSpeedImmediately(ByteBuffer _bb)
	{
		return GetRootAsISetTotalVehicleSpeedImmediately(_bb, default);
	}

	public static ISetTotalVehicleSpeedImmediately GetRootAsISetTotalVehicleSpeedImmediately(ByteBuffer _bb, ISetTotalVehicleSpeedImmediately obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTotalVehicleSpeedImmediately __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Speed<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IProcessedValueConstant SpeedAsIProcessedValueConstant()
	{
		return this.Speed<IProcessedValueConstant>().Value;
	}

	public IProcessedValueConstraint SpeedAsIProcessedValueConstraint()
	{
		return this.Speed<IProcessedValueConstraint>().Value;
	}
}
