using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TVarContextUnion
{
	public TVarContext Type { get; set; }

	public object Value { get; set; }

	public TVarContextUnion()
	{
		Type = TVarContext.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBehaviorTreeFragmentContextT AsIBehaviorTreeFragmentContext()
	{
		return As<IBehaviorTreeFragmentContextT>();
	}

	public static TVarContextUnion FromIBehaviorTreeFragmentContext(IBehaviorTreeFragmentContextT _ibehaviortreefragmentcontext)
	{
		return new TVarContextUnion
		{
			Type = TVarContext.IBehaviorTreeFragmentContext,
			Value = _ibehaviortreefragmentcontext
		};
	}

	public ICommonBtContextT AsICommonBtContext()
	{
		return As<ICommonBtContextT>();
	}

	public static TVarContextUnion FromICommonBtContext(ICommonBtContextT _icommonbtcontext)
	{
		return new TVarContextUnion
		{
			Type = TVarContext.ICommonBtContext,
			Value = _icommonbtcontext
		};
	}

	public IEntityTemplateContextT AsIEntityTemplateContext()
	{
		return As<IEntityTemplateContextT>();
	}

	public static TVarContextUnion FromIEntityTemplateContext(IEntityTemplateContextT _ientitytemplatecontext)
	{
		return new TVarContextUnion
		{
			Type = TVarContext.IEntityTemplateContext,
			Value = _ientitytemplatecontext
		};
	}

	public IEntityVarContextT AsIEntityVarContext()
	{
		return As<IEntityVarContextT>();
	}

	public static TVarContextUnion FromIEntityVarContext(IEntityVarContextT _ientityvarcontext)
	{
		return new TVarContextUnion
		{
			Type = TVarContext.IEntityVarContext,
			Value = _ientityvarcontext
		};
	}

	public ILevelPlayVarContextT AsILevelPlayVarContext()
	{
		return As<ILevelPlayVarContextT>();
	}

	public static TVarContextUnion FromILevelPlayVarContext(ILevelPlayVarContextT _ilevelplayvarcontext)
	{
		return new TVarContextUnion
		{
			Type = TVarContext.ILevelPlayVarContext,
			Value = _ilevelplayvarcontext
		};
	}

	public IQuestVarContextT AsIQuestVarContext()
	{
		return As<IQuestVarContextT>();
	}

	public static TVarContextUnion FromIQuestVarContext(IQuestVarContextT _iquestvarcontext)
	{
		return new TVarContextUnion
		{
			Type = TVarContext.IQuestVarContext,
			Value = _iquestvarcontext
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVarContextUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVarContext.IBehaviorTreeFragmentContext => IBehaviorTreeFragmentContext.Pack(builder, _o.AsIBehaviorTreeFragmentContext()).Value, 
			TVarContext.ICommonBtContext => ICommonBtContext.Pack(builder, _o.AsICommonBtContext()).Value, 
			TVarContext.IEntityTemplateContext => IEntityTemplateContext.Pack(builder, _o.AsIEntityTemplateContext()).Value, 
			TVarContext.IEntityVarContext => IEntityVarContext.Pack(builder, _o.AsIEntityVarContext()).Value, 
			TVarContext.ILevelPlayVarContext => ILevelPlayVarContext.Pack(builder, _o.AsILevelPlayVarContext()).Value, 
			TVarContext.IQuestVarContext => IQuestVarContext.Pack(builder, _o.AsIQuestVarContext()).Value, 
			_ => 0, 
		};
	}
}
