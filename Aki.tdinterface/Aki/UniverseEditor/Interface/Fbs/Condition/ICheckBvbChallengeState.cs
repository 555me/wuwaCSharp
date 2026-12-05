using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckBvbChallengeState : IFlatbufferObject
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

	public EBvbChallengeStateType ChallengeState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EBvbChallengeStateType.Default;
			}
			return (EBvbChallengeStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckBvbChallengeState GetRootAsICheckBvbChallengeState(ByteBuffer _bb)
	{
		return GetRootAsICheckBvbChallengeState(_bb, default);
	}

	public static ICheckBvbChallengeState GetRootAsICheckBvbChallengeState(ByteBuffer _bb, ICheckBvbChallengeState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckBvbChallengeState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckBvbChallengeState> CreateICheckBvbChallengeState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int ChallengeId = 0, EBvbChallengeStateType ChallengeState = EBvbChallengeStateType.Default)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddChallengeId(builder, ChallengeId);
		AddChallengeState(builder, ChallengeState);
		AddType(builder, Type);
		return EndICheckBvbChallengeState(builder);
	}

	public static void StartICheckBvbChallengeState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChallengeId(FlatBufferBuilder builder, int challengeId)
	{
		builder.AddInt(1, challengeId, 0);
	}

	public static void AddChallengeState(FlatBufferBuilder builder, EBvbChallengeStateType challengeState)
	{
		builder.AddByte(2, (byte)challengeState, (byte)0);
	}

	public static Offset<ICheckBvbChallengeState> EndICheckBvbChallengeState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckBvbChallengeState>(builder.EndTable());
	}

	public ICheckBvbChallengeStateT UnPack()
	{
		ICheckBvbChallengeStateT checkBvbChallengeStateT = new ICheckBvbChallengeStateT();
		UnPackTo(checkBvbChallengeStateT);
		return checkBvbChallengeStateT;
	}

	public void UnPackTo(ICheckBvbChallengeStateT _o)
	{
		_o.Type = Type;
		_o.ChallengeId = ChallengeId;
		_o.ChallengeState = ChallengeState;
	}

	public static Offset<ICheckBvbChallengeState> Pack(FlatBufferBuilder builder, ICheckBvbChallengeStateT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckBvbChallengeState(builder, _o.Type, _o.ChallengeId, _o.ChallengeState);
	}
}
