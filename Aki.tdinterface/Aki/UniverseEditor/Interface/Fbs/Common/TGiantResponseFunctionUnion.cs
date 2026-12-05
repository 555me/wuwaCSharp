using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TGiantResponseFunctionUnion
{
	public TGiantResponseFunction Type { get; set; }

	public object Value { get; set; }

	public TGiantResponseFunctionUnion()
	{
		Type = TGiantResponseFunction.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGiantResponsePlayAnimationT AsIGiantResponsePlayAnimation()
	{
		return As<IGiantResponsePlayAnimationT>();
	}

	public static TGiantResponseFunctionUnion FromIGiantResponsePlayAnimation(IGiantResponsePlayAnimationT _igiantresponseplayanimation)
	{
		return new TGiantResponseFunctionUnion
		{
			Type = TGiantResponseFunction.IGiantResponsePlayAnimation,
			Value = _igiantresponseplayanimation
		};
	}

	public IGiantResponsePlayFlowT AsIGiantResponsePlayFlow()
	{
		return As<IGiantResponsePlayFlowT>();
	}

	public static TGiantResponseFunctionUnion FromIGiantResponsePlayFlow(IGiantResponsePlayFlowT _igiantresponseplayflow)
	{
		return new TGiantResponseFunctionUnion
		{
			Type = TGiantResponseFunction.IGiantResponsePlayFlow,
			Value = _igiantresponseplayflow
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGiantResponseFunctionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGiantResponseFunction.IGiantResponsePlayAnimation => IGiantResponsePlayAnimation.Pack(builder, _o.AsIGiantResponsePlayAnimation()).Value, 
			TGiantResponseFunction.IGiantResponsePlayFlow => IGiantResponsePlayFlow.Pack(builder, _o.AsIGiantResponsePlayFlow()).Value, 
			_ => 0, 
		};
	}
}
