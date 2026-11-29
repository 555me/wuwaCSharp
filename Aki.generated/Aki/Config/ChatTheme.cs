using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct ChatTheme : IFlatbufferObject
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

	public int QualityId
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

	public string ChatThemePathSmall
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

	public string Name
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

	public string Desc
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

	public string GetWay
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

	public int SortId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string TogChatItemANml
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

	public string TogChatItemAHold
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

	public string TogChatItemAPress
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

	public string TogChatItemASel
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

	public int TogChatItemATextcolLength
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

	public string TogChatItemBNml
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

	public string TogChatItemBHold
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TogChatItemBPress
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

	public string TogChatItemBSel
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

	public int TogChatItemBTextcolLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string TxtTitle1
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

	public string TxtTitle2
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

	public string TxtDescri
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

	public string TxtGroup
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

	public string TxtFilter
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

	public string BgTitle1
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabTitle1
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgTitle2
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabTitle2
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgTitleSmall1
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabTitleSmall1
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgTitleSmall2
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabTitleSmall2
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgFilterNml
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgFilterHold
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgFilterPress
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgLeftChat
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabLeftChat
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgBlankChat
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabBlankChat
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgSelected
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgGroupChat
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgName
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgDescri
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgRightBig
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgRightBigPrefab
	{
		get
		{
			int num = __p.__offset(90);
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
			int num = __p.__offset(92);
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
			int num = __p.__offset(94);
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
			int num = __p.__offset(96);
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
			int num = __p.__offset(98);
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
			int num = __p.__offset(100);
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
			int num = __p.__offset(102);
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

	public static ChatTheme GetRootAsChatTheme(ByteBuffer _bb)
	{
		return GetRootAsChatTheme(_bb, default);
	}

	public static ChatTheme GetRootAsChatTheme(ByteBuffer _bb, ChatTheme obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ChatTheme __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetChatThemePathSmallBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetChatThemePathSmallArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGetWayBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetGetWayArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Span<byte> GetTogChatItemANmlBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetTogChatItemANmlArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTogChatItemAHoldBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTogChatItemAHoldArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTogChatItemAPressBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTogChatItemAPressArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTogChatItemASelBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTogChatItemASelArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string TogChatItemATextcol(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTogChatItemBNmlBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetTogChatItemBNmlArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTogChatItemBHoldBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetTogChatItemBHoldArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTogChatItemBPressBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetTogChatItemBPressArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTogChatItemBSelBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetTogChatItemBSelArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public string TogChatItemBTextcol(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetTxtTitle1Bytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetTxtTitle1Array()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTxtTitle2Bytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetTxtTitle2Array()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTxtDescriBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetTxtDescriArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTxtGroupBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetTxtGroupArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTxtFilterBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetTxtFilterArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgTitle1Bytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetBgTitle1Array()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabTitle1Bytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetPrefabTitle1Array()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgTitle2Bytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetBgTitle2Array()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabTitle2Bytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetPrefabTitle2Array()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgTitleSmall1Bytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetBgTitleSmall1Array()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabTitleSmall1Bytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetPrefabTitleSmall1Array()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgTitleSmall2Bytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetBgTitleSmall2Array()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabTitleSmall2Bytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetPrefabTitleSmall2Array()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgFilterNmlBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetBgFilterNmlArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgFilterHoldBytes()
	{
		return __p.__vector_as_span<byte>(68, 1);
	}

	public byte[] GetBgFilterHoldArray()
	{
		return __p.__vector_as_array<byte>(68) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgFilterPressBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetBgFilterPressArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgLeftChatBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetBgLeftChatArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabLeftChatBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetPrefabLeftChatArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgBlankChatBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetBgBlankChatArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPrefabBlankChatBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetPrefabBlankChatArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgSelectedBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetBgSelectedArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgGroupChatBytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetBgGroupChatArray()
	{
		return __p.__vector_as_array<byte>(82) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgNameBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetBgNameArray()
	{
		return __p.__vector_as_array<byte>(84) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetBgDescriArray()
	{
		return __p.__vector_as_array<byte>(86) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgRightBigBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetBgRightBigArray()
	{
		return __p.__vector_as_array<byte>(88) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgRightBigPrefabBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetBgRightBigPrefabArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(96) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(98) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(102) ?? Array.Empty<byte>();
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

	public string[] TogChatItemATextcol()
	{
		return TogChatItemATextcolIter().ToArray();
	}

	public IEnumerable<string> TogChatItemATextcolIter()
	{
		int length = TogChatItemATextcolLength;
		for (int i = 0; i < length; i++)
		{
			string text = TogChatItemATextcol(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] TogChatItemBTextcol()
	{
		return TogChatItemBTextcolIter().ToArray();
	}

	public IEnumerable<string> TogChatItemBTextcolIter()
	{
		int length = TogChatItemBTextcolLength;
		for (int i = 0; i < length; i++)
		{
			string text = TogChatItemBTextcol(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
