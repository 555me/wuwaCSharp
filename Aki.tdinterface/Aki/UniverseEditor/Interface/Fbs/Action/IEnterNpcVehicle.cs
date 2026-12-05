using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnterNpcVehicle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Target
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Seat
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnterNpcVehicle GetRootAsIEnterNpcVehicle(ByteBuffer _bb)
	{
		return GetRootAsIEnterNpcVehicle(_bb, default);
	}

	public static IEnterNpcVehicle GetRootAsIEnterNpcVehicle(ByteBuffer _bb, IEnterNpcVehicle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnterNpcVehicle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnterNpcVehicle> CreateIEnterNpcVehicle(FlatBufferBuilder builder, int Target = 0, int Seat = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSeat(builder, Seat);
		AddTarget(builder, Target);
		return EndIEnterNpcVehicle(builder);
	}

	public static void StartIEnterNpcVehicle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTarget(FlatBufferBuilder builder, int target)
	{
		builder.AddInt(0, target, 0);
	}

	public static void AddSeat(FlatBufferBuilder builder, int seat)
	{
		builder.AddInt(1, seat, 0);
	}

	public static Offset<IEnterNpcVehicle> EndIEnterNpcVehicle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnterNpcVehicle>(builder.EndTable());
	}

	public IEnterNpcVehicleT UnPack()
	{
		IEnterNpcVehicleT enterNpcVehicleT = new IEnterNpcVehicleT();
		UnPackTo(enterNpcVehicleT);
		return enterNpcVehicleT;
	}

	public void UnPackTo(IEnterNpcVehicleT _o)
	{
		_o.Target = Target;
		_o.Seat = Seat;
	}

	public static Offset<IEnterNpcVehicle> Pack(FlatBufferBuilder builder, IEnterNpcVehicleT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnterNpcVehicle(builder, _o.Target, _o.Seat);
	}
}
