using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GmTypeInfo : IFlatbufferObject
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

	public int KeyWordsLength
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

	public int GmOrderConfigListLength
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

	public static GmTypeInfo GetRootAsGmTypeInfo(ByteBuffer _bb)
	{
		return GetRootAsGmTypeInfo(_bb, default);
	}

	public static GmTypeInfo GetRootAsGmTypeInfo(ByteBuffer _bb, GmTypeInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GmTypeInfo __assign(int _i, ByteBuffer _bb)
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

	public string KeyWords(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int GmOrderConfigList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetGmOrderConfigListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetGmOrderConfigListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int[] GmOrderConfigList()
	{
		return GetGmOrderConfigListArray();
	}

	public IEnumerable<int> GmOrderConfigListIter()
	{
		int length = GmOrderConfigListLength;
		for (int i = 0; i < length; i++)
		{
			yield return GmOrderConfigList(i);
		}
	}

	public string[] KeyWords()
	{
		return KeyWordsIter().ToArray();
	}

	public IEnumerable<string> KeyWordsIter()
	{
		int length = KeyWordsLength;
		for (int i = 0; i < length; i++)
		{
			string text = KeyWords(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
