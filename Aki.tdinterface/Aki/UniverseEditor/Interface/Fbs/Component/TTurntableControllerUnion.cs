using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTurntableControllerUnion
{
	public TTurntableController Type { get; set; }

	public object Value { get; set; }

	public TTurntableControllerUnion()
	{
		Type = TTurntableController.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFixedAngleTurntableT AsIFixedAngleTurntable()
	{
		return As<IFixedAngleTurntableT>();
	}

	public static TTurntableControllerUnion FromIFixedAngleTurntable(IFixedAngleTurntableT _ifixedangleturntable)
	{
		return new TTurntableControllerUnion
		{
			Type = TTurntableController.IFixedAngleTurntable,
			Value = _ifixedangleturntable
		};
	}

	public IFreeAngleTurntableT AsIFreeAngleTurntable()
	{
		return As<IFreeAngleTurntableT>();
	}

	public static TTurntableControllerUnion FromIFreeAngleTurntable(IFreeAngleTurntableT _ifreeangleturntable)
	{
		return new TTurntableControllerUnion
		{
			Type = TTurntableController.IFreeAngleTurntable,
			Value = _ifreeangleturntable
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTurntableControllerUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTurntableController.IFixedAngleTurntable => IFixedAngleTurntable.Pack(builder, _o.AsIFixedAngleTurntable()).Value, 
			TTurntableController.IFreeAngleTurntable => IFreeAngleTurntable.Pack(builder, _o.AsIFreeAngleTurntable()).Value, 
			_ => 0, 
		};
	}
}
