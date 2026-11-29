using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockHintStepOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockHintStepType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockHintStepType.Roll;
			}
			return (ERollBlockHintStepType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockHintStepOperation GetRootAsIRollBlockHintStepOperation(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockHintStepOperation(_bb, default);
	}

	public static IRollBlockHintStepOperation GetRootAsIRollBlockHintStepOperation(ByteBuffer _bb, IRollBlockHintStepOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockHintStepOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockHintStepOperation> CreateIRollBlockHintStepOperation(FlatBufferBuilder builder, ERollBlockHintStepType Type = ERollBlockHintStepType.Roll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRollBlockHintStepOperation(builder);
	}

	public static void StartIRollBlockHintStepOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockHintStepType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRollBlockHintStepOperation> EndIRollBlockHintStepOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockHintStepOperation>(builder.EndTable());
	}

	public IRollBlockHintStepOperationT UnPack()
	{
		IRollBlockHintStepOperationT rollBlockHintStepOperationT = new IRollBlockHintStepOperationT();
		UnPackTo(rollBlockHintStepOperationT);
		return rollBlockHintStepOperationT;
	}

	public void UnPackTo(IRollBlockHintStepOperationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRollBlockHintStepOperation> Pack(FlatBufferBuilder builder, IRollBlockHintStepOperationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockHintStepOperation(builder, _o.Type);
	}
}
