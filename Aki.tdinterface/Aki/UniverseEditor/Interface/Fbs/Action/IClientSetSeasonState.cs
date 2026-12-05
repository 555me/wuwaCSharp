using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientSetSeasonState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int VolumeId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TClientSetSeasonState ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientSetSeasonState.NONE;
			}
			return (TClientSetSeasonState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientSetSeasonState GetRootAsIClientSetSeasonState(ByteBuffer _bb)
	{
		return GetRootAsIClientSetSeasonState(_bb, default);
	}

	public static IClientSetSeasonState GetRootAsIClientSetSeasonState(ByteBuffer _bb, IClientSetSeasonState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientSetSeasonState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILoopSeasonChange ConfigAsILoopSeasonChange()
	{
		return this.Config<ILoopSeasonChange>().Value;
	}

	public ISwitchSeason ConfigAsISwitchSeason()
	{
		return this.Config<ISwitchSeason>().Value;
	}

	public static Offset<IClientSetSeasonState> CreateIClientSetSeasonState(FlatBufferBuilder builder, int VolumeId = 0, TClientSetSeasonState Config_type = TClientSetSeasonState.NONE, int ConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddVolumeId(builder, VolumeId);
		AddConfigType(builder, Config_type);
		return EndIClientSetSeasonState(builder);
	}

	public static void StartIClientSetSeasonState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddVolumeId(FlatBufferBuilder builder, int volumeId)
	{
		builder.AddInt(0, volumeId, 0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TClientSetSeasonState configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<IClientSetSeasonState> EndIClientSetSeasonState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientSetSeasonState>(builder.EndTable());
	}

	public IClientSetSeasonStateT UnPack()
	{
		IClientSetSeasonStateT clientSetSeasonStateT = new IClientSetSeasonStateT();
		UnPackTo(clientSetSeasonStateT);
		return clientSetSeasonStateT;
	}

	public void UnPackTo(IClientSetSeasonStateT _o)
	{
		_o.VolumeId = VolumeId;
		_o.Config = new TClientSetSeasonStateUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TClientSetSeasonState.ILoopSeasonChange:
			_o.Config.Value = (this.Config<ILoopSeasonChange>().HasValue ? this.Config<ILoopSeasonChange>().Value.UnPack() : null);
			break;
		case TClientSetSeasonState.ISwitchSeason:
			_o.Config.Value = (this.Config<ISwitchSeason>().HasValue ? this.Config<ISwitchSeason>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientSetSeasonState> Pack(FlatBufferBuilder builder, IClientSetSeasonStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TClientSetSeasonState config_type = ((_o.Config != null) ? _o.Config.Type : TClientSetSeasonState.NONE);
		int configOffset = ((_o.Config != null) ? TClientSetSeasonStateUnion.Pack(builder, _o.Config) : 0);
		return CreateIClientSetSeasonState(builder, _o.VolumeId, config_type, configOffset);
	}
}
