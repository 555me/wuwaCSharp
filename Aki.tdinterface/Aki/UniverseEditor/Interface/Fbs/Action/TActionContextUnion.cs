using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TActionContextUnion
{
	public TActionContext Type { get; set; }

	public object Value { get; set; }

	public TActionContextUnion()
	{
		Type = TActionContext.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICommonBtActionContextT AsICommonBtActionContext()
	{
		return As<ICommonBtActionContextT>();
	}

	public static TActionContextUnion FromICommonBtActionContext(ICommonBtActionContextT _icommonbtactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.ICommonBtActionContext,
			Value = _icommonbtactioncontext
		};
	}

	public ICsvActionContextT AsICsvActionContext()
	{
		return As<ICsvActionContextT>();
	}

	public static TActionContextUnion FromICsvActionContext(ICsvActionContextT _icsvactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.ICsvActionContext,
			Value = _icsvactioncontext
		};
	}

	public IEntityActionContextT AsIEntityActionContext()
	{
		return As<IEntityActionContextT>();
	}

	public static TActionContextUnion FromIEntityActionContext(IEntityActionContextT _ientityactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.IEntityActionContext,
			Value = _ientityactioncontext
		};
	}

	public IFlowActionContextT AsIFlowActionContext()
	{
		return As<IFlowActionContextT>();
	}

	public static TActionContextUnion FromIFlowActionContext(IFlowActionContextT _iflowactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.IFlowActionContext,
			Value = _iflowactioncontext
		};
	}

	public IGmActionContextT AsIGmActionContext()
	{
		return As<IGmActionContextT>();
	}

	public static TActionContextUnion FromIGmActionContext(IGmActionContextT _igmactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.IGmActionContext,
			Value = _igmactioncontext
		};
	}

	public ILevelPlayActionContextT AsILevelPlayActionContext()
	{
		return As<ILevelPlayActionContextT>();
	}

	public static TActionContextUnion FromILevelPlayActionContext(ILevelPlayActionContextT _ilevelplayactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.ILevelPlayActionContext,
			Value = _ilevelplayactioncontext
		};
	}

	public IQuestActionContextT AsIQuestActionContext()
	{
		return As<IQuestActionContextT>();
	}

	public static TActionContextUnion FromIQuestActionContext(IQuestActionContextT _iquestactioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.IQuestActionContext,
			Value = _iquestactioncontext
		};
	}

	public IToolEditorActionContextT AsIToolEditorActionContext()
	{
		return As<IToolEditorActionContextT>();
	}

	public static TActionContextUnion FromIToolEditorActionContext(IToolEditorActionContextT _itooleditoractioncontext)
	{
		return new TActionContextUnion
		{
			Type = TActionContext.IToolEditorActionContext,
			Value = _itooleditoractioncontext
		};
	}

	public static int Pack(FlatBufferBuilder builder, TActionContextUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TActionContext.ICommonBtActionContext => ICommonBtActionContext.Pack(builder, _o.AsICommonBtActionContext()).Value, 
			TActionContext.ICsvActionContext => ICsvActionContext.Pack(builder, _o.AsICsvActionContext()).Value, 
			TActionContext.IEntityActionContext => IEntityActionContext.Pack(builder, _o.AsIEntityActionContext()).Value, 
			TActionContext.IFlowActionContext => IFlowActionContext.Pack(builder, _o.AsIFlowActionContext()).Value, 
			TActionContext.IGmActionContext => IGmActionContext.Pack(builder, _o.AsIGmActionContext()).Value, 
			TActionContext.ILevelPlayActionContext => ILevelPlayActionContext.Pack(builder, _o.AsILevelPlayActionContext()).Value, 
			TActionContext.IQuestActionContext => IQuestActionContext.Pack(builder, _o.AsIQuestActionContext()).Value, 
			TActionContext.IToolEditorActionContext => IToolEditorActionContext.Pack(builder, _o.AsIToolEditorActionContext()).Value, 
			_ => 0, 
		};
	}
}
