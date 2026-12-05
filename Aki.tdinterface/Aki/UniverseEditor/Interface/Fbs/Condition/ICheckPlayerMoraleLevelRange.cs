using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPlayerMoraleLevelRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MinMoraleLevel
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

	public int MaxMoraleLevel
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPlayerMoraleLevelRange GetRootAsICheckPlayerMoraleLevelRange(ByteBuffer _bb)
	{
		return GetRootAsICheckPlayerMoraleLevelRange(_bb, default);
	}

	public static ICheckPlayerMoraleLevelRange GetRootAsICheckPlayerMoraleLevelRange(ByteBuffer _bb, ICheckPlayerMoraleLevelRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPlayerMoraleLevelRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPlayerMoraleLevelRange> CreateICheckPlayerMoraleLevelRange(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int MinMoraleLevel = 0, int MaxMoraleLevel = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMaxMoraleLevel(builder, MaxMoraleLevel);
		AddMinMoraleLevel(builder, MinMoraleLevel);
		AddType(builder, Type);
		return EndICheckPlayerMoraleLevelRange(builder);
	}

	public static void StartICheckPlayerMoraleLevelRange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMinMoraleLevel(FlatBufferBuilder builder, int minMoraleLevel)
	{
		builder.AddInt(1, minMoraleLevel, 0);
	}

	public static void AddMaxMoraleLevel(FlatBufferBuilder builder, int maxMoraleLevel)
	{
		builder.AddInt(2, maxMoraleLevel, 0);
	}

	public static Offset<ICheckPlayerMoraleLevelRange> EndICheckPlayerMoraleLevelRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPlayerMoraleLevelRange>(builder.EndTable());
	}

	public ICheckPlayerMoraleLevelRangeT UnPack()
	{
		ICheckPlayerMoraleLevelRangeT checkPlayerMoraleLevelRangeT = new ICheckPlayerMoraleLevelRangeT();
		UnPackTo(checkPlayerMoraleLevelRangeT);
		return checkPlayerMoraleLevelRangeT;
	}

	public void UnPackTo(ICheckPlayerMoraleLevelRangeT _o)
	{
		_o.Type = Type;
		_o.MinMoraleLevel = MinMoraleLevel;
		_o.MaxMoraleLevel = MaxMoraleLevel;
	}

	public static Offset<ICheckPlayerMoraleLevelRange> Pack(FlatBufferBuilder builder, ICheckPlayerMoraleLevelRangeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPlayerMoraleLevelRange(builder, _o.Type, _o.MinMoraleLevel, _o.MaxMoraleLevel);
	}
}
