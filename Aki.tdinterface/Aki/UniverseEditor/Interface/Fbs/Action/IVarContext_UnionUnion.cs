using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVarContext_UnionUnion
{
	public IVarContext_Union Type { get; set; }

	public object Value { get; set; }

	public IVarContext_UnionUnion()
	{
		Type = IVarContext_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVarContextT AsIVarContext()
	{
		return As<IVarContextT>();
	}

	public static IVarContext_UnionUnion FromIVarContext(IVarContextT _ivarcontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.IVarContext,
			Value = _ivarcontext
		};
	}

	public IEntityVarContextT AsIEntityVarContext()
	{
		return As<IEntityVarContextT>();
	}

	public static IVarContext_UnionUnion FromIEntityVarContext(IEntityVarContextT _ientityvarcontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.IEntityVarContext,
			Value = _ientityvarcontext
		};
	}

	public IQuestVarContextT AsIQuestVarContext()
	{
		return As<IQuestVarContextT>();
	}

	public static IVarContext_UnionUnion FromIQuestVarContext(IQuestVarContextT _iquestvarcontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.IQuestVarContext,
			Value = _iquestvarcontext
		};
	}

	public ILevelPlayVarContextT AsILevelPlayVarContext()
	{
		return As<ILevelPlayVarContextT>();
	}

	public static IVarContext_UnionUnion FromILevelPlayVarContext(ILevelPlayVarContextT _ilevelplayvarcontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.ILevelPlayVarContext,
			Value = _ilevelplayvarcontext
		};
	}

	public IEntityTemplateContextT AsIEntityTemplateContext()
	{
		return As<IEntityTemplateContextT>();
	}

	public static IVarContext_UnionUnion FromIEntityTemplateContext(IEntityTemplateContextT _ientitytemplatecontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.IEntityTemplateContext,
			Value = _ientitytemplatecontext
		};
	}

	public IBehaviorTreeFragmentContextT AsIBehaviorTreeFragmentContext()
	{
		return As<IBehaviorTreeFragmentContextT>();
	}

	public static IVarContext_UnionUnion FromIBehaviorTreeFragmentContext(IBehaviorTreeFragmentContextT _ibehaviortreefragmentcontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.IBehaviorTreeFragmentContext,
			Value = _ibehaviortreefragmentcontext
		};
	}

	public ICommonBtContextT AsICommonBtContext()
	{
		return As<ICommonBtContextT>();
	}

	public static IVarContext_UnionUnion FromICommonBtContext(ICommonBtContextT _icommonbtcontext)
	{
		return new IVarContext_UnionUnion
		{
			Type = IVarContext_Union.ICommonBtContext,
			Value = _icommonbtcontext
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVarContext_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVarContext_Union.IVarContext => IVarContext.Pack(builder, _o.AsIVarContext()).Value, 
			IVarContext_Union.IEntityVarContext => IEntityVarContext.Pack(builder, _o.AsIEntityVarContext()).Value, 
			IVarContext_Union.IQuestVarContext => IQuestVarContext.Pack(builder, _o.AsIQuestVarContext()).Value, 
			IVarContext_Union.ILevelPlayVarContext => ILevelPlayVarContext.Pack(builder, _o.AsILevelPlayVarContext()).Value, 
			IVarContext_Union.IEntityTemplateContext => IEntityTemplateContext.Pack(builder, _o.AsIEntityTemplateContext()).Value, 
			IVarContext_Union.IBehaviorTreeFragmentContext => IBehaviorTreeFragmentContext.Pack(builder, _o.AsIBehaviorTreeFragmentContext()).Value, 
			IVarContext_Union.ICommonBtContext => ICommonBtContext.Pack(builder, _o.AsICommonBtContext()).Value, 
			_ => 0, 
		};
	}
}
