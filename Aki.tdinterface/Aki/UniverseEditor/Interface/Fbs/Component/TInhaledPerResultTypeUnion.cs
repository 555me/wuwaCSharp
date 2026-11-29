using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TInhaledPerResultTypeUnion
{
	public TInhaledPerResultType Type { get; set; }

	public object Value { get; set; }

	public TInhaledPerResultTypeUnion()
	{
		Type = TInhaledPerResultType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInhaledChangeSelfStateT AsIInhaledChangeSelfState()
	{
		return As<IInhaledChangeSelfStateT>();
	}

	public static TInhaledPerResultTypeUnion FromIInhaledChangeSelfState(IInhaledChangeSelfStateT _iinhaledchangeselfstate)
	{
		return new TInhaledPerResultTypeUnion
		{
			Type = TInhaledPerResultType.IInhaledChangeSelfState,
			Value = _iinhaledchangeselfstate
		};
	}

	public IInhaledDestroySelfT AsIInhaledDestroySelf()
	{
		return As<IInhaledDestroySelfT>();
	}

	public static TInhaledPerResultTypeUnion FromIInhaledDestroySelf(IInhaledDestroySelfT _iinhaleddestroyself)
	{
		return new TInhaledPerResultTypeUnion
		{
			Type = TInhaledPerResultType.IInhaledDestroySelf,
			Value = _iinhaleddestroyself
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInhaledPerResultTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInhaledPerResultType.IInhaledChangeSelfState => IInhaledChangeSelfState.Pack(builder, _o.AsIInhaledChangeSelfState()).Value, 
			TInhaledPerResultType.IInhaledDestroySelf => IInhaledDestroySelf.Pack(builder, _o.AsIInhaledDestroySelf()).Value, 
			_ => 0, 
		};
	}
}
