using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IQuestAreaConflictSelector : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAreaConflictSelector Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAreaConflictSelector.Quest;
			}
			return (EAreaConflictSelector)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public static IQuestAreaConflictSelector GetRootAsIQuestAreaConflictSelector(ByteBuffer _bb)
	{
		return GetRootAsIQuestAreaConflictSelector(_bb, default);
	}

	public static IQuestAreaConflictSelector GetRootAsIQuestAreaConflictSelector(ByteBuffer _bb, IQuestAreaConflictSelector obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestAreaConflictSelector __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuestAreaConflictSelector> CreateIQuestAreaConflictSelector(FlatBufferBuilder builder, EAreaConflictSelector Type = EAreaConflictSelector.Quest, int Id = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIQuestAreaConflictSelector(builder);
	}

	public static void StartIQuestAreaConflictSelector(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAreaConflictSelector type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static Offset<IQuestAreaConflictSelector> EndIQuestAreaConflictSelector(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestAreaConflictSelector>(builder.EndTable());
	}

	public IQuestAreaConflictSelectorT UnPack()
	{
		IQuestAreaConflictSelectorT questAreaConflictSelectorT = new IQuestAreaConflictSelectorT();
		UnPackTo(questAreaConflictSelectorT);
		return questAreaConflictSelectorT;
	}

	public void UnPackTo(IQuestAreaConflictSelectorT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
	}

	public static Offset<IQuestAreaConflictSelector> Pack(FlatBufferBuilder builder, IQuestAreaConflictSelectorT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuestAreaConflictSelector(builder, _o.Type, _o.Id);
	}
}
