using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TActorFaceExpressionUnion
{
	public TActorFaceExpression Type { get; set; }

	public object Value { get; set; }

	public TActorFaceExpressionUnion()
	{
		Type = TActorFaceExpression.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorFaceExpressionPlayT AsIActorFaceExpressionPlay()
	{
		return As<IActorFaceExpressionPlayT>();
	}

	public static TActorFaceExpressionUnion FromIActorFaceExpressionPlay(IActorFaceExpressionPlayT _iactorfaceexpressionplay)
	{
		return new TActorFaceExpressionUnion
		{
			Type = TActorFaceExpression.IActorFaceExpressionPlay,
			Value = _iactorfaceexpressionplay
		};
	}

	public IActorFaceExpressionStopT AsIActorFaceExpressionStop()
	{
		return As<IActorFaceExpressionStopT>();
	}

	public static TActorFaceExpressionUnion FromIActorFaceExpressionStop(IActorFaceExpressionStopT _iactorfaceexpressionstop)
	{
		return new TActorFaceExpressionUnion
		{
			Type = TActorFaceExpression.IActorFaceExpressionStop,
			Value = _iactorfaceexpressionstop
		};
	}

	public static int Pack(FlatBufferBuilder builder, TActorFaceExpressionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TActorFaceExpression.IActorFaceExpressionPlay => IActorFaceExpressionPlay.Pack(builder, _o.AsIActorFaceExpressionPlay()).Value, 
			TActorFaceExpression.IActorFaceExpressionStop => IActorFaceExpressionStop.Pack(builder, _o.AsIActorFaceExpressionStop()).Value, 
			_ => 0, 
		};
	}
}
