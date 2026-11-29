using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrackMarkUiPrefabConfig : IFlatbufferObject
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

	public string Desc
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

	public string PrefabPath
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

	public int UiOffsetLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TrackMarkUiPrefabConfig GetRootAsTrackMarkUiPrefabConfig(ByteBuffer _bb)
	{
		return GetRootAsTrackMarkUiPrefabConfig(_bb, default);
	}

	public static TrackMarkUiPrefabConfig GetRootAsTrackMarkUiPrefabConfig(ByteBuffer _bb, TrackMarkUiPrefabConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrackMarkUiPrefabConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPrefabPathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public float UiOffset(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetUiOffsetBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetUiOffsetArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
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
