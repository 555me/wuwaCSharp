using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SummonCfg : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, IntArray>? InheritSummonerAttributeCache;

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

	public string BlueprintType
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

	public int SurvivalTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InheritLevelType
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

	public int InheritLevelParam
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

	public int AttributeType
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

	public int InheritAttributeBaseType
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

	public int InheritSummonerAttributeLength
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

	public int UnCalculateBuffAttributesLength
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

	public int FollowSummonerAttrLength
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

	public int BornBuffIdLength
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

	public bool ShareDamage
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool InitVisiable
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BornSelectDamageAttributeTargetBuffLength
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

	public int ShowWeaponSubMeshLength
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

	public int ApplyTriggerRolesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static SummonCfg GetRootAsSummonCfg(ByteBuffer _bb)
	{
		return GetRootAsSummonCfg(_bb, default);
	}

	public static SummonCfg GetRootAsSummonCfg(ByteBuffer _bb, SummonCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SummonCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBlueprintTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBlueprintTypeArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public DicIntIntArray? InheritSummonerAttribute(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntIntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int UnCalculateBuffAttributes(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnCalculateBuffAttributesBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetUnCalculateBuffAttributesArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int FollowSummonerAttr(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFollowSummonerAttrBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetFollowSummonerAttrArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public long BornBuffId(int j)
	{
		int num = __p.__offset(24);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBornBuffIdBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(24, 8));
	}

	public long[] GetBornBuffIdArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(24) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public long BornSelectDamageAttributeTargetBuff(int j)
	{
		int num = __p.__offset(30);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetBornSelectDamageAttributeTargetBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(30, 8));
	}

	public long[] GetBornSelectDamageAttributeTargetBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(30) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public string ShowWeaponSubMesh(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ApplyTriggerRoles(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetApplyTriggerRolesBytes()
	{
		return __p.__vector_as_span<int>(34, 4);
	}

	public int[] GetApplyTriggerRolesArray()
	{
		return __p.__vector_as_array<int>(34) ?? Array.Empty<int>();
	}

	public int[] ApplyTriggerRoles()
	{
		return GetApplyTriggerRolesArray();
	}

	public IEnumerable<int> ApplyTriggerRolesIter()
	{
		int length = ApplyTriggerRolesLength;
		for (int i = 0; i < length; i++)
		{
			yield return ApplyTriggerRoles(i);
		}
	}

	public long[] BornBuffId()
	{
		return GetBornBuffIdArray();
	}

	public IEnumerable<long> BornBuffIdIter()
	{
		int length = BornBuffIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornBuffId(i);
		}
	}

	public long[] BornSelectDamageAttributeTargetBuff()
	{
		return GetBornSelectDamageAttributeTargetBuffArray();
	}

	public IEnumerable<long> BornSelectDamageAttributeTargetBuffIter()
	{
		int length = BornSelectDamageAttributeTargetBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornSelectDamageAttributeTargetBuff(i);
		}
	}

	public int[] FollowSummonerAttr()
	{
		return GetFollowSummonerAttrArray();
	}

	public IEnumerable<int> FollowSummonerAttrIter()
	{
		int length = FollowSummonerAttrLength;
		for (int i = 0; i < length; i++)
		{
			yield return FollowSummonerAttr(i);
		}
	}

	public Dictionary<int, IntArray> InheritSummonerAttribute()
	{
		return InheritSummonerAttributeIter().ToDictionary((DicIntIntArray element) => element.Key, (DicIntIntArray element) => element.Value.Value);
	}

	public IEnumerable<DicIntIntArray> InheritSummonerAttributeIter()
	{
		int length = InheritSummonerAttributeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntIntArray? dicIntIntArray = InheritSummonerAttribute(i);
			if (dicIntIntArray.HasValue)
			{
				yield return dicIntIntArray.Value;
			}
		}
	}

	public string[] ShowWeaponSubMesh()
	{
		return ShowWeaponSubMeshIter().ToArray();
	}

	public IEnumerable<string> ShowWeaponSubMeshIter()
	{
		int length = ShowWeaponSubMeshLength;
		for (int i = 0; i < length; i++)
		{
			string text = ShowWeaponSubMesh(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] UnCalculateBuffAttributes()
	{
		return GetUnCalculateBuffAttributesArray();
	}

	public IEnumerable<int> UnCalculateBuffAttributesIter()
	{
		int length = UnCalculateBuffAttributesLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnCalculateBuffAttributes(i);
		}
	}

	public IntArray? GetInheritSummonerAttribute(int key)
	{
		EnsureInheritSummonerAttributeCacheIfNeeded();
		if (!InheritSummonerAttributeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureInheritSummonerAttributeCacheIfNeeded()
	{
		if (InheritSummonerAttributeCache == null)
		{
			InheritSummonerAttributeCache = InheritSummonerAttributeIter().ToFrozenDictionary((DicIntIntArray kvp) => kvp.Key, (DicIntIntArray kvp) => kvp.Value.Value);
		}
	}

	public FrozenDictionary<int, IntArray> GetInheritSummonerAttributeFrozenDict()
	{
		EnsureInheritSummonerAttributeCacheIfNeeded();
		return InheritSummonerAttributeCache;
	}
}
