using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortalCreateMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicPortalCreateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicPortalCreateType.Bullet;
			}
			return (EDynamicPortalCreateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDynamicPortalConfig? PortalA
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicPortalConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDynamicPortalConfig? PortalB
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicPortalConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EPortalModel InitOpenPortal
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPortalRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IDynamicPortalCreateMode GetRootAsIDynamicPortalCreateMode(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortalCreateMode(_bb, default);
	}

	public static IDynamicPortalCreateMode GetRootAsIDynamicPortalCreateMode(ByteBuffer _bb, IDynamicPortalCreateMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortalCreateMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicPortalCreateMode> CreateIDynamicPortalCreateMode(FlatBufferBuilder builder, EDynamicPortalCreateType Type = EDynamicPortalCreateType.Bullet, Offset<IDynamicPortalConfig> PortalAOffset = default(Offset<IDynamicPortalConfig>), Offset<IDynamicPortalConfig> PortalBOffset = default(Offset<IDynamicPortalConfig>), EPortalModel InitOpenPortal = EPortalModel.A, Offset<IPortalRenderConfig> RenderConfigOffset = default(Offset<IPortalRenderConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddRenderConfig(builder, RenderConfigOffset);
		AddPortalB(builder, PortalBOffset);
		AddPortalA(builder, PortalAOffset);
		AddNullMask(builder, NullMask);
		AddInitOpenPortal(builder, InitOpenPortal);
		AddType(builder, Type);
		return EndIDynamicPortalCreateMode(builder);
	}

	public static void StartIDynamicPortalCreateMode(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicPortalCreateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPortalA(FlatBufferBuilder builder, Offset<IDynamicPortalConfig> portalAOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, portalAOffset.Value, 0);
	}

	public static void AddPortalB(FlatBufferBuilder builder, Offset<IDynamicPortalConfig> portalBOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, portalBOffset.Value, 0);
	}

	public static void AddInitOpenPortal(FlatBufferBuilder builder, EPortalModel initOpenPortal)
	{
		builder.AddByte(3, (byte)initOpenPortal, (byte)0);
	}

	public static void AddRenderConfig(FlatBufferBuilder builder, Offset<IPortalRenderConfig> renderConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, renderConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IDynamicPortalCreateMode> EndIDynamicPortalCreateMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicPortalCreateMode>(builder.EndTable());
	}

	public IDynamicPortalCreateModeT UnPack()
	{
		IDynamicPortalCreateModeT dynamicPortalCreateModeT = new IDynamicPortalCreateModeT();
		UnPackTo(dynamicPortalCreateModeT);
		return dynamicPortalCreateModeT;
	}

	public void UnPackTo(IDynamicPortalCreateModeT _o)
	{
		_o.Type = Type;
		_o.PortalA = (PortalA.HasValue ? PortalA.Value.UnPack() : null);
		_o.PortalB = (PortalB.HasValue ? PortalB.Value.UnPack() : null);
		_o.InitOpenPortal = InitOpenPortal;
		_o.RenderConfig = (RenderConfig.HasValue ? RenderConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicPortalCreateMode> Pack(FlatBufferBuilder builder, IDynamicPortalCreateModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDynamicPortalConfig> portalAOffset = ((_o.PortalA == null) ? default(Offset<IDynamicPortalConfig>) : IDynamicPortalConfig.Pack(builder, _o.PortalA));
		Offset<IDynamicPortalConfig> portalBOffset = ((_o.PortalB == null) ? default(Offset<IDynamicPortalConfig>) : IDynamicPortalConfig.Pack(builder, _o.PortalB));
		Offset<IPortalRenderConfig> renderConfigOffset = ((_o.RenderConfig == null) ? default(Offset<IPortalRenderConfig>) : IPortalRenderConfig.Pack(builder, _o.RenderConfig));
		return CreateIDynamicPortalCreateMode(builder, _o.Type, portalAOffset, portalBOffset, _o.InitOpenPortal, renderConfigOffset, _o.NullMask);
	}
}
