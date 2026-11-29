using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerConditionStepBase : IFlatbufferObject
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

	public static IRoleTowerConditionStepBase GetRootAsIRoleTowerConditionStepBase(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerConditionStepBase(_bb, default);
	}

	public static IRoleTowerConditionStepBase GetRootAsIRoleTowerConditionStepBase(ByteBuffer _bb, IRoleTowerConditionStepBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerConditionStepBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerConditionStepBase> CreateIRoleTowerConditionStepBase(FlatBufferBuilder builder, ERoleTowerConditionStep Type = ERoleTowerConditionStep.Prepare)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerConditionStepBase(builder);
	}

	public static void StartIRoleTowerConditionStepBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerConditionStepBase> EndIRoleTowerConditionStepBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerConditionStepBase>(builder.EndTable());
	}

	public IRoleTowerConditionStepBaseT UnPack()
	{
		IRoleTowerConditionStepBaseT roleTowerConditionStepBaseT = new IRoleTowerConditionStepBaseT();
		UnPackTo(roleTowerConditionStepBaseT);
		return roleTowerConditionStepBaseT;
	}

	public void UnPackTo(IRoleTowerConditionStepBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerConditionStepBase> Pack(FlatBufferBuilder builder, IRoleTowerConditionStepBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerConditionStepBase(builder, _o.Type);
	}
}
