using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INearbyTracking_UnionUnion
{
	public INearbyTracking_Union Type { get; set; }

	public object Value { get; set; }

	public INearbyTracking_UnionUnion()
	{
		Type = INearbyTracking_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INearbyTrackingT AsINearbyTracking()
	{
		return As<INearbyTrackingT>();
	}

	public static INearbyTracking_UnionUnion FromINearbyTracking(INearbyTrackingT _inearbytracking)
	{
		return new INearbyTracking_UnionUnion
		{
			Type = INearbyTracking_Union.INearbyTracking,
			Value = _inearbytracking
		};
	}

	public IIconNearbyTrackingT AsIIconNearbyTracking()
	{
		return As<IIconNearbyTrackingT>();
	}

	public static INearbyTracking_UnionUnion FromIIconNearbyTracking(IIconNearbyTrackingT _iiconnearbytracking)
	{
		return new INearbyTracking_UnionUnion
		{
			Type = INearbyTracking_Union.IIconNearbyTracking,
			Value = _iiconnearbytracking
		};
	}

	public IAudioPointNearbyTrackingT AsIAudioPointNearbyTracking()
	{
		return As<IAudioPointNearbyTrackingT>();
	}

	public static INearbyTracking_UnionUnion FromIAudioPointNearbyTracking(IAudioPointNearbyTrackingT _iaudiopointnearbytracking)
	{
		return new INearbyTracking_UnionUnion
		{
			Type = INearbyTracking_Union.IAudioPointNearbyTracking,
			Value = _iaudiopointnearbytracking
		};
	}

	public ICompassTrackingT AsICompassTracking()
	{
		return As<ICompassTrackingT>();
	}

	public static INearbyTracking_UnionUnion FromICompassTracking(ICompassTrackingT _icompasstracking)
	{
		return new INearbyTracking_UnionUnion
		{
			Type = INearbyTracking_Union.ICompassTracking,
			Value = _icompasstracking
		};
	}

	public IDarkTideNearbyTrackingT AsIDarkTideNearbyTracking()
	{
		return As<IDarkTideNearbyTrackingT>();
	}

	public static INearbyTracking_UnionUnion FromIDarkTideNearbyTracking(IDarkTideNearbyTrackingT _idarktidenearbytracking)
	{
		return new INearbyTracking_UnionUnion
		{
			Type = INearbyTracking_Union.IDarkTideNearbyTracking,
			Value = _idarktidenearbytracking
		};
	}

	public IStealthNearbyTrackingT AsIStealthNearbyTracking()
	{
		return As<IStealthNearbyTrackingT>();
	}

	public static INearbyTracking_UnionUnion FromIStealthNearbyTracking(IStealthNearbyTrackingT _istealthnearbytracking)
	{
		return new INearbyTracking_UnionUnion
		{
			Type = INearbyTracking_Union.IStealthNearbyTracking,
			Value = _istealthnearbytracking
		};
	}

	public static int Pack(FlatBufferBuilder builder, INearbyTracking_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INearbyTracking_Union.INearbyTracking => INearbyTracking.Pack(builder, _o.AsINearbyTracking()).Value, 
			INearbyTracking_Union.IIconNearbyTracking => IIconNearbyTracking.Pack(builder, _o.AsIIconNearbyTracking()).Value, 
			INearbyTracking_Union.IAudioPointNearbyTracking => IAudioPointNearbyTracking.Pack(builder, _o.AsIAudioPointNearbyTracking()).Value, 
			INearbyTracking_Union.ICompassTracking => ICompassTracking.Pack(builder, _o.AsICompassTracking()).Value, 
			INearbyTracking_Union.IDarkTideNearbyTracking => IDarkTideNearbyTracking.Pack(builder, _o.AsIDarkTideNearbyTracking()).Value, 
			INearbyTracking_Union.IStealthNearbyTracking => IStealthNearbyTracking.Pack(builder, _o.AsIStealthNearbyTracking()).Value, 
			_ => 0, 
		};
	}
}
