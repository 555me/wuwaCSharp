using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TTrackTypeUnion
{
	public TTrackType Type { get; set; }

	public object Value { get; set; }

	public TTrackTypeUnion()
	{
		Type = TTrackType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrackCaptureVisionsT AsITrackCaptureVisions()
	{
		return As<ITrackCaptureVisionsT>();
	}

	public static TTrackTypeUnion FromITrackCaptureVisions(ITrackCaptureVisionsT _itrackcapturevisions)
	{
		return new TTrackTypeUnion
		{
			Type = TTrackType.ITrackCaptureVisions,
			Value = _itrackcapturevisions
		};
	}

	public ITrackEntitiesT AsITrackEntities()
	{
		return As<ITrackEntitiesT>();
	}

	public static TTrackTypeUnion FromITrackEntities(ITrackEntitiesT _itrackentities)
	{
		return new TTrackTypeUnion
		{
			Type = TTrackType.ITrackEntities,
			Value = _itrackentities
		};
	}

	public ITrackEntityGroupT AsITrackEntityGroup()
	{
		return As<ITrackEntityGroupT>();
	}

	public static TTrackTypeUnion FromITrackEntityGroup(ITrackEntityGroupT _itrackentitygroup)
	{
		return new TTrackTypeUnion
		{
			Type = TTrackType.ITrackEntityGroup,
			Value = _itrackentitygroup
		};
	}

	public ITrackLevelPlayT AsITrackLevelPlay()
	{
		return As<ITrackLevelPlayT>();
	}

	public static TTrackTypeUnion FromITrackLevelPlay(ITrackLevelPlayT _itracklevelplay)
	{
		return new TTrackTypeUnion
		{
			Type = TTrackType.ITrackLevelPlay,
			Value = _itracklevelplay
		};
	}

	public ITrackLocationsT AsITrackLocations()
	{
		return As<ITrackLocationsT>();
	}

	public static TTrackTypeUnion FromITrackLocations(ITrackLocationsT _itracklocations)
	{
		return new TTrackTypeUnion
		{
			Type = TTrackType.ITrackLocations,
			Value = _itracklocations
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrackTypeUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrackType.ITrackCaptureVisions => ITrackCaptureVisions.Pack(builder, _o.AsITrackCaptureVisions()).Value, 
			TTrackType.ITrackEntities => ITrackEntities.Pack(builder, _o.AsITrackEntities()).Value, 
			TTrackType.ITrackEntityGroup => ITrackEntityGroup.Pack(builder, _o.AsITrackEntityGroup()).Value, 
			TTrackType.ITrackLevelPlay => ITrackLevelPlay.Pack(builder, _o.AsITrackLevelPlay()).Value, 
			TTrackType.ITrackLocations => ITrackLocations.Pack(builder, _o.AsITrackLocations()).Value, 
			_ => 0, 
		};
	}
}
