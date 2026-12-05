using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct RoverRogueBlessRole : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? BlessRoleWeightChangeCache;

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

	public int UnlockInsId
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

	public int ActivityId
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

	public int BlessRoleWeightChangeLength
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

	public int BaseWeight
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 100;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BlessRoleName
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

	public string UnlockDesc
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

	public int SortId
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

	public int EnableRoleTypeLength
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

	public string RoleIcon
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

	public string IconPath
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

	public string Stand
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

	public string UnlockStand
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

	public string SkillStand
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

	public string SkillDesc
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

	public int EntityId
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PortalBallEntityId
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

	public string BlessSelectDesc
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

	public int BlessVoiceLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoverRogueBlessRole GetRootAsRoverRogueBlessRole(ByteBuffer _bb)
	{
		return GetRootAsRoverRogueBlessRole(_bb, default);
	}

	public static RoverRogueBlessRole GetRootAsRoverRogueBlessRole(ByteBuffer _bb, RoverRogueBlessRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoverRogueBlessRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? BlessRoleWeightChange(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetBlessRoleNameBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetBlessRoleNameArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetUnlockDescArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public int EnableRoleType(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnableRoleTypeBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetEnableRoleTypeArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetRoleIconBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetRoleIconArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetIconPathArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetStandBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetStandArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockStandBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetUnlockStandArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillStandBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetSkillStandArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSkillDescBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetSkillDescArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBlessSelectDescBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetBlessSelectDescArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public int BlessVoice(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBlessVoiceBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetBlessVoiceArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public Dictionary<int, int> BlessRoleWeightChange()
	{
		return BlessRoleWeightChangeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> BlessRoleWeightChangeIter()
	{
		int length = BlessRoleWeightChangeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = BlessRoleWeightChange(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] BlessVoice()
	{
		return GetBlessVoiceArray();
	}

	public IEnumerable<int> BlessVoiceIter()
	{
		int length = BlessVoiceLength;
		for (int i = 0; i < length; i++)
		{
			yield return BlessVoice(i);
		}
	}

	public int[] EnableRoleType()
	{
		return GetEnableRoleTypeArray();
	}

	public IEnumerable<int> EnableRoleTypeIter()
	{
		int length = EnableRoleTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return EnableRoleType(i);
		}
	}

	public int? GetBlessRoleWeightChange(int key)
	{
		EnsureBlessRoleWeightChangeCacheIfNeeded();
		if (!BlessRoleWeightChangeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureBlessRoleWeightChangeCacheIfNeeded()
	{
		if (BlessRoleWeightChangeCache == null)
		{
			BlessRoleWeightChangeCache = BlessRoleWeightChangeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetBlessRoleWeightChangeFrozenDict()
	{
		EnsureBlessRoleWeightChangeCacheIfNeeded();
		return BlessRoleWeightChangeCache;
	}
}
