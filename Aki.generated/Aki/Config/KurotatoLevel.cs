using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct KurotatoLevel : IFlatbufferObject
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

	public int Difficulty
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

	public int SecondGroup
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

	public int InstId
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

	public int LevelGroup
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

	public int SortId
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

	public int PerId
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

	public int CharactersLength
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

	public int RecommendCharactersLength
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

	public int SaveWaveIdsLength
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

	public int TargetWaveIdsLength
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

	public int UnlockCharactersLength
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

	public int UnLockedItemsLength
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

	public int UnLockedWeaponsLength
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

	public string Icon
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

	public string Name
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

	public string Picture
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

	public string Number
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

	public int SpawnPointsLength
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

	public string LevelRange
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

	public string DetailDesc
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DetailDescParamsLength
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

	public int TargetDescLength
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

	public int TotalWave
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BoundCenterLength
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float BoundRadius
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static KurotatoLevel GetRootAsKurotatoLevel(ByteBuffer _bb)
	{
		return GetRootAsKurotatoLevel(_bb, default);
	}

	public static KurotatoLevel GetRootAsKurotatoLevel(ByteBuffer _bb, KurotatoLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public KurotatoLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Characters(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCharactersBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetCharactersArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int RecommendCharacters(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendCharactersBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetRecommendCharactersArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public int SaveWaveIds(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSaveWaveIdsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetSaveWaveIdsArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public int TargetWaveIds(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetWaveIdsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetTargetWaveIdsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public int UnlockCharacters(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnlockCharactersBytes()
	{
		return __p.__vector_as_span<int>(28, 4);
	}

	public int[] GetUnlockCharactersArray()
	{
		return __p.__vector_as_array<int>(28) ?? Array.Empty<int>();
	}

	public int UnLockedItems(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnLockedItemsBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetUnLockedItemsArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int UnLockedWeapons(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetUnLockedWeaponsBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetUnLockedWeaponsArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPictureBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetPictureArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNumberBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetNumberArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public int SpawnPoints(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpawnPointsBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetSpawnPointsArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public Span<byte> GetLevelRangeBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetLevelRangeArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDetailDescBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetDetailDescArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public string DetailDescParams(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string TargetDesc(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public float BoundCenter(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetBoundCenterBytes()
	{
		return __p.__vector_as_span<float>(54, 4);
	}

	public float[] GetBoundCenterArray()
	{
		return __p.__vector_as_array<float>(54) ?? Array.Empty<float>();
	}

	public float[] BoundCenter()
	{
		return GetBoundCenterArray();
	}

	public IEnumerable<float> BoundCenterIter()
	{
		int length = BoundCenterLength;
		for (int i = 0; i < length; i++)
		{
			yield return BoundCenter(i);
		}
	}

	public int[] Characters()
	{
		return GetCharactersArray();
	}

	public IEnumerable<int> CharactersIter()
	{
		int length = CharactersLength;
		for (int i = 0; i < length; i++)
		{
			yield return Characters(i);
		}
	}

	public string[] DetailDescParams()
	{
		return DetailDescParamsIter().ToArray();
	}

	public IEnumerable<string> DetailDescParamsIter()
	{
		int length = DetailDescParamsLength;
		for (int i = 0; i < length; i++)
		{
			string text = DetailDescParams(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] RecommendCharacters()
	{
		return GetRecommendCharactersArray();
	}

	public IEnumerable<int> RecommendCharactersIter()
	{
		int length = RecommendCharactersLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendCharacters(i);
		}
	}

	public int[] SaveWaveIds()
	{
		return GetSaveWaveIdsArray();
	}

	public IEnumerable<int> SaveWaveIdsIter()
	{
		int length = SaveWaveIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SaveWaveIds(i);
		}
	}

	public int[] SpawnPoints()
	{
		return GetSpawnPointsArray();
	}

	public IEnumerable<int> SpawnPointsIter()
	{
		int length = SpawnPointsLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpawnPoints(i);
		}
	}

	public string[] TargetDesc()
	{
		return TargetDescIter().ToArray();
	}

	public IEnumerable<string> TargetDescIter()
	{
		int length = TargetDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = TargetDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TargetWaveIds()
	{
		return GetTargetWaveIdsArray();
	}

	public IEnumerable<int> TargetWaveIdsIter()
	{
		int length = TargetWaveIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TargetWaveIds(i);
		}
	}

	public int[] UnLockedItems()
	{
		return GetUnLockedItemsArray();
	}

	public IEnumerable<int> UnLockedItemsIter()
	{
		int length = UnLockedItemsLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnLockedItems(i);
		}
	}

	public int[] UnLockedWeapons()
	{
		return GetUnLockedWeaponsArray();
	}

	public IEnumerable<int> UnLockedWeaponsIter()
	{
		int length = UnLockedWeaponsLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnLockedWeapons(i);
		}
	}

	public int[] UnlockCharacters()
	{
		return GetUnlockCharactersArray();
	}

	public IEnumerable<int> UnlockCharactersIter()
	{
		int length = UnlockCharactersLength;
		for (int i = 0; i < length; i++)
		{
			yield return UnlockCharacters(i);
		}
	}
}
