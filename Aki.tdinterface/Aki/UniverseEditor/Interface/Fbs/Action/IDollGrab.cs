using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDollGrab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TargetDollGrabMachineId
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

	public static IDollGrab GetRootAsIDollGrab(ByteBuffer _bb)
	{
		return GetRootAsIDollGrab(_bb, default);
	}

	public static IDollGrab GetRootAsIDollGrab(ByteBuffer _bb, IDollGrab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDollGrab> CreateIDollGrab(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int TargetDollGrabMachineId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetDollGrabMachineId(builder, TargetDollGrabMachineId);
		AddType(builder, Type);
		return EndIDollGrab(builder);
	}

	public static void StartIDollGrab(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetDollGrabMachineId(FlatBufferBuilder builder, int targetDollGrabMachineId)
	{
		builder.AddInt(1, targetDollGrabMachineId, 0);
	}

	public static Offset<IDollGrab> EndIDollGrab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDollGrab>(builder.EndTable());
	}

	public IDollGrabT UnPack()
	{
		IDollGrabT dollGrabT = new IDollGrabT();
		UnPackTo(dollGrabT);
		return dollGrabT;
	}

	public void UnPackTo(IDollGrabT _o)
	{
		_o.Type = Type;
		_o.TargetDollGrabMachineId = TargetDollGrabMachineId;
	}

	public static Offset<IDollGrab> Pack(FlatBufferBuilder builder, IDollGrabT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDollGrab(builder, _o.Type, _o.TargetDollGrabMachineId);
	}
}
