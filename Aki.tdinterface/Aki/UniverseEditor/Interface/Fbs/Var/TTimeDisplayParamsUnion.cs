using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TTimeDisplayParamsUnion
{
	public TTimeDisplayParams Type { get; set; }

	public object Value { get; set; }

	public TTimeDisplayParamsUnion()
	{
		Type = TTimeDisplayParams.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeDisplayParamsConstantT AsITimeDisplayParamsConstant()
	{
		return As<ITimeDisplayParamsConstantT>();
	}

	public static TTimeDisplayParamsUnion FromITimeDisplayParamsConstant(ITimeDisplayParamsConstantT _itimedisplayparamsconstant)
	{
		return new TTimeDisplayParamsUnion
		{
			Type = TTimeDisplayParams.ITimeDisplayParamsConstant,
			Value = _itimedisplayparamsconstant
		};
	}

	public ITimeDisplayParamsVarT AsITimeDisplayParamsVar()
	{
		return As<ITimeDisplayParamsVarT>();
	}

	public static TTimeDisplayParamsUnion FromITimeDisplayParamsVar(ITimeDisplayParamsVarT _itimedisplayparamsvar)
	{
		return new TTimeDisplayParamsUnion
		{
			Type = TTimeDisplayParams.ITimeDisplayParamsVar,
			Value = _itimedisplayparamsvar
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTimeDisplayParamsUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTimeDisplayParams.ITimeDisplayParamsConstant => ITimeDisplayParamsConstant.Pack(builder, _o.AsITimeDisplayParamsConstant()).Value, 
			TTimeDisplayParams.ITimeDisplayParamsVar => ITimeDisplayParamsVar.Pack(builder, _o.AsITimeDisplayParamsVar()).Value, 
			_ => 0, 
		};
	}
}
