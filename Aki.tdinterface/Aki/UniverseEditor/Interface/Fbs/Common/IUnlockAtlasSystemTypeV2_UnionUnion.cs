using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IUnlockAtlasSystemTypeV2_UnionUnion
{
	public IUnlockAtlasSystemTypeV2_Union Type { get; set; }

	public object Value { get; set; }

	public IUnlockAtlasSystemTypeV2_UnionUnion()
	{
		Type = IUnlockAtlasSystemTypeV2_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUnlockAtlasSystemTypeV2T AsIUnlockAtlasSystemTypeV2()
	{
		return As<IUnlockAtlasSystemTypeV2T>();
	}

	public static IUnlockAtlasSystemTypeV2_UnionUnion FromIUnlockAtlasSystemTypeV2(IUnlockAtlasSystemTypeV2T _iunlockatlassystemtypev2)
	{
		return new IUnlockAtlasSystemTypeV2_UnionUnion
		{
			Type = IUnlockAtlasSystemTypeV2_Union.IUnlockAtlasSystemTypeV2,
			Value = _iunlockatlassystemtypev2
		};
	}

	public IUnlockGeographicalAtlasV2T AsIUnlockGeographicalAtlasV2()
	{
		return As<IUnlockGeographicalAtlasV2T>();
	}

	public static IUnlockAtlasSystemTypeV2_UnionUnion FromIUnlockGeographicalAtlasV2(IUnlockGeographicalAtlasV2T _iunlockgeographicalatlasv2)
	{
		return new IUnlockAtlasSystemTypeV2_UnionUnion
		{
			Type = IUnlockAtlasSystemTypeV2_Union.IUnlockGeographicalAtlasV2,
			Value = _iunlockgeographicalatlasv2
		};
	}

	public IUnlockPlotPhotoAtlasV2T AsIUnlockPlotPhotoAtlasV2()
	{
		return As<IUnlockPlotPhotoAtlasV2T>();
	}

	public static IUnlockAtlasSystemTypeV2_UnionUnion FromIUnlockPlotPhotoAtlasV2(IUnlockPlotPhotoAtlasV2T _iunlockplotphotoatlasv2)
	{
		return new IUnlockAtlasSystemTypeV2_UnionUnion
		{
			Type = IUnlockAtlasSystemTypeV2_Union.IUnlockPlotPhotoAtlasV2,
			Value = _iunlockplotphotoatlasv2
		};
	}

	public IUnlockNounAtlasV2T AsIUnlockNounAtlasV2()
	{
		return As<IUnlockNounAtlasV2T>();
	}

	public static IUnlockAtlasSystemTypeV2_UnionUnion FromIUnlockNounAtlasV2(IUnlockNounAtlasV2T _iunlocknounatlasv2)
	{
		return new IUnlockAtlasSystemTypeV2_UnionUnion
		{
			Type = IUnlockAtlasSystemTypeV2_Union.IUnlockNounAtlasV2,
			Value = _iunlocknounatlasv2
		};
	}

	public IUnlockPanoramaAtlasV2T AsIUnlockPanoramaAtlasV2()
	{
		return As<IUnlockPanoramaAtlasV2T>();
	}

	public static IUnlockAtlasSystemTypeV2_UnionUnion FromIUnlockPanoramaAtlasV2(IUnlockPanoramaAtlasV2T _iunlockpanoramaatlasv2)
	{
		return new IUnlockAtlasSystemTypeV2_UnionUnion
		{
			Type = IUnlockAtlasSystemTypeV2_Union.IUnlockPanoramaAtlasV2,
			Value = _iunlockpanoramaatlasv2
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUnlockAtlasSystemTypeV2_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUnlockAtlasSystemTypeV2_Union.IUnlockAtlasSystemTypeV2 => IUnlockAtlasSystemTypeV2.Pack(builder, _o.AsIUnlockAtlasSystemTypeV2()).Value, 
			IUnlockAtlasSystemTypeV2_Union.IUnlockGeographicalAtlasV2 => IUnlockGeographicalAtlasV2.Pack(builder, _o.AsIUnlockGeographicalAtlasV2()).Value, 
			IUnlockAtlasSystemTypeV2_Union.IUnlockPlotPhotoAtlasV2 => IUnlockPlotPhotoAtlasV2.Pack(builder, _o.AsIUnlockPlotPhotoAtlasV2()).Value, 
			IUnlockAtlasSystemTypeV2_Union.IUnlockNounAtlasV2 => IUnlockNounAtlasV2.Pack(builder, _o.AsIUnlockNounAtlasV2()).Value, 
			IUnlockAtlasSystemTypeV2_Union.IUnlockPanoramaAtlasV2 => IUnlockPanoramaAtlasV2.Pack(builder, _o.AsIUnlockPanoramaAtlasV2()).Value, 
			_ => 0, 
		};
	}
}
