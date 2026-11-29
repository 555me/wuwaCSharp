using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreQuest : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisibleCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisibleCondition.Weather;
			}
			return (EVisibleCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PreQuestId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPreQuest GetRootAsIPreQuest(ByteBuffer _bb)
	{
		return GetRootAsIPreQuest(_bb, default);
	}

	public static IPreQuest GetRootAsIPreQuest(ByteBuffer _bb, IPreQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreQuest> CreateIPreQuest(FlatBufferBuilder builder, EVisibleCondition Type = EVisibleCondition.Weather, ECompare Compare = ECompare.Eq, int PreQuestId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPreQuestId(builder, PreQuestId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIPreQuest(builder);
	}

	public static void StartIPreQuest(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVisibleCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddPreQuestId(FlatBufferBuilder builder, int preQuestId)
	{
		builder.AddInt(2, preQuestId, 0);
	}

	public static Offset<IPreQuest> EndIPreQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreQuest>(builder.EndTable());
	}

	public IPreQuestT UnPack()
	{
		IPreQuestT preQuestT = new IPreQuestT();
		UnPackTo(preQuestT);
		return preQuestT;
	}

	public void UnPackTo(IPreQuestT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.PreQuestId = PreQuestId;
	}

	public static Offset<IPreQuest> Pack(FlatBufferBuilder builder, IPreQuestT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPreQuest(builder, _o.Type, _o.Compare, _o.PreQuestId);
	}
}
