using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ISurvivorsRougeConditionStepChestReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESurvivorsRougeConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESurvivorsRougeConditionStep.Prepare;
			}
			return (ESurvivorsRougeConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISurvivorsRougeConditionStepChestReward GetRootAsISurvivorsRougeConditionStepChestReward(ByteBuffer _bb)
	{
		return GetRootAsISurvivorsRougeConditionStepChestReward(_bb, default);
	}

	public static ISurvivorsRougeConditionStepChestReward GetRootAsISurvivorsRougeConditionStepChestReward(ByteBuffer _bb, ISurvivorsRougeConditionStepChestReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISurvivorsRougeConditionStepChestReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISurvivorsRougeConditionStepChestReward> CreateISurvivorsRougeConditionStepChestReward(FlatBufferBuilder builder, ESurvivorsRougeConditionStep Type = ESurvivorsRougeConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISurvivorsRougeConditionStepChestReward(builder);
	}

	public static void StartISurvivorsRougeConditionStepChestReward(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESurvivorsRougeConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISurvivorsRougeConditionStepChestReward> EndISurvivorsRougeConditionStepChestReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISurvivorsRougeConditionStepChestReward>(builder.EndTable());
	}

	public ISurvivorsRougeConditionStepChestRewardT UnPack()
	{
		ISurvivorsRougeConditionStepChestRewardT survivorsRougeConditionStepChestRewardT = new ISurvivorsRougeConditionStepChestRewardT();
		UnPackTo(survivorsRougeConditionStepChestRewardT);
		return survivorsRougeConditionStepChestRewardT;
	}

	public void UnPackTo(ISurvivorsRougeConditionStepChestRewardT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISurvivorsRougeConditionStepChestReward> Pack(FlatBufferBuilder builder, ISurvivorsRougeConditionStepChestRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISurvivorsRougeConditionStepChestReward(builder, _o.Type);
	}
}
