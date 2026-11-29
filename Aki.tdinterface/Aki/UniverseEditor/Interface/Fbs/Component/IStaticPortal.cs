using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStaticPortal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPortalType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPortalType.Static;
			}
			return (EPortalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPortalModel PortalModel
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPortalModel.A;
			}
			return (EPortalModel)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPortalRenderConfig? RenderConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPortalRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LinkPortalEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsStreamSource
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IStaticPortal GetRootAsIStaticPortal(ByteBuffer _bb)
	{
		return GetRootAsIStaticPortal(_bb, default);
	}

	public static IStaticPortal GetRootAsIStaticPortal(ByteBuffer _bb, IStaticPortal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStaticPortal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStaticPortal> CreateIStaticPortal(FlatBufferBuilder builder, EPortalType Type = EPortalType.Static, EPortalModel PortalModel = EPortalModel.A, Offset<IPortalRenderConfig> RenderConfigOffset = default(Offset<IPortalRenderConfig>), int LinkPortalEntityId = 0, bool IsStreamSource = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLinkPortalEntityId(builder, LinkPortalEntityId);
		AddRenderConfig(builder, RenderConfigOffset);
		AddNullMask(builder, NullMask);
		AddIsStreamSource(builder, IsStreamSource);
		AddPortalModel(builder, PortalModel);
		AddType(builder, Type);
		return EndIStaticPortal(builder);
	}

	public static void StartIStaticPortal(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EPortalType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPortalModel(FlatBufferBuilder builder, EPortalModel portalModel)
	{
		builder.AddByte(1, (byte)portalModel, (byte)0);
	}

	public static void AddRenderConfig(FlatBufferBuilder builder, Offset<IPortalRenderConfig> renderConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, renderConfigOffset.Value, 0);
	}

	public static void AddLinkPortalEntityId(FlatBufferBuilder builder, int linkPortalEntityId)
	{
		builder.AddInt(3, linkPortalEntityId, 0);
	}

	public static void AddIsStreamSource(FlatBufferBuilder builder, bool isStreamSource)
	{
		builder.AddBool(4, isStreamSource, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IStaticPortal> EndIStaticPortal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStaticPortal>(builder.EndTable());
	}

	public IStaticPortalT UnPack()
	{
		IStaticPortalT staticPortalT = new IStaticPortalT();
		UnPackTo(staticPortalT);
		return staticPortalT;
	}

	public void UnPackTo(IStaticPortalT _o)
	{
		_o.Type = Type;
		_o.PortalModel = PortalModel;
		_o.RenderConfig = (RenderConfig.HasValue ? RenderConfig.Value.UnPack() : null);
		_o.LinkPortalEntityId = LinkPortalEntityId;
		_o.IsStreamSource = IsStreamSource;
		_o.NullMask = NullMask;
	}

	public static Offset<IStaticPortal> Pack(FlatBufferBuilder builder, IStaticPortalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPortalRenderConfig> renderConfigOffset = ((_o.RenderConfig == null) ? default(Offset<IPortalRenderConfig>) : IPortalRenderConfig.Pack(builder, _o.RenderConfig));
		return CreateIStaticPortal(builder, _o.Type, _o.PortalModel, renderConfigOffset, _o.LinkPortalEntityId, _o.IsStreamSource, _o.NullMask);
	}
}
