using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DreamLinkRoleDungeon : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? WeaponShowCaseCache;

	private FrozenDictionary<string, string>? WeaponShowConfigCache;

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

	public int RoleId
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

	public string AnimationPath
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

	public int AddProgress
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

	public string IndexTexturePath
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

	public int WeaponShowConfigLength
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

	public int WeaponShowCaseLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DreamLinkRoleDungeon GetRootAsDreamLinkRoleDungeon(ByteBuffer _bb)
	{
		return GetRootAsDreamLinkRoleDungeon(_bb, default);
	}

	public static DreamLinkRoleDungeon GetRootAsDreamLinkRoleDungeon(ByteBuffer _bb, DreamLinkRoleDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DreamLinkRoleDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAnimationPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAnimationPathArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIndexTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetIndexTexturePathArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public DicStringString? WeaponShowConfig(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicStringString? WeaponShowCase(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Dictionary<string, string> WeaponShowCase()
	{
		return WeaponShowCaseIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> WeaponShowCaseIter()
	{
		int length = WeaponShowCaseLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = WeaponShowCase(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public Dictionary<string, string> WeaponShowConfig()
	{
		return WeaponShowConfigIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> WeaponShowConfigIter()
	{
		int length = WeaponShowConfigLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = WeaponShowConfig(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetWeaponShowCase(string key)
	{
		EnsureWeaponShowCaseCacheIfNeeded();
		if (!WeaponShowCaseCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetWeaponShowConfig(string key)
	{
		EnsureWeaponShowConfigCacheIfNeeded();
		if (!WeaponShowConfigCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureWeaponShowCaseCacheIfNeeded()
	{
		if (WeaponShowCaseCache == null)
		{
			WeaponShowCaseCache = WeaponShowCaseIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	private void EnsureWeaponShowConfigCacheIfNeeded()
	{
		if (WeaponShowConfigCache == null)
		{
			WeaponShowConfigCache = WeaponShowConfigIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetWeaponShowCaseFrozenDict()
	{
		EnsureWeaponShowCaseCacheIfNeeded();
		return WeaponShowCaseCache;
	}

	public FrozenDictionary<string, string> GetWeaponShowConfigFrozenDict()
	{
		EnsureWeaponShowConfigCacheIfNeeded();
		return WeaponShowConfigCache;
	}
}
