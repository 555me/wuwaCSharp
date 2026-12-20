using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEffectSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineType.Common;
			}
			return (ESplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Effect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TEffectSplineCreateOption CreateOptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TEffectSplineCreateOption.NONE;
			}
			return (TEffectSplineCreateOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IEffectSpline GetRootAsIEffectSpline(ByteBuffer _bb)
	{
		return GetRootAsIEffectSpline(_bb, default);
	}

	public static IEffectSpline GetRootAsIEffectSpline(ByteBuffer _bb, IEffectSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CreateOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEffectSplineEquidistantPointMode CreateOptionAsIEffectSplineEquidistantPointMode()
	{
		return this.CreateOption<IEffectSplineEquidistantPointMode>().Value;
	}

	public IEffectSplineWholeLineMode CreateOptionAsIEffectSplineWholeLineMode()
	{
		return this.CreateOption<IEffectSplineWholeLineMode>().Value;
	}

	public ICommonSplinePoint? Points(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(ICommonSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
