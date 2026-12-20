using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleSetSpeedImmediately : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVehicleSetSpeedImmediately SetSpeedConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVehicleSetSpeedImmediately.NONE;
			}
			return (TVehicleSetSpeedImmediately)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleSetSpeedImmediately GetRootAsIVehicleSetSpeedImmediately(ByteBuffer _bb)
	{
		return GetRootAsIVehicleSetSpeedImmediately(_bb, default);
	}

	public static IVehicleSetSpeedImmediately GetRootAsIVehicleSetSpeedImmediately(ByteBuffer _bb, IVehicleSetSpeedImmediately obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleSetSpeedImmediately __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SetSpeedConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetHorizontalVerticalSpeedImmediately SetSpeedConfigAsISetHorizontalVerticalSpeedImmediately()
	{
		return this.SetSpeedConfig<ISetHorizontalVerticalSpeedImmediately>().Value;
	}

	public ISetTotalVehicleSpeedImmediately SetSpeedConfigAsISetTotalVehicleSpeedImmediately()
	{
		return this.SetSpeedConfig<ISetTotalVehicleSpeedImmediately>().Value;
	}
}
