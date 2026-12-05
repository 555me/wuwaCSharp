using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritLevelConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IFindSunSpiritGridConfig? GridConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IFindSunSpiritGridConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MaxJumpHeight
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

	public int MaxTimes
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IFindSunSpiritLevelConfig GetRootAsIFindSunSpiritLevelConfig(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritLevelConfig(_bb, default);
	}

	public static IFindSunSpiritLevelConfig GetRootAsIFindSunSpiritLevelConfig(ByteBuffer _bb, IFindSunSpiritLevelConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritLevelConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFindSunSpiritLevelConfig> CreateIFindSunSpiritLevelConfig(FlatBufferBuilder builder, Offset<IFindSunSpiritGridConfig> GridConfigOffset = default(Offset<IFindSunSpiritGridConfig>), int MaxJumpHeight = 0, int MaxTimes = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMaxTimes(builder, MaxTimes);
		AddMaxJumpHeight(builder, MaxJumpHeight);
		AddGridConfig(builder, GridConfigOffset);
		AddNullMask(builder, NullMask);
		return EndIFindSunSpiritLevelConfig(builder);
	}

	public static void StartIFindSunSpiritLevelConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddGridConfig(FlatBufferBuilder builder, Offset<IFindSunSpiritGridConfig> gridConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gridConfigOffset.Value, 0);
	}

	public static void AddMaxJumpHeight(FlatBufferBuilder builder, int maxJumpHeight)
	{
		builder.AddInt(1, maxJumpHeight, 0);
	}

	public static void AddMaxTimes(FlatBufferBuilder builder, int maxTimes)
	{
		builder.AddInt(2, maxTimes, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IFindSunSpiritLevelConfig> EndIFindSunSpiritLevelConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpiritLevelConfig>(builder.EndTable());
	}

	public IFindSunSpiritLevelConfigT UnPack()
	{
		IFindSunSpiritLevelConfigT findSunSpiritLevelConfigT = new IFindSunSpiritLevelConfigT();
		UnPackTo(findSunSpiritLevelConfigT);
		return findSunSpiritLevelConfigT;
	}

	public void UnPackTo(IFindSunSpiritLevelConfigT _o)
	{
		_o.GridConfig = (GridConfig.HasValue ? GridConfig.Value.UnPack() : null);
		_o.MaxJumpHeight = MaxJumpHeight;
		_o.MaxTimes = MaxTimes;
		_o.NullMask = NullMask;
	}

	public static Offset<IFindSunSpiritLevelConfig> Pack(FlatBufferBuilder builder, IFindSunSpiritLevelConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFindSunSpiritGridConfig> gridConfigOffset = ((_o.GridConfig == null) ? default(Offset<IFindSunSpiritGridConfig>) : IFindSunSpiritGridConfig.Pack(builder, _o.GridConfig));
		return CreateIFindSunSpiritLevelConfig(builder, gridConfigOffset, _o.MaxJumpHeight, _o.MaxTimes, _o.NullMask);
	}
}
