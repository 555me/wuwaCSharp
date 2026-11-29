using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortalByBullet : IFlatbufferObject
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

	public IDynamicBulletConfig? TypeA
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicBulletConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDynamicBulletConfig? TypeB
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicBulletConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IDynamicPortalByBullet GetRootAsIDynamicPortalByBullet(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortalByBullet(_bb, default);
	}

	public static IDynamicPortalByBullet GetRootAsIDynamicPortalByBullet(ByteBuffer _bb, IDynamicPortalByBullet obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortalByBullet __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicPortalByBullet> CreateIDynamicPortalByBullet(FlatBufferBuilder builder, EDynamicPortalCreateType Type = EDynamicPortalCreateType.Bullet, Offset<IDynamicPortalConfig> PortalAOffset = default(Offset<IDynamicPortalConfig>), Offset<IDynamicPortalConfig> PortalBOffset = default(Offset<IDynamicPortalConfig>), EPortalModel InitOpenPortal = EPortalModel.A, Offset<IPortalRenderConfig> RenderConfigOffset = default(Offset<IPortalRenderConfig>), Offset<IDynamicBulletConfig> TypeAOffset = default(Offset<IDynamicBulletConfig>), Offset<IDynamicBulletConfig> TypeBOffset = default(Offset<IDynamicBulletConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddTypeB(builder, TypeBOffset);
		AddTypeA(builder, TypeAOffset);
		AddRenderConfig(builder, RenderConfigOffset);
		AddPortalB(builder, PortalBOffset);
		AddPortalA(builder, PortalAOffset);
		AddNullMask(builder, NullMask);
		AddInitOpenPortal(builder, InitOpenPortal);
		AddType(builder, Type);
		return EndIDynamicPortalByBullet(builder);
	}

	public static void StartIDynamicPortalByBullet(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddTypeA(FlatBufferBuilder builder, Offset<IDynamicBulletConfig> typeAOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, typeAOffset.Value, 0);
	}

	public static void AddTypeB(FlatBufferBuilder builder, Offset<IDynamicBulletConfig> typeBOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, typeBOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IDynamicPortalByBullet> EndIDynamicPortalByBullet(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicPortalByBullet>(builder.EndTable());
	}

	public IDynamicPortalByBulletT UnPack()
	{
		IDynamicPortalByBulletT dynamicPortalByBulletT = new IDynamicPortalByBulletT();
		UnPackTo(dynamicPortalByBulletT);
		return dynamicPortalByBulletT;
	}

	public void UnPackTo(IDynamicPortalByBulletT _o)
	{
		_o.Type = Type;
		_o.PortalA = (PortalA.HasValue ? PortalA.Value.UnPack() : null);
		_o.PortalB = (PortalB.HasValue ? PortalB.Value.UnPack() : null);
		_o.InitOpenPortal = InitOpenPortal;
		_o.RenderConfig = (RenderConfig.HasValue ? RenderConfig.Value.UnPack() : null);
		_o.TypeA = (TypeA.HasValue ? TypeA.Value.UnPack() : null);
		_o.TypeB = (TypeB.HasValue ? TypeB.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicPortalByBullet> Pack(FlatBufferBuilder builder, IDynamicPortalByBulletT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDynamicPortalConfig> portalAOffset = ((_o.PortalA == null) ? default(Offset<IDynamicPortalConfig>) : IDynamicPortalConfig.Pack(builder, _o.PortalA));
		Offset<IDynamicPortalConfig> portalBOffset = ((_o.PortalB == null) ? default(Offset<IDynamicPortalConfig>) : IDynamicPortalConfig.Pack(builder, _o.PortalB));
		Offset<IPortalRenderConfig> renderConfigOffset = ((_o.RenderConfig == null) ? default(Offset<IPortalRenderConfig>) : IPortalRenderConfig.Pack(builder, _o.RenderConfig));
		Offset<IDynamicBulletConfig> typeAOffset = ((_o.TypeA == null) ? default(Offset<IDynamicBulletConfig>) : IDynamicBulletConfig.Pack(builder, _o.TypeA));
		Offset<IDynamicBulletConfig> typeBOffset = ((_o.TypeB == null) ? default(Offset<IDynamicBulletConfig>) : IDynamicBulletConfig.Pack(builder, _o.TypeB));
		return CreateIDynamicPortalByBullet(builder, _o.Type, portalAOffset, portalBOffset, _o.InitOpenPortal, renderConfigOffset, typeAOffset, typeBOffset, _o.NullMask);
	}
}
