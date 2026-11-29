using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IExploreLevelCondtion : IFlatbufferObject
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

	public int ExploreLevel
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

	public static IExploreLevelCondtion GetRootAsIExploreLevelCondtion(ByteBuffer _bb)
	{
		return GetRootAsIExploreLevelCondtion(_bb, default);
	}

	public static IExploreLevelCondtion GetRootAsIExploreLevelCondtion(ByteBuffer _bb, IExploreLevelCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreLevelCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreLevelCondtion> CreateIExploreLevelCondtion(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int ExploreLevel = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddExploreLevel(builder, ExploreLevel);
		AddType(builder, Type);
		return EndIExploreLevelCondtion(builder);
	}

	public static void StartIExploreLevelCondtion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddExploreLevel(FlatBufferBuilder builder, int exploreLevel)
	{
		builder.AddInt(1, exploreLevel, 0);
	}

	public static Offset<IExploreLevelCondtion> EndIExploreLevelCondtion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreLevelCondtion>(builder.EndTable());
	}

	public IExploreLevelCondtionT UnPack()
	{
		IExploreLevelCondtionT exploreLevelCondtionT = new IExploreLevelCondtionT();
		UnPackTo(exploreLevelCondtionT);
		return exploreLevelCondtionT;
	}

	public void UnPackTo(IExploreLevelCondtionT _o)
	{
		_o.Type = Type;
		_o.ExploreLevel = ExploreLevel;
	}

	public static Offset<IExploreLevelCondtion> Pack(FlatBufferBuilder builder, IExploreLevelCondtionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreLevelCondtion(builder, _o.Type, _o.ExploreLevel);
	}
}
