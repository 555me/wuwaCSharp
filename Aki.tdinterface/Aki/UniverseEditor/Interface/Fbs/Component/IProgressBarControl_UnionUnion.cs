using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProgressBarControl_UnionUnion
{
	public IProgressBarControl_Union Type { get; set; }

	public object Value { get; set; }

	public IProgressBarControl_UnionUnion()
	{
		Type = IProgressBarControl_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IProgressBarControlT AsIProgressBarControl()
	{
		return As<IProgressBarControlT>();
	}

	public static IProgressBarControl_UnionUnion FromIProgressBarControl(IProgressBarControlT _iprogressbarcontrol)
	{
		return new IProgressBarControl_UnionUnion
		{
			Type = IProgressBarControl_Union.IProgressBarControl,
			Value = _iprogressbarcontrol
		};
	}

	public ICaptureStrategicPointT AsICaptureStrategicPoint()
	{
		return As<ICaptureStrategicPointT>();
	}

	public static IProgressBarControl_UnionUnion FromICaptureStrategicPoint(ICaptureStrategicPointT _icapturestrategicpoint)
	{
		return new IProgressBarControl_UnionUnion
		{
			Type = IProgressBarControl_Union.ICaptureStrategicPoint,
			Value = _icapturestrategicpoint
		};
	}

	public ICaptureStrategicPoint2T AsICaptureStrategicPoint2()
	{
		return As<ICaptureStrategicPoint2T>();
	}

	public static IProgressBarControl_UnionUnion FromICaptureStrategicPoint2(ICaptureStrategicPoint2T _icapturestrategicpoint2)
	{
		return new IProgressBarControl_UnionUnion
		{
			Type = IProgressBarControl_Union.ICaptureStrategicPoint2,
			Value = _icapturestrategicpoint2
		};
	}

	public IChargingDeviceT AsIChargingDevice()
	{
		return As<IChargingDeviceT>();
	}

	public static IProgressBarControl_UnionUnion FromIChargingDevice(IChargingDeviceT _ichargingdevice)
	{
		return new IProgressBarControl_UnionUnion
		{
			Type = IProgressBarControl_Union.IChargingDevice,
			Value = _ichargingdevice
		};
	}

	public ITimedStrikeDeviceT AsITimedStrikeDevice()
	{
		return As<ITimedStrikeDeviceT>();
	}

	public static IProgressBarControl_UnionUnion FromITimedStrikeDevice(ITimedStrikeDeviceT _itimedstrikedevice)
	{
		return new IProgressBarControl_UnionUnion
		{
			Type = IProgressBarControl_Union.ITimedStrikeDevice,
			Value = _itimedstrikedevice
		};
	}

	public IMatchTargetChargingDeviceT AsIMatchTargetChargingDevice()
	{
		return As<IMatchTargetChargingDeviceT>();
	}

	public static IProgressBarControl_UnionUnion FromIMatchTargetChargingDevice(IMatchTargetChargingDeviceT _imatchtargetchargingdevice)
	{
		return new IProgressBarControl_UnionUnion
		{
			Type = IProgressBarControl_Union.IMatchTargetChargingDevice,
			Value = _imatchtargetchargingdevice
		};
	}

	public static int Pack(FlatBufferBuilder builder, IProgressBarControl_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IProgressBarControl_Union.IProgressBarControl => IProgressBarControl.Pack(builder, _o.AsIProgressBarControl()).Value, 
			IProgressBarControl_Union.ICaptureStrategicPoint => ICaptureStrategicPoint.Pack(builder, _o.AsICaptureStrategicPoint()).Value, 
			IProgressBarControl_Union.ICaptureStrategicPoint2 => ICaptureStrategicPoint2.Pack(builder, _o.AsICaptureStrategicPoint2()).Value, 
			IProgressBarControl_Union.IChargingDevice => IChargingDevice.Pack(builder, _o.AsIChargingDevice()).Value, 
			IProgressBarControl_Union.ITimedStrikeDevice => ITimedStrikeDevice.Pack(builder, _o.AsITimedStrikeDevice()).Value, 
			IProgressBarControl_Union.IMatchTargetChargingDevice => IMatchTargetChargingDevice.Pack(builder, _o.AsIMatchTargetChargingDevice()).Value, 
			_ => 0, 
		};
	}
}
