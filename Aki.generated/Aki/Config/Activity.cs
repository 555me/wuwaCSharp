using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct Activity : IFlatbufferObject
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

	public int Type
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

	public int OpenType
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

	public int Sort
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 10;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PermanentSort
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return -1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TimeIsDisplay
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

	public bool ShowPermanentTips
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowTabTime
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ShowTabFinish
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool SinkTabFinish
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PreConditionGroupId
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

	public int PreOpenCondition
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string PreOpenText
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

	public bool ShowUnlockTip
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PreShowGuideQuestLength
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

	public bool IfShowQuestLeftTime
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool CloseGiveUpGuideQuest
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TabResource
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

	public string TabResource2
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

	public int TabTextureLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Name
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

	public string Title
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

	public string DescTheme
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

	public string Desc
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

	public string BgResource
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

	public int PreviewDrop
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PermanentPreviewDrop
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HelpId
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string DescThemeIcon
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

	public string TabTagIcon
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

	public int FilterTabType
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PermanentFilterType
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsTabEffectNotice
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TypePicIcon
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

	public int ShowTabTypeId
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 7;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShowActTypeIdsLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TimeShowId
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaListLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DownLoadSubPackageListLength
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string AreaTips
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

	public bool HideTabSidebar
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CaptionDecoFunc
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool HideActivity
	{
		get
		{
			int num = __p.__offset(88);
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

	public static Activity GetRootAsActivity(ByteBuffer _bb)
	{
		return GetRootAsActivity(_bb, default);
	}

	public static Activity GetRootAsActivity(ByteBuffer _bb, Activity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Activity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPreOpenTextBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetPreOpenTextArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public int PreShowGuideQuest(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreShowGuideQuestBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetPreShowGuideQuestArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetTabResourceBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetTabResourceArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTabResource2Bytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetTabResource2Array()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public string TabTexture(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescThemeBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetDescThemeArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgResourceBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetBgResourceArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescThemeIconBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetDescThemeIconArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTabTagIconBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetTabTagIconArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypePicIconBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetTypePicIconArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public int ShowActTypeIds(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowActTypeIdsBytes()
	{
		return __p.__vector_as_span<int>(74, 4);
	}

	public int[] GetShowActTypeIdsArray()
	{
		return __p.__vector_as_array<int>(74) ?? Array.Empty<int>();
	}

	public int AreaList(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaListBytes()
	{
		return __p.__vector_as_span<int>(78, 4);
	}

	public int[] GetAreaListArray()
	{
		return __p.__vector_as_array<int>(78) ?? Array.Empty<int>();
	}

	public int DownLoadSubPackageList(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDownLoadSubPackageListBytes()
	{
		return __p.__vector_as_span<int>(80, 4);
	}

	public int[] GetDownLoadSubPackageListArray()
	{
		return __p.__vector_as_array<int>(80) ?? Array.Empty<int>();
	}

	public Span<byte> GetAreaTipsBytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetAreaTipsArray()
	{
		return __p.__vector_as_array<byte>(82) ?? Array.Empty<byte>();
	}

	public int[] AreaList()
	{
		return GetAreaListArray();
	}

	public IEnumerable<int> AreaListIter()
	{
		int length = AreaListLength;
		for (int i = 0; i < length; i++)
		{
			yield return AreaList(i);
		}
	}

	public int[] DownLoadSubPackageList()
	{
		return GetDownLoadSubPackageListArray();
	}

	public IEnumerable<int> DownLoadSubPackageListIter()
	{
		int length = DownLoadSubPackageListLength;
		for (int i = 0; i < length; i++)
		{
			yield return DownLoadSubPackageList(i);
		}
	}

	public int[] PreShowGuideQuest()
	{
		return GetPreShowGuideQuestArray();
	}

	public IEnumerable<int> PreShowGuideQuestIter()
	{
		int length = PreShowGuideQuestLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreShowGuideQuest(i);
		}
	}

	public int[] ShowActTypeIds()
	{
		return GetShowActTypeIdsArray();
	}

	public IEnumerable<int> ShowActTypeIdsIter()
	{
		int length = ShowActTypeIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowActTypeIds(i);
		}
	}

	public string[] TabTexture()
	{
		return TabTextureIter().ToArray();
	}

	public IEnumerable<string> TabTextureIter()
	{
		int length = TabTextureLength;
		for (int i = 0; i < length; i++)
		{
			string text = TabTexture(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
