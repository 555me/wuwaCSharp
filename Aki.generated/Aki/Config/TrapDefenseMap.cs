using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrapDefenseMap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MapId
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

	public int CenterOffsetLength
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

	public int UiOffsetLength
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

	public int BigMapUiOffsetLength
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

	public float MiniMapScale
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MapScale
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string MiniMapResourcePath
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

	public string MiniMapLightResourcePath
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

	public string MapResourcePath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TrapDefenseMap GetRootAsTrapDefenseMap(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseMap(_bb, default);
	}

	public static TrapDefenseMap GetRootAsTrapDefenseMap(ByteBuffer _bb, TrapDefenseMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float CenterOffset(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCenterOffsetBytes()
	{
		return __p.__vector_as_span<float>(6, 4);
	}

	public float[] GetCenterOffsetArray()
	{
		return __p.__vector_as_array<float>(6) ?? Array.Empty<float>();
	}

	public float UiOffset(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetUiOffsetBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetUiOffsetArray()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public float BigMapUiOffset(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetBigMapUiOffsetBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetBigMapUiOffsetArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public Span<byte> GetMiniMapResourcePathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMiniMapResourcePathArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMiniMapLightResourcePathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetMiniMapLightResourcePathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMapResourcePathBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetMapResourcePathArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public float[] BigMapUiOffset()
	{
		return GetBigMapUiOffsetArray();
	}

	public IEnumerable<float> BigMapUiOffsetIter()
	{
		int length = BigMapUiOffsetLength;
		for (int i = 0; i < length; i++)
		{
			yield return BigMapUiOffset(i);
		}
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
