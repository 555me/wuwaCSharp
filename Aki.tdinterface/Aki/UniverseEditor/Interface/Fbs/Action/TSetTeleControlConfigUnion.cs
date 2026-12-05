using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSetTeleControlConfigUnion
{
	public TSetTeleControlConfig Type { get; set; }

	public object Value { get; set; }

	public TSetTeleControlConfigUnion()
	{
		Type = TSetTeleControlConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOpenGravityT AsIOpenGravity()
	{
		return As<IOpenGravityT>();
	}

	public static TSetTeleControlConfigUnion FromIOpenGravity(IOpenGravityT _iopengravity)
	{
		return new TSetTeleControlConfigUnion
		{
			Type = TSetTeleControlConfig.IOpenGravity,
			Value = _iopengravity
		};
	}

	public ISetResetPositionT AsISetResetPosition()
	{
		return As<ISetResetPositionT>();
	}

	public static TSetTeleControlConfigUnion FromISetResetPosition(ISetResetPositionT _isetresetposition)
	{
		return new TSetTeleControlConfigUnion
		{
			Type = TSetTeleControlConfig.ISetResetPosition,
			Value = _isetresetposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSetTeleControlConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSetTeleControlConfig.IOpenGravity => IOpenGravity.Pack(builder, _o.AsIOpenGravity()).Value, 
			TSetTeleControlConfig.ISetResetPosition => ISetResetPosition.Pack(builder, _o.AsISetResetPosition()).Value, 
			_ => 0, 
		};
	}
}
