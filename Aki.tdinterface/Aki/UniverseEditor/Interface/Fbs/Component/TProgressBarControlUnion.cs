using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TProgressBarControlUnion
{
	public TProgressBarControl Type { get; set; }

	public object Value { get; set; }

	public TProgressBarControlUnion()
	{
		Type = TProgressBarControl.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICaptureStrategicPointT AsICaptureStrategicPoint()
	{
		return As<ICaptureStrategicPointT>();
	}

	public static TProgressBarControlUnion FromICaptureStrategicPoint(ICaptureStrategicPointT _icapturestrategicpoint)
	{
		return new TProgressBarControlUnion
		{
			Type = TProgressBarControl.ICaptureStrategicPoint,
			Value = _icapturestrategicpoint
		};
	}

	public ICaptureStrategicPoint2T AsICaptureStrategicPoint2()
	{
		return As<ICaptureStrategicPoint2T>();
	}

	public static TProgressBarControlUnion FromICaptureStrategicPoint2(ICaptureStrategicPoint2T _icapturestrategicpoint2)
	{
		return new TProgressBarControlUnion
		{
			Type = TProgressBarControl.ICaptureStrategicPoint2,
			Value = _icapturestrategicpoint2
		};
	}

	public IChargingDeviceT AsIChargingDevice()
	{
		return As<IChargingDeviceT>();
	}

	public static TProgressBarControlUnion FromIChargingDevice(IChargingDeviceT _ichargingdevice)
	{
		return new TProgressBarControlUnion
		{
			Type = TProgressBarControl.IChargingDevice,
			Value = _ichargingdevice
		};
	}

	public IMatchTargetChargingDeviceT AsIMatchTargetChargingDevice()
	{
		return As<IMatchTargetChargingDeviceT>();
	}

	public static TProgressBarControlUnion FromIMatchTargetChargingDevice(IMatchTargetChargingDeviceT _imatchtargetchargingdevice)
	{
		return new TProgressBarControlUnion
		{
			Type = TProgressBarControl.IMatchTargetChargingDevice,
			Value = _imatchtargetchargingdevice
		};
	}

	public ITimedStrikeDeviceT AsITimedStrikeDevice()
	{
		return As<ITimedStrikeDeviceT>();
	}

	public static TProgressBarControlUnion FromITimedStrikeDevice(ITimedStrikeDeviceT _itimedstrikedevice)
	{
		return new TProgressBarControlUnion
		{
			Type = TProgressBarControl.ITimedStrikeDevice,
			Value = _itimedstrikedevice
		};
	}

	public static int Pack(FlatBufferBuilder builder, TProgressBarControlUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TProgressBarControl.ICaptureStrategicPoint => ICaptureStrategicPoint.Pack(builder, _o.AsICaptureStrategicPoint()).Value, 
			TProgressBarControl.ICaptureStrategicPoint2 => ICaptureStrategicPoint2.Pack(builder, _o.AsICaptureStrategicPoint2()).Value, 
			TProgressBarControl.IChargingDevice => IChargingDevice.Pack(builder, _o.AsIChargingDevice()).Value, 
			TProgressBarControl.IMatchTargetChargingDevice => IMatchTargetChargingDevice.Pack(builder, _o.AsIMatchTargetChargingDevice()).Value, 
			TProgressBarControl.ITimedStrikeDevice => ITimedStrikeDevice.Pack(builder, _o.AsITimedStrikeDevice()).Value, 
			_ => 0, 
		};
	}
}
