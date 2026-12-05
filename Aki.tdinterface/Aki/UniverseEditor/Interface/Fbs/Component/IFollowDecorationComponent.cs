using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowDecorationComponent : IFlatbufferObject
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

	public IFollowDecorationChairConfig? DecorationConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFollowDecorationChairConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IFollowDecorationComponent GetRootAsIFollowDecorationComponent(ByteBuffer _bb)
	{
		return GetRootAsIFollowDecorationComponent(_bb, default);
	}

	public static IFollowDecorationComponent GetRootAsIFollowDecorationComponent(ByteBuffer _bb, IFollowDecorationComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowDecorationComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFollowDecorationComponent> CreateIFollowDecorationComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IFollowDecorationChairConfig> DecorationConfigOffset = default(Offset<IFollowDecorationChairConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDecorationConfig(builder, DecorationConfigOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIFollowDecorationComponent(builder);
	}

	public static void StartIFollowDecorationComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddDecorationConfig(FlatBufferBuilder builder, Offset<IFollowDecorationChairConfig> decorationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, decorationConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IFollowDecorationComponent> EndIFollowDecorationComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowDecorationComponent>(builder.EndTable());
	}

	public IFollowDecorationComponentT UnPack()
	{
		IFollowDecorationComponentT followDecorationComponentT = new IFollowDecorationComponentT();
		UnPackTo(followDecorationComponentT);
		return followDecorationComponentT;
	}

	public void UnPackTo(IFollowDecorationComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.DecorationConfig = (DecorationConfig.HasValue ? DecorationConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IFollowDecorationComponent> Pack(FlatBufferBuilder builder, IFollowDecorationComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFollowDecorationChairConfig> decorationConfigOffset = ((_o.DecorationConfig == null) ? default(Offset<IFollowDecorationChairConfig>) : IFollowDecorationChairConfig.Pack(builder, _o.DecorationConfig));
		return CreateIFollowDecorationComponent(builder, _o.Disabled, decorationConfigOffset, _o.NullMask);
	}
}
