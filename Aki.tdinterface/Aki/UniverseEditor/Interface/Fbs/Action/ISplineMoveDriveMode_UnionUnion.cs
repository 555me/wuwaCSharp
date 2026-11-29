using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISplineMoveDriveMode_UnionUnion
{
	public ISplineMoveDriveMode_Union Type { get; set; }

	public object Value { get; set; }

	public ISplineMoveDriveMode_UnionUnion()
	{
		Type = ISplineMoveDriveMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISplineMoveDriveModeT AsISplineMoveDriveMode()
	{
		return As<ISplineMoveDriveModeT>();
	}

	public static ISplineMoveDriveMode_UnionUnion FromISplineMoveDriveMode(ISplineMoveDriveModeT _isplinemovedrivemode)
	{
		return new ISplineMoveDriveMode_UnionUnion
		{
			Type = ISplineMoveDriveMode_Union.ISplineMoveDriveMode,
			Value = _isplinemovedrivemode
		};
	}

	public IInputDrivenMoveDriveModeT AsIInputDrivenMoveDriveMode()
	{
		return As<IInputDrivenMoveDriveModeT>();
	}

	public static ISplineMoveDriveMode_UnionUnion FromIInputDrivenMoveDriveMode(IInputDrivenMoveDriveModeT _iinputdrivenmovedrivemode)
	{
		return new ISplineMoveDriveMode_UnionUnion
		{
			Type = ISplineMoveDriveMode_Union.IInputDrivenMoveDriveMode,
			Value = _iinputdrivenmovedrivemode
		};
	}

	public IPositionDrivenMoveDriveModeT AsIPositionDrivenMoveDriveMode()
	{
		return As<IPositionDrivenMoveDriveModeT>();
	}

	public static ISplineMoveDriveMode_UnionUnion FromIPositionDrivenMoveDriveMode(IPositionDrivenMoveDriveModeT _ipositiondrivenmovedrivemode)
	{
		return new ISplineMoveDriveMode_UnionUnion
		{
			Type = ISplineMoveDriveMode_Union.IPositionDrivenMoveDriveMode,
			Value = _ipositiondrivenmovedrivemode
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISplineMoveDriveMode_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISplineMoveDriveMode_Union.ISplineMoveDriveMode => ISplineMoveDriveMode.Pack(builder, _o.AsISplineMoveDriveMode()).Value, 
			ISplineMoveDriveMode_Union.IInputDrivenMoveDriveMode => IInputDrivenMoveDriveMode.Pack(builder, _o.AsIInputDrivenMoveDriveMode()).Value, 
			ISplineMoveDriveMode_Union.IPositionDrivenMoveDriveMode => IPositionDrivenMoveDriveMode.Pack(builder, _o.AsIPositionDrivenMoveDriveMode()).Value, 
			_ => 0, 
		};
	}
}
