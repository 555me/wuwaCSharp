using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILevelPlayRecallData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERecallDataType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERecallDataType.LevelPlay;
			}
			return (ERecallDataType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public ILevelPlayRecallConfig? RecallConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRecallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlayRecallData GetRootAsILevelPlayRecallData(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayRecallData(_bb, default);
	}

	public static ILevelPlayRecallData GetRootAsILevelPlayRecallData(ByteBuffer _bb, ILevelPlayRecallData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayRecallData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILevelPlayRecallData> CreateILevelPlayRecallData(FlatBufferBuilder builder, ERecallDataType Type = ERecallDataType.LevelPlay, int Id = 0, Offset<ILevelPlayRecallConfig> RecallConfigOffset = default(Offset<ILevelPlayRecallConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRecallConfig(builder, RecallConfigOffset);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndILevelPlayRecallData(builder);
	}

	public static void StartILevelPlayRecallData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ERecallDataType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddRecallConfig(FlatBufferBuilder builder, Offset<ILevelPlayRecallConfig> recallConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, recallConfigOffset.Value, 0);
	}

	public static Offset<ILevelPlayRecallData> EndILevelPlayRecallData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayRecallData>(builder.EndTable());
	}

	public ILevelPlayRecallDataT UnPack()
	{
		ILevelPlayRecallDataT levelPlayRecallDataT = new ILevelPlayRecallDataT();
		UnPackTo(levelPlayRecallDataT);
		return levelPlayRecallDataT;
	}

	public void UnPackTo(ILevelPlayRecallDataT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.RecallConfig = (RecallConfig.HasValue ? RecallConfig.Value.UnPack() : null);
	}

	public static Offset<ILevelPlayRecallData> Pack(FlatBufferBuilder builder, ILevelPlayRecallDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ILevelPlayRecallConfig> recallConfigOffset = ((_o.RecallConfig == null) ? default(Offset<ILevelPlayRecallConfig>) : ILevelPlayRecallConfig.Pack(builder, _o.RecallConfig));
		return CreateILevelPlayRecallData(builder, _o.Type, _o.Id, recallConfigOffset);
	}
}
