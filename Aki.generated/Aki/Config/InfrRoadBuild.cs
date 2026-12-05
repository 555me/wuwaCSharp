using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct InfrRoadBuild : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RequirementCache;

	private FrozenDictionary<int, int>? WeightPasserCache;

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

	public int MarkId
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

	public int DungeonId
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

	public int ConditionId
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

	public int BuildQuest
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

	public int BuildConditionQuestId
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

	public int JumpId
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

	public int Difficulty
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RequirementLength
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

	public int FireExpReward
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GiftCount
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GiftCD
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WeightPasserLength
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

	public int LoadDataLayersLength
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

	public int UnloadDataLayersLength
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

	public string Name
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

	public string Description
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

	public string BuildDoneDes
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

	public int EffectDesLength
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

	public string BuildDoneEffectDes
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string QuestDescription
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

	public int Length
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

	public string InfoPicturePath
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BodyCameraSettingsName
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool DisableMark
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static InfrRoadBuild GetRootAsInfrRoadBuild(ByteBuffer _bb)
	{
		return GetRootAsInfrRoadBuild(_bb, default);
	}

	public static InfrRoadBuild GetRootAsInfrRoadBuild(ByteBuffer _bb, InfrRoadBuild obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public InfrRoadBuild __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public DicIntInt? Requirement(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? WeightPasser(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int LoadDataLayers(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLoadDataLayersBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetLoadDataLayersArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int UnloadDataLayers(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnloadDataLayersBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetUnloadDataLayersArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuildDoneDesBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetBuildDoneDesArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public string EffectDes(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetBuildDoneEffectDesBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetBuildDoneEffectDesArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetQuestDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetQuestDescriptionArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetInfoPicturePathBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetInfoPicturePathArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBodyCameraSettingsNameBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetBodyCameraSettingsNameArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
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

	public int[] LoadDataLayers()
	{
		return GetLoadDataLayersArray();
	}

	public IEnumerable<int> LoadDataLayersIter()
	{
		int length = LoadDataLayersLength;
		for (int i = 0; i < length; i++)
		{
			yield return LoadDataLayers(i);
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

	public int[] UnloadDataLayers()
	{
		return GetUnloadDataLayersArray();
	}

	public IEnumerable<int> UnloadDataLayersIter()
	{
		int length = UnloadDataLayersLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnloadDataLayers(i);
		}
	}

	public Dictionary<int, int> WeightPasser()
	{
		return WeightPasserIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> WeightPasserIter()
	{
		int length = WeightPasserLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = WeightPasser(i);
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

	public int? GetWeightPasser(int key)
	{
		EnsureWeightPasserCacheIfNeeded();
		if (!WeightPasserCache.TryGetValue(key, out var value))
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

	private void EnsureWeightPasserCacheIfNeeded()
	{
		if (WeightPasserCache == null)
		{
			WeightPasserCache = WeightPasserIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRequirementFrozenDict()
	{
		EnsureRequirementCacheIfNeeded();
		return RequirementCache;
	}

	public FrozenDictionary<int, int> GetWeightPasserFrozenDict()
	{
		EnsureWeightPasserCacheIfNeeded();
		return WeightPasserCache;
	}
}
