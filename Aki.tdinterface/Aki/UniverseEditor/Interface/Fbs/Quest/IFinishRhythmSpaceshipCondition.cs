using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IFinishRhythmSpaceshipCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRhythmSpaceshipConditionStepInteract? Step
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IRhythmSpaceshipConditionStepInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFinishRhythmSpaceshipCondition GetRootAsIFinishRhythmSpaceshipCondition(ByteBuffer _bb)
	{
		return GetRootAsIFinishRhythmSpaceshipCondition(_bb, default);
	}

	public static IFinishRhythmSpaceshipCondition GetRootAsIFinishRhythmSpaceshipCondition(ByteBuffer _bb, IFinishRhythmSpaceshipCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishRhythmSpaceshipCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFinishRhythmSpaceshipCondition> CreateIFinishRhythmSpaceshipCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<IRhythmSpaceshipConditionStepInteract> StepOffset = default(Offset<IRhythmSpaceshipConditionStepInteract>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStep(builder, StepOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndIFinishRhythmSpaceshipCondition(builder);
	}

	public static void StartIFinishRhythmSpaceshipCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddStep(FlatBufferBuilder builder, Offset<IRhythmSpaceshipConditionStepInteract> stepOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, stepOffset.Value, 0);
	}

	public static Offset<IFinishRhythmSpaceshipCondition> EndIFinishRhythmSpaceshipCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishRhythmSpaceshipCondition>(builder.EndTable());
	}

	public IFinishRhythmSpaceshipConditionT UnPack()
	{
		IFinishRhythmSpaceshipConditionT finishRhythmSpaceshipConditionT = new IFinishRhythmSpaceshipConditionT();
		UnPackTo(finishRhythmSpaceshipConditionT);
		return finishRhythmSpaceshipConditionT;
	}

	public void UnPackTo(IFinishRhythmSpaceshipConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Step = (Step.HasValue ? Step.Value.UnPack() : null);
	}

	public static Offset<IFinishRhythmSpaceshipCondition> Pack(FlatBufferBuilder builder, IFinishRhythmSpaceshipConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<IRhythmSpaceshipConditionStepInteract> stepOffset = ((_o.Step == null) ? default(Offset<IRhythmSpaceshipConditionStepInteract>) : IRhythmSpaceshipConditionStepInteract.Pack(builder, _o.Step));
		return CreateIFinishRhythmSpaceshipCondition(builder, _o.Type, preConditionsOffset, stepOffset);
	}
}
