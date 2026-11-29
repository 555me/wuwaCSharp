using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPortalViewDistanceConfigUnion
{
	public TPortalViewDistanceConfig Type { get; set; }

	public object Value { get; set; }

	public TPortalViewDistanceConfigUnion()
	{
		Type = TPortalViewDistanceConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICustomViewDistanceT AsICustomViewDistance()
	{
		return As<ICustomViewDistanceT>();
	}

	public static TPortalViewDistanceConfigUnion FromICustomViewDistance(ICustomViewDistanceT _icustomviewdistance)
	{
		return new TPortalViewDistanceConfigUnion
		{
			Type = TPortalViewDistanceConfig.ICustomViewDistance,
			Value = _icustomviewdistance
		};
	}

	public IHighViewDistanceT AsIHighViewDistance()
	{
		return As<IHighViewDistanceT>();
	}

	public static TPortalViewDistanceConfigUnion FromIHighViewDistance(IHighViewDistanceT _ihighviewdistance)
	{
		return new TPortalViewDistanceConfigUnion
		{
			Type = TPortalViewDistanceConfig.IHighViewDistance,
			Value = _ihighviewdistance
		};
	}

	public ILowViewDistanceT AsILowViewDistance()
	{
		return As<ILowViewDistanceT>();
	}

	public static TPortalViewDistanceConfigUnion FromILowViewDistance(ILowViewDistanceT _ilowviewdistance)
	{
		return new TPortalViewDistanceConfigUnion
		{
			Type = TPortalViewDistanceConfig.ILowViewDistance,
			Value = _ilowviewdistance
		};
	}

	public IMidViewDistanceT AsIMidViewDistance()
	{
		return As<IMidViewDistanceT>();
	}

	public static TPortalViewDistanceConfigUnion FromIMidViewDistance(IMidViewDistanceT _imidviewdistance)
	{
		return new TPortalViewDistanceConfigUnion
		{
			Type = TPortalViewDistanceConfig.IMidViewDistance,
			Value = _imidviewdistance
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPortalViewDistanceConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPortalViewDistanceConfig.ICustomViewDistance => ICustomViewDistance.Pack(builder, _o.AsICustomViewDistance()).Value, 
			TPortalViewDistanceConfig.IHighViewDistance => IHighViewDistance.Pack(builder, _o.AsIHighViewDistance()).Value, 
			TPortalViewDistanceConfig.ILowViewDistance => ILowViewDistance.Pack(builder, _o.AsILowViewDistance()).Value, 
			TPortalViewDistanceConfig.IMidViewDistance => IMidViewDistance.Pack(builder, _o.AsIMidViewDistance()).Value, 
			_ => 0, 
		};
	}
}
