using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Area;

[Model(0)]
public class AreaModel : ModelBase
{
	public enum EAreaDangerLevel
	{
		High,
		Mid,
		Normal
	}

	private const int DEFAULT_AREA_ID = 1;

	private const int MAX_FATHER_DEPTH = 50;

	private Nullable CurAreaInfo;

	private string CurAreaDisplayNameId = "";

	private readonly Dictionary<int, TsTriggerVolume> Areas = new Dictionary<int, TsTriggerVolume>();

	private readonly Dictionary<int, HashSet<TsTriggerVolume>> ActiveOverlappingVolumes = new Dictionary<int, HashSet<TsTriggerVolume>>();

	private readonly List<int> ActiveOverlappingAreaOrder = new List<int>();

	private readonly Dictionary<int, int> PendingLeavingAreaCounts = new Dictionary<int, int>();

	private readonly Dictionary<int, int> FatherDepthCache = new Dictionary<int, int>();

	private readonly Dictionary<int, bool> AreaStates = new Dictionary<int, bool>();

	private readonly Dictionary<int, int> TipsLastShowTime = new Dictionary<int, int>();

	private int TipsShowCd;

	private readonly HashSet<int> StreamingBlockedAreas = new HashSet<int>();

	private bool EnableAreaNamePrompt = true;

	private bool IsWorldActive;

	private bool HasPrimaryAreaForCurrentWorld;

	private readonly List<int> TempRealTimeLoadAreaIds = new List<int>();

	private static AreaModel? _Instance;

