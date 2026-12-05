using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TRollBlockHintStepUnion
{
	public TRollBlockHintStep Type { get; set; }

	public object Value { get; set; }

	public TRollBlockHintStepUnion()
	{
		Type = TRollBlockHintStep.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockHintStepJumpT AsIRollBlockHintStepJump()
	{
		return As<IRollBlockHintStepJumpT>();
	}

	public static TRollBlockHintStepUnion FromIRollBlockHintStepJump(IRollBlockHintStepJumpT _irollblockhintstepjump)
	{
		return new TRollBlockHintStepUnion
		{
			Type = TRollBlockHintStep.IRollBlockHintStepJump,
			Value = _irollblockhintstepjump
		};
	}

	public IRollBlockHintStepOperationT AsIRollBlockHintStepOperation()
	{
		return As<IRollBlockHintStepOperationT>();
	}

	public static TRollBlockHintStepUnion FromIRollBlockHintStepOperation(IRollBlockHintStepOperationT _irollblockhintstepoperation)
	{
		return new TRollBlockHintStepUnion
		{
			Type = TRollBlockHintStep.IRollBlockHintStepOperation,
			Value = _irollblockhintstepoperation
		};
	}

	public IRollBlockHintStepRollT AsIRollBlockHintStepRoll()
	{
		return As<IRollBlockHintStepRollT>();
	}

	public static TRollBlockHintStepUnion FromIRollBlockHintStepRoll(IRollBlockHintStepRollT _irollblockhintsteproll)
	{
		return new TRollBlockHintStepUnion
		{
			Type = TRollBlockHintStep.IRollBlockHintStepRoll,
			Value = _irollblockhintsteproll
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRollBlockHintStepUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRollBlockHintStep.IRollBlockHintStepJump => IRollBlockHintStepJump.Pack(builder, _o.AsIRollBlockHintStepJump()).Value, 
			TRollBlockHintStep.IRollBlockHintStepOperation => IRollBlockHintStepOperation.Pack(builder, _o.AsIRollBlockHintStepOperation()).Value, 
			TRollBlockHintStep.IRollBlockHintStepRoll => IRollBlockHintStepRoll.Pack(builder, _o.AsIRollBlockHintStepRoll()).Value, 
			_ => 0, 
		};
	}
}
