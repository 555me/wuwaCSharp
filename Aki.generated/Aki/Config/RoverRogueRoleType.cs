using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueRoleType : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? TagCache;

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

	public int MaleRoleId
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

	public int FemaleRoleId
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

	public int UnlockConditionGroupId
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

	public string UnlockDesc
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

	public string Element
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

	public string ElementIcon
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

	public string ResultElementIcon
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int TagLength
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

	public int SkillTitleListLength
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

	public int SkillDescListLength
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

	public int ElementId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoverRogueRoleType GetRootAsRoverRogueRoleType(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueRoleType(_bb, default);
	}

	public static RoverRogueRoleType GetRootAsRoverRogueRoleType(ByteBuffer _bb, RoverRogueRoleType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueRoleType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUnlockDescBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetUnlockDescArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetElementArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetElementIconBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetElementIconArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetResultElementIconBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetResultElementIconArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public DicStringString? Tag(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string SkillTitleList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SkillDescList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string[] SkillDescList()
	{
		return SkillDescListIter().ToArray();
	}

	public IEnumerable<string> SkillDescListIter()
	{
		int length = SkillDescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillDescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SkillTitleList()
	{
		return SkillTitleListIter().ToArray();
	}

	public IEnumerable<string> SkillTitleListIter()
	{
		int length = SkillTitleListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillTitleList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public Dictionary<string, string> Tag()
	{
		return TagIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> TagIter()
	{
		int length = TagLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = Tag(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string? GetTag(string key)
	{
		EnsureTagCacheIfNeeded();
		if (!TagCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureTagCacheIfNeeded()
	{
		if (TagCache == null)
		{
			TagCache = TagIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetTagFrozenDict()
	{
		EnsureTagCacheIfNeeded();
		return TagCache;
	}
}
