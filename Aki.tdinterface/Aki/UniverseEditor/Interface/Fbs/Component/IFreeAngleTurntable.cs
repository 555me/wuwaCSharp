using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFreeAngleTurntable : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EControllerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EControllerType.FreeAngle;
			}
			return (EControllerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RotationSpeed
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

	public int ItemConfigLength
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

	public int IntervalAngle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static IFreeAngleTurntable GetRootAsIFreeAngleTurntable(ByteBuffer _bb)
	{
		return GetRootAsIFreeAngleTurntable(_bb, default);
	}

	public static IFreeAngleTurntable GetRootAsIFreeAngleTurntable(ByteBuffer _bb, IFreeAngleTurntable obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFreeAngleTurntable __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFreeAngleItem? ItemConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IFreeAngleItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
