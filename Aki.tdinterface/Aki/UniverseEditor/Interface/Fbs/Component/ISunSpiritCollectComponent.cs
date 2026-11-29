using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISunSpiritCollectComponent : IFlatbufferObject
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

	public int AreaId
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

	public float SunSpiritScale
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ISunSpiritPlayerBattleConfig? PlayerBattleConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISunSpiritPlayerBattleConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ISunSpiritCollectComponent GetRootAsISunSpiritCollectComponent(ByteBuffer _bb)
	{
		return GetRootAsISunSpiritCollectComponent(_bb, default);
	}

	public static ISunSpiritCollectComponent GetRootAsISunSpiritCollectComponent(ByteBuffer _bb, ISunSpiritCollectComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISunSpiritCollectComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISunSpiritCollectComponent> CreateISunSpiritCollectComponent(FlatBufferBuilder builder, bool Disabled = false, int AreaId = 0, float SunSpiritScale = 0f, Offset<ISunSpiritPlayerBattleConfig> PlayerBattleConfigOffset = default(Offset<ISunSpiritPlayerBattleConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPlayerBattleConfig(builder, PlayerBattleConfigOffset);
		AddSunSpiritScale(builder, SunSpiritScale);
		AddAreaId(builder, AreaId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISunSpiritCollectComponent(builder);
	}

	public static void StartISunSpiritCollectComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAreaId(FlatBufferBuilder builder, int areaId)
	{
		builder.AddInt(1, areaId, 0);
	}

	public static void AddSunSpiritScale(FlatBufferBuilder builder, float sunSpiritScale)
	{
		builder.AddFloat(2, sunSpiritScale, 0.0);
	}

	public static void AddPlayerBattleConfig(FlatBufferBuilder builder, Offset<ISunSpiritPlayerBattleConfig> playerBattleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, playerBattleConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISunSpiritCollectComponent> EndISunSpiritCollectComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISunSpiritCollectComponent>(builder.EndTable());
	}

	public ISunSpiritCollectComponentT UnPack()
	{
		ISunSpiritCollectComponentT sunSpiritCollectComponentT = new ISunSpiritCollectComponentT();
		UnPackTo(sunSpiritCollectComponentT);
		return sunSpiritCollectComponentT;
	}

	public void UnPackTo(ISunSpiritCollectComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AreaId = AreaId;
		_o.SunSpiritScale = SunSpiritScale;
		_o.PlayerBattleConfig = (PlayerBattleConfig.HasValue ? PlayerBattleConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISunSpiritCollectComponent> Pack(FlatBufferBuilder builder, ISunSpiritCollectComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISunSpiritPlayerBattleConfig> playerBattleConfigOffset = ((_o.PlayerBattleConfig == null) ? default(Offset<ISunSpiritPlayerBattleConfig>) : ISunSpiritPlayerBattleConfig.Pack(builder, _o.PlayerBattleConfig));
		return CreateISunSpiritCollectComponent(builder, _o.Disabled, _o.AreaId, _o.SunSpiritScale, playerBattleConfigOffset, _o.NullMask);
	}
}
