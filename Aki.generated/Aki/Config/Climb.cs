using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Climb : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ClimbDetectPointsLength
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

	public float DetectRadius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 20f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ClimbRadius
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 40f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public Vector? ClimbFromTop
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? ClimbVault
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

	public Vector? ClimbOnTop
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? VaultRange
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? UpArriveRange
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? ClimbSprintVault
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? SprintVaultRange
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float ForwardBlockHeight
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 50f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ForwardBlockRadius
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 30f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? ForwardBlockDistance
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float SprintVaultLongNeedDistance
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 48f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float SprintVaultLongHeight
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 75f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public FloatRange? SprintVaultLongRange
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public Vector? BlockUpOffset
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float BlockUpDetectRadius
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 20f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BlockUpDetectDistance
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 250f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BlockUpBackDistance
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 100f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BlockUpBackMinDist
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 50f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public Vector? BlockUpFinalMove
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public FloatRange? BlockUpVerticalRange
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return default(FloatRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Climb GetRootAsClimb(ByteBuffer _bb)
	{
		return GetRootAsClimb(_bb, default);
	}

	public static Climb GetRootAsClimb(ByteBuffer _bb, Climb obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Climb __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(4) ?? Array.Empty<byte>();
	}

	public Vector? ClimbDetectPoints(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(Vector).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Vector[] ClimbDetectPoints()
	{
		return ClimbDetectPointsIter().ToArray();
	}

	public IEnumerable<Vector> ClimbDetectPointsIter()
	{
		int length = ClimbDetectPointsLength;
		for (int i = 0; i < length; i++)
		{
			Vector? vector = ClimbDetectPoints(i);
			if (vector.HasValue)
			{
				yield return vector.Value;
			}
		}
	}
}
