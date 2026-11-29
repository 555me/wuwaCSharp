using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFaceExpressionType_UnionUnion
{
	public IActorFaceExpressionType_Union Type { get; set; }

	public object Value { get; set; }

	public IActorFaceExpressionType_UnionUnion()
	{
		Type = IActorFaceExpressionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActorFaceExpressionTypeT AsIActorFaceExpressionType()
	{
		return As<IActorFaceExpressionTypeT>();
	}

	public static IActorFaceExpressionType_UnionUnion FromIActorFaceExpressionType(IActorFaceExpressionTypeT _iactorfaceexpressiontype)
	{
		return new IActorFaceExpressionType_UnionUnion
		{
			Type = IActorFaceExpressionType_Union.IActorFaceExpressionType,
			Value = _iactorfaceexpressiontype
		};
	}

	public IActorFaceExpressionPlayT AsIActorFaceExpressionPlay()
	{
		return As<IActorFaceExpressionPlayT>();
	}

	public static IActorFaceExpressionType_UnionUnion FromIActorFaceExpressionPlay(IActorFaceExpressionPlayT _iactorfaceexpressionplay)
	{
		return new IActorFaceExpressionType_UnionUnion
		{
			Type = IActorFaceExpressionType_Union.IActorFaceExpressionPlay,
			Value = _iactorfaceexpressionplay
		};
	}

	public IActorFaceExpressionStopT AsIActorFaceExpressionStop()
	{
		return As<IActorFaceExpressionStopT>();
	}

	public static IActorFaceExpressionType_UnionUnion FromIActorFaceExpressionStop(IActorFaceExpressionStopT _iactorfaceexpressionstop)
	{
		return new IActorFaceExpressionType_UnionUnion
		{
			Type = IActorFaceExpressionType_Union.IActorFaceExpressionStop,
			Value = _iactorfaceexpressionstop
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActorFaceExpressionType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActorFaceExpressionType_Union.IActorFaceExpressionType => IActorFaceExpressionType.Pack(builder, _o.AsIActorFaceExpressionType()).Value, 
			IActorFaceExpressionType_Union.IActorFaceExpressionPlay => IActorFaceExpressionPlay.Pack(builder, _o.AsIActorFaceExpressionPlay()).Value, 
			IActorFaceExpressionType_Union.IActorFaceExpressionStop => IActorFaceExpressionStop.Pack(builder, _o.AsIActorFaceExpressionStop()).Value, 
			_ => 0, 
		};
	}
}
