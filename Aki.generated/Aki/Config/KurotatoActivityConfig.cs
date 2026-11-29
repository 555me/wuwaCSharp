using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoActivityConfig : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? BulletCountMaxCache;

	private FrozenDictionary<int, string>? CameraShakeCache;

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

	public int ScoreItem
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

	public int CurrencyItemId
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

	public int UpgradeRewardCount
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 4;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShopProductCount
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 4;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeaponCount
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 6;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float DamageDefenseConst
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 20f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int HarvestingParamsLength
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

	public int ConsecutiveKillMaxTimeInterval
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

	public int ConsecutiveKillHoldDuration
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 5;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ConsecutiveKillStartShowNumArrayLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PersonalCardId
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

	public int BulletCountMaxLength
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

	public float CameraShakeCd
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0.5f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int CameraShakeLength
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

	public static KurotatoActivityConfig GetRootAsKurotatoActivityConfig(ByteBuffer _bb)
	{
		return GetRootAsKurotatoActivityConfig(_bb, default);
	}

	public static KurotatoActivityConfig GetRootAsKurotatoActivityConfig(ByteBuffer _bb, KurotatoActivityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoActivityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public float HarvestingParams(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetHarvestingParamsBytes()
	{
		return __p.__vector_as_span<float>(20, 4);
	}

	public float[] GetHarvestingParamsArray()
	{
		return __p.__vector_as_array<float>(20) ?? Array.Empty<float>();
	}

	public int ConsecutiveKillStartShowNumArray(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConsecutiveKillStartShowNumArrayBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetConsecutiveKillStartShowNumArrayArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public DicIntInt? BulletCountMax(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? CameraShake(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<int, int> BulletCountMax()
	{
		return BulletCountMaxIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BulletCountMaxIter()
	{
		int length = BulletCountMaxLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BulletCountMax(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, string> CameraShake()
	{
		return CameraShakeIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> CameraShakeIter()
	{
		int length = CameraShakeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = CameraShake(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] ConsecutiveKillStartShowNumArray()
	{
		return GetConsecutiveKillStartShowNumArrayArray();
	}

	public IEnumerable<int> ConsecutiveKillStartShowNumArrayIter()
	{
		int length = ConsecutiveKillStartShowNumArrayLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConsecutiveKillStartShowNumArray(i);
		}
	}

	public float[] HarvestingParams()
	{
		return GetHarvestingParamsArray();
	}

	public IEnumerable<float> HarvestingParamsIter()
	{
		int length = HarvestingParamsLength;
		for (int i = 0; i < length; i++)
		{
			yield return HarvestingParams(i);
		}
	}

	public int? GetBulletCountMax(int key)
	{
		EnsureBulletCountMaxCacheIfNeeded();
		if (!BulletCountMaxCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetCameraShake(int key)
	{
		EnsureCameraShakeCacheIfNeeded();
		if (!CameraShakeCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBulletCountMaxCacheIfNeeded()
	{
		if (BulletCountMaxCache == null)
		{
			BulletCountMaxCache = BulletCountMaxIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureCameraShakeCacheIfNeeded()
	{
		if (CameraShakeCache == null)
		{
			CameraShakeCache = CameraShakeIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetBulletCountMaxFrozenDict()
	{
		EnsureBulletCountMaxCacheIfNeeded();
		return BulletCountMaxCache;
	}

	public FrozenDictionary<int, string> GetCameraShakeFrozenDict()
	{
		EnsureCameraShakeCacheIfNeeded();
		return CameraShakeCache;
	}
}
