using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TRecallConditionUnion
{
	public TRecallCondition Type { get; set; }

	public object Value { get; set; }

	public TRecallConditionUnion()
	{
		Type = TRecallCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRecallConditionByEntityTypeT AsIRecallConditionByEntityType()
	{
		return As<IRecallConditionByEntityTypeT>();
	}

	public static TRecallConditionUnion FromIRecallConditionByEntityType(IRecallConditionByEntityTypeT _irecallconditionbyentitytype)
	{
		return new TRecallConditionUnion
		{
			Type = TRecallCondition.IRecallConditionByEntityType,
			Value = _irecallconditionbyentitytype
		};
	}

	public IRecallConditionByGroupT AsIRecallConditionByGroup()
	{
		return As<IRecallConditionByGroupT>();
	}

	public static TRecallConditionUnion FromIRecallConditionByGroup(IRecallConditionByGroupT _irecallconditionbygroup)
	{
		return new TRecallConditionUnion
		{
			Type = TRecallCondition.IRecallConditionByGroup,
			Value = _irecallconditionbygroup
		};
	}

	public IRecallConditionByTemplateT AsIRecallConditionByTemplate()
	{
		return As<IRecallConditionByTemplateT>();
	}

	public static TRecallConditionUnion FromIRecallConditionByTemplate(IRecallConditionByTemplateT _irecallconditionbytemplate)
	{
		return new TRecallConditionUnion
		{
			Type = TRecallCondition.IRecallConditionByTemplate,
			Value = _irecallconditionbytemplate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRecallConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRecallCondition.IRecallConditionByEntityType => IRecallConditionByEntityType.Pack(builder, _o.AsIRecallConditionByEntityType()).Value, 
			TRecallCondition.IRecallConditionByGroup => IRecallConditionByGroup.Pack(builder, _o.AsIRecallConditionByGroup()).Value, 
			TRecallCondition.IRecallConditionByTemplate => IRecallConditionByTemplate.Pack(builder, _o.AsIRecallConditionByTemplate()).Value, 
			_ => 0, 
		};
	}
}
