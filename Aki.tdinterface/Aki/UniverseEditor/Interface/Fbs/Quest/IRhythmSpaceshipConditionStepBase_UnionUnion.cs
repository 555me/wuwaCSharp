using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRhythmSpaceshipConditionStepBase_UnionUnion
{
	public IRhythmSpaceshipConditionStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRhythmSpaceshipConditionStepBase_UnionUnion()
	{
		Type = IRhythmSpaceshipConditionStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRhythmSpaceshipConditionStepBaseT AsIRhythmSpaceshipConditionStepBase()
	{
		return As<IRhythmSpaceshipConditionStepBaseT>();
	}

	public static IRhythmSpaceshipConditionStepBase_UnionUnion FromIRhythmSpaceshipConditionStepBase(IRhythmSpaceshipConditionStepBaseT _irhythmspaceshipconditionstepbase)
	{
		return new IRhythmSpaceshipConditionStepBase_UnionUnion
		{
			Type = IRhythmSpaceshipConditionStepBase_Union.IRhythmSpaceshipConditionStepBase,
			Value = _irhythmspaceshipconditionstepbase
		};
	}

	public IRhythmSpaceshipConditionStepInteractT AsIRhythmSpaceshipConditionStepInteract()
	{
		return As<IRhythmSpaceshipConditionStepInteractT>();
	}

	public static IRhythmSpaceshipConditionStepBase_UnionUnion FromIRhythmSpaceshipConditionStepInteract(IRhythmSpaceshipConditionStepInteractT _irhythmspaceshipconditionstepinteract)
	{
		return new IRhythmSpaceshipConditionStepBase_UnionUnion
		{
			Type = IRhythmSpaceshipConditionStepBase_Union.IRhythmSpaceshipConditionStepInteract,
			Value = _irhythmspaceshipconditionstepinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRhythmSpaceshipConditionStepBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRhythmSpaceshipConditionStepBase_Union.IRhythmSpaceshipConditionStepBase => IRhythmSpaceshipConditionStepBase.Pack(builder, _o.AsIRhythmSpaceshipConditionStepBase()).Value, 
			IRhythmSpaceshipConditionStepBase_Union.IRhythmSpaceshipConditionStepInteract => IRhythmSpaceshipConditionStepInteract.Pack(builder, _o.AsIRhythmSpaceshipConditionStepInteract()).Value, 
			_ => 0, 
		};
	}
}
