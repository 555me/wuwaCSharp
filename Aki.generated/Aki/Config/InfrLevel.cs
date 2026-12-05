using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct InfrLevel : IFlatbufferObject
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

	public int Exp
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

	public int ConditionId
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

	public int RequirementLength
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

	public int RoadCoinAdd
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

	public int Reward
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

	public string Description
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

	public int QuestDescriptionsLength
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

	public int QuestIdsLength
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

	public string Name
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

	public int EffectDesLength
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

	public string StageDescription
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

	public string InfoPicturePath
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

	public string MarkStageName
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

	public string BuildSuccessDes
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

	public string ScenePath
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

	public int JumpId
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

	public string VideoName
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

	public string VideoPath
	{
		get
		{
			int num = __p.__offset(40);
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

	public static InfrLevel GetRootAsInfrLevel(ByteBuffer _bb)
	{
		return GetRootAsInfrLevel(_bb, default);
	}

	public static InfrLevel GetRootAsInfrLevel(ByteBuffer _bb, InfrLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public InfrLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Requirement(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public string QuestDescriptions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int QuestIds(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetQuestIdsBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetQuestIdsArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public string EffectDes(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetStageDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetStageDescriptionArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInfoPicturePathBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetInfoPicturePathArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMarkStageNameBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetMarkStageNameArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuildSuccessDesBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetBuildSuccessDesArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetScenePathBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetScenePathArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoNameBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetVideoNameArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetVideoPathBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetVideoPathArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public string[] EffectDes()
	{
		return EffectDesIter().ToArray();
	}

	public IEnumerable<string> EffectDesIter()
	{
		int length = EffectDesLength;
		for (int i = 0; i < length; i++)
		{
			string text = EffectDes(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] QuestDescriptions()
	{
		return QuestDescriptionsIter().ToArray();
	}

	public IEnumerable<string> QuestDescriptionsIter()
	{
		int length = QuestDescriptionsLength;
		for (int i = 0; i < length; i++)
		{
			string text = QuestDescriptions(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] QuestIds()
	{
		return GetQuestIdsArray();
	}

	public IEnumerable<int> QuestIdsIter()
	{
		int length = QuestIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return QuestIds(i);
		}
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
