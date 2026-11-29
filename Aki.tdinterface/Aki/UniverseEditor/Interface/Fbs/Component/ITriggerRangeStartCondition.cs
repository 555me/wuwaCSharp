using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerRangeStartCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterStartCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterStartCondition.Immediate;
			}
			return (ESpawnMonsterStartCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Range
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

	public static ITriggerRangeStartCondition GetRootAsITriggerRangeStartCondition(ByteBuffer _bb)
	{
		return GetRootAsITriggerRangeStartCondition(_bb, default);
	}

	public static ITriggerRangeStartCondition GetRootAsITriggerRangeStartCondition(ByteBuffer _bb, ITriggerRangeStartCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerRangeStartCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITriggerRangeStartCondition> CreateITriggerRangeStartCondition(FlatBufferBuilder builder, ESpawnMonsterStartCondition Type = ESpawnMonsterStartCondition.Immediate, int Range = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRange(builder, Range);
		AddType(builder, Type);
		return EndITriggerRangeStartCondition(builder);
	}

	public static void StartITriggerRangeStartCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterStartCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, int range)
	{
		builder.AddInt(1, range, 0);
	}

	public static Offset<ITriggerRangeStartCondition> EndITriggerRangeStartCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerRangeStartCondition>(builder.EndTable());
	}

	public ITriggerRangeStartConditionT UnPack()
	{
		ITriggerRangeStartConditionT triggerRangeStartConditionT = new ITriggerRangeStartConditionT();
		UnPackTo(triggerRangeStartConditionT);
		return triggerRangeStartConditionT;
	}

	public void UnPackTo(ITriggerRangeStartConditionT _o)
	{
		_o.Type = Type;
		_o.Range = Range;
	}

	public static Offset<ITriggerRangeStartCondition> Pack(FlatBufferBuilder builder, ITriggerRangeStartConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITriggerRangeStartCondition(builder, _o.Type, _o.Range);
	}
}
