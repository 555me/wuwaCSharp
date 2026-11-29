using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TNearbyTrackingUnion
{
	public TNearbyTracking Type { get; set; }

	public object Value { get; set; }

	public TNearbyTrackingUnion()
	{
		Type = TNearbyTracking.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAudioPointNearbyTrackingT AsIAudioPointNearbyTracking()
	{
		return As<IAudioPointNearbyTrackingT>();
	}

	public static TNearbyTrackingUnion FromIAudioPointNearbyTracking(IAudioPointNearbyTrackingT _iaudiopointnearbytracking)
	{
		return new TNearbyTrackingUnion
		{
			Type = TNearbyTracking.IAudioPointNearbyTracking,
			Value = _iaudiopointnearbytracking
		};
	}

	public ICompassTrackingT AsICompassTracking()
	{
		return As<ICompassTrackingT>();
	}

	public static TNearbyTrackingUnion FromICompassTracking(ICompassTrackingT _icompasstracking)
	{
		return new TNearbyTrackingUnion
		{
			Type = TNearbyTracking.ICompassTracking,
			Value = _icompasstracking
		};
	}

	public IDarkTideNearbyTrackingT AsIDarkTideNearbyTracking()
	{
		return As<IDarkTideNearbyTrackingT>();
	}

	public static TNearbyTrackingUnion FromIDarkTideNearbyTracking(IDarkTideNearbyTrackingT _idarktidenearbytracking)
	{
		return new TNearbyTrackingUnion
		{
			Type = TNearbyTracking.IDarkTideNearbyTracking,
			Value = _idarktidenearbytracking
		};
	}

	public IIconNearbyTrackingT AsIIconNearbyTracking()
	{
		return As<IIconNearbyTrackingT>();
	}

	public static TNearbyTrackingUnion FromIIconNearbyTracking(IIconNearbyTrackingT _iiconnearbytracking)
	{
		return new TNearbyTrackingUnion
		{
			Type = TNearbyTracking.IIconNearbyTracking,
			Value = _iiconnearbytracking
		};
	}

	public IStealthNearbyTrackingT AsIStealthNearbyTracking()
	{
		return As<IStealthNearbyTrackingT>();
	}

	public static TNearbyTrackingUnion FromIStealthNearbyTracking(IStealthNearbyTrackingT _istealthnearbytracking)
	{
		return new TNearbyTrackingUnion
		{
			Type = TNearbyTracking.IStealthNearbyTracking,
			Value = _istealthnearbytracking
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNearbyTrackingUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNearbyTracking.IAudioPointNearbyTracking => IAudioPointNearbyTracking.Pack(builder, _o.AsIAudioPointNearbyTracking()).Value, 
			TNearbyTracking.ICompassTracking => ICompassTracking.Pack(builder, _o.AsICompassTracking()).Value, 
			TNearbyTracking.IDarkTideNearbyTracking => IDarkTideNearbyTracking.Pack(builder, _o.AsIDarkTideNearbyTracking()).Value, 
			TNearbyTracking.IIconNearbyTracking => IIconNearbyTracking.Pack(builder, _o.AsIIconNearbyTracking()).Value, 
			TNearbyTracking.IStealthNearbyTracking => IStealthNearbyTracking.Pack(builder, _o.AsIStealthNearbyTracking()).Value, 
			_ => 0, 
		};
	}
}
