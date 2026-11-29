using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckChildQuestFinished : IFlatbufferObject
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

	public int ChildQuestId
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

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICheckChildQuestFinished GetRootAsICheckChildQuestFinished(ByteBuffer _bb)
	{
		return GetRootAsICheckChildQuestFinished(_bb, default);
	}

	public static ICheckChildQuestFinished GetRootAsICheckChildQuestFinished(ByteBuffer _bb, ICheckChildQuestFinished obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckChildQuestFinished __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckChildQuestFinished> CreateICheckChildQuestFinished(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int QuestId = 0, int ChildQuestId = 0, ECompare Compare = ECompare.Eq, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddChildQuestId(builder, ChildQuestId);
		AddQuestId(builder, QuestId);
		AddNullMask(builder, NullMask);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICheckChildQuestFinished(builder);
	}

	public static void StartICheckChildQuestFinished(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(1, questId, 0);
	}

	public static void AddChildQuestId(FlatBufferBuilder builder, int childQuestId)
	{
		builder.AddInt(2, childQuestId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(3, (byte)compare, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ICheckChildQuestFinished> EndICheckChildQuestFinished(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckChildQuestFinished>(builder.EndTable());
	}

	public ICheckChildQuestFinishedT UnPack()
	{
		ICheckChildQuestFinishedT checkChildQuestFinishedT = new ICheckChildQuestFinishedT();
		UnPackTo(checkChildQuestFinishedT);
		return checkChildQuestFinishedT;
	}

	public void UnPackTo(ICheckChildQuestFinishedT _o)
	{
		_o.Type = Type;
		_o.QuestId = QuestId;
		_o.ChildQuestId = ChildQuestId;
		_o.Compare = Compare;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckChildQuestFinished> Pack(FlatBufferBuilder builder, ICheckChildQuestFinishedT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckChildQuestFinished(builder, _o.Type, _o.QuestId, _o.ChildQuestId, _o.Compare, _o.NullMask);
	}
}
