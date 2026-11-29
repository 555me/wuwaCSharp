using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IBaseAccessQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAccessQuestCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAccessQuestCondition.ExploreLevel;
			}
			return (EAccessQuestCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBaseAccessQuestCondition GetRootAsIBaseAccessQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIBaseAccessQuestCondition(_bb, default);
	}

	public static IBaseAccessQuestCondition GetRootAsIBaseAccessQuestCondition(ByteBuffer _bb, IBaseAccessQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseAccessQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBaseAccessQuestCondition> CreateIBaseAccessQuestCondition(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBaseAccessQuestCondition(builder);
	}

	public static void StartIBaseAccessQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBaseAccessQuestCondition> EndIBaseAccessQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBaseAccessQuestCondition>(builder.EndTable());
	}

	public IBaseAccessQuestConditionT UnPack()
	{
		IBaseAccessQuestConditionT baseAccessQuestConditionT = new IBaseAccessQuestConditionT();
		UnPackTo(baseAccessQuestConditionT);
		return baseAccessQuestConditionT;
	}

	public void UnPackTo(IBaseAccessQuestConditionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBaseAccessQuestCondition> Pack(FlatBufferBuilder builder, IBaseAccessQuestConditionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBaseAccessQuestCondition(builder, _o.Type);
	}
}
