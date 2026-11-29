using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct NpcSystemBackground : IFlatbufferObject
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

	public string ViewName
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

	public string Title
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

	public string TitleTexturePath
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

	public string TitleBgTexturePath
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

	public string TitleSymbolColor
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

	public string CaptionTitle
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

	public string CaptionTitleSpritePath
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

	public int CostItemListLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsHelpButtonVisible
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int HelpGroupId
	{
		get
		{
			int num = __p.__offset(24);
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

	public static NpcSystemBackground GetRootAsNpcSystemBackground(ByteBuffer _bb)
	{
		return GetRootAsNpcSystemBackground(_bb, default);
	}

	public static NpcSystemBackground GetRootAsNpcSystemBackground(ByteBuffer _bb, NpcSystemBackground obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public NpcSystemBackground __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetViewNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetViewNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTitleTexturePathArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBgTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTitleBgTexturePathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleSymbolColorBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetTitleSymbolColorArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCaptionTitleBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetCaptionTitleArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCaptionTitleSpritePathBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetCaptionTitleSpritePathArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int CostItemList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCostItemListBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetCostItemListArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int[] CostItemList()
	{
		return GetCostItemListArray();
	}

	public IEnumerable<int> CostItemListIter()
	{
		int length = CostItemListLength;
		for (int i = 0; i < length; i++)
		{
			yield return CostItemList(i);
		}
	}
}
