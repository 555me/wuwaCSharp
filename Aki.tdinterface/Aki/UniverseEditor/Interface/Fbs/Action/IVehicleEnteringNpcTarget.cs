using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEnteringNpcTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleEnteringTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleEnteringTarget.Player;
			}
			return (EVehicleEnteringTarget)__p.bb.Get(num + __p.bb_pos);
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

	public int TargetNpc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleEnteringNpcTarget GetRootAsIVehicleEnteringNpcTarget(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEnteringNpcTarget(_bb, default);
	}

	public static IVehicleEnteringNpcTarget GetRootAsIVehicleEnteringNpcTarget(ByteBuffer _bb, IVehicleEnteringNpcTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEnteringNpcTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleEnteringNpcTarget> CreateIVehicleEnteringNpcTarget(FlatBufferBuilder builder, EVehicleEnteringTarget Type = EVehicleEnteringTarget.Player, int TargetVehicle = 0, int TargetNpc = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTargetNpc(builder, TargetNpc);
		AddTargetVehicle(builder, TargetVehicle);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVehicleEnteringNpcTarget(builder);
	}

	public static void StartIVehicleEnteringNpcTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleEnteringTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetVehicle(FlatBufferBuilder builder, int targetVehicle)
	{
		builder.AddInt(1, targetVehicle, 0);
	}

	public static void AddTargetNpc(FlatBufferBuilder builder, int targetNpc)
	{
		builder.AddInt(2, targetNpc, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVehicleEnteringNpcTarget> EndIVehicleEnteringNpcTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleEnteringNpcTarget>(builder.EndTable());
	}

	public IVehicleEnteringNpcTargetT UnPack()
	{
		IVehicleEnteringNpcTargetT vehicleEnteringNpcTargetT = new IVehicleEnteringNpcTargetT();
		UnPackTo(vehicleEnteringNpcTargetT);
		return vehicleEnteringNpcTargetT;
	}

	public void UnPackTo(IVehicleEnteringNpcTargetT _o)
	{
		_o.Type = Type;
		_o.TargetVehicle = TargetVehicle;
		_o.TargetNpc = TargetNpc;
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleEnteringNpcTarget> Pack(FlatBufferBuilder builder, IVehicleEnteringNpcTargetT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleEnteringNpcTarget(builder, _o.Type, _o.TargetVehicle, _o.TargetNpc, _o.NullMask);
	}
}
