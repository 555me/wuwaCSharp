using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoCharacter : IFlatbufferObject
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

	public int ActivityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 3401;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BasicProperty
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

	public int TemplateId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockConditionId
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

	public int InitItemIdsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitWeaponIdsLength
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

	public string Name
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

	public int SortId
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

	public string Desc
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

	public int DescParamsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Icon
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

	public int RelatedCharacterId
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

	public int TrialRole
	{
		get
		{
			int num = __p.__offset(30);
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
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExcludedTagsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendedTagsLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExcludedRecommendWeaponIdsLength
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

	public int ExcludedRecommendItemIdsLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SimpleCombatSubtypeId
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitBuffsLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MainPropertyLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int JumpLevelId
	{
		get
		{
			int num = __p.__offset(48);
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

	public static KurotatoCharacter GetRootAsKurotatoCharacter(ByteBuffer _bb)
	{
		return GetRootAsKurotatoCharacter(_bb, default);
	}

	public static KurotatoCharacter GetRootAsKurotatoCharacter(ByteBuffer _bb, KurotatoCharacter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoCharacter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int InitItemIds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitItemIdsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetInitItemIdsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int InitWeaponIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitWeaponIdsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetInitWeaponIdsArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string DescParams(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string ExcludedTags(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string RecommendedTags(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ExcludedRecommendWeaponIds(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludedRecommendWeaponIdsBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetExcludedRecommendWeaponIdsArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public int ExcludedRecommendItemIds(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExcludedRecommendItemIdsBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetExcludedRecommendItemIdsArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public int InitBuffs(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitBuffsBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetInitBuffsArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public int MainProperty(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMainPropertyBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetMainPropertyArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public string[] DescParams()
	{
		return DescParamsIter().ToArray();
	}

	public IEnumerable<string> DescParamsIter()
	{
		int length = DescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DescParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ExcludedRecommendItemIds()
	{
		return GetExcludedRecommendItemIdsArray();
	}

	public IEnumerable<int> ExcludedRecommendItemIdsIter()
	{
		int length = ExcludedRecommendItemIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExcludedRecommendItemIds(i);
		}
	}

	public int[] ExcludedRecommendWeaponIds()
	{
		return GetExcludedRecommendWeaponIdsArray();
	}

	public IEnumerable<int> ExcludedRecommendWeaponIdsIter()
	{
		int length = ExcludedRecommendWeaponIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExcludedRecommendWeaponIds(i);
		}
	}

	public string[] ExcludedTags()
	{
		return ExcludedTagsIter().ToArray();
	}

	public IEnumerable<string> ExcludedTagsIter()
	{
		int length = ExcludedTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = ExcludedTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] InitBuffs()
	{
		return GetInitBuffsArray();
	}

	public IEnumerable<int> InitBuffsIter()
	{
		int length = InitBuffsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitBuffs(i);
		}
	}

	public int[] InitItemIds()
	{
		return GetInitItemIdsArray();
	}

	public IEnumerable<int> InitItemIdsIter()
	{
		int length = InitItemIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitItemIds(i);
		}
	}

	public int[] InitWeaponIds()
	{
		return GetInitWeaponIdsArray();
	}

	public IEnumerable<int> InitWeaponIdsIter()
	{
		int length = InitWeaponIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return InitWeaponIds(i);
		}
	}

	public int[] MainProperty()
	{
		return GetMainPropertyArray();
	}

	public IEnumerable<int> MainPropertyIter()
	{
		int length = MainPropertyLength;
		for (int i = 0; i < length; i++)
		{
			yield return MainProperty(i);
		}
	}

	public string[] RecommendedTags()
	{
		return RecommendedTagsIter().ToArray();
	}

	public IEnumerable<string> RecommendedTagsIter()
	{
		int length = RecommendedTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = RecommendedTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
