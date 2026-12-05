using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IAcceptQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int QuestId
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

	public static IAcceptQuest GetRootAsIAcceptQuest(ByteBuffer _bb)
	{
		return GetRootAsIAcceptQuest(_bb, default);
	}

	public static IAcceptQuest GetRootAsIAcceptQuest(ByteBuffer _bb, IAcceptQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAcceptQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAcceptQuest> CreateIAcceptQuest(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int QuestId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddQuestId(builder, QuestId);
		AddType(builder, Type);
		return EndIAcceptQuest(builder);
	}

	public static void StartIAcceptQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(1, questId, 0);
	}

	public static Offset<IAcceptQuest> EndIAcceptQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAcceptQuest>(builder.EndTable());
	}

	public IAcceptQuestT UnPack()
	{
		IAcceptQuestT acceptQuestT = new IAcceptQuestT();
		UnPackTo(acceptQuestT);
		return acceptQuestT;
	}

	public void UnPackTo(IAcceptQuestT _o)
	{
		_o.Type = Type;
		_o.QuestId = QuestId;
	}

	public static Offset<IAcceptQuest> Pack(FlatBufferBuilder builder, IAcceptQuestT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAcceptQuest(builder, _o.Type, _o.QuestId);
	}
}
