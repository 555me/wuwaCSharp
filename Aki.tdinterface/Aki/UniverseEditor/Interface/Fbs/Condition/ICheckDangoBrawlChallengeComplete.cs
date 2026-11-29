using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckDangoBrawlChallengeComplete : IFlatbufferObject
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

	public int ChallengeId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckDangoBrawlChallengeComplete GetRootAsICheckDangoBrawlChallengeComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckDangoBrawlChallengeComplete(_bb, default);
	}

	public static ICheckDangoBrawlChallengeComplete GetRootAsICheckDangoBrawlChallengeComplete(ByteBuffer _bb, ICheckDangoBrawlChallengeComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckDangoBrawlChallengeComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckDangoBrawlChallengeComplete> CreateICheckDangoBrawlChallengeComplete(FlatBufferBuilder builder, ECheckSystemStateType Type = ECheckSystemStateType.TrackMoonBuilding, int ChallengeId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddChallengeId(builder, ChallengeId);
		AddType(builder, Type);
		return EndICheckDangoBrawlChallengeComplete(builder);
	}

	public static void StartICheckDangoBrawlChallengeComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckSystemStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChallengeId(FlatBufferBuilder builder, int challengeId)
	{
		builder.AddInt(1, challengeId, 0);
	}

	public static Offset<ICheckDangoBrawlChallengeComplete> EndICheckDangoBrawlChallengeComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckDangoBrawlChallengeComplete>(builder.EndTable());
	}

	public ICheckDangoBrawlChallengeCompleteT UnPack()
	{
		ICheckDangoBrawlChallengeCompleteT checkDangoBrawlChallengeCompleteT = new ICheckDangoBrawlChallengeCompleteT();
		UnPackTo(checkDangoBrawlChallengeCompleteT);
		return checkDangoBrawlChallengeCompleteT;
	}

	public void UnPackTo(ICheckDangoBrawlChallengeCompleteT _o)
	{
		_o.Type = Type;
		_o.ChallengeId = ChallengeId;
	}

	public static Offset<ICheckDangoBrawlChallengeComplete> Pack(FlatBufferBuilder builder, ICheckDangoBrawlChallengeCompleteT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckDangoBrawlChallengeComplete(builder, _o.Type, _o.ChallengeId);
	}
}
