using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TRefreshConditionUnion
{
	public TRefreshCondition Type { get; set; }

	public object Value { get; set; }

	public TRefreshConditionUnion()
	{
		Type = TRefreshCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRefreshOnDeathT AsIRefreshOnDeath()
	{
		return As<IRefreshOnDeathT>();
	}

	public static TRefreshConditionUnion FromIRefreshOnDeath(IRefreshOnDeathT _irefreshondeath)
	{
		return new TRefreshConditionUnion
		{
			Type = TRefreshCondition.IRefreshOnDeath,
			Value = _irefreshondeath
		};
	}

	public IRefreshOnHostInteractT AsIRefreshOnHostInteract()
	{
		return As<IRefreshOnHostInteractT>();
	}

	public static TRefreshConditionUnion FromIRefreshOnHostInteract(IRefreshOnHostInteractT _irefreshonhostinteract)
	{
		return new TRefreshConditionUnion
		{
			Type = TRefreshCondition.IRefreshOnHostInteract,
			Value = _irefreshonhostinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRefreshConditionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRefreshCondition.IRefreshOnDeath => IRefreshOnDeath.Pack(builder, _o.AsIRefreshOnDeath()).Value, 
			TRefreshCondition.IRefreshOnHostInteract => IRefreshOnHostInteract.Pack(builder, _o.AsIRefreshOnHostInteract()).Value, 
			_ => 0, 
		};
	}
}
