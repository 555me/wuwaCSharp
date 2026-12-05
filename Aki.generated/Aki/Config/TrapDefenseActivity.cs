using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct TrapDefenseActivity : IFlatbufferObject
{
	private Table __p;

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

	public int InstId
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

	public int ModeType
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

	public int GroupId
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

	public int LevelGainingLength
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

	public int OpenDay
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

	public int OpenCondition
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

	public int NextId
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

	public int StarRatingConditionsLength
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

	public int RewardStarLimit
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardMoneyCount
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

	public int RewardBuildingTypesLength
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

	public int RewardAuxiliaryTypesLength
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

	public int RewardBdLength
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

	public int InitHealth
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

	public int InitGold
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

	public int InitMaxBuildingCount
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AuxiliarySummonCfgId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DefaultBuildingTypeLength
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

	public int DefaultAuxiliaryTypeLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ForceBuildingTypeLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ForceAuxiliaryTypeLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendBuildingTypeLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendAuxiliaryTypeLength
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

	public int BaseEquipCount
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 3;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BaseAuxiliaryCount
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BaseResolvePolluteCount
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Difficulty
	{
		get
		{
			int num = __p.__offset(60);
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
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelNameImage
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelImage
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ResultImage
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DifficultyDesc
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DifficultyDescArgsLength
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LockDesc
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

	public string TargetDesc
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

	public int RewardDrop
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

	public string RewardDesc
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int UseBdListLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int GuranteeDraw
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

	public int MonsterWaveMainId
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LoopStartWaveId
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LoopStartWaveDesc
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SplineListLength
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string LevelMapUiShow
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int UnlockLevelNeedStar
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool NeedStarWhenPause
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsCanSave
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int WorldKillZ
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ObstacleSegmentsLength
	{
		get
		{
			int num = __p.__offset(104);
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

	public static TrapDefenseActivity GetRootAsTrapDefenseActivity(ByteBuffer _bb)
	{
		return GetRootAsTrapDefenseActivity(_bb, default);
	}

	public static TrapDefenseActivity GetRootAsTrapDefenseActivity(ByteBuffer _bb, TrapDefenseActivity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TrapDefenseActivity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int LevelGaining(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetLevelGainingBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetLevelGainingArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public IntArray? StarRatingConditions(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int RewardBuildingTypes(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardBuildingTypesBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetRewardBuildingTypesArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int RewardAuxiliaryTypes(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardAuxiliaryTypesBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetRewardAuxiliaryTypesArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int RewardBd(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRewardBdBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetRewardBdArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int DefaultBuildingType(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultBuildingTypeBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetDefaultBuildingTypeArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int DefaultAuxiliaryType(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultAuxiliaryTypeBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetDefaultAuxiliaryTypeArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public int ForceBuildingType(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetForceBuildingTypeBytes()
	{
		return __p.__vector_as_span<int>(46, 4);
	}

	public int[] GetForceBuildingTypeArray()
	{
		return __p.__vector_as_array<int>(46) ?? Array.Empty<int>();
	}

	public int ForceAuxiliaryType(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetForceAuxiliaryTypeBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetForceAuxiliaryTypeArray()
	{
		return __p.__vector_as_array<int>(48) ?? Array.Empty<int>();
	}

	public int RecommendBuildingType(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendBuildingTypeBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetRecommendBuildingTypeArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public int RecommendAuxiliaryType(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendAuxiliaryTypeBytes()
	{
		return __p.__vector_as_span<int>(52, 4);
	}

	public int[] GetRecommendAuxiliaryTypeArray()
	{
		return __p.__vector_as_array<int>(52) ?? Array.Empty<int>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelNameImageBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetLevelNameImageArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLevelImageBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetLevelImageArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public Span<byte> GetResultImageBytes()
	{
		return __p.__vector_as_span<byte>(68, 1);
	}

	public byte[] GetResultImageArray()
	{
		return __p.__vector_as_array<byte>(68) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDifficultyDescBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetDifficultyDescArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public string DifficultyDescArgs(int j)
	{
		int num = __p.__offset(72);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetLockDescBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetLockDescArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTargetDescBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetTargetDescArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRewardDescBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetRewardDescArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public int UseBdList(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUseBdListBytes()
	{
		return __p.__vector_as_span<int>(82, 4);
	}

	public int[] GetUseBdListArray()
	{
		return __p.__vector_as_array<int>(82) ?? Array.Empty<int>();
	}

	public Span<byte> GetLoopStartWaveDescBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetLoopStartWaveDescArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public int SplineList(int j)
	{
		int num = __p.__offset(92);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSplineListBytes()
	{
		return __p.__vector_as_span<int>(92, 4);
	}

	public int[] GetSplineListArray()
	{
		return __p.__vector_as_array<int>(92) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelMapUiShowBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetLevelMapUiShowArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public IntArray? ObstacleSegments(int j)
	{
		int num = __p.__offset(104);
		if (num == 0)
		{
			return null;
		}
		return default(IntArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int[] DefaultAuxiliaryType()
	{
		return GetDefaultAuxiliaryTypeArray();
	}

	public IEnumerable<int> DefaultAuxiliaryTypeIter()
	{
		int length = DefaultAuxiliaryTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return DefaultAuxiliaryType(i);
		}
	}

	public int[] DefaultBuildingType()
	{
		return GetDefaultBuildingTypeArray();
	}

	public IEnumerable<int> DefaultBuildingTypeIter()
	{
		int length = DefaultBuildingTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return DefaultBuildingType(i);
		}
	}

	public string[] DifficultyDescArgs()
	{
		return DifficultyDescArgsIter().ToArray();
	}

	public IEnumerable<string> DifficultyDescArgsIter()
	{
		int length = DifficultyDescArgsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DifficultyDescArgs(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] ForceAuxiliaryType()
	{
		return GetForceAuxiliaryTypeArray();
	}

	public IEnumerable<int> ForceAuxiliaryTypeIter()
	{
		int length = ForceAuxiliaryTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ForceAuxiliaryType(i);
		}
	}

	public int[] ForceBuildingType()
	{
		return GetForceBuildingTypeArray();
	}

	public IEnumerable<int> ForceBuildingTypeIter()
	{
		int length = ForceBuildingTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ForceBuildingType(i);
		}
	}

	public int[] LevelGaining()
	{
		return GetLevelGainingArray();
	}

	public IEnumerable<int> LevelGainingIter()
	{
		int length = LevelGainingLength;
		for (int i = 0; i < length; i++)
		{
			yield return LevelGaining(i);
		}
	}

	public IntArray[] ObstacleSegments()
	{
		return ObstacleSegmentsIter().ToArray();
	}

	public IEnumerable<IntArray> ObstacleSegmentsIter()
	{
		int length = ObstacleSegmentsLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = ObstacleSegments(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] RecommendAuxiliaryType()
	{
		return GetRecommendAuxiliaryTypeArray();
	}

	public IEnumerable<int> RecommendAuxiliaryTypeIter()
	{
		int length = RecommendAuxiliaryTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendAuxiliaryType(i);
		}
	}

	public int[] RecommendBuildingType()
	{
		return GetRecommendBuildingTypeArray();
	}

	public IEnumerable<int> RecommendBuildingTypeIter()
	{
		int length = RecommendBuildingTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendBuildingType(i);
		}
	}

	public int[] RewardAuxiliaryTypes()
	{
		return GetRewardAuxiliaryTypesArray();
	}

	public IEnumerable<int> RewardAuxiliaryTypesIter()
	{
		int length = RewardAuxiliaryTypesLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardAuxiliaryTypes(i);
		}
	}

	public int[] RewardBd()
	{
		return GetRewardBdArray();
	}

	public IEnumerable<int> RewardBdIter()
	{
		int length = RewardBdLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardBd(i);
		}
	}

	public int[] RewardBuildingTypes()
	{
		return GetRewardBuildingTypesArray();
	}

	public IEnumerable<int> RewardBuildingTypesIter()
	{
		int length = RewardBuildingTypesLength;
		for (int i = 0; i < length; i++)
		{
			yield return RewardBuildingTypes(i);
		}
	}

	public int[] SplineList()
	{
		return GetSplineListArray();
	}

	public IEnumerable<int> SplineListIter()
	{
		int length = SplineListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SplineList(i);
		}
	}

	public IntArray[] StarRatingConditions()
	{
		return StarRatingConditionsIter().ToArray();
	}

	public IEnumerable<IntArray> StarRatingConditionsIter()
	{
		int length = StarRatingConditionsLength;
		for (int i = 0; i < length; i++)
		{
			IntArray? intArray = StarRatingConditions(i);
			if (intArray.HasValue)
			{
				yield return intArray.Value;
			}
		}
	}

	public int[] UseBdList()
	{
		return GetUseBdListArray();
	}

	public IEnumerable<int> UseBdListIter()
	{
		int length = UseBdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return UseBdList(i);
		}
	}
}
