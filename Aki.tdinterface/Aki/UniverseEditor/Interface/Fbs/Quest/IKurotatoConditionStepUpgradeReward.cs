using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKurotatoConditionStepUpgradeReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EKurotatoConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EKurotatoConditionStep.Prepare;
			}
			return (EKurotatoConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IKurotatoConditionStepUpgradeReward GetRootAsIKurotatoConditionStepUpgradeReward(ByteBuffer _bb)
	{
		return GetRootAsIKurotatoConditionStepUpgradeReward(_bb, default);
	}

	public static IKurotatoConditionStepUpgradeReward GetRootAsIKurotatoConditionStepUpgradeReward(ByteBuffer _bb, IKurotatoConditionStepUpgradeReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKurotatoConditionStepUpgradeReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IKurotatoConditionStepUpgradeReward> CreateIKurotatoConditionStepUpgradeReward(FlatBufferBuilder builder, EKurotatoConditionStep Type = EKurotatoConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIKurotatoConditionStepUpgradeReward(builder);
	}

	public static void StartIKurotatoConditionStepUpgradeReward(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EKurotatoConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IKurotatoConditionStepUpgradeReward> EndIKurotatoConditionStepUpgradeReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IKurotatoConditionStepUpgradeReward>(builder.EndTable());
	}

	public IKurotatoConditionStepUpgradeRewardT UnPack()
	{
		IKurotatoConditionStepUpgradeRewardT kurotatoConditionStepUpgradeRewardT = new IKurotatoConditionStepUpgradeRewardT();
		UnPackTo(kurotatoConditionStepUpgradeRewardT);
		return kurotatoConditionStepUpgradeRewardT;
	}

	public void UnPackTo(IKurotatoConditionStepUpgradeRewardT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IKurotatoConditionStepUpgradeReward> Pack(FlatBufferBuilder builder, IKurotatoConditionStepUpgradeRewardT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIKurotatoConditionStepUpgradeReward(builder, _o.Type);
	}
}
