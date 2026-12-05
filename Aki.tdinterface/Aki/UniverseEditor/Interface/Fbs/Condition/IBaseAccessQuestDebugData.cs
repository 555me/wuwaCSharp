using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IBaseAccessQuestDebugData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConditionLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConditionLogicType.BaseAccessQuest;
			}
			return (EConditionLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IAccessQuestCondition? BaseAccessQuestConditionGroup
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IAccessQuestCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBaseAccessQuestDebugData GetRootAsIBaseAccessQuestDebugData(ByteBuffer _bb)
	{
		return GetRootAsIBaseAccessQuestDebugData(_bb, default);
	}

	public static IBaseAccessQuestDebugData GetRootAsIBaseAccessQuestDebugData(ByteBuffer _bb, IBaseAccessQuestDebugData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBaseAccessQuestDebugData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBaseAccessQuestDebugData> CreateIBaseAccessQuestDebugData(FlatBufferBuilder builder, EConditionLogicType Type = EConditionLogicType.BaseAccessQuest, Offset<IAccessQuestCondition> BaseAccessQuestConditionGroupOffset = default(Offset<IAccessQuestCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBaseAccessQuestConditionGroup(builder, BaseAccessQuestConditionGroupOffset);
		AddType(builder, Type);
		return EndIBaseAccessQuestDebugData(builder);
	}

	public static void StartIBaseAccessQuestDebugData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EConditionLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBaseAccessQuestConditionGroup(FlatBufferBuilder builder, Offset<IAccessQuestCondition> baseAccessQuestConditionGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, baseAccessQuestConditionGroupOffset.Value, 0);
	}

	public static Offset<IBaseAccessQuestDebugData> EndIBaseAccessQuestDebugData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBaseAccessQuestDebugData>(builder.EndTable());
	}

	public IBaseAccessQuestDebugDataT UnPack()
	{
		IBaseAccessQuestDebugDataT baseAccessQuestDebugDataT = new IBaseAccessQuestDebugDataT();
		UnPackTo(baseAccessQuestDebugDataT);
		return baseAccessQuestDebugDataT;
	}

	public void UnPackTo(IBaseAccessQuestDebugDataT _o)
	{
		_o.Type = Type;
		_o.BaseAccessQuestConditionGroup = (BaseAccessQuestConditionGroup.HasValue ? BaseAccessQuestConditionGroup.Value.UnPack() : null);
	}

	public static Offset<IBaseAccessQuestDebugData> Pack(FlatBufferBuilder builder, IBaseAccessQuestDebugDataT _o)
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
		Offset<IAccessQuestCondition> baseAccessQuestConditionGroupOffset = ((_o.BaseAccessQuestConditionGroup == null) ? default(Offset<IAccessQuestCondition>) : IAccessQuestCondition.Pack(builder, _o.BaseAccessQuestConditionGroup));
		return CreateIBaseAccessQuestDebugData(builder, _o.Type, baseAccessQuestConditionGroupOffset);
	}
}
