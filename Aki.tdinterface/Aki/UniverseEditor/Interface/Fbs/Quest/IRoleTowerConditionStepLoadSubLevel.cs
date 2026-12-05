using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerConditionStepLoadSubLevel : IFlatbufferObject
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

	public static IRoleTowerConditionStepLoadSubLevel GetRootAsIRoleTowerConditionStepLoadSubLevel(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerConditionStepLoadSubLevel(_bb, default);
	}

	public static IRoleTowerConditionStepLoadSubLevel GetRootAsIRoleTowerConditionStepLoadSubLevel(ByteBuffer _bb, IRoleTowerConditionStepLoadSubLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerConditionStepLoadSubLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerConditionStepLoadSubLevel> CreateIRoleTowerConditionStepLoadSubLevel(FlatBufferBuilder builder, ERoleTowerConditionStep Type = ERoleTowerConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerConditionStepLoadSubLevel(builder);
	}

	public static void StartIRoleTowerConditionStepLoadSubLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerConditionStepLoadSubLevel> EndIRoleTowerConditionStepLoadSubLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerConditionStepLoadSubLevel>(builder.EndTable());
	}

	public IRoleTowerConditionStepLoadSubLevelT UnPack()
	{
		IRoleTowerConditionStepLoadSubLevelT roleTowerConditionStepLoadSubLevelT = new IRoleTowerConditionStepLoadSubLevelT();
		UnPackTo(roleTowerConditionStepLoadSubLevelT);
		return roleTowerConditionStepLoadSubLevelT;
	}

	public void UnPackTo(IRoleTowerConditionStepLoadSubLevelT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerConditionStepLoadSubLevel> Pack(FlatBufferBuilder builder, IRoleTowerConditionStepLoadSubLevelT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerConditionStepLoadSubLevel(builder, _o.Type);
	}
}
