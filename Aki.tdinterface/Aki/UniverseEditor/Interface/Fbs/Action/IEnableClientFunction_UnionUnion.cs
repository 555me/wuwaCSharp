using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableClientFunction_UnionUnion
{
	public IEnableClientFunction_Union Type { get; set; }

	public object Value { get; set; }

	public IEnableClientFunction_UnionUnion()
	{
		Type = IEnableClientFunction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnableClientFunctionT AsIEnableClientFunction()
	{
		return As<IEnableClientFunctionT>();
	}

	public static IEnableClientFunction_UnionUnion FromIEnableClientFunction(IEnableClientFunctionT _ienableclientfunction)
	{
		return new IEnableClientFunction_UnionUnion
		{
			Type = IEnableClientFunction_Union.IEnableClientFunction,
			Value = _ienableclientfunction
		};
	}

	public IHealthBarDisplayClientFunctionT AsIHealthBarDisplayClientFunction()
	{
		return As<IHealthBarDisplayClientFunctionT>();
	}

	public static IEnableClientFunction_UnionUnion FromIHealthBarDisplayClientFunction(IHealthBarDisplayClientFunctionT _ihealthbardisplayclientfunction)
	{
		return new IEnableClientFunction_UnionUnion
		{
			Type = IEnableClientFunction_Union.IHealthBarDisplayClientFunction,
			Value = _ihealthbardisplayclientfunction
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnableClientFunction_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnableClientFunction_Union.IEnableClientFunction => IEnableClientFunction.Pack(builder, _o.AsIEnableClientFunction()).Value, 
			IEnableClientFunction_Union.IHealthBarDisplayClientFunction => IHealthBarDisplayClientFunction.Pack(builder, _o.AsIHealthBarDisplayClientFunction()).Value, 
			_ => 0, 
		};
	}
}
