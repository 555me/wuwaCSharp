using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientSetPlayerPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TClientTeleportConfig TelePortConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TClientTeleportConfig.NONE;
			}
			return (TClientTeleportConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientSetPlayerPos GetRootAsIClientSetPlayerPos(ByteBuffer _bb)
	{
		return GetRootAsIClientSetPlayerPos(_bb, default);
	}

	public static IClientSetPlayerPos GetRootAsIClientSetPlayerPos(ByteBuffer _bb, IClientSetPlayerPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientSetPlayerPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TelePortConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientTpRelativeEntityPos TelePortConfigAsIClientTpRelativeEntityPos()
	{
		return this.TelePortConfig<IClientTpRelativeEntityPos>().Value;
	}

	public IClientTpToStreamingTargetPoint TelePortConfigAsIClientTpToStreamingTargetPoint()
	{
		return this.TelePortConfig<IClientTpToStreamingTargetPoint>().Value;
	}

	public static Offset<IClientSetPlayerPos> CreateIClientSetPlayerPos(FlatBufferBuilder builder, TClientTeleportConfig TelePortConfig_type = TClientTeleportConfig.NONE, int TelePortConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTelePortConfig(builder, TelePortConfigOffset);
		AddTelePortConfigType(builder, TelePortConfig_type);
		return EndIClientSetPlayerPos(builder);
	}

	public static void StartIClientSetPlayerPos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTelePortConfigType(FlatBufferBuilder builder, TClientTeleportConfig telePortConfigType)
	{
		builder.AddByte(0, (byte)telePortConfigType, (byte)0);
	}

	public static void AddTelePortConfig(FlatBufferBuilder builder, int telePortConfigOffset)
	{
		builder.AddOffset(1, telePortConfigOffset, 0);
	}

	public static Offset<IClientSetPlayerPos> EndIClientSetPlayerPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientSetPlayerPos>(builder.EndTable());
	}

	public IClientSetPlayerPosT UnPack()
	{
		IClientSetPlayerPosT clientSetPlayerPosT = new IClientSetPlayerPosT();
		UnPackTo(clientSetPlayerPosT);
		return clientSetPlayerPosT;
	}

	public void UnPackTo(IClientSetPlayerPosT _o)
	{
		_o.TelePortConfig = new TClientTeleportConfigUnion();
		_o.TelePortConfig.Type = TelePortConfigType;
		switch (TelePortConfigType)
		{
		case TClientTeleportConfig.IClientTpRelativeEntityPos:
			_o.TelePortConfig.Value = (this.TelePortConfig<IClientTpRelativeEntityPos>().HasValue ? this.TelePortConfig<IClientTpRelativeEntityPos>().Value.UnPack() : null);
			break;
		case TClientTeleportConfig.IClientTpToStreamingTargetPoint:
			_o.TelePortConfig.Value = (this.TelePortConfig<IClientTpToStreamingTargetPoint>().HasValue ? this.TelePortConfig<IClientTpToStreamingTargetPoint>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientSetPlayerPos> Pack(FlatBufferBuilder builder, IClientSetPlayerPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TClientTeleportConfig telePortConfig_type = ((_o.TelePortConfig != null) ? _o.TelePortConfig.Type : TClientTeleportConfig.NONE);
		int telePortConfigOffset = ((_o.TelePortConfig != null) ? TClientTeleportConfigUnion.Pack(builder, _o.TelePortConfig) : 0);
		return CreateIClientSetPlayerPos(builder, telePortConfig_type, telePortConfigOffset);
	}
}
