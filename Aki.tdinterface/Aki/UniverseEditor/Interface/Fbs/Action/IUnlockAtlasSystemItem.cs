using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockAtlasSystemItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockSystemItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockSystemItemType.CookSystem;
			}
			return (EUnlockSystemItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUnlockAtlasSystemOptionV2 UnlockOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TUnlockAtlasSystemOptionV2.NONE;
			}
			return (TUnlockAtlasSystemOptionV2)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IUnlockAtlasSystemItem GetRootAsIUnlockAtlasSystemItem(ByteBuffer _bb)
	{
		return GetRootAsIUnlockAtlasSystemItem(_bb, default);
	}

	public static IUnlockAtlasSystemItem GetRootAsIUnlockAtlasSystemItem(ByteBuffer _bb, IUnlockAtlasSystemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockAtlasSystemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? UnlockOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUnlockGeographicalAtlasV2 UnlockOptionAsIUnlockGeographicalAtlasV2()
	{
		return this.UnlockOption<IUnlockGeographicalAtlasV2>().Value;
	}

	public IUnlockNounAtlasV2 UnlockOptionAsIUnlockNounAtlasV2()
	{
		return this.UnlockOption<IUnlockNounAtlasV2>().Value;
	}

	public IUnlockPanoramaAtlasV2 UnlockOptionAsIUnlockPanoramaAtlasV2()
	{
		return this.UnlockOption<IUnlockPanoramaAtlasV2>().Value;
	}

	public IUnlockPlotPhotoAtlasV2 UnlockOptionAsIUnlockPlotPhotoAtlasV2()
	{
		return this.UnlockOption<IUnlockPlotPhotoAtlasV2>().Value;
	}
}
