using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhotographCameraTransformBase_UnionUnion
{
	public IPhotographCameraTransformBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPhotographCameraTransformBase_UnionUnion()
	{
		Type = IPhotographCameraTransformBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhotographCameraTransformBaseT AsIPhotographCameraTransformBase()
	{
		return As<IPhotographCameraTransformBaseT>();
	}

	public static IPhotographCameraTransformBase_UnionUnion FromIPhotographCameraTransformBase(IPhotographCameraTransformBaseT _iphotographcameratransformbase)
	{
		return new IPhotographCameraTransformBase_UnionUnion
		{
			Type = IPhotographCameraTransformBase_Union.IPhotographCameraTransformBase,
			Value = _iphotographcameratransformbase
		};
	}

	public IPhotographCameraTransformAbsoluteT AsIPhotographCameraTransformAbsolute()
	{
		return As<IPhotographCameraTransformAbsoluteT>();
	}

	public static IPhotographCameraTransformBase_UnionUnion FromIPhotographCameraTransformAbsolute(IPhotographCameraTransformAbsoluteT _iphotographcameratransformabsolute)
	{
		return new IPhotographCameraTransformBase_UnionUnion
		{
			Type = IPhotographCameraTransformBase_Union.IPhotographCameraTransformAbsolute,
			Value = _iphotographcameratransformabsolute
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhotographCameraTransformBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhotographCameraTransformBase_Union.IPhotographCameraTransformBase => IPhotographCameraTransformBase.Pack(builder, _o.AsIPhotographCameraTransformBase()).Value, 
			IPhotographCameraTransformBase_Union.IPhotographCameraTransformAbsolute => IPhotographCameraTransformAbsolute.Pack(builder, _o.AsIPhotographCameraTransformAbsolute()).Value, 
			_ => 0, 
		};
	}
}
