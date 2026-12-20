using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILinearOverRangeCameraShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECameraShakeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECameraShakeType.Constant;
			}
			return (ECameraShakeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CenterEntityId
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

	public int MinRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxRange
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

	public static ILinearOverRangeCameraShake GetRootAsILinearOverRangeCameraShake(ByteBuffer _bb)
	{
		return GetRootAsILinearOverRangeCameraShake(_bb, default);
	}

	public static ILinearOverRangeCameraShake GetRootAsILinearOverRangeCameraShake(ByteBuffer _bb, ILinearOverRangeCameraShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILinearOverRangeCameraShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
