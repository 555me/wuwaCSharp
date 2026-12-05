using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SpringChat : IFlatbufferObject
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

	public int ContentListLength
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

	public int PosListLength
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

	public int AnimNameListLength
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

	public string LeftSpineAtlas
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

	public string LeftSpineSkeletonData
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

	public string RightSpineAtlas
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

	public string RightSpineSkeletonData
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SpringChat GetRootAsSpringChat(ByteBuffer _bb)
	{
		return GetRootAsSpringChat(_bb, default);
	}

	public static SpringChat GetRootAsSpringChat(ByteBuffer _bb, SpringChat obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SpringChat __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string ContentList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int PosList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPosListBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetPosListArray()
	{
		return __p.__vector_as_array<int>(8) ?? Array.Empty<int>();
	}

	public string AnimNameList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetLeftSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetLeftSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLeftSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetLeftSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRightSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetRightSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRightSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetRightSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public string[] AnimNameList()
	{
		return AnimNameListIter().ToArray();
	}

	public IEnumerable<string> AnimNameListIter()
	{
		int length = AnimNameListLength;
		for (int i = 0; i < length; i++)
		{
			string text = AnimNameList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] ContentList()
	{
		return ContentListIter().ToArray();
	}

	public IEnumerable<string> ContentListIter()
	{
		int length = ContentListLength;
		for (int i = 0; i < length; i++)
		{
			string text = ContentList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] PosList()
	{
		return GetPosListArray();
	}

	public IEnumerable<int> PosListIter()
	{
		int length = PosListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PosList(i);
		}
	}
}
