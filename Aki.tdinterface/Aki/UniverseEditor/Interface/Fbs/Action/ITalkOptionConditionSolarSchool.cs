using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkOptionConditionSolarSchool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkOptionConditionSystem Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkOptionConditionSystem.SolarSchool;
			}
			return (ETalkOptionConditionSystem)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionGroupId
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

	public static ITalkOptionConditionSolarSchool GetRootAsITalkOptionConditionSolarSchool(ByteBuffer _bb)
	{
		return GetRootAsITalkOptionConditionSolarSchool(_bb, default);
	}

	public static ITalkOptionConditionSolarSchool GetRootAsITalkOptionConditionSolarSchool(ByteBuffer _bb, ITalkOptionConditionSolarSchool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkOptionConditionSolarSchool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITalkOptionConditionSolarSchool> CreateITalkOptionConditionSolarSchool(FlatBufferBuilder builder, ETalkOptionConditionSystem Type = ETalkOptionConditionSystem.SolarSchool, int ConditionGroupId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConditionGroupId(builder, ConditionGroupId);
		AddType(builder, Type);
		return EndITalkOptionConditionSolarSchool(builder);
	}

	public static void StartITalkOptionConditionSolarSchool(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkOptionConditionSystem type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditionGroupId(FlatBufferBuilder builder, int conditionGroupId)
	{
		builder.AddInt(1, conditionGroupId, 0);
	}

	public static Offset<ITalkOptionConditionSolarSchool> EndITalkOptionConditionSolarSchool(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkOptionConditionSolarSchool>(builder.EndTable());
	}

	public ITalkOptionConditionSolarSchoolT UnPack()
	{
		ITalkOptionConditionSolarSchoolT talkOptionConditionSolarSchoolT = new ITalkOptionConditionSolarSchoolT();
		UnPackTo(talkOptionConditionSolarSchoolT);
		return talkOptionConditionSolarSchoolT;
	}

	public void UnPackTo(ITalkOptionConditionSolarSchoolT _o)
	{
		_o.Type = Type;
		_o.ConditionGroupId = ConditionGroupId;
	}

	public static Offset<ITalkOptionConditionSolarSchool> Pack(FlatBufferBuilder builder, ITalkOptionConditionSolarSchoolT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITalkOptionConditionSolarSchool(builder, _o.Type, _o.ConditionGroupId);
	}
}
