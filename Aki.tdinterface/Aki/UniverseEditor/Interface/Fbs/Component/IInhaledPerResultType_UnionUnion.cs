using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhaledPerResultType_UnionUnion
{
	public IInhaledPerResultType_Union Type { get; set; }

	public object Value { get; set; }

	public IInhaledPerResultType_UnionUnion()
	{
		Type = IInhaledPerResultType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInhaledPerResultTypeT AsIInhaledPerResultType()
	{
		return As<IInhaledPerResultTypeT>();
	}

	public static IInhaledPerResultType_UnionUnion FromIInhaledPerResultType(IInhaledPerResultTypeT _iinhaledperresulttype)
	{
		return new IInhaledPerResultType_UnionUnion
		{
			Type = IInhaledPerResultType_Union.IInhaledPerResultType,
			Value = _iinhaledperresulttype
		};
	}

	public IInhaledDestroySelfT AsIInhaledDestroySelf()
	{
		return As<IInhaledDestroySelfT>();
	}

	public static IInhaledPerResultType_UnionUnion FromIInhaledDestroySelf(IInhaledDestroySelfT _iinhaleddestroyself)
	{
		return new IInhaledPerResultType_UnionUnion
		{
			Type = IInhaledPerResultType_Union.IInhaledDestroySelf,
			Value = _iinhaleddestroyself
		};
	}

	public IInhaledChangeSelfStateT AsIInhaledChangeSelfState()
	{
		return As<IInhaledChangeSelfStateT>();
	}

	public static IInhaledPerResultType_UnionUnion FromIInhaledChangeSelfState(IInhaledChangeSelfStateT _iinhaledchangeselfstate)
	{
		return new IInhaledPerResultType_UnionUnion
		{
			Type = IInhaledPerResultType_Union.IInhaledChangeSelfState,
			Value = _iinhaledchangeselfstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInhaledPerResultType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInhaledPerResultType_Union.IInhaledPerResultType => IInhaledPerResultType.Pack(builder, _o.AsIInhaledPerResultType()).Value, 
			IInhaledPerResultType_Union.IInhaledDestroySelf => IInhaledDestroySelf.Pack(builder, _o.AsIInhaledDestroySelf()).Value, 
			IInhaledPerResultType_Union.IInhaledChangeSelfState => IInhaledChangeSelfState.Pack(builder, _o.AsIInhaledChangeSelfState()).Value, 
			_ => 0, 
		};
	}
}
