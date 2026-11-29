using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsDestroy
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IDestroyQuest GetRootAsIDestroyQuest(ByteBuffer _bb)
	{
		return GetRootAsIDestroyQuest(_bb, default);
	}

	public static IDestroyQuest GetRootAsIDestroyQuest(ByteBuffer _bb, IDestroyQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDestroyQuest> CreateIDestroyQuest(FlatBufferBuilder builder, int QuestId = 0, bool IsDestroy = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddQuestId(builder, QuestId);
		AddNullMask(builder, NullMask);
		AddIsDestroy(builder, IsDestroy);
		return EndIDestroyQuest(builder);
	}

	public static void StartIDestroyQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddQuestId(FlatBufferBuilder builder, int questId)
	{
		builder.AddInt(0, questId, 0);
	}

	public static void AddIsDestroy(FlatBufferBuilder builder, bool isDestroy)
	{
		builder.AddBool(1, isDestroy, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDestroyQuest> EndIDestroyQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyQuest>(builder.EndTable());
	}

	public IDestroyQuestT UnPack()
	{
		IDestroyQuestT destroyQuestT = new IDestroyQuestT();
		UnPackTo(destroyQuestT);
		return destroyQuestT;
	}

	public void UnPackTo(IDestroyQuestT _o)
	{
		_o.QuestId = QuestId;
		_o.IsDestroy = IsDestroy;
		_o.NullMask = NullMask;
	}

	public static Offset<IDestroyQuest> Pack(FlatBufferBuilder builder, IDestroyQuestT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDestroyQuest(builder, _o.QuestId, _o.IsDestroy, _o.NullMask);
	}
}
