using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveConfig_UnionUnion
{
	public ISplineMoveConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISplineMoveConfig_UnionUnion()
	{
		Type = ISplineMoveConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISplineMoveConfigT AsISplineMoveConfig()
	{
		return As<ISplineMoveConfigT>();
	}

	public static ISplineMoveConfig_UnionUnion FromISplineMoveConfig(ISplineMoveConfigT _isplinemoveconfig)
	{
		return new ISplineMoveConfig_UnionUnion
		{
			Type = ISplineMoveConfig_Union.ISplineMoveConfig,
			Value = _isplinemoveconfig
		};
	}

	public IOpenSplineMoveT AsIOpenSplineMove()
	{
		return As<IOpenSplineMoveT>();
	}

	public static ISplineMoveConfig_UnionUnion FromIOpenSplineMove(IOpenSplineMoveT _iopensplinemove)
	{
		return new ISplineMoveConfig_UnionUnion
		{
			Type = ISplineMoveConfig_Union.IOpenSplineMove,
			Value = _iopensplinemove
		};
	}

	public ICloseSplineMoveT AsICloseSplineMove()
	{
		return As<ICloseSplineMoveT>();
	}

	public static ISplineMoveConfig_UnionUnion FromICloseSplineMove(ICloseSplineMoveT _iclosesplinemove)
	{
		return new ISplineMoveConfig_UnionUnion
		{
			Type = ISplineMoveConfig_Union.ICloseSplineMove,
			Value = _iclosesplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISplineMoveConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISplineMoveConfig_Union.ISplineMoveConfig => ISplineMoveConfig.Pack(builder, _o.AsISplineMoveConfig()).Value, 
			ISplineMoveConfig_Union.IOpenSplineMove => IOpenSplineMove.Pack(builder, _o.AsIOpenSplineMove()).Value, 
			ISplineMoveConfig_Union.ICloseSplineMove => ICloseSplineMove.Pack(builder, _o.AsICloseSplineMove()).Value, 
			_ => 0, 
		};
	}
}
