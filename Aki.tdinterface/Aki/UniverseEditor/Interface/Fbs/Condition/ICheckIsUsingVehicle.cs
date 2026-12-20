using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsUsingVehicle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleConditionType.UsingVehicle;
			}
			return (EVehicleConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetVehicle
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

	public EVehicleSeat Seat
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EVehicleSeat.Seat0;
			}
			return (EVehicleSeat)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public bool CheckIsBeingUsed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckIsUsingVehicle GetRootAsICheckIsUsingVehicle(ByteBuffer _bb)
	{
		return GetRootAsICheckIsUsingVehicle(_bb, default);
	}

	public static ICheckIsUsingVehicle GetRootAsICheckIsUsingVehicle(ByteBuffer _bb, ICheckIsUsingVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsUsingVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
