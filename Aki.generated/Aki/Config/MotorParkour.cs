using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorParkour : IFlatbufferObject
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

	public int ActivityId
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

	public int InstId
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

	public int RewardIdsLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LevelName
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

	public string RouteName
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

	public string SmallBgTexture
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

	public string SelectedSmallBgTexture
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

	public string RaceTrackTexture
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RomanNum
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

	public string MapTexture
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

	public int CenterOffsetLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UiOffsetLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float MapScale
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int SplineId
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SplineStartIndex
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SplineEndIndex
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RouteTextureRotation
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MotorParkour GetRootAsMotorParkour(ByteBuffer _bb)
	{
		return GetRootAsMotorParkour(_bb, default);
	}

	public static MotorParkour GetRootAsMotorParkour(ByteBuffer _bb, MotorParkour obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorParkour __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetRewardIdsArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetLevelNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRouteNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRouteNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallBgTextureBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetSmallBgTextureArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSelectedSmallBgTextureBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetSelectedSmallBgTextureArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRaceTrackTextureBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetRaceTrackTextureArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRomanNumBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetRomanNumArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMapTextureBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetMapTextureArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public float CenterOffset(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCenterOffsetBytes()
	{
		return __p.__vector_as_span<float>(26, 4);
	}

	public float[] GetCenterOffsetArray()
	{
		return __p.__vector_as_array<float>(26) ?? Array.Empty<float>();
	}

	public float UiOffset(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetUiOffsetBytes()
	{
		return __p.__vector_as_span<float>(28, 4);
	}

	public float[] GetUiOffsetArray()
	{
		return __p.__vector_as_array<float>(28) ?? Array.Empty<float>();
	}

	public float[] CenterOffset()
	{
		return GetCenterOffsetArray();
	}

	public IEnumerable<float> CenterOffsetIter()
	{
		int length = CenterOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return CenterOffset(i);
		}
	}

	public int[] RewardIds()
	{
		return GetRewardIdsArray();
	}

	public IEnumerable<int> RewardIdsIter()
	{
		int length = RewardIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardIds(i);
		}
	}

	public float[] UiOffset()
	{
		return GetUiOffsetArray();
	}

	public IEnumerable<float> UiOffsetIter()
	{
		int length = UiOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return UiOffset(i);
		}
	}
}
