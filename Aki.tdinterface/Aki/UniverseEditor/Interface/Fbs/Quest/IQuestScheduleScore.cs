using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleScore : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestScheduleScore GetRootAsIQuestScheduleScore(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleScore(_bb, default);
	}

	public static IQuestScheduleScore GetRootAsIQuestScheduleScore(ByteBuffer _bb, IQuestScheduleScore obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleScore __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestScheduleScore> CreateIQuestScheduleScore(FlatBufferBuilder builder, EQuestScheduleType Type = EQuestScheduleType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIQuestScheduleScore(builder);
	}

	public static void StartIQuestScheduleScore(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EQuestScheduleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IQuestScheduleScore> EndIQuestScheduleScore(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestScheduleScore>(builder.EndTable());
	}

	public IQuestScheduleScoreT UnPack()
	{
		IQuestScheduleScoreT questScheduleScoreT = new IQuestScheduleScoreT();
		UnPackTo(questScheduleScoreT);
		return questScheduleScoreT;
	}

	public void UnPackTo(IQuestScheduleScoreT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IQuestScheduleScore> Pack(FlatBufferBuilder builder, IQuestScheduleScoreT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestScheduleScore(builder, _o.Type);
	}
}
