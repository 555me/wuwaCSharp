using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMoveToPointTypeUnion
{
	public TMoveToPointType Type { get; set; }

	public object Value { get; set; }

	public TMoveToPointTypeUnion()
	{
		Type = TMoveToPointType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUniformMotionT AsIUniformMotion()
	{
		return As<IUniformMotionT>();
	}

	public static TMoveToPointTypeUnion FromIUniformMotion(IUniformMotionT _iuniformmotion)
	{
		return new TMoveToPointTypeUnion
		{
			Type = TMoveToPointType.IUniformMotion,
			Value = _iuniformmotion
		};
	}

	public IVariableMotionT AsIVariableMotion()
	{
		return As<IVariableMotionT>();
	}

	public static TMoveToPointTypeUnion FromIVariableMotion(IVariableMotionT _ivariablemotion)
	{
		return new TMoveToPointTypeUnion
		{
			Type = TMoveToPointType.IVariableMotion,
			Value = _ivariablemotion
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMoveToPointTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMoveToPointType.IUniformMotion => IUniformMotion.Pack(builder, _o.AsIUniformMotion()).Value, 
			TMoveToPointType.IVariableMotion => IVariableMotion.Pack(builder, _o.AsIVariableMotion()).Value, 
			_ => 0, 
		};
	}
}
