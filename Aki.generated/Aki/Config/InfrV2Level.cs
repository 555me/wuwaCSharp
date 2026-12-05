using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct InfrV2Level : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RequirementCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Level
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

	public int ConditionId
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

	public int RequirementLength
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

	public string Description
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public string InfoPicturePath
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

	public string BuildSuccessDes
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

	public int JumpId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static InfrV2Level GetRootAsInfrV2Level(ByteBuffer _bb)
	{
		return GetRootAsInfrV2Level(_bb, default);
	}

	public static InfrV2Level GetRootAsInfrV2Level(ByteBuffer _bb, InfrV2Level obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public InfrV2Level __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Requirement(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInfoPicturePathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetInfoPicturePathArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuildSuccessDesBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetBuildSuccessDesArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> Requirement()
	{
		return RequirementIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RequirementIter()
	{
		int length = RequirementLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = Requirement(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetRequirement(int key)
	{
		EnsureRequirementCacheIfNeeded();
		if (!RequirementCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureRequirementCacheIfNeeded()
	{
		if (RequirementCache == null)
		{
			RequirementCache = RequirementIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRequirementFrozenDict()
	{
		EnsureRequirementCacheIfNeeded();
		return RequirementCache;
	}
}
