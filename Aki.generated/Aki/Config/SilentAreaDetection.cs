using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SilentAreaDetection : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? ShowRewardMapCache;

	private FrozenDictionary<int, int>? ShowRewardMapCalabashCache;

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

	public string Name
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

	public int GuideId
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

	public int LevelPlayListLength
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

	public string InstanceSubTypeDescription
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

	public int DangerType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Secondary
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

	public int TypeDescription2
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

	public int MatType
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

	public string AttributesDescriptionLock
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

	public string AttributesDescriptionUnlock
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

	public string BigIcon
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

	public string LockBigIcon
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

	public string TemporaryIconUnLock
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

	public string TemporaryIconlock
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

	public int ShowReward
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ShowRewardMapLength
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

	public int ShowRewardMapCalabashLength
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

	public int BeginTimeStamp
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

	public int PreOpenId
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

	public int MarkId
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

	public int LockCon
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

	public int MapId
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhantomIdLength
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

	public int FirstDropId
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

	public int AdditionalId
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

	public int SortId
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

	public string NewContent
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

	public int DetectionTabType
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PhantomFetterGroupLength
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

	public int WeaponFetterGroupLength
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

	public int PeriodicityChallengeType
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DetectionTitlePanel
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LeftBgSprite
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

	public string RightBgSprite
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

	public string LeftBgTexture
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

	public int DungeonId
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

	public int JumpType
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InstanceDungeonEntranceId
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int JumpWithSubDungeonId
	{
		get
		{
			int num = __p.__offset(84);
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

	public static SilentAreaDetection GetRootAsSilentAreaDetection(ByteBuffer _bb)
	{
		return GetRootAsSilentAreaDetection(_bb, default);
	}

	public static SilentAreaDetection GetRootAsSilentAreaDetection(ByteBuffer _bb, SilentAreaDetection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SilentAreaDetection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6) ?? Array.Empty<byte>();
	}

	public int LevelPlayList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelPlayListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetLevelPlayListArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetInstanceSubTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetInstanceSubTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionLockBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetAttributesDescriptionLockArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionUnlockBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetAttributesDescriptionUnlockArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBigIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBigIconArray()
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

	public Span<byte> GetLockBigIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetLockBigIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTemporaryIconUnLockBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetTemporaryIconUnLockArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTemporaryIconlockBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetTemporaryIconlockArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public DicIntInt? ShowRewardMap(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? ShowRewardMapCalabash(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PhantomId(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomIdBytes()
	{
		return __p.__vector_as_span<int>(52, 4);
	}

	public int[] GetPhantomIdArray()
	{
		return __p.__vector_as_array<int>(52) ?? Array.Empty<int>();
	}

	public Span<byte> GetNewContentBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetNewContentArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public int PhantomFetterGroup(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomFetterGroupBytes()
	{
		return __p.__vector_as_span<int>(64, 4);
	}

	public int[] GetPhantomFetterGroupArray()
	{
		return __p.__vector_as_array<int>(64) ?? Array.Empty<int>();
	}

	public int WeaponFetterGroup(int j)
	{
		int num = __p.__offset(66);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWeaponFetterGroupBytes()
	{
		return __p.__vector_as_span<int>(66, 4);
	}

	public int[] GetWeaponFetterGroupArray()
	{
		return __p.__vector_as_array<int>(66) ?? Array.Empty<int>();
	}

	public Span<byte> GetLeftBgSpriteBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetLeftBgSpriteArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRightBgSpriteBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetRightBgSpriteArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLeftBgTextureBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetLeftBgTextureArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public int[] LevelPlayList()
	{
		return GetLevelPlayListArray();
	}

	public IEnumerable<int> LevelPlayListIter()
	{
		int length = LevelPlayListLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelPlayList(i);
		}
	}

	public int[] PhantomFetterGroup()
	{
		return GetPhantomFetterGroupArray();
	}

	public IEnumerable<int> PhantomFetterGroupIter()
	{
		int length = PhantomFetterGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomFetterGroup(i);
		}
	}

	public int[] PhantomId()
	{
		return GetPhantomIdArray();
	}

	public IEnumerable<int> PhantomIdIter()
	{
		int length = PhantomIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomId(i);
		}
	}

	public Dictionary<int, int> ShowRewardMap()
	{
		return ShowRewardMapIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ShowRewardMapIter()
	{
		int length = ShowRewardMapLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ShowRewardMap(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> ShowRewardMapCalabash()
	{
		return ShowRewardMapCalabashIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> ShowRewardMapCalabashIter()
	{
		int length = ShowRewardMapCalabashLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = ShowRewardMapCalabash(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] WeaponFetterGroup()
	{
		return GetWeaponFetterGroupArray();
	}

	public IEnumerable<int> WeaponFetterGroupIter()
	{
		int length = WeaponFetterGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return WeaponFetterGroup(i);
		}
	}

	public int? GetShowRewardMap(int key)
	{
		EnsureShowRewardMapCacheIfNeeded();
		if (!ShowRewardMapCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetShowRewardMapCalabash(int key)
	{
		EnsureShowRewardMapCalabashCacheIfNeeded();
		if (!ShowRewardMapCalabashCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureShowRewardMapCacheIfNeeded()
	{
		if (ShowRewardMapCache == null)
		{
			ShowRewardMapCache = ShowRewardMapIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureShowRewardMapCalabashCacheIfNeeded()
	{
		if (ShowRewardMapCalabashCache == null)
		{
			ShowRewardMapCalabashCache = ShowRewardMapCalabashIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetShowRewardMapFrozenDict()
	{
		EnsureShowRewardMapCacheIfNeeded();
		return ShowRewardMapCache;
	}

	public FrozenDictionary<int, int> GetShowRewardMapCalabashFrozenDict()
	{
		EnsureShowRewardMapCalabashCacheIfNeeded();
		return ShowRewardMapCalabashCache;
	}
}
