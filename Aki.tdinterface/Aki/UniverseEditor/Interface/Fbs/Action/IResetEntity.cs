using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TResetEntityConfig ResetEntityConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TResetEntityConfig.NONE;
			}
			return (TResetEntityConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetEntity GetRootAsIResetEntity(ByteBuffer _bb)
	{
		return GetRootAsIResetEntity(_bb, default);
	}

	public static IResetEntity GetRootAsIResetEntity(ByteBuffer _bb, IResetEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ResetEntityConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IJigsawItemEntity ResetEntityConfigAsIJigsawItemEntity()
	{
		return this.ResetEntityConfig<IJigsawItemEntity>().Value;
	}

	public IResetTeleControlEntity ResetEntityConfigAsIResetTeleControlEntity()
	{
		return this.ResetEntityConfig<IResetTeleControlEntity>().Value;
	}

	public static Offset<IResetEntity> CreateIResetEntity(FlatBufferBuilder builder, TResetEntityConfig ResetEntityConfig_type = TResetEntityConfig.NONE, int ResetEntityConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddResetEntityConfig(builder, ResetEntityConfigOffset);
		AddResetEntityConfigType(builder, ResetEntityConfig_type);
		return EndIResetEntity(builder);
	}

	public static void StartIResetEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddResetEntityConfigType(FlatBufferBuilder builder, TResetEntityConfig resetEntityConfigType)
	{
		builder.AddByte(0, (byte)resetEntityConfigType, (byte)0);
	}

	public static void AddResetEntityConfig(FlatBufferBuilder builder, int resetEntityConfigOffset)
	{
		builder.AddOffset(1, resetEntityConfigOffset, 0);
	}

	public static Offset<IResetEntity> EndIResetEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetEntity>(builder.EndTable());
	}

	public IResetEntityT UnPack()
	{
		IResetEntityT resetEntityT = new IResetEntityT();
		UnPackTo(resetEntityT);
		return resetEntityT;
	}

	public void UnPackTo(IResetEntityT _o)
	{
		_o.ResetEntityConfig = new TResetEntityConfigUnion();
		_o.ResetEntityConfig.Type = ResetEntityConfigType;
		switch (ResetEntityConfigType)
		{
		case TResetEntityConfig.IJigsawItemEntity:
			_o.ResetEntityConfig.Value = (this.ResetEntityConfig<IJigsawItemEntity>().HasValue ? this.ResetEntityConfig<IJigsawItemEntity>().Value.UnPack() : null);
			break;
		case TResetEntityConfig.IResetTeleControlEntity:
			_o.ResetEntityConfig.Value = (this.ResetEntityConfig<IResetTeleControlEntity>().HasValue ? this.ResetEntityConfig<IResetTeleControlEntity>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IResetEntity> Pack(FlatBufferBuilder builder, IResetEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TResetEntityConfig resetEntityConfig_type = ((_o.ResetEntityConfig != null) ? _o.ResetEntityConfig.Type : TResetEntityConfig.NONE);
		int resetEntityConfigOffset = ((_o.ResetEntityConfig != null) ? TResetEntityConfigUnion.Pack(builder, _o.ResetEntityConfig) : 0);
		return CreateIResetEntity(builder, resetEntityConfig_type, resetEntityConfigOffset);
	}
}
