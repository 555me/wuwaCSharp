using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRhythmSpaceshipConditionStepInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERhythmSpaceshipConditionStep Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERhythmSpaceshipConditionStep.Interact;
			}
			return (ERhythmSpaceshipConditionStep)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRhythmSpaceshipConditionStepInteract GetRootAsIRhythmSpaceshipConditionStepInteract(ByteBuffer _bb)
	{
		return GetRootAsIRhythmSpaceshipConditionStepInteract(_bb, default);
	}

	public static IRhythmSpaceshipConditionStepInteract GetRootAsIRhythmSpaceshipConditionStepInteract(ByteBuffer _bb, IRhythmSpaceshipConditionStepInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRhythmSpaceshipConditionStepInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRhythmSpaceshipConditionStepInteract> CreateIRhythmSpaceshipConditionStepInteract(FlatBufferBuilder builder, ERhythmSpaceshipConditionStep Type = ERhythmSpaceshipConditionStep.Interact)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRhythmSpaceshipConditionStepInteract(builder);
	}

	public static void StartIRhythmSpaceshipConditionStepInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERhythmSpaceshipConditionStep type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRhythmSpaceshipConditionStepInteract> EndIRhythmSpaceshipConditionStepInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRhythmSpaceshipConditionStepInteract>(builder.EndTable());
	}

	public IRhythmSpaceshipConditionStepInteractT UnPack()
	{
		IRhythmSpaceshipConditionStepInteractT rhythmSpaceshipConditionStepInteractT = new IRhythmSpaceshipConditionStepInteractT();
		UnPackTo(rhythmSpaceshipConditionStepInteractT);
		return rhythmSpaceshipConditionStepInteractT;
	}

	public void UnPackTo(IRhythmSpaceshipConditionStepInteractT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRhythmSpaceshipConditionStepInteract> Pack(FlatBufferBuilder builder, IRhythmSpaceshipConditionStepInteractT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRhythmSpaceshipConditionStepInteract(builder, _o.Type);
	}
}
