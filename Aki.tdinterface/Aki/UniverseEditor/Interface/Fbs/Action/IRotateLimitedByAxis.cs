using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRotateLimitedByAxis : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERotateSceneItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERotateSceneItemType.RotateLimitedByAxis;
			}
			return (ERotateSceneItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AxesLength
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

	public bool StopOnCollision
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IRotateLimitedByAxis GetRootAsIRotateLimitedByAxis(ByteBuffer _bb)
	{
		return GetRootAsIRotateLimitedByAxis(_bb, default);
	}

	public static IRotateLimitedByAxis GetRootAsIRotateLimitedByAxis(ByteBuffer _bb, IRotateLimitedByAxis obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRotateLimitedByAxis __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILimitedRotateAxisConfig? Axes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILimitedRotateAxisConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
