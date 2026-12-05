using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEnteringPlayerTarget : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IVehicleEnteringPlayerTarget GetRootAsIVehicleEnteringPlayerTarget(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEnteringPlayerTarget(_bb, default);
	}

	public static IVehicleEnteringPlayerTarget GetRootAsIVehicleEnteringPlayerTarget(ByteBuffer _bb, IVehicleEnteringPlayerTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEnteringPlayerTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleEnteringPlayerTarget> CreateIVehicleEnteringPlayerTarget(FlatBufferBuilder builder, EVehicleEnteringTarget Type = EVehicleEnteringTarget.Player, int TargetVehicle = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTargetVehicle(builder, TargetVehicle);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVehicleEnteringPlayerTarget(builder);
	}

	public static void StartIVehicleEnteringPlayerTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleEnteringTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetVehicle(FlatBufferBuilder builder, int targetVehicle)
	{
		builder.AddInt(1, targetVehicle, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IVehicleEnteringPlayerTarget> EndIVehicleEnteringPlayerTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleEnteringPlayerTarget>(builder.EndTable());
	}

	public IVehicleEnteringPlayerTargetT UnPack()
	{
		IVehicleEnteringPlayerTargetT vehicleEnteringPlayerTargetT = new IVehicleEnteringPlayerTargetT();
		UnPackTo(vehicleEnteringPlayerTargetT);
		return vehicleEnteringPlayerTargetT;
	}

	public void UnPackTo(IVehicleEnteringPlayerTargetT _o)
	{
		_o.Type = Type;
		_o.TargetVehicle = TargetVehicle;
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleEnteringPlayerTarget> Pack(FlatBufferBuilder builder, IVehicleEnteringPlayerTargetT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleEnteringPlayerTarget(builder, _o.Type, _o.TargetVehicle, _o.NullMask);
	}
}
