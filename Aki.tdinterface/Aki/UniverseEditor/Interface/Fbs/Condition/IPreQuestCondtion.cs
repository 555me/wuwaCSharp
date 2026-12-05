using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreQuestCondtion : IFlatbufferObject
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

	public int PreQuest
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

	public static IPreQuestCondtion GetRootAsIPreQuestCondtion(ByteBuffer _bb)
	{
		return GetRootAsIPreQuestCondtion(_bb, default);
	}

	public static IPreQuestCondtion GetRootAsIPreQuestCondtion(ByteBuffer _bb, IPreQuestCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreQuestCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreQuestCondtion> CreateIPreQuestCondtion(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, int PreQuest = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPreQuest(builder, PreQuest);
		AddType(builder, Type);
		return EndIPreQuestCondtion(builder);
	}

	public static void StartIPreQuestCondtion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreQuest(FlatBufferBuilder builder, int preQuest)
	{
		builder.AddInt(1, preQuest, 0);
	}

	public static Offset<IPreQuestCondtion> EndIPreQuestCondtion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreQuestCondtion>(builder.EndTable());
	}

	public IPreQuestCondtionT UnPack()
	{
		IPreQuestCondtionT preQuestCondtionT = new IPreQuestCondtionT();
		UnPackTo(preQuestCondtionT);
		return preQuestCondtionT;
	}

	public void UnPackTo(IPreQuestCondtionT _o)
	{
		_o.Type = Type;
		_o.PreQuest = PreQuest;
	}

	public static Offset<IPreQuestCondtion> Pack(FlatBufferBuilder builder, IPreQuestCondtionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPreQuestCondtion(builder, _o.Type, _o.PreQuest);
	}
}
