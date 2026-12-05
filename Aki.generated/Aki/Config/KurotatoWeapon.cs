using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoWeapon : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, float>? InheritScaleCache;

	private FrozenDictionary<int, int>? InheritSourceCache;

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

	public int BasicProperty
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

	public int GroupId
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

	public int ShowPropertyLength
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

	public int EffectLength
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

	public int SimpleCombatSubtypeId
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

	public int InitBuffsLength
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

	public string BgDesc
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

	public string Icon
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

	public int Quality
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

	public int ShopBasicCost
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

	public float ShopSellMutiply
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0.6f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int InheritScaleLength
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

	public int InheritSourceLength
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

	public float AttackSpeedBasic
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int Attr136Basic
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

	public int Attr140Basic
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr139Basic
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Attr151Basic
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

	public string AttackDes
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

	public int AttackDesParamLength
	{
		get
		{
			int num = __p.__offset(52);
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

	public static KurotatoWeapon GetRootAsKurotatoWeapon(ByteBuffer _bb)
	{
		return GetRootAsKurotatoWeapon(_bb, default);
	}

	public static KurotatoWeapon GetRootAsKurotatoWeapon(ByteBuffer _bb, KurotatoWeapon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoWeapon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ShowProperty(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowPropertyBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetShowPropertyArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public int Effect(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEffectBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetEffectArray()
	{
		return __p.__vector_as_array<int>(12) ?? Array.Empty<int>();
	}

	public int InitBuffs(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetInitBuffsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetInitBuffsArray()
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

	public Span<byte> GetBgDescBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBgDescArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public DicIntFloat? InheritScale(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntFloat).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? InheritSource(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetAttackDesBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetAttackDesArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public string AttackDesParam(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] AttackDesParam()
	{
		return AttackDesParamIter().ToArray();
	}

	public IEnumerable<string> AttackDesParamIter()
	{
		int length = AttackDesParamLength;
		for (int i = 0; i < length; i++)
		{
			string text = AttackDesParam(i);
			if (text != null)
			{
				yield return text;
			}
		}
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

	public int[] Effect()
	{
		return GetEffectArray();
	}

	public IEnumerable<int> EffectIter()
	{
		int length = EffectLength;
		for (int i = 0; i < length; i++)
		{
			yield return Effect(i);
		}
	}

	public Dictionary<int, float> InheritScale()
	{
		return InheritScaleIter().ToDictionary((DicIntFloat element) => element.Key, (DicIntFloat element) => element.Value);
	}

	public IEnumerable<DicIntFloat> InheritScaleIter()
	{
		int length = InheritScaleLength;
		for (int i = 0; i < length; i++)
		{
			DicIntFloat? dicIntFloat = InheritScale(i);
			if (dicIntFloat.HasValue)
			{
				yield return dicIntFloat.Value;
			}
		}
	}

	public Dictionary<int, int> InheritSource()
	{
		return InheritSourceIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> InheritSourceIter()
	{
		int length = InheritSourceLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = InheritSource(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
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

	public int[] ShowProperty()
	{
		return GetShowPropertyArray();
	}

	public IEnumerable<int> ShowPropertyIter()
	{
		int length = ShowPropertyLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowProperty(i);
		}
	}

	public float? GetInheritScale(int key)
	{
		EnsureInheritScaleCacheIfNeeded();
		if (!InheritScaleCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetInheritSource(int key)
	{
		EnsureInheritSourceCacheIfNeeded();
		if (!InheritSourceCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureInheritScaleCacheIfNeeded()
	{
		if (InheritScaleCache == null)
		{
			InheritScaleCache = InheritScaleIter().ToFrozenDictionary((DicIntFloat kvp) => kvp.Key, (DicIntFloat kvp) => kvp.Value);
		}
	}

	private void EnsureInheritSourceCacheIfNeeded()
	{
		if (InheritSourceCache == null)
		{
			InheritSourceCache = InheritSourceIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, float> GetInheritScaleFrozenDict()
	{
		EnsureInheritScaleCacheIfNeeded();
		return InheritScaleCache;
	}

	public FrozenDictionary<int, int> GetInheritSourceFrozenDict()
	{
		EnsureInheritSourceCacheIfNeeded();
		return InheritSourceCache;
	}
}
