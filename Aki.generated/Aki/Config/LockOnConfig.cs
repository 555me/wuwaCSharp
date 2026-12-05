using Google.FlatBuffers;

namespace Aki.Config;

public struct LockOnConfig : IFlatbufferObject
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

	public int Distance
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

	public int UpDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 300;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DownDistance
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 800;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SectorRadius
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

	public int SectorAngle
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float ToleranceAngle
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 22.5f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static LockOnConfig GetRootAsLockOnConfig(ByteBuffer _bb)
	{
		return GetRootAsLockOnConfig(_bb, default);
	}

	public static LockOnConfig GetRootAsLockOnConfig(ByteBuffer _bb, LockOnConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public LockOnConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
