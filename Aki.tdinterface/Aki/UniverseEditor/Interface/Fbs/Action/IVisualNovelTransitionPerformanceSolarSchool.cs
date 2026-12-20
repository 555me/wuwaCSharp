using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelTransitionPerformanceSolarSchool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelSubType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return (EVisualNovelSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVisualNovelTransitionConfig TransitionConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVisualNovelTransitionConfig.NONE;
			}
			return (TVisualNovelTransitionConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVisualNovelTransitionPerformanceSolarSchool GetRootAsIVisualNovelTransitionPerformanceSolarSchool(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelTransitionPerformanceSolarSchool(_bb, default);
	}

	public static IVisualNovelTransitionPerformanceSolarSchool GetRootAsIVisualNovelTransitionPerformanceSolarSchool(ByteBuffer _bb, IVisualNovelTransitionPerformanceSolarSchool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelTransitionPerformanceSolarSchool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransitionConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelTransitionLocation TransitionConfigAsIVisualNovelTransitionLocation()
	{
		return this.TransitionConfig<IVisualNovelTransitionLocation>().Value;
	}

	public IVisualNovelTransitionTime TransitionConfigAsIVisualNovelTransitionTime()
	{
		return this.TransitionConfig<IVisualNovelTransitionTime>().Value;
	}
}
