using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMoveDriveModeUnion
{
	public TMoveDriveMode Type { get; set; }

	public object Value { get; set; }

	public TMoveDriveModeUnion()
	{
		Type = TMoveDriveMode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInputDrivenMoveDriveModeT AsIInputDrivenMoveDriveMode()
	{
		return As<IInputDrivenMoveDriveModeT>();
	}

	public static TMoveDriveModeUnion FromIInputDrivenMoveDriveMode(IInputDrivenMoveDriveModeT _iinputdrivenmovedrivemode)
	{
		return new TMoveDriveModeUnion
		{
			Type = TMoveDriveMode.IInputDrivenMoveDriveMode,
			Value = _iinputdrivenmovedrivemode
		};
	}

	public IPositionDrivenMoveDriveModeT AsIPositionDrivenMoveDriveMode()
	{
		return As<IPositionDrivenMoveDriveModeT>();
	}

	public static TMoveDriveModeUnion FromIPositionDrivenMoveDriveMode(IPositionDrivenMoveDriveModeT _ipositiondrivenmovedrivemode)
	{
		return new TMoveDriveModeUnion
		{
			Type = TMoveDriveMode.IPositionDrivenMoveDriveMode,
			Value = _ipositiondrivenmovedrivemode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMoveDriveModeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMoveDriveMode.IInputDrivenMoveDriveMode => IInputDrivenMoveDriveMode.Pack(builder, _o.AsIInputDrivenMoveDriveMode()).Value, 
			TMoveDriveMode.IPositionDrivenMoveDriveMode => IPositionDrivenMoveDriveMode.Pack(builder, _o.AsIPositionDrivenMoveDriveMode()).Value, 
			_ => 0, 
		};
	}
}
