using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMoveComponent : IFlatbufferObject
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

	public float InitSpeed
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

	public static IMoveComponent GetRootAsIMoveComponent(ByteBuffer _bb)
	{
		return GetRootAsIMoveComponent(_bb, default);
	}

	public static IMoveComponent GetRootAsIMoveComponent(ByteBuffer _bb, IMoveComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMoveComponent> CreateIMoveComponent(FlatBufferBuilder builder, bool Disabled = false, float InitSpeed = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInitSpeed(builder, InitSpeed);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIMoveComponent(builder);
	}

	public static void StartIMoveComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddInitSpeed(FlatBufferBuilder builder, float initSpeed)
	{
		builder.AddFloat(1, initSpeed, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMoveComponent> EndIMoveComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveComponent>(builder.EndTable());
	}

	public IMoveComponentT UnPack()
	{
		IMoveComponentT moveComponentT = new IMoveComponentT();
		UnPackTo(moveComponentT);
		return moveComponentT;
	}

	public void UnPackTo(IMoveComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.InitSpeed = InitSpeed;
		_o.NullMask = NullMask;
	}

	public static Offset<IMoveComponent> Pack(FlatBufferBuilder builder, IMoveComponentT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMoveComponent(builder, _o.Disabled, _o.InitSpeed, _o.NullMask);
	}
}
