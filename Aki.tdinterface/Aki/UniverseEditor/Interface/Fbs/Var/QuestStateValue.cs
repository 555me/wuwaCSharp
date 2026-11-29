using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct QuestStateValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestState Value
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestState.InActive;
			}
			return (EQuestState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static QuestStateValue GetRootAsQuestStateValue(ByteBuffer _bb)
	{
		return GetRootAsQuestStateValue(_bb, default);
	}

	public static QuestStateValue GetRootAsQuestStateValue(ByteBuffer _bb, QuestStateValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public QuestStateValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<QuestStateValue> CreateQuestStateValue(FlatBufferBuilder builder, EQuestState value = EQuestState.InActive)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, value);
		return EndQuestStateValue(builder);
	}

	public static void StartQuestStateValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, EQuestState value)
	{
		builder.AddByte(0, (byte)value, (byte)0);
	}

	public static Offset<QuestStateValue> EndQuestStateValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<QuestStateValue>(builder.EndTable());
	}

	public QuestStateValueT UnPack()
	{
		QuestStateValueT questStateValueT = new QuestStateValueT();
		UnPackTo(questStateValueT);
		return questStateValueT;
	}

	public void UnPackTo(QuestStateValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<QuestStateValue> Pack(FlatBufferBuilder builder, QuestStateValueT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateQuestStateValue(builder, _o.Value);
	}
}
