using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowTrackEndType_UnionUnion
{
	public IFollowTrackEndType_Union Type { get; set; }

	public object Value { get; set; }

	public IFollowTrackEndType_UnionUnion()
	{
		Type = IFollowTrackEndType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowTrackEndTypeT AsIFollowTrackEndType()
	{
		return As<IFollowTrackEndTypeT>();
	}

	public static IFollowTrackEndType_UnionUnion FromIFollowTrackEndType(IFollowTrackEndTypeT _ifollowtrackendtype)
	{
		return new IFollowTrackEndType_UnionUnion
		{
			Type = IFollowTrackEndType_Union.IFollowTrackEndType,
			Value = _ifollowtrackendtype
		};
	}

	public IFollowTrackToStartT AsIFollowTrackToStart()
	{
		return As<IFollowTrackToStartT>();
	}

	public static IFollowTrackEndType_UnionUnion FromIFollowTrackToStart(IFollowTrackToStartT _ifollowtracktostart)
	{
		return new IFollowTrackEndType_UnionUnion
		{
			Type = IFollowTrackEndType_Union.IFollowTrackToStart,
			Value = _ifollowtracktostart
		};
	}

	public IFollowTrackToFoundationT AsIFollowTrackToFoundation()
	{
		return As<IFollowTrackToFoundationT>();
	}

	public static IFollowTrackEndType_UnionUnion FromIFollowTrackToFoundation(IFollowTrackToFoundationT _ifollowtracktofoundation)
	{
		return new IFollowTrackEndType_UnionUnion
		{
			Type = IFollowTrackEndType_Union.IFollowTrackToFoundation,
			Value = _ifollowtracktofoundation
		};
	}

	public IFollowTrackToSplineDestinationT AsIFollowTrackToSplineDestination()
	{
		return As<IFollowTrackToSplineDestinationT>();
	}

	public static IFollowTrackEndType_UnionUnion FromIFollowTrackToSplineDestination(IFollowTrackToSplineDestinationT _ifollowtracktosplinedestination)
	{
		return new IFollowTrackEndType_UnionUnion
		{
			Type = IFollowTrackEndType_Union.IFollowTrackToSplineDestination,
			Value = _ifollowtracktosplinedestination
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFollowTrackEndType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFollowTrackEndType_Union.IFollowTrackEndType => IFollowTrackEndType.Pack(builder, _o.AsIFollowTrackEndType()).Value, 
			IFollowTrackEndType_Union.IFollowTrackToStart => IFollowTrackToStart.Pack(builder, _o.AsIFollowTrackToStart()).Value, 
			IFollowTrackEndType_Union.IFollowTrackToFoundation => IFollowTrackToFoundation.Pack(builder, _o.AsIFollowTrackToFoundation()).Value, 
			IFollowTrackEndType_Union.IFollowTrackToSplineDestination => IFollowTrackToSplineDestination.Pack(builder, _o.AsIFollowTrackToSplineDestination()).Value, 
			_ => 0, 
		};
	}
}
