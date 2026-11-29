using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRollBlockComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IRollBlockComponent GetRootAsIRollBlockComponent(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockComponent(_bb, default);
	}

	public static IRollBlockComponent GetRootAsIRollBlockComponent(ByteBuffer _bb, IRollBlockComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockComponent> CreateIRollBlockComponent(FlatBufferBuilder builder, bool Disabled = false, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIRollBlockComponent(builder);
	}

	public static void StartIRollBlockComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IRollBlockComponent> EndIRollBlockComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockComponent>(builder.EndTable());
	}

	public IRollBlockComponentT UnPack()
	{
		IRollBlockComponentT rollBlockComponentT = new IRollBlockComponentT();
		UnPackTo(rollBlockComponentT);
		return rollBlockComponentT;
	}

	public void UnPackTo(IRollBlockComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.NullMask = NullMask;
	}

	public static Offset<IRollBlockComponent> Pack(FlatBufferBuilder builder, IRollBlockComponentT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockComponent(builder, _o.Disabled, _o.NullMask);
	}
}
