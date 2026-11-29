using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlOccupation : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? AccumulateProCache;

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

	public int WobblePlateId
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

	public int AccumulateProLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CoreItemAttrLength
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

	public string Name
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

	public string RoleName
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Color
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

	public string ColorBackpack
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

	public int SpineAtlasPathsLength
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

	public int SpineSkeletonDataPathsLength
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

	public string SpineAnim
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

	public int IconTitleLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string IconSmall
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

	public string IconTransparent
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

	public string IconRound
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

	public string Desc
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

	public string RoleDesc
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

	public int TagIdListLength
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

	public int IconSubTitleLength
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

	public string SpeIcon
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoBrawlOccupation GetRootAsDangoBrawlOccupation(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlOccupation(_bb, default);
	}

	public static DangoBrawlOccupation GetRootAsDangoBrawlOccupation(ByteBuffer _bb, DangoBrawlOccupation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlOccupation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? AccumulatePro(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int CoreItemAttr(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCoreItemAttrBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetCoreItemAttrArray()
	{
		return __p.__vector_as_array<int>(10) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetRoleNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetColorBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetColorArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetColorBackpackBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetColorBackpackArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public string SpineAtlasPaths(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SpineSkeletonDataPaths(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public string IconTitle(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconTransparentBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetIconTransparentArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconRoundBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetIconRoundArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleDescBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetRoleDescArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int TagIdList(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagIdListBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetTagIdListArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public string IconSubTitle(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetSpeIconBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetSpeIconArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> AccumulatePro()
	{
		return AccumulateProIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AccumulateProIter()
	{
		int length = AccumulateProLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AccumulatePro(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] CoreItemAttr()
	{
		return GetCoreItemAttrArray();
	}

	public IEnumerable<int> CoreItemAttrIter()
	{
		int length = CoreItemAttrLength;
		for (int i = 0; i < length; i++)
		{
			yield return CoreItemAttr(i);
		}
	}

	public string[] IconSubTitle()
	{
		return IconSubTitleIter().ToArray();
	}

	public IEnumerable<string> IconSubTitleIter()
	{
		int length = IconSubTitleLength;
		for (int i = 0; i < length; i++)
		{
			string text = IconSubTitle(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] IconTitle()
	{
		return IconTitleIter().ToArray();
	}

	public IEnumerable<string> IconTitleIter()
	{
		int length = IconTitleLength;
		for (int i = 0; i < length; i++)
		{
			string text = IconTitle(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SpineAtlasPaths()
	{
		return SpineAtlasPathsIter().ToArray();
	}

	public IEnumerable<string> SpineAtlasPathsIter()
	{
		int length = SpineAtlasPathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpineAtlasPaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SpineSkeletonDataPaths()
	{
		return SpineSkeletonDataPathsIter().ToArray();
	}

	public IEnumerable<string> SpineSkeletonDataPathsIter()
	{
		int length = SpineSkeletonDataPathsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SpineSkeletonDataPaths(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TagIdList()
	{
		return GetTagIdListArray();
	}

	public IEnumerable<int> TagIdListIter()
	{
		int length = TagIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TagIdList(i);
		}
	}

	public int? GetAccumulatePro(int key)
	{
		EnsureAccumulateProCacheIfNeeded();
		if (!AccumulateProCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAccumulateProCacheIfNeeded()
	{
		if (AccumulateProCache == null)
		{
			AccumulateProCache = AccumulateProIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetAccumulateProFrozenDict()
	{
		EnsureAccumulateProCacheIfNeeded();
		return AccumulateProCache;
	}
}
