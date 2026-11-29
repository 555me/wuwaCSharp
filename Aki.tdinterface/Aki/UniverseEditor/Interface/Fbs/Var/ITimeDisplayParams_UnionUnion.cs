using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITimeDisplayParams_UnionUnion
{
	public ITimeDisplayParams_Union Type { get; set; }

	public object Value { get; set; }

	public ITimeDisplayParams_UnionUnion()
	{
		Type = ITimeDisplayParams_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeDisplayParamsT AsITimeDisplayParams()
	{
		return As<ITimeDisplayParamsT>();
	}

	public static ITimeDisplayParams_UnionUnion FromITimeDisplayParams(ITimeDisplayParamsT _itimedisplayparams)
	{
		return new ITimeDisplayParams_UnionUnion
		{
			Type = ITimeDisplayParams_Union.ITimeDisplayParams,
			Value = _itimedisplayparams
		};
	}

	public ITimeDisplayParamsConstantT AsITimeDisplayParamsConstant()
	{
		return As<ITimeDisplayParamsConstantT>();
	}

	public static ITimeDisplayParams_UnionUnion FromITimeDisplayParamsConstant(ITimeDisplayParamsConstantT _itimedisplayparamsconstant)
	{
		return new ITimeDisplayParams_UnionUnion
		{
			Type = ITimeDisplayParams_Union.ITimeDisplayParamsConstant,
			Value = _itimedisplayparamsconstant
		};
	}

	public ITimeDisplayParamsVarT AsITimeDisplayParamsVar()
	{
		return As<ITimeDisplayParamsVarT>();
	}

	public static ITimeDisplayParams_UnionUnion FromITimeDisplayParamsVar(ITimeDisplayParamsVarT _itimedisplayparamsvar)
	{
		return new ITimeDisplayParams_UnionUnion
		{
			Type = ITimeDisplayParams_Union.ITimeDisplayParamsVar,
			Value = _itimedisplayparamsvar
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimeDisplayParams_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimeDisplayParams_Union.ITimeDisplayParams => ITimeDisplayParams.Pack(builder, _o.AsITimeDisplayParams()).Value, 
			ITimeDisplayParams_Union.ITimeDisplayParamsConstant => ITimeDisplayParamsConstant.Pack(builder, _o.AsITimeDisplayParamsConstant()).Value, 
			ITimeDisplayParams_Union.ITimeDisplayParamsVar => ITimeDisplayParamsVar.Pack(builder, _o.AsITimeDisplayParamsVar()).Value, 
			_ => 0, 
		};
	}
}
