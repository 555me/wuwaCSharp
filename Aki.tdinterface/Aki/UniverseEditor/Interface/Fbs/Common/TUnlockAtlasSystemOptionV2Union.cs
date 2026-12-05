using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class TUnlockAtlasSystemOptionV2Union
{
	public TUnlockAtlasSystemOptionV2 Type { get; set; }

	public object Value { get; set; }

	public TUnlockAtlasSystemOptionV2Union()
	{
		Type = TUnlockAtlasSystemOptionV2.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUnlockGeographicalAtlasV2T AsIUnlockGeographicalAtlasV2()
	{
		return As<IUnlockGeographicalAtlasV2T>();
	}

	public static TUnlockAtlasSystemOptionV2Union FromIUnlockGeographicalAtlasV2(IUnlockGeographicalAtlasV2T _iunlockgeographicalatlasv2)
	{
		return new TUnlockAtlasSystemOptionV2Union
		{
			Type = TUnlockAtlasSystemOptionV2.IUnlockGeographicalAtlasV2,
			Value = _iunlockgeographicalatlasv2
		};
	}

	public IUnlockNounAtlasV2T AsIUnlockNounAtlasV2()
	{
		return As<IUnlockNounAtlasV2T>();
	}

	public static TUnlockAtlasSystemOptionV2Union FromIUnlockNounAtlasV2(IUnlockNounAtlasV2T _iunlocknounatlasv2)
	{
		return new TUnlockAtlasSystemOptionV2Union
		{
			Type = TUnlockAtlasSystemOptionV2.IUnlockNounAtlasV2,
			Value = _iunlocknounatlasv2
		};
	}

	public IUnlockPanoramaAtlasV2T AsIUnlockPanoramaAtlasV2()
	{
		return As<IUnlockPanoramaAtlasV2T>();
	}

	public static TUnlockAtlasSystemOptionV2Union FromIUnlockPanoramaAtlasV2(IUnlockPanoramaAtlasV2T _iunlockpanoramaatlasv2)
	{
		return new TUnlockAtlasSystemOptionV2Union
		{
			Type = TUnlockAtlasSystemOptionV2.IUnlockPanoramaAtlasV2,
			Value = _iunlockpanoramaatlasv2
		};
	}

	public IUnlockPlotPhotoAtlasV2T AsIUnlockPlotPhotoAtlasV2()
	{
		return As<IUnlockPlotPhotoAtlasV2T>();
	}

	public static TUnlockAtlasSystemOptionV2Union FromIUnlockPlotPhotoAtlasV2(IUnlockPlotPhotoAtlasV2T _iunlockplotphotoatlasv2)
	{
		return new TUnlockAtlasSystemOptionV2Union
		{
			Type = TUnlockAtlasSystemOptionV2.IUnlockPlotPhotoAtlasV2,
			Value = _iunlockplotphotoatlasv2
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUnlockAtlasSystemOptionV2Union _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUnlockAtlasSystemOptionV2.IUnlockGeographicalAtlasV2 => IUnlockGeographicalAtlasV2.Pack(builder, _o.AsIUnlockGeographicalAtlasV2()).Value, 
			TUnlockAtlasSystemOptionV2.IUnlockNounAtlasV2 => IUnlockNounAtlasV2.Pack(builder, _o.AsIUnlockNounAtlasV2()).Value, 
			TUnlockAtlasSystemOptionV2.IUnlockPanoramaAtlasV2 => IUnlockPanoramaAtlasV2.Pack(builder, _o.AsIUnlockPanoramaAtlasV2()).Value, 
			TUnlockAtlasSystemOptionV2.IUnlockPlotPhotoAtlasV2 => IUnlockPlotPhotoAtlasV2.Pack(builder, _o.AsIUnlockPlotPhotoAtlasV2()).Value, 
			_ => 0, 
		};
	}
}
