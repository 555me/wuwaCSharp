using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TChangeEntityStateUnion
{
	public TChangeEntityState Type { get; set; }

	public object Value { get; set; }

	public TChangeEntityStateUnion()
	{
		Type = TChangeEntityState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeEntityStateBatchDirectlyT AsIChangeEntityStateBatchDirectly()
	{
		return As<IChangeEntityStateBatchDirectlyT>();
	}

	public static TChangeEntityStateUnion FromIChangeEntityStateBatchDirectly(IChangeEntityStateBatchDirectlyT _ichangeentitystatebatchdirectly)
	{
		return new TChangeEntityStateUnion
		{
			Type = TChangeEntityState.IChangeEntityStateBatchDirectly,
			Value = _ichangeentitystatebatchdirectly
		};
	}

	public IChangeEntityStateDirectlyT AsIChangeEntityStateDirectly()
	{
		return As<IChangeEntityStateDirectlyT>();
	}

	public static TChangeEntityStateUnion FromIChangeEntityStateDirectly(IChangeEntityStateDirectlyT _ichangeentitystatedirectly)
	{
		return new TChangeEntityStateUnion
		{
			Type = TChangeEntityState.IChangeEntityStateDirectly,
			Value = _ichangeentitystatedirectly
		};
	}

	public IChangeEntityStateLoopT AsIChangeEntityStateLoop()
	{
		return As<IChangeEntityStateLoopT>();
	}

	public static TChangeEntityStateUnion FromIChangeEntityStateLoop(IChangeEntityStateLoopT _ichangeentitystateloop)
	{
		return new TChangeEntityStateUnion
		{
			Type = TChangeEntityState.IChangeEntityStateLoop,
			Value = _ichangeentitystateloop
		};
	}

	public static int Pack(FlatBufferBuilder builder, TChangeEntityStateUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TChangeEntityState.IChangeEntityStateBatchDirectly => IChangeEntityStateBatchDirectly.Pack(builder, _o.AsIChangeEntityStateBatchDirectly()).Value, 
			TChangeEntityState.IChangeEntityStateDirectly => IChangeEntityStateDirectly.Pack(builder, _o.AsIChangeEntityStateDirectly()).Value, 
			TChangeEntityState.IChangeEntityStateLoop => IChangeEntityStateLoop.Pack(builder, _o.AsIChangeEntityStateLoop()).Value, 
			_ => 0, 
		};
	}
}
