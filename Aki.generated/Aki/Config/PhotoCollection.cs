using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhotoCollection : IFlatbufferObject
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

	public int WhiteListLength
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

	public int BlackListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhotoCollection GetRootAsPhotoCollection(ByteBuffer _bb)
	{
		return GetRootAsPhotoCollection(_bb, default);
	}

	public static PhotoCollection GetRootAsPhotoCollection(ByteBuffer _bb, PhotoCollection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhotoCollection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int WhiteList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWhiteListBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetWhiteListArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public int BlackList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBlackListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetBlackListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public int[] BlackList()
	{
		return GetBlackListArray();
	}

	public IEnumerable<int> BlackListIter()
	{
		int length = BlackListLength;
		for (int i = 0; i < length; i++)
		{
			yield return BlackList(i);
		}
	}

	public int[] WhiteList()
	{
		return GetWhiteListArray();
	}

	public IEnumerable<int> WhiteListIter()
	{
		int length = WhiteListLength;
		for (int i = 0; i < length; i++)
		{
			yield return WhiteList(i);
		}
	}
}
