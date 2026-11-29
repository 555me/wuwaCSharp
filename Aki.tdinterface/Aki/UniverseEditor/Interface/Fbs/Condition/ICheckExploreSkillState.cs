using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckExploreSkillState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICheckPlayerAirBubbleEnabled? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckPlayerAirBubbleEnabled).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckExploreSkillState GetRootAsICheckExploreSkillState(ByteBuffer _bb)
	{
		return GetRootAsICheckExploreSkillState(_bb, default);
	}

	public static ICheckExploreSkillState GetRootAsICheckExploreSkillState(ByteBuffer _bb, ICheckExploreSkillState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckExploreSkillState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckExploreSkillState> CreateICheckExploreSkillState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<ICheckPlayerAirBubbleEnabled> ConditionOffset = default(Offset<ICheckPlayerAirBubbleEnabled>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCondition(builder, ConditionOffset);
		AddType(builder, Type);
		return EndICheckExploreSkillState(builder);
	}

	public static void StartICheckExploreSkillState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ICheckPlayerAirBubbleEnabled> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static Offset<ICheckExploreSkillState> EndICheckExploreSkillState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckExploreSkillState>(builder.EndTable());
	}

	public ICheckExploreSkillStateT UnPack()
	{
		ICheckExploreSkillStateT checkExploreSkillStateT = new ICheckExploreSkillStateT();
		UnPackTo(checkExploreSkillStateT);
		return checkExploreSkillStateT;
	}

	public void UnPackTo(ICheckExploreSkillStateT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
	}

	public static Offset<ICheckExploreSkillState> Pack(FlatBufferBuilder builder, ICheckExploreSkillStateT _o)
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
		Offset<ICheckPlayerAirBubbleEnabled> conditionOffset = ((_o.Condition == null) ? default(Offset<ICheckPlayerAirBubbleEnabled>) : ICheckPlayerAirBubbleEnabled.Pack(builder, _o.Condition));
		return CreateICheckExploreSkillState(builder, _o.Type, conditionOffset);
	}
}
