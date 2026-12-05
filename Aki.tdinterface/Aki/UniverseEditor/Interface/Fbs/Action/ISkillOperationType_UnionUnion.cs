using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkillOperationType_UnionUnion
{
	public ISkillOperationType_Union Type { get; set; }

	public object Value { get; set; }

	public ISkillOperationType_UnionUnion()
	{
		Type = ISkillOperationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkillOperationTypeT AsISkillOperationType()
	{
		return As<ISkillOperationTypeT>();
	}

	public static ISkillOperationType_UnionUnion FromISkillOperationType(ISkillOperationTypeT _iskilloperationtype)
	{
		return new ISkillOperationType_UnionUnion
		{
			Type = ISkillOperationType_Union.ISkillOperationType,
			Value = _iskilloperationtype
		};
	}

	public IEnableSkillOperationT AsIEnableSkillOperation()
	{
		return As<IEnableSkillOperationT>();
	}

	public static ISkillOperationType_UnionUnion FromIEnableSkillOperation(IEnableSkillOperationT _ienableskilloperation)
	{
		return new ISkillOperationType_UnionUnion
		{
			Type = ISkillOperationType_Union.IEnableSkillOperation,
			Value = _ienableskilloperation
		};
	}

	public IDisableSkillOperationT AsIDisableSkillOperation()
	{
		return As<IDisableSkillOperationT>();
	}

	public static ISkillOperationType_UnionUnion FromIDisableSkillOperation(IDisableSkillOperationT _idisableskilloperation)
	{
		return new ISkillOperationType_UnionUnion
		{
			Type = ISkillOperationType_Union.IDisableSkillOperation,
			Value = _idisableskilloperation
		};
	}

	public IDisableSectionalSkillOperationT AsIDisableSectionalSkillOperation()
	{
		return As<IDisableSectionalSkillOperationT>();
	}

	public static ISkillOperationType_UnionUnion FromIDisableSectionalSkillOperation(IDisableSectionalSkillOperationT _idisablesectionalskilloperation)
	{
		return new ISkillOperationType_UnionUnion
		{
			Type = ISkillOperationType_Union.IDisableSectionalSkillOperation,
			Value = _idisablesectionalskilloperation
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISkillOperationType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISkillOperationType_Union.ISkillOperationType => ISkillOperationType.Pack(builder, _o.AsISkillOperationType()).Value, 
			ISkillOperationType_Union.IEnableSkillOperation => IEnableSkillOperation.Pack(builder, _o.AsIEnableSkillOperation()).Value, 
			ISkillOperationType_Union.IDisableSkillOperation => IDisableSkillOperation.Pack(builder, _o.AsIDisableSkillOperation()).Value, 
			ISkillOperationType_Union.IDisableSectionalSkillOperation => IDisableSectionalSkillOperation.Pack(builder, _o.AsIDisableSectionalSkillOperation()).Value, 
			_ => 0, 
		};
	}
}
