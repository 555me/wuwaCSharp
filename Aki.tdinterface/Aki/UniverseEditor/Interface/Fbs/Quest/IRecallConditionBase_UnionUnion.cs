using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallConditionBase_UnionUnion
{
	public IRecallConditionBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRecallConditionBase_UnionUnion()
	{
		Type = IRecallConditionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRecallConditionBaseT AsIRecallConditionBase()
	{
		return As<IRecallConditionBaseT>();
	}

	public static IRecallConditionBase_UnionUnion FromIRecallConditionBase(IRecallConditionBaseT _irecallconditionbase)
	{
		return new IRecallConditionBase_UnionUnion
		{
			Type = IRecallConditionBase_Union.IRecallConditionBase,
			Value = _irecallconditionbase
		};
	}

	public IRecallConditionByEntityTypeT AsIRecallConditionByEntityType()
	{
		return As<IRecallConditionByEntityTypeT>();
	}

	public static IRecallConditionBase_UnionUnion FromIRecallConditionByEntityType(IRecallConditionByEntityTypeT _irecallconditionbyentitytype)
	{
		return new IRecallConditionBase_UnionUnion
		{
			Type = IRecallConditionBase_Union.IRecallConditionByEntityType,
			Value = _irecallconditionbyentitytype
		};
	}

	public IRecallConditionByTemplateT AsIRecallConditionByTemplate()
	{
		return As<IRecallConditionByTemplateT>();
	}

	public static IRecallConditionBase_UnionUnion FromIRecallConditionByTemplate(IRecallConditionByTemplateT _irecallconditionbytemplate)
	{
		return new IRecallConditionBase_UnionUnion
		{
			Type = IRecallConditionBase_Union.IRecallConditionByTemplate,
			Value = _irecallconditionbytemplate
		};
	}

	public IRecallConditionByGroupT AsIRecallConditionByGroup()
	{
		return As<IRecallConditionByGroupT>();
	}

	public static IRecallConditionBase_UnionUnion FromIRecallConditionByGroup(IRecallConditionByGroupT _irecallconditionbygroup)
	{
		return new IRecallConditionBase_UnionUnion
		{
			Type = IRecallConditionBase_Union.IRecallConditionByGroup,
			Value = _irecallconditionbygroup
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRecallConditionBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRecallConditionBase_Union.IRecallConditionBase => IRecallConditionBase.Pack(builder, _o.AsIRecallConditionBase()).Value, 
			IRecallConditionBase_Union.IRecallConditionByEntityType => IRecallConditionByEntityType.Pack(builder, _o.AsIRecallConditionByEntityType()).Value, 
			IRecallConditionBase_Union.IRecallConditionByTemplate => IRecallConditionByTemplate.Pack(builder, _o.AsIRecallConditionByTemplate()).Value, 
			IRecallConditionBase_Union.IRecallConditionByGroup => IRecallConditionByGroup.Pack(builder, _o.AsIRecallConditionByGroup()).Value, 
			_ => 0, 
		};
	}
}
