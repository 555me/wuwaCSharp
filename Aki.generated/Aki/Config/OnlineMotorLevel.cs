using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct OnlineMotorLevel : IFlatbufferObject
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

	public int PreLevel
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

	public int OpenDay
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

	public int LevelTaskIdsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LevelTitleSprite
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

	public string LevelRomanSprite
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

	public string LevelTitleTexture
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

	public string LevelTitleTextureSelect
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

	public string Name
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

	public string LevelTexture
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

	public int Difficulty
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CenterOffsetLength
	{
		get
		{
			int num = __p.__offset(30);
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
			int num = __p.__offset(32);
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
			int num = __p.__offset(34);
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
			int num = __p.__offset(36);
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
			int num = __p.__offset(38);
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
			int num = __p.__offset(40);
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
			int num = __p.__offset(42);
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

	public static OnlineMotorLevel GetRootAsOnlineMotorLevel(ByteBuffer _bb)
	{
		return GetRootAsOnlineMotorLevel(_bb, default);
	}

	public static OnlineMotorLevel GetRootAsOnlineMotorLevel(ByteBuffer _bb, OnlineMotorLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public OnlineMotorLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelTaskIds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelTaskIdsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetLevelTaskIdsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelTitleSpriteBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetLevelTitleSpriteArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelRomanSpriteBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetLevelRomanSpriteArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelTitleTextureBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetLevelTitleTextureArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelTitleTextureSelectBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetLevelTitleTextureSelectArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelTextureBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetLevelTextureArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public float CenterOffset(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCenterOffsetBytes()
	{
		return __p.__vector_as_span<float>(30, 4);
	}

	public float[] GetCenterOffsetArray()
	{
		return __p.__vector_as_array<float>(30) ?? Array.Empty<float>();
	}

	public float UiOffset(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetUiOffsetBytes()
	{
		return __p.__vector_as_span<float>(32, 4);
	}

	public float[] GetUiOffsetArray()
	{
		return __p.__vector_as_array<float>(32) ?? Array.Empty<float>();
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

	public int[] LevelTaskIds()
	{
		return GetLevelTaskIdsArray();
	}

	public IEnumerable<int> LevelTaskIdsIter()
	{
		int length = LevelTaskIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelTaskIds(i);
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
