using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPromptQuestChapterUI : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestChapterState ChapterState
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestChapterState.Start;
			}
			return (EQuestChapterState)__p.bb.Get(num + __p.bb_pos);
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPromptQuestChapterUI GetRootAsIPromptQuestChapterUI(ByteBuffer _bb)
	{
		return GetRootAsIPromptQuestChapterUI(_bb, default);
	}

	public static IPromptQuestChapterUI GetRootAsIPromptQuestChapterUI(ByteBuffer _bb, IPromptQuestChapterUI obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPromptQuestChapterUI __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPromptQuestChapterUI> CreateIPromptQuestChapterUI(FlatBufferBuilder builder, EQuestChapterState ChapterState = EQuestChapterState.Start, int QuestId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddQuestId(builder, QuestId);
		AddNullMask(builder, NullMask);
		AddChapterState(builder, ChapterState);
		return EndIPromptQuestChapterUI(builder);
	}

	public static void StartIPromptQuestChapterUI(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddChapterState(FlatBufferBuilder builder, EQuestChapterState chapterState)
	{
		builder.AddByte(0, (byte)chapterState, (byte)0);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(1, questId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPromptQuestChapterUI> EndIPromptQuestChapterUI(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPromptQuestChapterUI>(builder.EndTable());
	}

	public IPromptQuestChapterUIT UnPack()
	{
		IPromptQuestChapterUIT promptQuestChapterUIT = new IPromptQuestChapterUIT();
		UnPackTo(promptQuestChapterUIT);
		return promptQuestChapterUIT;
	}

	public void UnPackTo(IPromptQuestChapterUIT _o)
	{
		_o.ChapterState = ChapterState;
		_o.QuestId = QuestId;
		_o.NullMask = NullMask;
	}

	public static Offset<IPromptQuestChapterUI> Pack(FlatBufferBuilder builder, IPromptQuestChapterUIT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPromptQuestChapterUI(builder, _o.ChapterState, _o.QuestId, _o.NullMask);
	}
}
