using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleExitPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool DestroyVehicle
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

	public TExitVehicleType ExitTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TExitVehicleType.NONE;
			}
			return (TExitVehicleType)__p.bb.Get(num + __p.bb_pos);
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

	public static IVehicleExitPlayer GetRootAsIVehicleExitPlayer(ByteBuffer _bb)
	{
		return GetRootAsIVehicleExitPlayer(_bb, default);
	}

	public static IVehicleExitPlayer GetRootAsIVehicleExitPlayer(ByteBuffer _bb, IVehicleExitPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleExitPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExitType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IExitVehicleLaunch ExitTypeAsIExitVehicleLaunch()
	{
		return this.ExitType<IExitVehicleLaunch>().Value;
	}

	public IExitVehicleSeatStandUp ExitTypeAsIExitVehicleSeatStandUp()
	{
		return this.ExitType<IExitVehicleSeatStandUp>().Value;
	}

	public IExitVehicleStandUp ExitTypeAsIExitVehicleStandUp()
	{
		return this.ExitType<IExitVehicleStandUp>().Value;
	}

	public IExitVehicleTeleport ExitTypeAsIExitVehicleTeleport()
	{
		return this.ExitType<IExitVehicleTeleport>().Value;
	}
}
