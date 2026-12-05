using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ExhibitPhantom : IFlatbufferObject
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

	public int BodyType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ZoomLength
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

	public int LocationLength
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

	public int RotatorLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool Lock
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ExhibitPhantom GetRootAsExhibitPhantom(ByteBuffer _bb)
	{
		return GetRootAsExhibitPhantom(_bb, default);
	}

	public static ExhibitPhantom GetRootAsExhibitPhantom(ByteBuffer _bb, ExhibitPhantom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ExhibitPhantom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float Zoom(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetZoomBytes()
	{
		return __p.__vector_as_span<float>(8, 4);
	}

	public float[] GetZoomArray()
	{
		return __p.__vector_as_array<float>(8) ?? Array.Empty<float>();
	}

	public float Location(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetLocationBytes()
	{
		return __p.__vector_as_span<float>(10, 4);
	}

	public float[] GetLocationArray()
	{
		return __p.__vector_as_array<float>(10) ?? Array.Empty<float>();
	}

	public float Rotator(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetRotatorBytes()
	{
		return __p.__vector_as_span<float>(12, 4);
	}

	public float[] GetRotatorArray()
	{
		return __p.__vector_as_array<float>(12) ?? Array.Empty<float>();
	}

	public float[] Location()
	{
		return GetLocationArray();
	}

	public IEnumerable<float> LocationIter()
	{
		int length = LocationLength;
		for (int i = 0; i < length; i++)
		{
			yield return Location(i);
		}
	}

	public float[] Rotator()
	{
		return GetRotatorArray();
	}

	public IEnumerable<float> RotatorIter()
	{
		int length = RotatorLength;
		for (int i = 0; i < length; i++)
		{
			yield return Rotator(i);
		}
	}

	public float[] Zoom()
	{
		return GetZoomArray();
	}

	public IEnumerable<float> ZoomIter()
	{
		int length = ZoomLength;
		for (int i = 0; i < length; i++)
		{
			yield return Zoom(i);
		}
	}
}
