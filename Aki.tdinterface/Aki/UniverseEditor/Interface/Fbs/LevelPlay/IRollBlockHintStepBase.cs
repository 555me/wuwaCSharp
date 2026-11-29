using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockHintStepBase : IFlatbufferObject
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

	public static IRollBlockHintStepBase GetRootAsIRollBlockHintStepBase(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockHintStepBase(_bb, default);
	}

	public static IRollBlockHintStepBase GetRootAsIRollBlockHintStepBase(ByteBuffer _bb, IRollBlockHintStepBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockHintStepBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockHintStepBase> CreateIRollBlockHintStepBase(FlatBufferBuilder builder, ERollBlockHintStepType Type = ERollBlockHintStepType.Roll)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRollBlockHintStepBase(builder);
	}

	public static void StartIRollBlockHintStepBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockHintStepType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRollBlockHintStepBase> EndIRollBlockHintStepBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockHintStepBase>(builder.EndTable());
	}

	public IRollBlockHintStepBaseT UnPack()
	{
		IRollBlockHintStepBaseT rollBlockHintStepBaseT = new IRollBlockHintStepBaseT();
		UnPackTo(rollBlockHintStepBaseT);
		return rollBlockHintStepBaseT;
	}

	public void UnPackTo(IRollBlockHintStepBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRollBlockHintStepBase> Pack(FlatBufferBuilder builder, IRollBlockHintStepBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockHintStepBase(builder, _o.Type);
	}
}
