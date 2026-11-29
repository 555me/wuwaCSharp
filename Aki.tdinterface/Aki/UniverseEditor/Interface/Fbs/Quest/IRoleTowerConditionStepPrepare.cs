using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerConditionStepPrepare : IFlatbufferObject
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

	public static IRoleTowerConditionStepPrepare GetRootAsIRoleTowerConditionStepPrepare(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerConditionStepPrepare(_bb, default);
	}

	public static IRoleTowerConditionStepPrepare GetRootAsIRoleTowerConditionStepPrepare(ByteBuffer _bb, IRoleTowerConditionStepPrepare obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerConditionStepPrepare __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerConditionStepPrepare> CreateIRoleTowerConditionStepPrepare(FlatBufferBuilder builder, ERoleTowerConditionStep Type = ERoleTowerConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerConditionStepPrepare(builder);
	}

	public static void StartIRoleTowerConditionStepPrepare(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerConditionStepPrepare> EndIRoleTowerConditionStepPrepare(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerConditionStepPrepare>(builder.EndTable());
	}

	public IRoleTowerConditionStepPrepareT UnPack()
	{
		IRoleTowerConditionStepPrepareT roleTowerConditionStepPrepareT = new IRoleTowerConditionStepPrepareT();
		UnPackTo(roleTowerConditionStepPrepareT);
		return roleTowerConditionStepPrepareT;
	}

	public void UnPackTo(IRoleTowerConditionStepPrepareT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerConditionStepPrepare> Pack(FlatBufferBuilder builder, IRoleTowerConditionStepPrepareT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerConditionStepPrepare(builder, _o.Type);
	}
}