	public string? AreaName
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (CurAreaInfo.HasValue)
			{
				AreaConfig instance = AreaConfig.Instance;
				Area value = CurAreaInfo.Value;
				return instance.GetAreaLocalName(value.Title);
			}
			return null;
		}
	}

	public string? AreaHintName
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			if (!CurAreaInfo.HasValue)
			{
				return null;
			}
			if (string.IsNullOrEmpty(CurAreaDisplayNameId))
			{
				Log instance = Log.Instance;
				Area value = CurAreaInfo.Value;
				(string, object) reference = ("区域id", value.AreaId);
				instance.Error((ELogModule)137, (ELogAuthor)7, "[区域.xlsx]当前需要显示的区域提示没有配置对应文本", new ReadOnlySpan<(string, object)>(in reference));
				return null;
			}
			return AreaConfig.Instance.GetAreaLocalName(CurAreaDisplayNameId);
		}
	}

	public Nullable AreaInfo => CurAreaInfo;

	public bool IsRealTimeLoadEntity { get; private set; }

	public Dictionary<int, TsTriggerVolume> AllAreas => Areas;

	public IReadOnlyList<int> OverlappingAreaIds => ActiveOverlappingAreaOrder;

	public static AreaModel Instance => _Instance;

	protected override bool OnInit()
	{
		SetAreaInfo(1);
		TipsShowCd = ConfigCommonParamById.GetIntConfig("AreaTipsShowCd").GetValueOrDefault();
		return true;
	}

	protected override bool OnClear()
	{
		AreaStates.Clear();
		Areas.Clear();
		ClearOverlappingAreas();
		FatherDepthCache.Clear();
		TipsLastShowTime.Clear();
		StreamingBlockedAreas.Clear();
		IsWorldActive = false;
		IsRealTimeLoadEntity = false;
		HasPrimaryAreaForCurrentWorld = false;
		TempRealTimeLoadAreaIds.Clear();
		return true;
	}

	public void SetEnableAreaNamePrompt(bool disable)
	{
		EnableAreaNamePrompt = !disable;
	}

	public bool IsInOverlappingArea(int areaId)
	{
		return ActiveOverlappingVolumes.ContainsKey(areaId);
	}

	public bool EnterOverlappingArea(int areaId, TsTriggerVolume volume)
	{
		if (areaId == 0)
		{
			return false;
		}
		if (!ActiveOverlappingVolumes.TryGetValue(areaId, out HashSet<TsTriggerVolume> value))
		{
			value = new HashSet<TsTriggerVolume>();
			ActiveOverlappingVolumes[areaId] = value;
		}
		bool flag = value.Count == 0;
		value.Add(volume);
		if (flag)
		{
			if (!ActiveOverlappingAreaOrder.Contains(areaId))
			{
				ActiveOverlappingAreaOrder.Add(areaId);
			}
			TryRefreshRealTimeLoadEntity();
			return true;
		}
		return false;
	}

	public bool LeaveOverlappingArea(int areaId, TsTriggerVolume volume)
	{
		if (areaId == 0)
		{
			return false;
		}
		if (!ActiveOverlappingVolumes.TryGetValue(areaId, out HashSet<TsTriggerVolume> value))
		{
			return false;
		}
		value.Remove(volume);
		if (value.Count > 0)
		{
			return false;
		}
		ActiveOverlappingVolumes.Remove(areaId);
		ActiveOverlappingAreaOrder.Remove(areaId);
		TryRefreshRealTimeLoadEntity();
		return true;
	}

	public bool ForceLeaveOverlappingArea(int areaId)
	{
		if (areaId == 0)
		{
			return false;
		}
		bool flag = ActiveOverlappingVolumes.Remove(areaId);
		ActiveOverlappingAreaOrder.Remove(areaId);
		if (flag)
		{
			TryRefreshRealTimeLoadEntity();
		}
		return flag;
	}

	public void OnWorldDoneRealTimeLoadEntity()
	{
		IsWorldActive = true;
		RefreshRealTimeLoadEntityState();
	}

	public void MarkCurrentWorldPrimaryAreaReady()
	{
		HasPrimaryAreaForCurrentWorld = true;
	}

	public void TryRefreshRealTimeLoadEntity()
	{
		if (IsWorldActive)
		{
			RefreshRealTimeLoadEntityState();
		}
	}

	public void RefreshRealTimeLoadEntityState()
	{
		bool isRealTimeLoadEntity = ComputeRealTimeLoadEntityState();
		ApplyRealTimeLoadEntityState(isRealTimeLoadEntity);
	}

	public void ResetRealTimeLoadEntityState()
	{
		IsWorldActive = false;
		HasPrimaryAreaForCurrentWorld = false;
		ApplyRealTimeLoadEntityState(isRealTimeLoadEntity: false);
	}

	private bool ComputeRealTimeLoadEntityState()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		AreaConfig instance = AreaConfig.Instance;
		if (instance != null)
		{
			if (HasPrimaryAreaForCurrentWorld)
			{
				GetExpandedActiveAreaIds(TempRealTimeLoadAreaIds);
				for (int i = 0; i < TempRealTimeLoadAreaIds.Count; i++)
				{
					Nullable areaInfo = instance.GetAreaInfo(TempRealTimeLoadAreaIds[i]);
					if (areaInfo.HasValue)
					{
						Area value = areaInfo.Value;
						if (value.IsRealTimeLoadEntity)
						{
							return true;
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < ActiveOverlappingAreaOrder.Count; j++)
				{
					if (IsAreaOrAncestorRealTimeLoadEntity(ActiveOverlappingAreaOrder[j], instance))
					{
						return true;
					}
				}
			}
		}
		Nullable val = GameModeModel.Instance?.InstanceDungeon;
		if (val.HasValue)
		{
			InstanceDungeon value2 = val.Value;
			return value2.IsRealTimeLoadEntity;
		}
		return false;
	}

	private bool IsAreaOrAncestorRealTimeLoadEntity(int startAreaId, AreaConfig areaConfig)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		int num = startAreaId;
		int num2 = 0;
		while (num != 0 && num2 < 50)
		{
			Nullable areaInfo = areaConfig.GetAreaInfo(num);
			if (!areaInfo.HasValue)
			{
				break;
			}
			Area value = areaInfo.Value;
			if (value.IsRealTimeLoadEntity)
			{
				return true;
			}
			value = areaInfo.Value;
			int father = value.Father;
			if (father == num)
			{
				break;
			}
			num = father;
			num2++;
		}
		return false;
	}

	private void ApplyRealTimeLoadEntityState(bool isRealTimeLoadEntity)
	{
		if (IsRealTimeLoadEntity != isRealTimeLoadEntity)
		{
			IsRealTimeLoadEntity = isRealTimeLoadEntity;
			EventSystem.Instance.Emit(EEventName.OnRealTimeLoadEntityChanged, isRealTimeLoadEntity);
		}
	}

	public void MarkPendingLeavingArea(int areaId)
	{
		if (areaId != 0)
		{
			PendingLeavingAreaCounts.TryGetValue(areaId, out var value);
			PendingLeavingAreaCounts[areaId] = value + 1;
			if (value == 0)
			{
				TryRefreshRealTimeLoadEntity();
			}
		}
	}

	public void ClearPendingLeavingArea(int areaId)
	{
		if (PendingLeavingAreaCounts.TryGetValue(areaId, out var value))
		{
			if (value <= 1)
			{
				PendingLeavingAreaCounts.Remove(areaId);
			}
			else
			{
				PendingLeavingAreaCounts[areaId] = value - 1;
			}
		}
	}

	public void ClearOverlappingAreas()
	{
		ActiveOverlappingVolumes.Clear();
		ActiveOverlappingAreaOrder.Clear();
		PendingLeavingAreaCounts.Clear();
	}

	private int GetFatherDepth(int areaId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (areaId == 0)
		{
			return 0;
		}
		if (FatherDepthCache.TryGetValue(areaId, out var value))
		{
			return value;
		}
		AreaConfig instance = AreaConfig.Instance;
		if (instance == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = areaId;
		HashSet<int> hashSet = new HashSet<int>();
		while (num2 != 0 && num < 50 && hashSet.Add(num2))
		{
			num++;
			Nullable areaInfo = instance.GetAreaInfo(num2);
			int num3;
			if (!areaInfo.HasValue)
			{
				num3 = 0;
			}
			else
			{
				Area valueOrDefault = areaInfo.GetValueOrDefault();
				num3 = valueOrDefault.Father;
			}
			int num4 = num3;
			if (num4 == num2)
			{
				break;
			}
			num2 = num4;
		}
		FatherDepthCache[areaId] = num;
		return num;
	}

	public void GetExpandedActiveAreaIds(List<int> outExpandedAreaIds)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		outExpandedAreaIds.Clear();
		ref Nullable curAreaInfo = ref CurAreaInfo;
		int num;
		Area valueOrDefault;
		if (!curAreaInfo.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = curAreaInfo.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int num2 = num;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		for (int i = 0; i < ActiveOverlappingAreaOrder.Count; i++)
		{
			int num3 = ActiveOverlappingAreaOrder[i];
			if (num3 != 0 && !dictionary.ContainsKey(num3))
			{
				dictionary[num3] = i;
				list.Add(num3);
			}
		}
		if (num2 != 0 && !PendingLeavingAreaCounts.ContainsKey(num2) && !dictionary.ContainsKey(num2))
		{
			dictionary[num2] = -1;
			list.Add(num2);
		}
		if (list.Count == 0)
		{
			return;
		}
		AreaConfig instance = AreaConfig.Instance;
		HashSet<int> hashSet = new HashSet<int>();
		for (int j = 0; j < list.Count; j++)
		{
			int num4 = list[j];
			int num5 = 0;
			while (num4 != 0 && num5 < 50 && hashSet.Add(num4))
			{
				Nullable val = instance?.GetAreaInfo(num4);
				int num6;
				if (!val.HasValue)
				{
					num6 = 0;
				}
				else
				{
					valueOrDefault = val.GetValueOrDefault();
					num6 = valueOrDefault.Father;
				}
				int num7 = num6;
				if (num7 == num4)
				{
					break;
				}
				num4 = num7;
				num5++;
			}
		}
		List<(int, int, bool, int, bool)> list2 = new List<(int, int, bool, int, bool)>(hashSet.Count);
		foreach (int item in hashSet)
		{
			bool flag = dictionary.TryGetValue(item, out var value);
			list2.Add((item, GetFatherDepth(item), flag, flag ? value : int.MinValue, item == num2));
		}
		list2.Sort(((int AreaId, int FatherDepth, bool IsDirectActive, int EnterOrder, bool IsPrimary) a, (int AreaId, int FatherDepth, bool IsDirectActive, int EnterOrder, bool IsPrimary) b) =>
		{
			int num9 = b.FatherDepth.CompareTo(a.FatherDepth);
			if (num9 != 0)
			{
				return num9;
			}
			int num10 = b.IsDirectActive.CompareTo(a.IsDirectActive);
			if (num10 != 0)
			{
				return num10;
			}
			int num11 = b.EnterOrder.CompareTo(a.EnterOrder);
			if (num11 != 0)
			{
				return num11;
			}
			int num12 = b.IsPrimary.CompareTo(a.IsPrimary);
			return (num12 != 0) ? num12 : b.AreaId.CompareTo(a.AreaId);
		});
		for (int num8 = 0; num8 < list2.Count; num8++)
		{
			outExpandedAreaIds.Add(list2[num8].Item1);
		}
	}

	public int GetCurrentAreaId(EAreaLevel? areaLevel = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetAreaId(CurAreaInfo.Value, areaLevel);
	}

	public int GetAreaId(Area targetAreaInfo, EAreaLevel? areaLevel = null)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!areaLevel.HasValue)
		{
			return targetAreaInfo.AreaId;
		}
		AreaConfig instance = AreaConfig.Instance;
		int num = targetAreaInfo.AreaId;
		Nullable areaInfo = instance.GetAreaInfo(num);
		while (areaInfo.HasValue)
		{
			Area value = areaInfo.Value;
			if (value.Level == (int)areaLevel.Value)
			{
				break;
			}
			value = areaInfo.Value;
			num = value.Father;
			areaInfo = instance.GetAreaInfo(num);
		}
		return num;
	}

	public List<int> GetAllAreaIdInheritable(Area targetAreaInfo)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		list.Add(targetAreaInfo.AreaId);
		AreaConfig instance = AreaConfig.Instance;
		int num = targetAreaInfo.Father;
		Nullable val = ((num == 0) ? ((Nullable)null) : instance.GetAreaInfo(num));
		while (num != 0 && val.HasValue)
		{
			list.Add(num);
			Area value = val.Value;
			int father = value.Father;
			if (num == father || father == 0)
			{
				break;
			}
			num = father;
			val = instance.GetAreaInfo(num);
		}
		return list;
	}

	public List<int> GetAllAreaIdInheritableById(int targetAreaId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		AreaConfig instance = AreaConfig.Instance;
		Nullable areaInfo = instance.GetAreaInfo(targetAreaId);
		if (!areaInfo.HasValue)
		{
			return list;
		}
		list.Add(targetAreaId);
		Area value = areaInfo.Value;
		int num = value.Father;
		Nullable val = ((num == 0) ? ((Nullable)null) : instance.GetAreaInfo(num));
		while (num != 0 && val.HasValue)
		{
			list.Add(num);
			value = val.Value;
			int father = value.Father;
			if (num == father || father == 0)
			{
				break;
			}
			num = father;
			val = instance.GetAreaInfo(num);
		}
		return list;
	}

	public void SetAreaInfo(int areaId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (areaId == 0)
		{
			return;
		}
		if (CurAreaInfo.HasValue)
		{
			Area value = CurAreaInfo.Value;
			if (value.Level == 2)
			{
				MapModel instance = MapModel.Instance;
				value = CurAreaInfo.Value;
				instance.LastHighLevelArea = value.AreaId;
			}
		}
		CurAreaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		PlayerInfoModel.Instance?.SetNumberPropById(EPlayerInfoNumber.AreaId, areaId);
		TryRefreshRealTimeLoadEntity();
	}

	public void SetAreaName(int areaId, bool timerIgnore = false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable curAreaInfo = ref CurAreaInfo;
		int? num;
		Area val;
		if (!curAreaInfo.HasValue)
		{
			num = null;
		}
		else
		{
			val = curAreaInfo.GetValueOrDefault();
			num = val.AreaId;
		}
		int? p = num;
		SetAreaInfo(areaId);
		val = CurAreaInfo.Value;
		if (val.Tips == 0)
		{
			EventSystem.Instance.Emit(EEventName.ChangeArea, p, areaId);
			return;
		}
		val = CurAreaInfo.Value;
		CurAreaDisplayNameId = val.Title;
		TipsLastShowTime.TryGetValue(areaId, out var value);
		if (((!TipsLastShowTime.ContainsKey(areaId) | timerIgnore) || Time.Instance.PlayerTime - (double)value > (double)TipsShowCd) && EnableAreaNamePrompt)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.AreaView))
			{
				EventSystem.Instance.Emit(EEventName.UpdateAreaView);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.AreaView);
			}
			TipsLastShowTime[areaId] = (int)Time.Instance.PlayerTime;
		}
		EventSystem.Instance.Emit(EEventName.ChangeArea, p, areaId);
	}

	public void AddArea(int inAreaId, TsTriggerVolume inArea)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (Areas.ContainsKey(inAreaId))
		{
			return;
		}
		if (StreamingBlockedAreas.Contains(inAreaId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			ref Nullable curAreaInfo = ref CurAreaInfo;
			int? num;
			if (!curAreaInfo.HasValue)
			{
				num = null;
			}
			else
			{
				Area valueOrDefault = curAreaInfo.GetValueOrDefault();
				num = valueOrDefault.AreaId;
			}
			reference = ("CurAreaId", num);
			buffer[1] = ("BlockedAreaId", inAreaId);
			buffer[2] = ("StreamingBlockedAreas", StreamingBlockedAreas);
			instance.Error((ELogModule)137, (ELogAuthor)73, "传送时应该完成流送的Volume加载完成并触发BeginPlay", (ReadOnlySpan<(string, object)>)buffer);
			StreamingBlockedAreas.Remove(inAreaId);
		}
		Areas[inAreaId] = inArea;
	}

	public void AddWatchArea(int inAreaId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		ref(string, object) reference = ref buffer[0];
		ref Nullable curAreaInfo = ref CurAreaInfo;
		int? num;
		if (!curAreaInfo.HasValue)
		{
			num = null;
		}
		else
		{
			Area valueOrDefault = curAreaInfo.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		reference = ("CurAreaId", num);
		buffer[1] = ("BlockedAreaId", inAreaId);
		buffer[2] = ("StreamingBlockedAreas", StreamingBlockedAreas);
		instance.Error((ELogModule)137, (ELogAuthor)73, "传送时应该完成流送的Volume实际上没有加载出来", (ReadOnlySpan<(string, object)>)buffer);
		StreamingBlockedAreas.Add(inAreaId);
	}

	public TsTriggerVolume? GetArea(int inAreaId)
	{
		Areas.TryGetValue(inAreaId, out TsTriggerVolume value);
		return value;
	}

	public void RemoveArea(int inAreaId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Areas.Remove(inAreaId);
		if (StreamingBlockedAreas.Contains(inAreaId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			ref Nullable curAreaInfo = ref CurAreaInfo;
			int? num;
			if (!curAreaInfo.HasValue)
			{
				num = null;
			}
			else
			{
				Area valueOrDefault = curAreaInfo.GetValueOrDefault();
				num = valueOrDefault.AreaId;
			}
			reference = ("CurAreaId", num);
			buffer[1] = ("BlockedAreaId", inAreaId);
			buffer[2] = ("StreamingBlockedAreas", StreamingBlockedAreas);
			instance.Error((ELogModule)137, (ELogAuthor)73, "传送时应该完成流送的Volume触发了EndPlay", (ReadOnlySpan<(string, object)>)buffer);
			StreamingBlockedAreas.Remove(inAreaId);
		}
	}

	public bool? GetAreaState(int inAreaId)
	{
		if (AreaStates.TryGetValue(inAreaId, out var value))
		{
			return value;
		}
		return null;
	}

	public void ToggleAreaState(int inAreaId, bool inEnable)
	{
		TsTriggerVolume tsTriggerVolume = (Areas.TryGetValue(inAreaId, out TsTriggerVolume value) ? value : null);
		if ((AreaStates.TryGetValue(inAreaId, out var value2) ? new bool?(value2) : ((bool?)null)) != inEnable)
		{
			AreaStates[inAreaId] = inEnable;
			tsTriggerVolume?.ToggleArea(inEnable);
		}
	}

	public void InitAreaStates(IReadOnlyList<Area> defaultAreaInfos, IReadOnlyList<SceneAreaState> modifiedAreaStates)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		AreaStates.Clear();
		foreach (Area defaultAreaInfo in defaultAreaInfos)
		{
			Area current = defaultAreaInfo;
			AreaStates[current.AreaId] = current.IsInitActived;
		}
		foreach (SceneAreaState modifiedAreaState in modifiedAreaStates)
		{
			AreaStates[modifiedAreaState.AreaId] = modifiedAreaState.State;
		}
	}

	public void InitArea(IReadOnlyList<SceneAreaState> initModifiedAreaStates)
	{
		List<Area> defaultAreaInfos = AreaConfig.Instance.GetAllAreaInfo() ?? new List<Area>();
		InitAreaStates(defaultAreaInfos, initModifiedAreaStates);
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.AreaId);
		if (numberPropById.HasValue && numberPropById.GetValueOrDefault() != 0)
		{
			AreaController.Instance.EnterAreaRequest(1, numberPropById.Value, ensureChange: false, "AreaModel.InitArea");
		}
	}

	public IReadOnlyDictionary<int, bool> GetAreaStates()
	{
		return AreaStates;
	}

	public int? GetAreaCountryId()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!CurAreaInfo.HasValue)
		{
			Log.Instance.Error((ELogModule)137, (ELogAuthor)10, "区域数据为空", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Area value = CurAreaInfo.Value;
		if (value.CountryId == 0)
		{
			Log instance = Log.Instance;
			value = CurAreaInfo.Value;
			(string, object) reference = ("区域id", value.AreaId);
			instance.Error((ELogModule)137, (ELogAuthor)10, "[区域.xlsx]当前区域没有配置所属国家id", new ReadOnlySpan<(string, object)>(in reference));
			return null;
		}
		value = CurAreaInfo.Value;
		return value.CountryId;
	}

	public EAreaDangerLevel GetAreaDangerLevel()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		int num = 0;
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (num < roleInstance.GetLevelData().GetLevel())
			{
				num = roleInstance.GetLevelData().GetLevel();
			}
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("HighDangerLevelOffset");
		int? intConfig2 = ConfigCommonParamById.GetIntConfig("MidDangerLevelOffset");
		int? num2 = null;
		if (CurAreaInfo.HasValue)
		{
			Area value = CurAreaInfo.Value;
			int? worldMonsterLevelMax = value.GetWorldMonsterLevelMax(WorldLevelModel.Instance.CurWorldLevel);
			if (worldMonsterLevelMax.HasValue)
			{
				int valueOrDefault = worldMonsterLevelMax.GetValueOrDefault();
				num2 = valueOrDefault;
			}
		}
		if (num2.HasValue && num2 != 0)
		{
			int num3 = num - num2.Value;
			if (num3 < intConfig2.Value && num3 >= intConfig.Value)
			{
				return EAreaDangerLevel.Mid;
			}
			if (num3 < intConfig.Value)
			{
				return EAreaDangerLevel.High;
			}
		}
		return EAreaDangerLevel.Normal;
	}

	public string GetAreaDangerText(EAreaDangerLevel dangerLevel)
	{
		return dangerLevel switch
		{
			EAreaDangerLevel.High => TextConfig.Instance.GetTextById("AreaHighDangerText"), 
			EAreaDangerLevel.Mid => TextConfig.Instance.GetTextById("AreaHighMidText"), 
			_ => "", 
		};
	}

	public bool IsExistRecommendPlayPoint()
	{
		return GetCurrentExploreAreaData()?.IsShowRecommendPlayPoint() ?? false;
	}

	public ExploreAreaData? GetCurrentExploreAreaData()
	{
		int worldMapLevelOneAreaId = MapUtil.GetWorldMapLevelOneAreaId();
		return ExploreProgressModel.Instance.GetExploreAreaData(worldMapLevelOneAreaId);
	}

	public string GetDebugString()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		Nullable areaInfo = AreaInfo;
		int? num;
		Area valueOrDefault;
		if (!areaInfo.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = areaInfo.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int? num2 = num;
		text += $"当前区域:{num2}\n";
		string text2 = text;
		areaInfo = AreaInfo;
		object obj;
		if (!areaInfo.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = areaInfo.GetValueOrDefault();
			obj = valueOrDefault.AreaName;
		}
		text = text2 + "\t关联区块:" + (string?)obj + "\n";
		while (num2.HasValue && num2.GetValueOrDefault() > 0)
		{
			num2 = AreaConfig.Instance.GetParentAreaId(num2.Value);
			int? num3 = num2;
			if (!num3.HasValue || num3.GetValueOrDefault() <= 0)
			{
				break;
			}
			text += $"父级区域:{num2}\n";
			string text3 = text;
			areaInfo = AreaConfig.Instance.GetAreaInfo(num2.Value);
			object obj2;
			if (!areaInfo.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = areaInfo.GetValueOrDefault();
				obj2 = valueOrDefault.AreaName;
			}
			text = text3 + "\t关联区块:" + (string?)obj2 + "\n";
		}
		return text;
	}

	public static AreaModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AreaModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AreaModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
