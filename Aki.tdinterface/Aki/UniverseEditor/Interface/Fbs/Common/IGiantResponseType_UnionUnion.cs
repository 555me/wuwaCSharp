using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantResponseType_UnionUnion
{
	public IGiantResponseType_Union Type { get; set; }

	public object Value { get; set; }

	public IGiantResponseType_UnionUnion()
	{
		Type = IGiantResponseType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantResponseTypeT AsIGiantResponseType()
	{
		return As<IGiantResponseTypeT>();
	}

	public static IGiantResponseType_UnionUnion FromIGiantResponseType(IGiantResponseTypeT _igiantresponsetype)
	{
		return new IGiantResponseType_UnionUnion
		{
			Type = IGiantResponseType_Union.IGiantResponseType,
			Value = _igiantresponsetype
		};
	}

	public IGiantResponsePlayAnimationT AsIGiantResponsePlayAnimation()
	{
		return As<IGiantResponsePlayAnimationT>();
	}

	public static IGiantResponseType_UnionUnion FromIGiantResponsePlayAnimation(IGiantResponsePlayAnimationT _igiantresponseplayanimation)
	{
		return new IGiantResponseType_UnionUnion
		{
			Type = IGiantResponseType_Union.IGiantResponsePlayAnimation,
			Value = _igiantresponseplayanimation
		};
	}

	public IGiantResponsePlayFlowT AsIGiantResponsePlayFlow()
	{
		return As<IGiantResponsePlayFlowT>();
	}

	public static IGiantResponseType_UnionUnion FromIGiantResponsePlayFlow(IGiantResponsePlayFlowT _igiantresponseplayflow)
	{
		return new IGiantResponseType_UnionUnion
		{
			Type = IGiantResponseType_Union.IGiantResponsePlayFlow,
			Value = _igiantresponseplayflow
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGiantResponseType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGiantResponseType_Union.IGiantResponseType => IGiantResponseType.Pack(builder, _o.AsIGiantResponseType()).Value, 
			IGiantResponseType_Union.IGiantResponsePlayAnimation => IGiantResponsePlayAnimation.Pack(builder, _o.AsIGiantResponsePlayAnimation()).Value, 
			IGiantResponseType_Union.IGiantResponsePlayFlow => IGiantResponsePlayFlow.Pack(builder, _o.AsIGiantResponsePlayFlow()).Value, 
			_ => 0, 
		};
	}
}
