using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockHintStepBase_UnionUnion
{
	public IRollBlockHintStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRollBlockHintStepBase_UnionUnion()
	{
		Type = IRollBlockHintStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockHintStepBaseT AsIRollBlockHintStepBase()
	{
		return As<IRollBlockHintStepBaseT>();
	}

	public static IRollBlockHintStepBase_UnionUnion FromIRollBlockHintStepBase(IRollBlockHintStepBaseT _irollblockhintstepbase)
	{
		return new IRollBlockHintStepBase_UnionUnion
		{
			Type = IRollBlockHintStepBase_Union.IRollBlockHintStepBase,
			Value = _irollblockhintstepbase
		};
	}

	public IRollBlockHintStepRollT AsIRollBlockHintStepRoll()
	{
		return As<IRollBlockHintStepRollT>();
	}

	public static IRollBlockHintStepBase_UnionUnion FromIRollBlockHintStepRoll(IRollBlockHintStepRollT _irollblockhintsteproll)
	{
		return new IRollBlockHintStepBase_UnionUnion
		{
			Type = IRollBlockHintStepBase_Union.IRollBlockHintStepRoll,
			Value = _irollblockhintsteproll
		};
	}

	public IRollBlockHintStepJumpT AsIRollBlockHintStepJump()
	{
		return As<IRollBlockHintStepJumpT>();
	}

	public static IRollBlockHintStepBase_UnionUnion FromIRollBlockHintStepJump(IRollBlockHintStepJumpT _irollblockhintstepjump)
	{
		return new IRollBlockHintStepBase_UnionUnion
		{
			Type = IRollBlockHintStepBase_Union.IRollBlockHintStepJump,
			Value = _irollblockhintstepjump
		};
	}

	public IRollBlockHintStepOperationT AsIRollBlockHintStepOperation()
	{
		return As<IRollBlockHintStepOperationT>();
	}

	public static IRollBlockHintStepBase_UnionUnion FromIRollBlockHintStepOperation(IRollBlockHintStepOperationT _irollblockhintstepoperation)
	{
		return new IRollBlockHintStepBase_UnionUnion
		{
			Type = IRollBlockHintStepBase_Union.IRollBlockHintStepOperation,
			Value = _irollblockhintstepoperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRollBlockHintStepBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRollBlockHintStepBase_Union.IRollBlockHintStepBase => IRollBlockHintStepBase.Pack(builder, _o.AsIRollBlockHintStepBase()).Value, 
			IRollBlockHintStepBase_Union.IRollBlockHintStepRoll => IRollBlockHintStepRoll.Pack(builder, _o.AsIRollBlockHintStepRoll()).Value, 
			IRollBlockHintStepBase_Union.IRollBlockHintStepJump => IRollBlockHintStepJump.Pack(builder, _o.AsIRollBlockHintStepJump()).Value, 
			IRollBlockHintStepBase_Union.IRollBlockHintStepOperation => IRollBlockHintStepOperation.Pack(builder, _o.AsIRollBlockHintStepOperation()).Value, 
			_ => 0, 
		};
	}
}
