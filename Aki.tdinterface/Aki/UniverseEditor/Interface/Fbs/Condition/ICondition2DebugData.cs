using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICondition2DebugData : IFlatbufferObject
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

	public IConditionGroup? Condition2Group
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICondition2DebugData GetRootAsICondition2DebugData(ByteBuffer _bb)
	{
		return GetRootAsICondition2DebugData(_bb, default);
	}

	public static ICondition2DebugData GetRootAsICondition2DebugData(ByteBuffer _bb, ICondition2DebugData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICondition2DebugData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICondition2DebugData> CreateICondition2DebugData(FlatBufferBuilder builder, EConditionLogicType Type = EConditionLogicType.BaseAccessQuest, Offset<IConditionGroup> Condition2GroupOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCondition2Group(builder, Condition2GroupOffset);
		AddType(builder, Type);
		return EndICondition2DebugData(builder);
	}

	public static void StartICondition2DebugData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EConditionLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition2Group(FlatBufferBuilder builder, Offset<IConditionGroup> condition2GroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, condition2GroupOffset.Value, 0);
	}

	public static Offset<ICondition2DebugData> EndICondition2DebugData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICondition2DebugData>(builder.EndTable());
	}

	public ICondition2DebugDataT UnPack()
	{
		ICondition2DebugDataT condition2DebugDataT = new ICondition2DebugDataT();
		UnPackTo(condition2DebugDataT);
		return condition2DebugDataT;
	}

	public void UnPackTo(ICondition2DebugDataT _o)
	{
		_o.Type = Type;
		_o.Condition2Group = (Condition2Group.HasValue ? Condition2Group.Value.UnPack() : null);
	}

	public static Offset<ICondition2DebugData> Pack(FlatBufferBuilder builder, ICondition2DebugDataT _o)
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
		Offset<IConditionGroup> condition2GroupOffset = ((_o.Condition2Group == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition2Group));
		return CreateICondition2DebugData(builder, _o.Type, condition2GroupOffset);
	}
}
