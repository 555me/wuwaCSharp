using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEffectSplineEquidistantPointMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectSplineCreateMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectSplineCreateMode.WholeLine;
			}
			return (EEffectSplineCreateMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Space
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IEffectSplineEquidistantPointMode GetRootAsIEffectSplineEquidistantPointMode(ByteBuffer _bb)
	{
		return GetRootAsIEffectSplineEquidistantPointMode(_bb, default);
	}

	public static IEffectSplineEquidistantPointMode GetRootAsIEffectSplineEquidistantPointMode(ByteBuffer _bb, IEffectSplineEquidistantPointMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectSplineEquidistantPointMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
