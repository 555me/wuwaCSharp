using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackType_UnionUnion
{
	public ITrackType_Union Type { get; set; }

	public object Value { get; set; }

	public ITrackType_UnionUnion()
	{
		Type = ITrackType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrackTypeT AsITrackType()
	{
		return As<ITrackTypeT>();
	}

	public static ITrackType_UnionUnion FromITrackType(ITrackTypeT _itracktype)
	{
		return new ITrackType_UnionUnion
		{
			Type = ITrackType_Union.ITrackType,
			Value = _itracktype
		};
	}

	public ITrackLocationsT AsITrackLocations()
	{
		return As<ITrackLocationsT>();
	}

	public static ITrackType_UnionUnion FromITrackLocations(ITrackLocationsT _itracklocations)
	{
		return new ITrackType_UnionUnion
		{
			Type = ITrackType_Union.ITrackLocations,
			Value = _itracklocations
		};
	}

	public ITrackEntitiesT AsITrackEntities()
	{
		return As<ITrackEntitiesT>();
	}

	public static ITrackType_UnionUnion FromITrackEntities(ITrackEntitiesT _itrackentities)
	{
		return new ITrackType_UnionUnion
		{
			Type = ITrackType_Union.ITrackEntities,
			Value = _itrackentities
		};
	}

	public ITrackCaptureVisionsT AsITrackCaptureVisions()
	{
		return As<ITrackCaptureVisionsT>();
	}

	public static ITrackType_UnionUnion FromITrackCaptureVisions(ITrackCaptureVisionsT _itrackcapturevisions)
	{
		return new ITrackType_UnionUnion
		{
			Type = ITrackType_Union.ITrackCaptureVisions,
			Value = _itrackcapturevisions
		};
	}

	public ITrackEntityGroupT AsITrackEntityGroup()
	{
		return As<ITrackEntityGroupT>();
	}

	public static ITrackType_UnionUnion FromITrackEntityGroup(ITrackEntityGroupT _itrackentitygroup)
	{
		return new ITrackType_UnionUnion
		{
			Type = ITrackType_Union.ITrackEntityGroup,
			Value = _itrackentitygroup
		};
	}

	public ITrackLevelPlayT AsITrackLevelPlay()
	{
		return As<ITrackLevelPlayT>();
	}

	public static ITrackType_UnionUnion FromITrackLevelPlay(ITrackLevelPlayT _itracklevelplay)
	{
		return new ITrackType_UnionUnion
		{
			Type = ITrackType_Union.ITrackLevelPlay,
			Value = _itracklevelplay
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrackType_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrackType_Union.ITrackType => ITrackType.Pack(builder, _o.AsITrackType()).Value, 
			ITrackType_Union.ITrackLocations => ITrackLocations.Pack(builder, _o.AsITrackLocations()).Value, 
			ITrackType_Union.ITrackEntities => ITrackEntities.Pack(builder, _o.AsITrackEntities()).Value, 
			ITrackType_Union.ITrackCaptureVisions => ITrackCaptureVisions.Pack(builder, _o.AsITrackCaptureVisions()).Value, 
			ITrackType_Union.ITrackEntityGroup => ITrackEntityGroup.Pack(builder, _o.AsITrackEntityGroup()).Value, 
			ITrackType_Union.ITrackLevelPlay => ITrackLevelPlay.Pack(builder, _o.AsITrackLevelPlay()).Value, 
			_ => 0, 
		};
	}
}
