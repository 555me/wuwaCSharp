using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionContextType_UnionUnion
{
	public IActionContextType_Union Type { get; set; }

	public object Value { get; set; }

	public IActionContextType_UnionUnion()
	{
		Type = IActionContextType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActionContextTypeT AsIActionContextType()
	{
		return As<IActionContextTypeT>();
	}

	public static IActionContextType_UnionUnion FromIActionContextType(IActionContextTypeT _iactioncontexttype)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.IActionContextType,
			Value = _iactioncontexttype
		};
	}

	public IEntityActionContextT AsIEntityActionContext()
	{
		return As<IEntityActionContextT>();
	}

	public static IActionContextType_UnionUnion FromIEntityActionContext(IEntityActionContextT _ientityactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.IEntityActionContext,
			Value = _ientityactioncontext
		};
	}

	public IFlowActionContextT AsIFlowActionContext()
	{
		return As<IFlowActionContextT>();
	}

	public static IActionContextType_UnionUnion FromIFlowActionContext(IFlowActionContextT _iflowactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.IFlowActionContext,
			Value = _iflowactioncontext
		};
	}

	public ILevelPlayActionContextT AsILevelPlayActionContext()
	{
		return As<ILevelPlayActionContextT>();
	}

	public static IActionContextType_UnionUnion FromILevelPlayActionContext(ILevelPlayActionContextT _ilevelplayactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.ILevelPlayActionContext,
			Value = _ilevelplayactioncontext
		};
	}

	public ICommonBtActionContextT AsICommonBtActionContext()
	{
		return As<ICommonBtActionContextT>();
	}

	public static IActionContextType_UnionUnion FromICommonBtActionContext(ICommonBtActionContextT _icommonbtactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.ICommonBtActionContext,
			Value = _icommonbtactioncontext
		};
	}

	public IQuestActionContextT AsIQuestActionContext()
	{
		return As<IQuestActionContextT>();
	}

	public static IActionContextType_UnionUnion FromIQuestActionContext(IQuestActionContextT _iquestactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.IQuestActionContext,
			Value = _iquestactioncontext
		};
	}

	public IGmActionContextT AsIGmActionContext()
	{
		return As<IGmActionContextT>();
	}

	public static IActionContextType_UnionUnion FromIGmActionContext(IGmActionContextT _igmactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.IGmActionContext,
			Value = _igmactioncontext
		};
	}

	public IToolEditorActionContextT AsIToolEditorActionContext()
	{
		return As<IToolEditorActionContextT>();
	}

	public static IActionContextType_UnionUnion FromIToolEditorActionContext(IToolEditorActionContextT _itooleditoractioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.IToolEditorActionContext,
			Value = _itooleditoractioncontext
		};
	}

	public ICsvActionContextT AsICsvActionContext()
	{
		return As<ICsvActionContextT>();
	}

	public static IActionContextType_UnionUnion FromICsvActionContext(ICsvActionContextT _icsvactioncontext)
	{
		return new IActionContextType_UnionUnion
		{
			Type = IActionContextType_Union.ICsvActionContext,
			Value = _icsvactioncontext
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActionContextType_UnionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActionContextType_Union.IActionContextType => IActionContextType.Pack(builder, _o.AsIActionContextType()).Value, 
			IActionContextType_Union.IEntityActionContext => IEntityActionContext.Pack(builder, _o.AsIEntityActionContext()).Value, 
			IActionContextType_Union.IFlowActionContext => IFlowActionContext.Pack(builder, _o.AsIFlowActionContext()).Value, 
			IActionContextType_Union.ILevelPlayActionContext => ILevelPlayActionContext.Pack(builder, _o.AsILevelPlayActionContext()).Value, 
			IActionContextType_Union.ICommonBtActionContext => ICommonBtActionContext.Pack(builder, _o.AsICommonBtActionContext()).Value, 
			IActionContextType_Union.IQuestActionContext => IQuestActionContext.Pack(builder, _o.AsIQuestActionContext()).Value, 
			IActionContextType_Union.IGmActionContext => IGmActionContext.Pack(builder, _o.AsIGmActionContext()).Value, 
			IActionContextType_Union.IToolEditorActionContext => IToolEditorActionContext.Pack(builder, _o.AsIToolEditorActionContext()).Value, 
			IActionContextType_Union.ICsvActionContext => ICsvActionContext.Pack(builder, _o.AsICsvActionContext()).Value, 
			_ => 0, 
		};
	}
}
