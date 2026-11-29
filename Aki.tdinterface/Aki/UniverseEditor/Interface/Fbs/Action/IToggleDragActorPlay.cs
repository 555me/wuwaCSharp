using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleDragActorPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TToggleDragActorPlay ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TToggleDragActorPlay.NONE;
			}
			return (TToggleDragActorPlay)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleDragActorPlay GetRootAsIToggleDragActorPlay(ByteBuffer _bb)
	{
		return GetRootAsIToggleDragActorPlay(_bb, default);
	}

	public static IToggleDragActorPlay GetRootAsIToggleDragActorPlay(ByteBuffer _bb, IToggleDragActorPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleDragActorPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IToggleDragActorPlayDisable ConfigAsIToggleDragActorPlayDisable()
	{
		return this.Config<IToggleDragActorPlayDisable>().Value;
	}

	public IToggleDragActorPlayEnable ConfigAsIToggleDragActorPlayEnable()
	{
		return this.Config<IToggleDragActorPlayEnable>().Value;
	}

	public static Offset<IToggleDragActorPlay> CreateIToggleDragActorPlay(FlatBufferBuilder builder, TToggleDragActorPlay Config_type = TToggleDragActorPlay.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndIToggleDragActorPlay(builder);
	}

	public static void StartIToggleDragActorPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TToggleDragActorPlay configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<IToggleDragActorPlay> EndIToggleDragActorPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleDragActorPlay>(builder.EndTable());
	}

	public IToggleDragActorPlayT UnPack()
	{
		IToggleDragActorPlayT toggleDragActorPlayT = new IToggleDragActorPlayT();
		UnPackTo(toggleDragActorPlayT);
		return toggleDragActorPlayT;
	}

	public void UnPackTo(IToggleDragActorPlayT _o)
	{
		_o.Config = new TToggleDragActorPlayUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TToggleDragActorPlay.IToggleDragActorPlayDisable:
			_o.Config.Value = (this.Config<IToggleDragActorPlayDisable>().HasValue ? this.Config<IToggleDragActorPlayDisable>().Value.UnPack() : null);
			break;
		case TToggleDragActorPlay.IToggleDragActorPlayEnable:
			_o.Config.Value = (this.Config<IToggleDragActorPlayEnable>().HasValue ? this.Config<IToggleDragActorPlayEnable>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IToggleDragActorPlay> Pack(FlatBufferBuilder builder, IToggleDragActorPlayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TToggleDragActorPlay config_type = ((_o.Config != null) ? _o.Config.Type : TToggleDragActorPlay.NONE);
		int configOffset = ((_o.Config != null) ? TToggleDragActorPlayUnion.Pack(builder, _o.Config) : 0);
		return CreateIToggleDragActorPlay(builder, config_type, configOffset);
	}
}
