using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshConditionBase_UnionUnion
{
	public IRefreshConditionBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRefreshConditionBase_UnionUnion()
	{
		Type = IRefreshConditionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRefreshConditionBaseT AsIRefreshConditionBase()
	{
		return As<IRefreshConditionBaseT>();
	}

	public static IRefreshConditionBase_UnionUnion FromIRefreshConditionBase(IRefreshConditionBaseT _irefreshconditionbase)
	{
		return new IRefreshConditionBase_UnionUnion
		{
			Type = IRefreshConditionBase_Union.IRefreshConditionBase,
			Value = _irefreshconditionbase
		};
	}

	public IRefreshOnDeathT AsIRefreshOnDeath()
	{
		return As<IRefreshOnDeathT>();
	}

	public static IRefreshConditionBase_UnionUnion FromIRefreshOnDeath(IRefreshOnDeathT _irefreshondeath)
	{
		return new IRefreshConditionBase_UnionUnion
		{
			Type = IRefreshConditionBase_Union.IRefreshOnDeath,
			Value = _irefreshondeath
		};
	}

	public IRefreshOnHostInteractT AsIRefreshOnHostInteract()
	{
		return As<IRefreshOnHostInteractT>();
	}

	public static IRefreshConditionBase_UnionUnion FromIRefreshOnHostInteract(IRefreshOnHostInteractT _irefreshonhostinteract)
	{
		return new IRefreshConditionBase_UnionUnion
		{
			Type = IRefreshConditionBase_Union.IRefreshOnHostInteract,
			Value = _irefreshonhostinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRefreshConditionBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRefreshConditionBase_Union.IRefreshConditionBase => IRefreshConditionBase.Pack(builder, _o.AsIRefreshConditionBase()).Value, 
			IRefreshConditionBase_Union.IRefreshOnDeath => IRefreshOnDeath.Pack(builder, _o.AsIRefreshOnDeath()).Value, 
			IRefreshConditionBase_Union.IRefreshOnHostInteract => IRefreshOnHostInteract.Pack(builder, _o.AsIRefreshOnHostInteract()).Value, 
			_ => 0, 
		};
	}
}
