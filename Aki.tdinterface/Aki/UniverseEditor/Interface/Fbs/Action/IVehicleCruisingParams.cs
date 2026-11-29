using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleCruisingParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float ForwardSpeed
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ForwardAcceleration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool DisableSprint
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IVehicleCruisingParams GetRootAsIVehicleCruisingParams(ByteBuffer _bb)
	{
		return GetRootAsIVehicleCruisingParams(_bb, default);
	}

	public static IVehicleCruisingParams GetRootAsIVehicleCruisingParams(ByteBuffer _bb, IVehicleCruisingParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleCruisingParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleCruisingParams> CreateIVehicleCruisingParams(FlatBufferBuilder builder, float ForwardSpeed = 0f, float ForwardAcceleration = 0f, bool DisableSprint = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddForwardAcceleration(builder, ForwardAcceleration);
		AddForwardSpeed(builder, ForwardSpeed);
		AddNullMask(builder, NullMask);
		AddDisableSprint(builder, DisableSprint);
		return EndIVehicleCruisingParams(builder);
	}

	public static void StartIVehicleCruisingParams(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddForwardSpeed(FlatBufferBuilder builder, float forwardSpeed)
	{
		builder.AddFloat(0, forwardSpeed, 0.0);
	}

	public static void AddForwardAcceleration(FlatBufferBuilder builder, float forwardAcceleration)
	{
		builder.AddFloat(1, forwardAcceleration, 0.0);
	}

	public static void AddDisableSprint(FlatBufferBuilder builder, bool disableSprint)
	{
		builder.AddBool(2, disableSprint, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IVehicleCruisingParams> EndIVehicleCruisingParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleCruisingParams>(builder.EndTable());
	}

	public IVehicleCruisingParamsT UnPack()
	{
		IVehicleCruisingParamsT vehicleCruisingParamsT = new IVehicleCruisingParamsT();
		UnPackTo(vehicleCruisingParamsT);
		return vehicleCruisingParamsT;
	}

	public void UnPackTo(IVehicleCruisingParamsT _o)
	{
		_o.ForwardSpeed = ForwardSpeed;
		_o.ForwardAcceleration = ForwardAcceleration;
		_o.DisableSprint = DisableSprint;
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleCruisingParams> Pack(FlatBufferBuilder builder, IVehicleCruisingParamsT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleCruisingParams(builder, _o.ForwardSpeed, _o.ForwardAcceleration, _o.DisableSprint, _o.NullMask);
	}
}
