using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckAtlasUnlocked : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUnlockAtlasSystemOptionV2 AtlasType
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

	public bool Unlocked
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static ICheckAtlasUnlocked GetRootAsICheckAtlasUnlocked(ByteBuffer _bb)
	{
		return GetRootAsICheckAtlasUnlocked(_bb, default);
	}

	public static ICheckAtlasUnlocked GetRootAsICheckAtlasUnlocked(ByteBuffer _bb, ICheckAtlasUnlocked obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckAtlasUnlocked __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Atlas<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUnlockGeographicalAtlasV2 AtlasAsIUnlockGeographicalAtlasV2()
	{
		return this.Atlas<IUnlockGeographicalAtlasV2>().Value;
	}

	public IUnlockNounAtlasV2 AtlasAsIUnlockNounAtlasV2()
	{
		return this.Atlas<IUnlockNounAtlasV2>().Value;
	}

	public IUnlockPanoramaAtlasV2 AtlasAsIUnlockPanoramaAtlasV2()
	{
		return this.Atlas<IUnlockPanoramaAtlasV2>().Value;
	}

	public IUnlockPlotPhotoAtlasV2 AtlasAsIUnlockPlotPhotoAtlasV2()
	{
		return this.Atlas<IUnlockPlotPhotoAtlasV2>().Value;
	}
}
