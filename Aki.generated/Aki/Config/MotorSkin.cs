using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MotorSkin : IFlatbufferObject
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

	public bool DefaultFlag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SortIndex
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

	public bool Editable
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BindStickerLength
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

	public int BindFrame
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BindDecorationsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ModelId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string StandAnim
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

	public int QualityId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 5;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public string TypeDescription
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

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgDescription
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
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

	public string SkinIcon
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MainIcon
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconBig
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconMiddle
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Mesh
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ObtainedShowDescription
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(50);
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

	public static MotorSkin GetRootAsMotorSkin(ByteBuffer _bb)
	{
		return GetRootAsMotorSkin(_bb, default);
	}

	public static MotorSkin GetRootAsMotorSkin(ByteBuffer _bb, MotorSkin obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MotorSkin __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BindSticker(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBindStickerBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBindStickerArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int BindDecorations(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBindDecorationsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetBindDecorationsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetStandAnimBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetStandAnimArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetSkinIconBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetSkinIconArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMainIconBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetMainIconArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBigBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetIconBigArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMeshBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetMeshArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public int[] BindDecorations()
	{
		return GetBindDecorationsArray();
	}

	public IEnumerable<int> BindDecorationsIter()
	{
		int length = BindDecorationsLength;
		for (int i = 0; i < length; i++)
		{
			yield return BindDecorations(i);
		}
	}

	public int[] BindSticker()
	{
		return GetBindStickerArray();
	}

	public IEnumerable<int> BindStickerIter()
	{
		int length = BindStickerLength;
		for (int i = 0; i < length; i++)
		{
			yield return BindSticker(i);
		}
	}

	public int[] ItemAccess()
	{
		return GetItemAccessArray();
	}

	public IEnumerable<int> ItemAccessIter()
	{
		int length = ItemAccessLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemAccess(i);
		}
	}
}
