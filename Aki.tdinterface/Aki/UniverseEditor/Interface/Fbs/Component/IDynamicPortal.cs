using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortal : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicPortal GetRootAsIDynamicPortal(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortal(_bb, default);
	}

	public static IDynamicPortal GetRootAsIDynamicPortal(ByteBuffer _bb, IDynamicPortal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicPortal> CreateIDynamicPortal(FlatBufferBuilder builder, EPortalType Type = EPortalType.Static, EPortalModel PortalModel = EPortalModel.A, Offset<IPortalRenderConfig> RenderConfigOffset = default(Offset<IPortalRenderConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRenderConfig(builder, RenderConfigOffset);
		AddPortalModel(builder, PortalModel);
		AddType(builder, Type);
		return EndIDynamicPortal(builder);
	}

	public static void StartIDynamicPortal(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<IDynamicPortal> EndIDynamicPortal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicPortal>(builder.EndTable());
	}

	public IDynamicPortalT UnPack()
	{
		IDynamicPortalT dynamicPortalT = new IDynamicPortalT();
		UnPackTo(dynamicPortalT);
		return dynamicPortalT;
	}

	public void UnPackTo(IDynamicPortalT _o)
	{
		_o.Type = Type;
		_o.PortalModel = PortalModel;
		_o.RenderConfig = (RenderConfig.HasValue ? RenderConfig.Value.UnPack() : null);
	}

	public static Offset<IDynamicPortal> Pack(FlatBufferBuilder builder, IDynamicPortalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPortalRenderConfig> renderConfigOffset = ((_o.RenderConfig == null) ? default(Offset<IPortalRenderConfig>) : IPortalRenderConfig.Pack(builder, _o.RenderConfig));
		return CreateIDynamicPortal(builder, _o.Type, _o.PortalModel, renderConfigOffset);
	}
}
