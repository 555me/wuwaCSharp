using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifySceneUiSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSceneUiSubtitleOperation ConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSceneUiSubtitleOperation.NONE;
			}
			return (TSceneUiSubtitleOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifySceneUiSubtitle GetRootAsIModifySceneUiSubtitle(ByteBuffer _bb)
	{
		return GetRootAsIModifySceneUiSubtitle(_bb, default);
	}

	public static IModifySceneUiSubtitle GetRootAsIModifySceneUiSubtitle(ByteBuffer _bb, IModifySceneUiSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifySceneUiSubtitle __assign(int _i, ByteBuffer _bb)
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

	public IRemoveSceneUiSubtitle ConfigAsIRemoveSceneUiSubtitle()
	{
		return this.Config<IRemoveSceneUiSubtitle>().Value;
	}

	public ISpawnSceneUiSubtitle ConfigAsISpawnSceneUiSubtitle()
	{
		return this.Config<ISpawnSceneUiSubtitle>().Value;
	}

	public static Offset<IModifySceneUiSubtitle> CreateIModifySceneUiSubtitle(FlatBufferBuilder builder, TSceneUiSubtitleOperation Config_type = TSceneUiSubtitleOperation.NONE, int ConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		return EndIModifySceneUiSubtitle(builder);
	}

	public static void StartIModifySceneUiSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TSceneUiSubtitleOperation configType)
	{
		builder.AddByte(0, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(1, configOffset, 0);
	}

	public static Offset<IModifySceneUiSubtitle> EndIModifySceneUiSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifySceneUiSubtitle>(builder.EndTable());
	}

	public IModifySceneUiSubtitleT UnPack()
	{
		IModifySceneUiSubtitleT modifySceneUiSubtitleT = new IModifySceneUiSubtitleT();
		UnPackTo(modifySceneUiSubtitleT);
		return modifySceneUiSubtitleT;
	}

	public void UnPackTo(IModifySceneUiSubtitleT _o)
	{
		_o.Config = new TSceneUiSubtitleOperationUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TSceneUiSubtitleOperation.IRemoveSceneUiSubtitle:
			_o.Config.Value = (this.Config<IRemoveSceneUiSubtitle>().HasValue ? this.Config<IRemoveSceneUiSubtitle>().Value.UnPack() : null);
			break;
		case TSceneUiSubtitleOperation.ISpawnSceneUiSubtitle:
			_o.Config.Value = (this.Config<ISpawnSceneUiSubtitle>().HasValue ? this.Config<ISpawnSceneUiSubtitle>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IModifySceneUiSubtitle> Pack(FlatBufferBuilder builder, IModifySceneUiSubtitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSceneUiSubtitleOperation config_type = ((_o.Config != null) ? _o.Config.Type : TSceneUiSubtitleOperation.NONE);
		int configOffset = ((_o.Config != null) ? TSceneUiSubtitleOperationUnion.Pack(builder, _o.Config) : 0);
		return CreateIModifySceneUiSubtitle(builder, config_type, configOffset);
	}
}
