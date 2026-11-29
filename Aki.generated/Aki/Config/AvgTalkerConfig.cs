using System;
using Google.FlatBuffers;

namespace Aki.Config;

public struct AvgTalkerConfig : IFlatbufferObject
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

	public bool IsGroup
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

	public string Interjections
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineAtlas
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

	public string SpineSkeletonData
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SolarSchoolSpineAtlas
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

	public string SolarSchoolSpineSkeletonData
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SolarSchoolDefaultExpressionId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string SolarSchoolPortraitTexture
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

	public string SolarSchoolPortraitTransform
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SolarSchoolHeadIconTransform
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static AvgTalkerConfig GetRootAsAvgTalkerConfig(ByteBuffer _bb)
	{
		return GetRootAsAvgTalkerConfig(_bb, default);
	}

	public static AvgTalkerConfig GetRootAsAvgTalkerConfig(ByteBuffer _bb, AvgTalkerConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public AvgTalkerConfig __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetInterjectionsBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetInterjectionsArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSolarSchoolSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSolarSchoolSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSolarSchoolSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSolarSchoolSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSolarSchoolPortraitTextureBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetSolarSchoolPortraitTextureArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSolarSchoolPortraitTransformBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetSolarSchoolPortraitTransformArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSolarSchoolHeadIconTransformBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetSolarSchoolHeadIconTransformArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}
}
