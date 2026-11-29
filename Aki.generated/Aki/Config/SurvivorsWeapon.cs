using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SurvivorsWeapon : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? EvolveIdsCache;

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
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UnlockConditionId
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

	public int Maxlevel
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

	public int BindWeaponsIdLength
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

	public int EvolveIdsLength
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

	public string Name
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

	public string Icon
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

	public int RecommendPropertyLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PropertyListLength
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

	public int TemplateId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SurvivorsWeapon GetRootAsSurvivorsWeapon(ByteBuffer _bb)
	{
		return GetRootAsSurvivorsWeapon(_bb, default);
	}

	public static SurvivorsWeapon GetRootAsSurvivorsWeapon(ByteBuffer _bb, SurvivorsWeapon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SurvivorsWeapon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BindWeaponsId(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBindWeaponsIdBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetBindWeaponsIdArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public DicIntInt? EvolveIds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public int RecommendProperty(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendPropertyBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetRecommendPropertyArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int PropertyList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPropertyListBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetPropertyListArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int[] BindWeaponsId()
	{
		return GetBindWeaponsIdArray();
	}

	public IEnumerable<int> BindWeaponsIdIter()
	{
		int length = BindWeaponsIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BindWeaponsId(i);
		}
	}

	public Dictionary<int, int> EvolveIds()
	{
		return EvolveIdsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> EvolveIdsIter()
	{
		int length = EvolveIdsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = EvolveIds(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] PropertyList()
	{
		return GetPropertyListArray();
	}

	public IEnumerable<int> PropertyListIter()
	{
		int length = PropertyListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PropertyList(i);
		}
	}

	public int[] RecommendProperty()
	{
		return GetRecommendPropertyArray();
	}

	public IEnumerable<int> RecommendPropertyIter()
	{
		int length = RecommendPropertyLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendProperty(i);
		}
	}

	public int? GetEvolveIds(int key)
	{
		EnsureEvolveIdsCacheIfNeeded();
		if (!EvolveIdsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureEvolveIdsCacheIfNeeded()
	{
		if (EvolveIdsCache == null)
		{
			EvolveIdsCache = EvolveIdsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetEvolveIdsFrozenDict()
	{
		EnsureEvolveIdsCacheIfNeeded();
		return EvolveIdsCache;
	}
}
