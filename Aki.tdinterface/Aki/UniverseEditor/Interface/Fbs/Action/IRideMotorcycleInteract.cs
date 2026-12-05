using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRideMotorcycleInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MotorcycleEntityId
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

	public static IRideMotorcycleInteract GetRootAsIRideMotorcycleInteract(ByteBuffer _bb)
	{
		return GetRootAsIRideMotorcycleInteract(_bb, default);
	}

	public static IRideMotorcycleInteract GetRootAsIRideMotorcycleInteract(ByteBuffer _bb, IRideMotorcycleInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRideMotorcycleInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRideMotorcycleInteract> CreateIRideMotorcycleInteract(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, int MotorcycleEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMotorcycleEntityId(builder, MotorcycleEntityId);
		AddType(builder, Type);
		return EndIRideMotorcycleInteract(builder);
	}

	public static void StartIRideMotorcycleInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMotorcycleEntityId(FlatBufferBuilder builder, int motorcycleEntityId)
	{
		builder.AddInt(1, motorcycleEntityId, 0);
	}

	public static Offset<IRideMotorcycleInteract> EndIRideMotorcycleInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRideMotorcycleInteract>(builder.EndTable());
	}

	public IRideMotorcycleInteractT UnPack()
	{
		IRideMotorcycleInteractT rideMotorcycleInteractT = new IRideMotorcycleInteractT();
		UnPackTo(rideMotorcycleInteractT);
		return rideMotorcycleInteractT;
	}

	public void UnPackTo(IRideMotorcycleInteractT _o)
	{
		_o.Type = Type;
		_o.MotorcycleEntityId = MotorcycleEntityId;
	}

	public static Offset<IRideMotorcycleInteract> Pack(FlatBufferBuilder builder, IRideMotorcycleInteractT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRideMotorcycleInteract(builder, _o.Type, _o.MotorcycleEntityId);
	}
}
