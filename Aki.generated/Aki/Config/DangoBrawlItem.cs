using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlItem : IFlatbufferObject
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

	public int ShapeTemplateId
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

	public int Type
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

	public bool IsSpeItem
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

	public int SubType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ActiveSkill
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

	public int AddAttrLength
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

	public int Price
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

	public int Damage
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Cd
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Cost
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

	public int Quality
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

	public int OccupationId
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ItemTagsLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EffectItemTagLength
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

	public bool EffectNoSameItem
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Icon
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

	public string IconHandBook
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

	public string IconRaycast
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

	public float IconBackpackScale
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconShopScale
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconCombineScale
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconHandBookScale
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconHandBookScale2
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconOccupationScale
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconOccupationScale2
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconRoleScale
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconBattleScale
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IconRoleDetailScale
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string Name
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

	public int SpeEffectDescLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpeEffectDescParamLength
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string StarDesc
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

	public int StarDescParamLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsShowInHandBook
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int UIAnimShowType
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string UIAnimSeqName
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

	public int UINiagaraType
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string UINiagaraPath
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

	public int RecommendOccupationLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsBlockSell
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

	public int CDMaskRangeLength
	{
		get
		{
			int num = __p.__offset(86);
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

	public static DangoBrawlItem GetRootAsDangoBrawlItem(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlItem(_bb, default);
	}

	public static DangoBrawlItem GetRootAsDangoBrawlItem(ByteBuffer _bb, DangoBrawlItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ProAddEntry? AddAttr(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(ProAddEntry).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ItemTags(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemTagsBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetItemTagsArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int EffectItemTag(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectItemTagBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetEffectItemTagArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconHandBookBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetIconHandBookArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconRaycastBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetIconRaycastArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public string SpeEffectDesc(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public StringArray? SpeEffectDescParam(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return null;
		}
		return default(StringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetStarDescBytes()
	{
		return __p.__vector_as_span<byte>(68, 1);
	}

	public byte[] GetStarDescArray()
	{
		return __p.__vector_as_array<byte>(68) ?? Array.Empty<byte>();
	}

	public string StarDescParam(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetUIAnimSeqNameBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetUIAnimSeqNameArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUINiagaraPathBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetUINiagaraPathArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public int RecommendOccupation(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendOccupationBytes()
	{
		return __p.__vector_as_span<int>(82, 4);
	}

	public int[] GetRecommendOccupationArray()
	{
		return __p.__vector_as_array<int>(82) ?? Array.Empty<int>();
	}

	public IntArray? CDMaskRange(int j)
	{
		int num = __p.__offset(86);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ProAddEntry[] AddAttr()
	{
		return AddAttrIter().ToArray();
	}

	public IEnumerable<ProAddEntry> AddAttrIter()
	{
		int length = AddAttrLength;
		for (int i = 0; i < length; i++)
		{
			ProAddEntry? proAddEntry = AddAttr(i);
			if (proAddEntry.HasValue)
			{
				yield return proAddEntry.Value;
			}
		}
	}

	public IntArray[] CDMaskRange()
	{
		return CDMaskRangeIter().ToArray();
	}

	public IEnumerable<IntArray> CDMaskRangeIter()
	{
		int length = CDMaskRangeLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = CDMaskRange(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] EffectItemTag()
	{
		return GetEffectItemTagArray();
	}

	public IEnumerable<int> EffectItemTagIter()
	{
		int length = EffectItemTagLength;
		for (int i = 0; i < length; i++)
		{
			yield return EffectItemTag(i);
		}
	}

	public int[] ItemTags()
	{
		return GetItemTagsArray();
	}

	public IEnumerable<int> ItemTagsIter()
	{
		int length = ItemTagsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemTags(i);
		}
	}

	public int[] RecommendOccupation()
	{
		return GetRecommendOccupationArray();
	}

	public IEnumerable<int> RecommendOccupationIter()
	{
		int length = RecommendOccupationLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendOccupation(i);
		}
	}

	public string[] SpeEffectDesc()
	{
		return SpeEffectDescIter().ToArray();
	}

	public IEnumerable<string> SpeEffectDescIter()
	{
		int length = SpeEffectDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpeEffectDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public StringArray[] SpeEffectDescParam()
	{
		return SpeEffectDescParamIter().ToArray();
	}

	public IEnumerable<StringArray> SpeEffectDescParamIter()
	{
		int length = SpeEffectDescParamLength;
		for (int i = 0; i < length; i++)
		{
			StringArray? stringArray = SpeEffectDescParam(i);
			if (stringArray.HasValue)
			{
				yield return stringArray.Value;
			}
		}
	}

	public string[] StarDescParam()
	{
		return StarDescParamIter().ToArray();
	}

	public IEnumerable<string> StarDescParamIter()
	{
		int length = StarDescParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = StarDescParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
