using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPerformanceOptimizationComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PerformanceOptimizationListTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PerformanceOptimizationListLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPerformanceOptimizationComponent GetRootAsIPerformanceOptimizationComponent(ByteBuffer _bb)
	{
		return GetRootAsIPerformanceOptimizationComponent(_bb, default);
	}

	public static IPerformanceOptimizationComponent GetRootAsIPerformanceOptimizationComponent(ByteBuffer _bb, IPerformanceOptimizationComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformanceOptimizationComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TPerformanceOptimizationType PerformanceOptimizationListType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TPerformanceOptimizationType.NONE;
		}
		return (TPerformanceOptimizationType)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? PerformanceOptimizationList<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
