using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISystemFunction_UnionUnion
{
	public ISystemFunction_Union Type { get; set; }

	public object Value { get; set; }

	public ISystemFunction_UnionUnion()
	{
		Type = ISystemFunction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISystemFunctionT AsISystemFunction()
	{
		return As<ISystemFunctionT>();
	}

	public static ISystemFunction_UnionUnion FromISystemFunction(ISystemFunctionT _isystemfunction)
	{
		return new ISystemFunction_UnionUnion
		{
			Type = ISystemFunction_Union.ISystemFunction,
			Value = _isystemfunction
		};
	}

	public IBuyGoodsT AsIBuyGoods()
	{
		return As<IBuyGoodsT>();
	}

	public static ISystemFunction_UnionUnion FromIBuyGoods(IBuyGoodsT _ibuygoods)
	{
		return new ISystemFunction_UnionUnion
		{
			Type = ISystemFunction_Union.IBuyGoods,
			Value = _ibuygoods
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISystemFunction_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISystemFunction_Union.ISystemFunction => ISystemFunction.Pack(builder, _o.AsISystemFunction()).Value, 
			ISystemFunction_Union.IBuyGoods => IBuyGoods.Pack(builder, _o.AsIBuyGoods()).Value, 
			_ => 0, 
		};
	}
}
