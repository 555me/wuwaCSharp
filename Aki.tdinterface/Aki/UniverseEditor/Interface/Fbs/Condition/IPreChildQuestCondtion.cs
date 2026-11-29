using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreChildQuestCondtion : IFlatbufferObject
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

	public IChildQuestCondition? PreChildQuest
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IChildQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPreChildQuestCondtion GetRootAsIPreChildQuestCondtion(ByteBuffer _bb)
	{
		return GetRootAsIPreChildQuestCondtion(_bb, default);
	}

	public static IPreChildQuestCondtion GetRootAsIPreChildQuestCondtion(ByteBuffer _bb, IPreChildQuestCondtion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreChildQuestCondtion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreChildQuestCondtion> CreateIPreChildQuestCondtion(FlatBufferBuilder builder, EAccessQuestCondition Type = EAccessQuestCondition.ExploreLevel, Offset<IChildQuestCondition> PreChildQuestOffset = default(Offset<IChildQuestCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPreChildQuest(builder, PreChildQuestOffset);
		AddType(builder, Type);
		return EndIPreChildQuestCondtion(builder);
	}

	public static void StartIPreChildQuestCondtion(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EAccessQuestCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreChildQuest(FlatBufferBuilder builder, Offset<IChildQuestCondition> preChildQuestOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preChildQuestOffset.Value, 0);
	}

	public static Offset<IPreChildQuestCondtion> EndIPreChildQuestCondtion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreChildQuestCondtion>(builder.EndTable());
	}

	public IPreChildQuestCondtionT UnPack()
	{
		IPreChildQuestCondtionT preChildQuestCondtionT = new IPreChildQuestCondtionT();
		UnPackTo(preChildQuestCondtionT);
		return preChildQuestCondtionT;
	}

	public void UnPackTo(IPreChildQuestCondtionT _o)
	{
		_o.Type = Type;
		_o.PreChildQuest = (PreChildQuest.HasValue ? PreChildQuest.Value.UnPack() : null);
	}

	public static Offset<IPreChildQuestCondtion> Pack(FlatBufferBuilder builder, IPreChildQuestCondtionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IChildQuestCondition> preChildQuestOffset = ((_o.PreChildQuest == null) ? default(Offset<IChildQuestCondition>) : IChildQuestCondition.Pack(builder, _o.PreChildQuest));
		return CreateIPreChildQuestCondtion(builder, _o.Type, preChildQuestOffset);
	}
}
