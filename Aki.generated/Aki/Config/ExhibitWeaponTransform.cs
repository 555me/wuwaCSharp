using Google.FlatBuffers;

namespace Aki.Config;

public struct ExhibitWeaponTransform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public Vector? Location
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? Rotation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Size
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int RotateTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public Vector? ScabbardOffset
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool ShowScabbard
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public Vector? AxisRotate
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? ScabbardRotationOffset
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ExhibitWeaponTransform GetRootAsExhibitWeaponTransform(ByteBuffer _bb)
	{
		return GetRootAsExhibitWeaponTransform(_bb, default);
	}

	public static ExhibitWeaponTransform GetRootAsExhibitWeaponTransform(ByteBuffer _bb, ExhibitWeaponTransform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExhibitWeaponTransform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
