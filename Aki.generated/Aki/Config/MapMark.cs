using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct MapMark : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? DeliveryPropCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MarkId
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

	public int InstanceDungeonId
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

	public int MapId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RelativeDungeonId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 8;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RelativeType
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

	public int RelativeSubType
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

	public int RelativeId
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

	public int EntityConfigId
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

	public int FogHide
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

	public int ObjectType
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

	public int ShowPriority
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

	public int ShowRangeLength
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

	public int ShowCondition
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

	public int CreateOnStart
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EnableQuickTransfer
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsDisableGameplayFinishIcon
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FinishIsShow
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

	public int FogShow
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

	public string MarkTitle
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

	public string MarkDesc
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

	public string LockMarkPic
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

	public string UnlockMarkPic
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

	public string GameplayLockText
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

	public int GameplayLockJumpId
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MultiMapFloorId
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

	public int ConnetMultiMapFloorIdLength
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

	public int MultiFloorShowCondition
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

	public IntVector? MarkVector
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return default(IntVector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GravityFlip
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

	public int MapShow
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

	public float Scale
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float CornerScale
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ToBeDiscovered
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

	public int IsMonster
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

	public int TrackHudEnable
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float TrackAutoCancelDistance
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 400f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int HistoryState
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AssociatedGameplayMarksLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AreaShowTextLength
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DeliveryPropLength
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

	public bool IsDisableBtnGoto
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FirstReward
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

	public int Reward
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

	public int MarkFuncType
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TreasureChestCountTargetLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static MapMark GetRootAsMapMark(ByteBuffer _bb)
	{
		return GetRootAsMapMark(_bb, default);
	}

	public static MapMark GetRootAsMapMark(ByteBuffer _bb, MapMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public MapMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ShowRange(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShowRangeBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetShowRangeArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetMarkTitleBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetMarkTitleArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMarkDescBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetMarkDescArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLockMarkPicBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetLockMarkPicArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockMarkPicBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetUnlockMarkPicArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetGameplayLockTextBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetGameplayLockTextArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public int ConnetMultiMapFloorId(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetConnetMultiMapFloorIdBytes()
	{
		return __p.__vector_as_span<int>(54, 4);
	}

	public int[] GetConnetMultiMapFloorIdArray()
	{
		return __p.__vector_as_array<int>(54) ?? Array.Empty<int>();
	}

	public int AssociatedGameplayMarks(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAssociatedGameplayMarksBytes()
	{
		return __p.__vector_as_span<int>(78, 4);
	}

	public int[] GetAssociatedGameplayMarksArray()
	{
		return __p.__vector_as_array<int>(78) ?? Array.Empty<int>();
	}

	public string AreaShowText(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public DicIntInt? DeliveryProp(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int TreasureChestCountTarget(int j)
	{
		int num = __p.__offset(92);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTreasureChestCountTargetBytes()
	{
		return __p.__vector_as_span<int>(92, 4);
	}

	public int[] GetTreasureChestCountTargetArray()
	{
		return __p.__vector_as_array<int>(92) ?? Array.Empty<int>();
	}

	public string[] AreaShowText()
	{
		return AreaShowTextIter().ToArray();
	}

	public IEnumerable<string> AreaShowTextIter()
	{
		int length = AreaShowTextLength;
		for (int i = 0; i < length; i++)
		{
			string text = AreaShowText(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] AssociatedGameplayMarks()
	{
		return GetAssociatedGameplayMarksArray();
	}

	public IEnumerable<int> AssociatedGameplayMarksIter()
	{
		int length = AssociatedGameplayMarksLength;
		for (int i = 0; i < length; i++)
		{
			yield return AssociatedGameplayMarks(i);
		}
	}

	public int[] ConnetMultiMapFloorId()
	{
		return GetConnetMultiMapFloorIdArray();
	}

	public IEnumerable<int> ConnetMultiMapFloorIdIter()
	{
		int length = ConnetMultiMapFloorIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConnetMultiMapFloorId(i);
		}
	}

	public Dictionary<int, int> DeliveryProp()
	{
		return DeliveryPropIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> DeliveryPropIter()
	{
		int length = DeliveryPropLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = DeliveryProp(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] ShowRange()
	{
		return GetShowRangeArray();
	}

	public IEnumerable<int> ShowRangeIter()
	{
		int length = ShowRangeLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShowRange(i);
		}
	}

	public int[] TreasureChestCountTarget()
	{
		return GetTreasureChestCountTargetArray();
	}

	public IEnumerable<int> TreasureChestCountTargetIter()
	{
		int length = TreasureChestCountTargetLength;
		for (int i = 0; i < length; i++)
		{
			yield return TreasureChestCountTarget(i);
		}
	}

	public int? GetDeliveryProp(int key)
	{
		EnsureDeliveryPropCacheIfNeeded();
		if (!DeliveryPropCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureDeliveryPropCacheIfNeeded()
	{
		if (DeliveryPropCache == null)
		{
			DeliveryPropCache = DeliveryPropIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetDeliveryPropFrozenDict()
	{
		EnsureDeliveryPropCacheIfNeeded();
		return DeliveryPropCache;
	}
}
