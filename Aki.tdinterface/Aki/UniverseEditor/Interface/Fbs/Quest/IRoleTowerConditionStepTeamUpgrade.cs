using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerConditionStepTeamUpgrade : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoleTowerConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoleTowerConditionStep.Prepare;
			}
			return (ERoleTowerConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleTowerConditionStepTeamUpgrade GetRootAsIRoleTowerConditionStepTeamUpgrade(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerConditionStepTeamUpgrade(_bb, default);
	}

	public static IRoleTowerConditionStepTeamUpgrade GetRootAsIRoleTowerConditionStepTeamUpgrade(ByteBuffer _bb, IRoleTowerConditionStepTeamUpgrade obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerConditionStepTeamUpgrade __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerConditionStepTeamUpgrade> CreateIRoleTowerConditionStepTeamUpgrade(FlatBufferBuilder builder, ERoleTowerConditionStep Type = ERoleTowerConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerConditionStepTeamUpgrade(builder);
	}

	public static void StartIRoleTowerConditionStepTeamUpgrade(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerConditionStepTeamUpgrade> EndIRoleTowerConditionStepTeamUpgrade(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerConditionStepTeamUpgrade>(builder.EndTable());
	}

	public IRoleTowerConditionStepTeamUpgradeT UnPack()
	{
		IRoleTowerConditionStepTeamUpgradeT roleTowerConditionStepTeamUpgradeT = new IRoleTowerConditionStepTeamUpgradeT();
		UnPackTo(roleTowerConditionStepTeamUpgradeT);
		return roleTowerConditionStepTeamUpgradeT;
	}

	public void UnPackTo(IRoleTowerConditionStepTeamUpgradeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerConditionStepTeamUpgrade> Pack(FlatBufferBuilder builder, IRoleTowerConditionStepTeamUpgradeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerConditionStepTeamUpgrade(builder, _o.Type);
	}
}
