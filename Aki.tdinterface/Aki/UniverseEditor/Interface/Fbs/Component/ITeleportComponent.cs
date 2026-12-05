using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITeleportComponent : IFlatbufferObject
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

	public int TeleporterId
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

	public IPosA? TeleportPos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGravityFlipTeleportConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IGravityFlipTeleportConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ITeleportComponent GetRootAsITeleportComponent(ByteBuffer _bb)
	{
		return GetRootAsITeleportComponent(_bb, default);
	}

	public static ITeleportComponent GetRootAsITeleportComponent(ByteBuffer _bb, ITeleportComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportComponent> CreateITeleportComponent(FlatBufferBuilder builder, bool Disabled = false, int TeleporterId = 0, Offset<IPosA> TeleportPosOffset = default(Offset<IPosA>), Offset<IGravityFlipTeleportConfig> GravityConfigOffset = default(Offset<IGravityFlipTeleportConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddGravityConfig(builder, GravityConfigOffset);
		AddTeleportPos(builder, TeleportPosOffset);
		AddTeleporterId(builder, TeleporterId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndITeleportComponent(builder);
	}

	public static void StartITeleportComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTeleporterId(FlatBufferBuilder builder, int teleporterId)
	{
		builder.AddInt(1, teleporterId, 0);
	}

	public static void AddTeleportPos(FlatBufferBuilder builder, Offset<IPosA> teleportPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, teleportPosOffset.Value, 0);
	}

	public static void AddGravityConfig(FlatBufferBuilder builder, Offset<IGravityFlipTeleportConfig> gravityConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, gravityConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITeleportComponent> EndITeleportComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportComponent>(builder.EndTable());
	}

	public ITeleportComponentT UnPack()
	{
		ITeleportComponentT teleportComponentT = new ITeleportComponentT();
		UnPackTo(teleportComponentT);
		return teleportComponentT;
	}

	public void UnPackTo(ITeleportComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TeleporterId = TeleporterId;
		_o.TeleportPos = (TeleportPos.HasValue ? TeleportPos.Value.UnPack() : null);
		_o.GravityConfig = (GravityConfig.HasValue ? GravityConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportComponent> Pack(FlatBufferBuilder builder, ITeleportComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> teleportPosOffset = ((_o.TeleportPos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.TeleportPos));
		Offset<IGravityFlipTeleportConfig> gravityConfigOffset = ((_o.GravityConfig == null) ? default(Offset<IGravityFlipTeleportConfig>) : IGravityFlipTeleportConfig.Pack(builder, _o.GravityConfig));
		return CreateITeleportComponent(builder, _o.Disabled, _o.TeleporterId, teleportPosOffset, gravityConfigOffset, _o.NullMask);
	}
}
