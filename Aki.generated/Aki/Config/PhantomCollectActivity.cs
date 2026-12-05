using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomCollectActivity : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, string>? PhantomActivityImageCache;

	private FrozenDictionary<int, string>? PhantomDescCache;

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

	public int PhantomsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PhantomReward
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

	public int PhantomDescLength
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

	public int PhantomActivityImageLength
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

	public int DataDockLevel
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

	public int DataDockReward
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

	public int PhantomSideQuestLength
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

	public int PhantomSideQuestReward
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomCollectActivity GetRootAsPhantomCollectActivity(ByteBuffer _bb)
	{
		return GetRootAsPhantomCollectActivity(_bb, default);
	}

	public static PhantomCollectActivity GetRootAsPhantomCollectActivity(ByteBuffer _bb, PhantomCollectActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomCollectActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Phantoms(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPhantomsArray()
	{
		return __p.__vector_as_array<int>(6) ?? Array.Empty<int>();
	}

	public DicIntString? PhantomDesc(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntString? PhantomActivityImage(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PhantomSideQuest(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhantomSideQuestBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetPhantomSideQuestArray()
	{
		return __p.__vector_as_array<int>(18) ?? Array.Empty<int>();
	}

	public Dictionary<int, string> PhantomActivityImage()
	{
		return PhantomActivityImageIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> PhantomActivityImageIter()
	{
		int length = PhantomActivityImageLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = PhantomActivityImage(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public Dictionary<int, string> PhantomDesc()
	{
		return PhantomDescIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> PhantomDescIter()
	{
		int length = PhantomDescLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = PhantomDesc(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] PhantomSideQuest()
	{
		return GetPhantomSideQuestArray();
	}

	public IEnumerable<int> PhantomSideQuestIter()
	{
		int length = PhantomSideQuestLength;
		for (int i = 0; i < length; i++)
		{
			yield return PhantomSideQuest(i);
		}
	}

	public int[] Phantoms()
	{
		return GetPhantomsArray();
	}

	public IEnumerable<int> PhantomsIter()
	{
		int length = PhantomsLength;
		for (int i = 0; i < length; i++)
		{
			yield return Phantoms(i);
		}
	}

	public string? GetPhantomActivityImage(int key)
	{
		EnsurePhantomActivityImageCacheIfNeeded();
		if (!PhantomActivityImageCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	public string? GetPhantomDesc(int key)
	{
		EnsurePhantomDescCacheIfNeeded();
		if (!PhantomDescCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsurePhantomActivityImageCacheIfNeeded()
	{
		if (PhantomActivityImageCache == null)
		{
			PhantomActivityImageCache = PhantomActivityImageIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	private void EnsurePhantomDescCacheIfNeeded()
	{
		if (PhantomDescCache == null)
		{
			PhantomDescCache = PhantomDescIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, string> GetPhantomActivityImageFrozenDict()
	{
		EnsurePhantomActivityImageCacheIfNeeded();
		return PhantomActivityImageCache;
	}

	public FrozenDictionary<int, string> GetPhantomDescFrozenDict()
	{
		EnsurePhantomDescCacheIfNeeded();
		return PhantomDescCache;
	}
}
