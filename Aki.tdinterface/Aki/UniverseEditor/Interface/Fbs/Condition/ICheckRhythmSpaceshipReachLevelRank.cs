using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRhythmSpaceshipReachLevelRank : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RhythmSpaceshipLevelId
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

	public ERhythmSpaceshipLevelRank Rank
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERhythmSpaceshipLevelRank.None;
			}
			return (ERhythmSpaceshipLevelRank)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckRhythmSpaceshipReachLevelRank GetRootAsICheckRhythmSpaceshipReachLevelRank(ByteBuffer _bb)
	{
		return GetRootAsICheckRhythmSpaceshipReachLevelRank(_bb, default);
	}

	public static ICheckRhythmSpaceshipReachLevelRank GetRootAsICheckRhythmSpaceshipReachLevelRank(ByteBuffer _bb, ICheckRhythmSpaceshipReachLevelRank obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRhythmSpaceshipReachLevelRank __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckRhythmSpaceshipReachLevelRank> CreateICheckRhythmSpaceshipReachLevelRank(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int RhythmSpaceshipLevelId = 0, ERhythmSpaceshipLevelRank Rank = ERhythmSpaceshipLevelRank.None)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRhythmSpaceshipLevelId(builder, RhythmSpaceshipLevelId);
		AddRank(builder, Rank);
		AddType(builder, Type);
		return EndICheckRhythmSpaceshipReachLevelRank(builder);
	}

	public static void StartICheckRhythmSpaceshipReachLevelRank(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRhythmSpaceshipLevelId(FlatBufferBuilder builder, int rhythmSpaceshipLevelId)
	{
		builder.AddInt(1, rhythmSpaceshipLevelId, 0);
	}

	public static void AddRank(FlatBufferBuilder builder, ERhythmSpaceshipLevelRank rank)
	{
		builder.AddByte(2, (byte)rank, (byte)0);
	}

	public static Offset<ICheckRhythmSpaceshipReachLevelRank> EndICheckRhythmSpaceshipReachLevelRank(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckRhythmSpaceshipReachLevelRank>(builder.EndTable());
	}

	public ICheckRhythmSpaceshipReachLevelRankT UnPack()
	{
		ICheckRhythmSpaceshipReachLevelRankT checkRhythmSpaceshipReachLevelRankT = new ICheckRhythmSpaceshipReachLevelRankT();
		UnPackTo(checkRhythmSpaceshipReachLevelRankT);
		return checkRhythmSpaceshipReachLevelRankT;
	}

	public void UnPackTo(ICheckRhythmSpaceshipReachLevelRankT _o)
	{
		_o.Type = Type;
		_o.RhythmSpaceshipLevelId = RhythmSpaceshipLevelId;
		_o.Rank = Rank;
	}

	public static Offset<ICheckRhythmSpaceshipReachLevelRank> Pack(FlatBufferBuilder builder, ICheckRhythmSpaceshipReachLevelRankT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckRhythmSpaceshipReachLevelRank(builder, _o.Type, _o.RhythmSpaceshipLevelId, _o.Rank);
	}
}
