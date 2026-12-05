using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct FoleySynthBoneConfig : IFlatbufferObject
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

	public string Name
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

	public string BoneName
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model1Ceil
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Model1CeilEventPath
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model1Floor
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Model1FloorEventPath
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model1CeilInterpolation
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Model1FloorInterpolation
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Model1RtpcPath
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model2Ceil
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Model2CeilEventPath
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model2Floor
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Model2FloorPath
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model2FloorPrecent
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Model2RptcVelocityMax
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Model2RptcAccelerationMax
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Model2RptcVelocityDuring
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float Model2CeilInterpolation
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Model2FloorInterpolation
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static FoleySynthBoneConfig GetRootAsFoleySynthBoneConfig(ByteBuffer _bb)
	{
		return GetRootAsFoleySynthBoneConfig(_bb, default);
	}

	public static FoleySynthBoneConfig GetRootAsFoleySynthBoneConfig(ByteBuffer _bb, FoleySynthBoneConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public FoleySynthBoneConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBoneNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetBoneNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel1CeilEventPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetModel1CeilEventPathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel1FloorEventPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetModel1FloorEventPathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel1RtpcPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetModel1RtpcPathArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel2CeilEventPathBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetModel2CeilEventPathArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel2FloorPathBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetModel2FloorPathArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel2RptcVelocityMaxBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetModel2RptcVelocityMaxArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel2RptcAccelerationMaxBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetModel2RptcAccelerationMaxArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetModel2RptcVelocityDuringBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetModel2RptcVelocityDuringArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}
}
