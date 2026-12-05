using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TFollowTrackEndOptionUnion
{
	public TFollowTrackEndOption Type { get; set; }

	public object Value { get; set; }

	public TFollowTrackEndOptionUnion()
	{
		Type = TFollowTrackEndOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowTrackToFoundationT AsIFollowTrackToFoundation()
	{
		return As<IFollowTrackToFoundationT>();
	}

	public static TFollowTrackEndOptionUnion FromIFollowTrackToFoundation(IFollowTrackToFoundationT _ifollowtracktofoundation)
	{
		return new TFollowTrackEndOptionUnion
		{
			Type = TFollowTrackEndOption.IFollowTrackToFoundation,
			Value = _ifollowtracktofoundation
		};
	}

	public IFollowTrackToSplineDestinationT AsIFollowTrackToSplineDestination()
	{
		return As<IFollowTrackToSplineDestinationT>();
	}

	public static TFollowTrackEndOptionUnion FromIFollowTrackToSplineDestination(IFollowTrackToSplineDestinationT _ifollowtracktosplinedestination)
	{
		return new TFollowTrackEndOptionUnion
		{
			Type = TFollowTrackEndOption.IFollowTrackToSplineDestination,
			Value = _ifollowtracktosplinedestination
		};
	}

	public IFollowTrackToStartT AsIFollowTrackToStart()
	{
		return As<IFollowTrackToStartT>();
	}

	public static TFollowTrackEndOptionUnion FromIFollowTrackToStart(IFollowTrackToStartT _ifollowtracktostart)
	{
		return new TFollowTrackEndOptionUnion
		{
			Type = TFollowTrackEndOption.IFollowTrackToStart,
			Value = _ifollowtracktostart
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFollowTrackEndOptionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFollowTrackEndOption.IFollowTrackToFoundation => IFollowTrackToFoundation.Pack(builder, _o.AsIFollowTrackToFoundation()).Value, 
			TFollowTrackEndOption.IFollowTrackToSplineDestination => IFollowTrackToSplineDestination.Pack(builder, _o.AsIFollowTrackToSplineDestination()).Value, 
			TFollowTrackEndOption.IFollowTrackToStart => IFollowTrackToStart.Pack(builder, _o.AsIFollowTrackToStart()).Value, 
			_ => 0, 
		};
	}
}
