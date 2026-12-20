using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRangeAdsorptionFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundation.CategoryMatching;
			}
			return (EItemFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICategoryMatchingCondition? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAdsorptionMatchingAnimation? Animation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAdsorptionMatchingAnimation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingAnimation? CategoryAnimation
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingAnimation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICategoryMatchingSucceed? Callback
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ICategoryMatchingSucceed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IRangeAdsorptionFoundation GetRootAsIRangeAdsorptionFoundation(ByteBuffer _bb)
	{
		return GetRootAsIRangeAdsorptionFoundation(_bb, default);
	}

	public static IRangeAdsorptionFoundation GetRootAsIRangeAdsorptionFoundation(ByteBuffer _bb, IRangeAdsorptionFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeAdsorptionFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
