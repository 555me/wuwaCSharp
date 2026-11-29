using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSkillOperationUnion
{
	public TSkillOperation Type { get; set; }

	public object Value { get; set; }

	public TSkillOperationUnion()
	{
		Type = TSkillOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDisableSectionalSkillOperationT AsIDisableSectionalSkillOperation()
	{
		return As<IDisableSectionalSkillOperationT>();
	}

	public static TSkillOperationUnion FromIDisableSectionalSkillOperation(IDisableSectionalSkillOperationT _idisablesectionalskilloperation)
	{
		return new TSkillOperationUnion
		{
			Type = TSkillOperation.IDisableSectionalSkillOperation,
			Value = _idisablesectionalskilloperation
		};
	}

	public IDisableSkillOperationT AsIDisableSkillOperation()
	{
		return As<IDisableSkillOperationT>();
	}

	public static TSkillOperationUnion FromIDisableSkillOperation(IDisableSkillOperationT _idisableskilloperation)
	{
		return new TSkillOperationUnion
		{
			Type = TSkillOperation.IDisableSkillOperation,
			Value = _idisableskilloperation
		};
	}

	public IEnableSkillOperationT AsIEnableSkillOperation()
	{
		return As<IEnableSkillOperationT>();
	}

	public static TSkillOperationUnion FromIEnableSkillOperation(IEnableSkillOperationT _ienableskilloperation)
	{
		return new TSkillOperationUnion
		{
			Type = TSkillOperation.IEnableSkillOperation,
			Value = _ienableskilloperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSkillOperationUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSkillOperation.IDisableSectionalSkillOperation => IDisableSectionalSkillOperation.Pack(builder, _o.AsIDisableSectionalSkillOperation()).Value, 
			TSkillOperation.IDisableSkillOperation => IDisableSkillOperation.Pack(builder, _o.AsIDisableSkillOperation()).Value, 
			TSkillOperation.IEnableSkillOperation => IEnableSkillOperation.Pack(builder, _o.AsIEnableSkillOperation()).Value, 
			_ => 0, 
		};
	}
}
