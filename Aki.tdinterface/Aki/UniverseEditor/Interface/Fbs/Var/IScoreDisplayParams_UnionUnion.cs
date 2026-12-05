using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IScoreDisplayParams_UnionUnion
{
	public IScoreDisplayParams_Union Type { get; set; }

	public object Value { get; set; }

	public IScoreDisplayParams_UnionUnion()
	{
		Type = IScoreDisplayParams_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IScoreDisplayParamsT AsIScoreDisplayParams()
	{
		return As<IScoreDisplayParamsT>();
	}

	public static IScoreDisplayParams_UnionUnion FromIScoreDisplayParams(IScoreDisplayParamsT _iscoredisplayparams)
	{
		return new IScoreDisplayParams_UnionUnion
		{
			Type = IScoreDisplayParams_Union.IScoreDisplayParams,
			Value = _iscoredisplayparams
		};
	}

	public IScoreDisplayParamsVarT AsIScoreDisplayParamsVar()
	{
		return As<IScoreDisplayParamsVarT>();
	}

	public static IScoreDisplayParams_UnionUnion FromIScoreDisplayParamsVar(IScoreDisplayParamsVarT _iscoredisplayparamsvar)
	{
		return new IScoreDisplayParams_UnionUnion
		{
			Type = IScoreDisplayParams_Union.IScoreDisplayParamsVar,
			Value = _iscoredisplayparamsvar
		};
	}

	public static int Pack(FlatBufferBuilder builder, IScoreDisplayParams_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IScoreDisplayParams_Union.IScoreDisplayParams => IScoreDisplayParams.Pack(builder, _o.AsIScoreDisplayParams()).Value, 
			IScoreDisplayParams_Union.IScoreDisplayParamsVar => IScoreDisplayParamsVar.Pack(builder, _o.AsIScoreDisplayParamsVar()).Value, 
			_ => 0, 
		};
	}
}
