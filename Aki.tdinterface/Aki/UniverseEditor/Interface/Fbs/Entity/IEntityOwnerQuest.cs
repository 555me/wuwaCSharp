using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityOwnerQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityOwnerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityOwnerType.Quest;
			}
			return (EEntityOwnerType)__p.bb.Get(num + __p.bb_pos);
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

	public static IEntityOwnerQuest GetRootAsIEntityOwnerQuest(ByteBuffer _bb)
	{
		return GetRootAsIEntityOwnerQuest(_bb, default);
	}

	public static IEntityOwnerQuest GetRootAsIEntityOwnerQuest(ByteBuffer _bb, IEntityOwnerQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityOwnerQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityOwnerQuest> CreateIEntityOwnerQuest(FlatBufferBuilder builder, EEntityOwnerType Type = EEntityOwnerType.Quest, int QuestId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddQuestId(builder, QuestId);
		AddType(builder, Type);
		return EndIEntityOwnerQuest(builder);
	}

	public static void StartIEntityOwnerQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityOwnerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(1, questId, 0);
	}

	public static Offset<IEntityOwnerQuest> EndIEntityOwnerQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityOwnerQuest>(builder.EndTable());
	}

	public IEntityOwnerQuestT UnPack()
	{
		IEntityOwnerQuestT entityOwnerQuestT = new IEntityOwnerQuestT();
		UnPackTo(entityOwnerQuestT);
		return entityOwnerQuestT;
	}

	public void UnPackTo(IEntityOwnerQuestT _o)
	{
		_o.Type = Type;
		_o.QuestId = QuestId;
	}

	public static Offset<IEntityOwnerQuest> Pack(FlatBufferBuilder builder, IEntityOwnerQuestT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEntityOwnerQuest(builder, _o.Type, _o.QuestId);
	}
}
