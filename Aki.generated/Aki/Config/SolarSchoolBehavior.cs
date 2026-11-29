using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct SolarSchoolBehavior : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? AttrLowerCache;

	private FrozenDictionary<int, int>? AttrRequireCache;

	private FrozenDictionary<int, int>? AttrUpperCache;

	private FrozenDictionary<int, int>? AttrWeightCache;

	private FrozenDictionary<int, int>? FailAttrChangeCache;

	private FrozenDictionary<int, int>? SucAttrChangeCache;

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

	public int BehaviorId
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

	public int BehaviorType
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

	public int Category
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

	public int Level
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

	public int ShowConditionGroupId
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

	public int ExecuteConditionGroupId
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

	public int Location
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

	public int RoleId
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

	public int AvailableTimeSlotLength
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

	public int AttrLowerLength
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

	public int AttrUpperLength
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

	public int AttrWeightLength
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

	public int SucAttrChangeLength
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

	public int FailAttrChangeLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RewardSuccess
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

	public int RewardFail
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

	public int RewardFinish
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

	public int RequireCount
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsWorkDay
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsRecommend
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FirstAction
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PreActionListLength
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

	public string OptionIcon
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AttrRequireLength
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

	public int FinishCount
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BindRoleId
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StarLevel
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

	public int DeliverEntry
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

	public int OccupyDayOfWeekLength
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AppearDay
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AcceptDeadline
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

	public int FinishValidWeek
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

	public int FinishDeadline
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowInMap
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int AcceptAction
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FailAction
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

	public int FinishAction
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InviteAction
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string OccupyText
	{
		get
		{
			int num = __p.__offset(84);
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
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TargetText
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DescText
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

	public string ShortDescText
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ExcuteDescText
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

	public bool NeedSucShow
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string BehaviourIcon
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OccupyIcon
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineResMale
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineResFemale
	{
		get
		{
			int num = __p.__offset(104);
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

	public static SolarSchoolBehavior GetRootAsSolarSchoolBehavior(ByteBuffer _bb)
	{
		return GetRootAsSolarSchoolBehavior(_bb, default);
	}

	public static SolarSchoolBehavior GetRootAsSolarSchoolBehavior(ByteBuffer _bb, SolarSchoolBehavior obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public SolarSchoolBehavior __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AvailableTimeSlot(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAvailableTimeSlotBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetAvailableTimeSlotArray()
	{
		return __p.__vector_as_array<int>(24) ?? Array.Empty<int>();
	}

	public DicIntInt? AttrLower(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? AttrUpper(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? AttrWeight(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? SucAttrChange(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? FailAttrChange(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PreActionList(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPreActionListBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetPreActionListArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public Span<byte> GetOptionIconBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetOptionIconArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public DicIntInt? AttrRequire(int j)
	{
		int num = __p.__offset(54);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int OccupyDayOfWeek(int j)
	{
		int num = __p.__offset(64);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOccupyDayOfWeekBytes()
	{
		return __p.__vector_as_span<int>(64, 4);
	}

	public int[] GetOccupyDayOfWeekArray()
	{
		return __p.__vector_as_array<int>(64) ?? Array.Empty<int>();
	}

	public Span<byte> GetOccupyTextBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetOccupyTextArray()
	{
		return __p.__vector_as_array<byte>(84) ?? Array.Empty<byte>();
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(86) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTargetTextBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetTargetTextArray()
	{
		return __p.__vector_as_array<byte>(88) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescTextBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetDescTextArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShortDescTextBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetShortDescTextArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetExcuteDescTextBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetExcuteDescTextArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBehaviourIconBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetBehaviourIconArray()
	{
		return __p.__vector_as_array<byte>(98) ?? Array.Empty<byte>();
	}

	public Span<byte> GetOccupyIconBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetOccupyIconArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineResMaleBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetSpineResMaleArray()
	{
		return __p.__vector_as_array<byte>(102) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineResFemaleBytes()
	{
		return __p.__vector_as_span<byte>(104, 1);
	}

	public byte[] GetSpineResFemaleArray()
	{
		return __p.__vector_as_array<byte>(104) ?? Array.Empty<byte>();
	}

	public Dictionary<int, int> AttrLower()
	{
		return AttrLowerIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AttrLowerIter()
	{
		int length = AttrLowerLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AttrLower(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> AttrRequire()
	{
		return AttrRequireIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AttrRequireIter()
	{
		int length = AttrRequireLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AttrRequire(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> AttrUpper()
	{
		return AttrUpperIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AttrUpperIter()
	{
		int length = AttrUpperLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AttrUpper(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public Dictionary<int, int> AttrWeight()
	{
		return AttrWeightIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> AttrWeightIter()
	{
		int length = AttrWeightLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = AttrWeight(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] AvailableTimeSlot()
	{
		return GetAvailableTimeSlotArray();
	}

	public IEnumerable<int> AvailableTimeSlotIter()
	{
		int length = AvailableTimeSlotLength;
		for (int i = 0; i < length; i++)
		{
			yield return AvailableTimeSlot(i);
		}
	}

	public Dictionary<int, int> FailAttrChange()
	{
		return FailAttrChangeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> FailAttrChangeIter()
	{
		int length = FailAttrChangeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = FailAttrChange(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] OccupyDayOfWeek()
	{
		return GetOccupyDayOfWeekArray();
	}

	public IEnumerable<int> OccupyDayOfWeekIter()
	{
		int length = OccupyDayOfWeekLength;
		for (int i = 0; i < length; i++)
		{
			yield return OccupyDayOfWeek(i);
		}
	}

	public int[] PreActionList()
	{
		return GetPreActionListArray();
	}

	public IEnumerable<int> PreActionListIter()
	{
		int length = PreActionListLength;
		for (int i = 0; i < length; i++)
		{
			yield return PreActionList(i);
		}
	}

	public Dictionary<int, int> SucAttrChange()
	{
		return SucAttrChangeIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> SucAttrChangeIter()
	{
		int length = SucAttrChangeLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = SucAttrChange(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int? GetAttrLower(int key)
	{
		EnsureAttrLowerCacheIfNeeded();
		if (!AttrLowerCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetAttrRequire(int key)
	{
		EnsureAttrRequireCacheIfNeeded();
		if (!AttrRequireCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetAttrUpper(int key)
	{
		EnsureAttrUpperCacheIfNeeded();
		if (!AttrUpperCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetAttrWeight(int key)
	{
		EnsureAttrWeightCacheIfNeeded();
		if (!AttrWeightCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetFailAttrChange(int key)
	{
		EnsureFailAttrChangeCacheIfNeeded();
		if (!FailAttrChangeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetSucAttrChange(int key)
	{
		EnsureSucAttrChangeCacheIfNeeded();
		if (!SucAttrChangeCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	private void EnsureAttrLowerCacheIfNeeded()
	{
		if (AttrLowerCache == null)
		{
			AttrLowerCache = AttrLowerIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureAttrRequireCacheIfNeeded()
	{
		if (AttrRequireCache == null)
		{
			AttrRequireCache = AttrRequireIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureAttrUpperCacheIfNeeded()
	{
		if (AttrUpperCache == null)
		{
			AttrUpperCache = AttrUpperIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureAttrWeightCacheIfNeeded()
	{
		if (AttrWeightCache == null)
		{
			AttrWeightCache = AttrWeightIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureFailAttrChangeCacheIfNeeded()
	{
		if (FailAttrChangeCache == null)
		{
			FailAttrChangeCache = FailAttrChangeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSucAttrChangeCacheIfNeeded()
	{
		if (SucAttrChangeCache == null)
		{
			SucAttrChangeCache = SucAttrChangeIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetAttrLowerFrozenDict()
	{
		EnsureAttrLowerCacheIfNeeded();
		return AttrLowerCache;
	}

	public FrozenDictionary<int, int> GetAttrRequireFrozenDict()
	{
		EnsureAttrRequireCacheIfNeeded();
		return AttrRequireCache;
	}

	public FrozenDictionary<int, int> GetAttrUpperFrozenDict()
	{
		EnsureAttrUpperCacheIfNeeded();
		return AttrUpperCache;
	}

	public FrozenDictionary<int, int> GetAttrWeightFrozenDict()
	{
		EnsureAttrWeightCacheIfNeeded();
		return AttrWeightCache;
	}

	public FrozenDictionary<int, int> GetFailAttrChangeFrozenDict()
	{
		EnsureFailAttrChangeCacheIfNeeded();
		return FailAttrChangeCache;
	}

	public FrozenDictionary<int, int> GetSucAttrChangeFrozenDict()
	{
		EnsureSucAttrChangeCacheIfNeeded();
		return SucAttrChangeCache;
	}
}
