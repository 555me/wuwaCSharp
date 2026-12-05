using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IViewDistanceMode_UnionUnion
{
	public IViewDistanceMode_Union Type { get; set; }

	public object Value { get; set; }

	public IViewDistanceMode_UnionUnion()
	{
		Type = IViewDistanceMode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IViewDistanceModeT AsIViewDistanceMode()
	{
		return As<IViewDistanceModeT>();
	}

	public static IViewDistanceMode_UnionUnion FromIViewDistanceMode(IViewDistanceModeT _iviewdistancemode)
	{
		return new IViewDistanceMode_UnionUnion
		{
			Type = IViewDistanceMode_Union.IViewDistanceMode,
			Value = _iviewdistancemode
		};
	}

	public ILowViewDistanceT AsILowViewDistance()
	{
		return As<ILowViewDistanceT>();
	}

	public static IViewDistanceMode_UnionUnion FromILowViewDistance(ILowViewDistanceT _ilowviewdistance)
	{
		return new IViewDistanceMode_UnionUnion
		{
			Type = IViewDistanceMode_Union.ILowViewDistance,
			Value = _ilowviewdistance
		};
	}

	public IMidViewDistanceT AsIMidViewDistance()
	{
		return As<IMidViewDistanceT>();
	}

	public static IViewDistanceMode_UnionUnion FromIMidViewDistance(IMidViewDistanceT _imidviewdistance)
	{
		return new IViewDistanceMode_UnionUnion
		{
			Type = IViewDistanceMode_Union.IMidViewDistance,
			Value = _imidviewdistance
		};
	}

	public IHighViewDistanceT AsIHighViewDistance()
	{
		return As<IHighViewDistanceT>();
	}

	public static IViewDistanceMode_UnionUnion FromIHighViewDistance(IHighViewDistanceT _ihighviewdistance)
	{
		return new IViewDistanceMode_UnionUnion
		{
			Type = IViewDistanceMode_Union.IHighViewDistance,
			Value = _ihighviewdistance
		};
	}

	public ICustomViewDistanceT AsICustomViewDistance()
	{
		return As<ICustomViewDistanceT>();
	}

	public static IViewDistanceMode_UnionUnion FromICustomViewDistance(ICustomViewDistanceT _icustomviewdistance)
	{
		return new IViewDistanceMode_UnionUnion
		{
			Type = IViewDistanceMode_Union.ICustomViewDistance,
			Value = _icustomviewdistance
		};
	}

	public static int Pack(FlatBufferBuilder builder, IViewDistanceMode_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IViewDistanceMode_Union.IViewDistanceMode => IViewDistanceMode.Pack(builder, _o.AsIViewDistanceMode()).Value, 
			IViewDistanceMode_Union.ILowViewDistance => ILowViewDistance.Pack(builder, _o.AsILowViewDistance()).Value, 
			IViewDistanceMode_Union.IMidViewDistance => IMidViewDistance.Pack(builder, _o.AsIMidViewDistance()).Value, 
			IViewDistanceMode_Union.IHighViewDistance => IHighViewDistance.Pack(builder, _o.AsIHighViewDistance()).Value, 
			IViewDistanceMode_Union.ICustomViewDistance => ICustomViewDistance.Pack(builder, _o.AsICustomViewDistance()).Value, 
			_ => 0, 
		};
	}
}
