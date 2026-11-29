using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IPreChildQuest : IFlatbufferObject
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

	public IChildQuestCondition? PreChildQuest
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPreChildQuest GetRootAsIPreChildQuest(ByteBuffer _bb)
	{
		return GetRootAsIPreChildQuest(_bb, default);
	}

	public static IPreChildQuest GetRootAsIPreChildQuest(ByteBuffer _bb, IPreChildQuest obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreChildQuest __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPreChildQuest> CreateIPreChildQuest(FlatBufferBuilder builder, EVisibleCondition Type = EVisibleCondition.Weather, ECompare Compare = ECompare.Eq, Offset<IChildQuestCondition> PreChildQuestOffset = default(Offset<IChildQuestCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPreChildQuest(builder, PreChildQuestOffset);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndIPreChildQuest(builder);
	}

	public static void StartIPreChildQuest(FlatBufferBuilder builder)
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

	public static void AddPreChildQuest(FlatBufferBuilder builder, Offset<IChildQuestCondition> preChildQuestOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, preChildQuestOffset.Value, 0);
	}

	public static Offset<IPreChildQuest> EndIPreChildQuest(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreChildQuest>(builder.EndTable());
	}

	public IPreChildQuestT UnPack()
	{
		IPreChildQuestT preChildQuestT = new IPreChildQuestT();
		UnPackTo(preChildQuestT);
		return preChildQuestT;
	}

	public void UnPackTo(IPreChildQuestT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.PreChildQuest = (PreChildQuest.HasValue ? PreChildQuest.Value.UnPack() : null);
	}

	public static Offset<IPreChildQuest> Pack(FlatBufferBuilder builder, IPreChildQuestT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IChildQuestCondition> preChildQuestOffset = ((_o.PreChildQuest == null) ? default(Offset<IChildQuestCondition>) : IChildQuestCondition.Pack(builder, _o.PreChildQuest));
		return CreateIPreChildQuest(builder, _o.Type, _o.Compare, preChildQuestOffset);
	}
}
