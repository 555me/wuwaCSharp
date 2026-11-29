using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyEntityDecoration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public TEntityDecorationConfig ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TEntityDecorationConfig.NONE;
			}
			return (TEntityDecorationConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifyEntityDecoration GetRootAsIModifyEntityDecoration(ByteBuffer _bb)
	{
		return GetRootAsIModifyEntityDecoration(_bb, default);
	}

	public static IModifyEntityDecoration GetRootAsIModifyEntityDecoration(ByteBuffer _bb, IModifyEntityDecoration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyEntityDecoration __assign(int _i, ByteBuffer _bb)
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

	public IAddEntityDecoration ConfigAsIAddEntityDecoration()
	{
		return this.Config<IAddEntityDecoration>().Value;
	}

	public IRemoveEntityDecoration ConfigAsIRemoveEntityDecoration()
	{
		return this.Config<IRemoveEntityDecoration>().Value;
	}

	public static Offset<IModifyEntityDecoration> CreateIModifyEntityDecoration(FlatBufferBuilder builder, int EntityId = 0, TEntityDecorationConfig Config_type = TEntityDecorationConfig.NONE, int ConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddEntityId(builder, EntityId);
		AddConfigType(builder, Config_type);
		return EndIModifyEntityDecoration(builder);
	}

	public static void StartIModifyEntityDecoration(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TEntityDecorationConfig configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<IModifyEntityDecoration> EndIModifyEntityDecoration(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyEntityDecoration>(builder.EndTable());
	}

	public IModifyEntityDecorationT UnPack()
	{
		IModifyEntityDecorationT modifyEntityDecorationT = new IModifyEntityDecorationT();
		UnPackTo(modifyEntityDecorationT);
		return modifyEntityDecorationT;
	}

	public void UnPackTo(IModifyEntityDecorationT _o)
	{
		_o.EntityId = EntityId;
		_o.Config = new TEntityDecorationConfigUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TEntityDecorationConfig.IAddEntityDecoration:
			_o.Config.Value = (this.Config<IAddEntityDecoration>().HasValue ? this.Config<IAddEntityDecoration>().Value.UnPack() : null);
			break;
		case TEntityDecorationConfig.IRemoveEntityDecoration:
			_o.Config.Value = (this.Config<IRemoveEntityDecoration>().HasValue ? this.Config<IRemoveEntityDecoration>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IModifyEntityDecoration> Pack(FlatBufferBuilder builder, IModifyEntityDecorationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEntityDecorationConfig config_type = ((_o.Config != null) ? _o.Config.Type : TEntityDecorationConfig.NONE);
		int configOffset = ((_o.Config != null) ? TEntityDecorationConfigUnion.Pack(builder, _o.Config) : 0);
		return CreateIModifyEntityDecoration(builder, _o.EntityId, config_type, configOffset);
	}
}
