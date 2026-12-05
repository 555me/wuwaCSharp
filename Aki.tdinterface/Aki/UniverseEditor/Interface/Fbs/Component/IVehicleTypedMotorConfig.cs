using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleTypedMotorConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleType.Gongduola;
			}
			return (EVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TrialAttributeId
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

	public static IVehicleTypedMotorConfig GetRootAsIVehicleTypedMotorConfig(ByteBuffer _bb)
	{
		return GetRootAsIVehicleTypedMotorConfig(_bb, default);
	}

	public static IVehicleTypedMotorConfig GetRootAsIVehicleTypedMotorConfig(ByteBuffer _bb, IVehicleTypedMotorConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleTypedMotorConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVehicleTypedMotorConfig> CreateIVehicleTypedMotorConfig(FlatBufferBuilder builder, EVehicleType Type = EVehicleType.Gongduola, int TrialAttributeId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTrialAttributeId(builder, TrialAttributeId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIVehicleTypedMotorConfig(builder);
	}

	public static void StartIVehicleTypedMotorConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTrialAttributeId(FlatBufferBuilder builder, int trialAttributeId)
	{
		builder.AddInt(1, trialAttributeId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IVehicleTypedMotorConfig> EndIVehicleTypedMotorConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleTypedMotorConfig>(builder.EndTable());
	}

	public IVehicleTypedMotorConfigT UnPack()
	{
		IVehicleTypedMotorConfigT vehicleTypedMotorConfigT = new IVehicleTypedMotorConfigT();
		UnPackTo(vehicleTypedMotorConfigT);
		return vehicleTypedMotorConfigT;
	}

	public void UnPackTo(IVehicleTypedMotorConfigT _o)
	{
		_o.Type = Type;
		_o.TrialAttributeId = TrialAttributeId;
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleTypedMotorConfig> Pack(FlatBufferBuilder builder, IVehicleTypedMotorConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVehicleTypedMotorConfig(builder, _o.Type, _o.TrialAttributeId, _o.NullMask);
	}
}
