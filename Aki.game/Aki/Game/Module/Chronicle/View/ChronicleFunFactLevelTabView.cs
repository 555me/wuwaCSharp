using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelTabView : UiTabViewBase
{
	private enum EComponents
	{
		MultiScrollLevel
	}

	private MultiTemplateScrollView? LevelScrollView;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private readonly List<ChronicleFunFactData> CollectFunFactDataList = new List<ChronicleFunFactData>();

	private readonly List<ChronicleFunFactData> EggFunFactDataList = new List<ChronicleFunFactData>();

	private bool IsCacheReady;

	private ChronicleFunFactLevelTitleTemplateData? CollectTitleTemplate;

	private ChronicleFunFactLevelTitleTemplateData? EggTitleTemplate;

	private readonly Dictionary<int, List<ChronicleFunFactLevelCollectTemplateData>> CollectTemplateMap = new Dictionary<int, List<ChronicleFunFactLevelCollectTemplateData>>();

	private readonly Dictionary<int, List<ChronicleFunFactLevelEggTemplateData>> EggTemplateMap = new Dictionary<int, List<ChronicleFunFactLevelEggTemplateData>>();

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIMultiTemplateScrollViewComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelScrollView = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(0));
		RefreshScroll();
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		if (LevelScrollView != null)
		{
			RefreshScroll();
		}
	}

	protected override void OnShowUiTabViewFromView()
	{
		if (LevelScrollView != null)
		{
			RefreshScroll();
		}
	}

	private void EnsureCache()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (IsCacheReady)
		{
			return;
		}
		IsCacheReady = true;
		if (!(Params is ChronicleFunFactTabData chronicleFunFactTabData))
		{
			return;
		}
		if (chronicleFunFactTabData.ChildContents.Count > 0)
		{
			WanderingTrailsContent value = chronicleFunFactTabData.ChildContents[0];
			CollectTitleTemplate = CreateTitleTemplate(value);
			foreach (ChronicleFunFactData sortedFunFactData in ChronicleModel.Instance.GetSortedFunFactDataList(value.Id))
			{
				AddToMap(CollectTemplateMap, sortedFunFactData.ZoneId, CreateCollectTemplate(sortedFunFactData));
			}
		}
		if (chronicleFunFactTabData.ChildContents.Count <= 1)
		{
			return;
		}
		WanderingTrailsContent value2 = chronicleFunFactTabData.ChildContents[1];
		EggTitleTemplate = CreateTitleTemplate(value2);
		foreach (ChronicleFunFactData sortedFunFactData2 in ChronicleModel.Instance.GetSortedFunFactDataList(value2.Id))
		{
			AddToMap(EggTemplateMap, sortedFunFactData2.ZoneId, CreateEggTemplate(sortedFunFactData2));
		}
	}

	private void AddToMap<T>(Dictionary<int, List<T>> map, int zoneId, T item)
	{
		if (!map.TryGetValue(zoneId, out List<T> value))
		{
			value = (map[zoneId] = new List<T>());
		}
		value.Add(item);
	}

	private List<T> GetZoneTemplates<T>(Dictionary<int, List<T>> map, int zoneId)
	{
		if (zoneId > 0)
		{
			if (!map.TryGetValue(zoneId, out List<T> value))
			{
				return new List<T>();
			}
			return value;
		}
		List<T> list = new List<T>();
		foreach (List<T> value2 in map.Values)
		{
			list.AddRange(value2);
		}
		return list;
	}

	private void RefreshScroll()
	{
		EnsureCache();
		BuildScrollDataList();
		LevelScrollView?.RefreshByData(new MultiTemplateScrollViewRefreshContext(ScrollDataList)
		{
			PlayGridAnim = true
		});
	}

	private void BuildScrollDataList()
	{
		int zoneId = ((ExtraParams is int num) ? num : 0);
		CollectFunFactDataList.Clear();
		EggFunFactDataList.Clear();
		ScrollDataList.Clear();
		AppendCollectGroup(zoneId);
		AppendEggGroup(zoneId);
	}

	private void AppendCollectGroup(int zoneId)
	{
		List<ChronicleFunFactLevelCollectTemplateData> zoneTemplates = GetZoneTemplates(CollectTemplateMap, zoneId);
		if (zoneTemplates.Count == 0 || CollectTitleTemplate == null)
		{
			return;
		}
		zoneTemplates.Sort(CompareCollectTemplate);
		foreach (ChronicleFunFactLevelCollectTemplateData item in zoneTemplates)
		{
			ChronicleFunFactCollectItemData data = item.Data;
			if (data.FunFactData != null)
			{
				int funFactId = data.FunFactData.FunFactId;
				data.VersionCollectNum = ChronicleModel.Instance.GetFunFactCollectTotal(funFactId);
				data.HasCollectNum = Math.Min(ChronicleModel.Instance.GetFunFactCollectCount(funFactId), data.VersionCollectNum);
				data.CanDelivery = ChronicleModel.Instance.CanFunFactCollectDelivery(funFactId);
			}
		}
		ScrollDataList.Add(CollectTitleTemplate);
		foreach (ChronicleFunFactLevelCollectTemplateData item2 in zoneTemplates)
		{
			if (item2.Data.FunFactData != null)
			{
				CollectFunFactDataList.Add(item2.Data.FunFactData);
			}
			ScrollDataList.Add(item2);
		}
	}

	private void AppendEggGroup(int zoneId)
	{
		List<ChronicleFunFactLevelEggTemplateData> zoneTemplates = GetZoneTemplates(EggTemplateMap, zoneId);
		if (zoneTemplates.Count == 0 || EggTitleTemplate == null)
		{
			return;
		}
		zoneTemplates.Sort(CompareEggTemplate);
		int num = 0;
		foreach (ChronicleFunFactLevelEggTemplateData item in zoneTemplates)
		{
			ChronicleFunFactData? funFactData = item.Data.FunFactData;
			if (funFactData != null && funFactData.State == ChronicleFunFactState.Finished)
			{
				num++;
			}
		}
		EggTitleTemplate.Data.CurProgress = num;
		EggTitleTemplate.Data.MaxProgress = zoneTemplates.Count;
		ScrollDataList.Add(EggTitleTemplate);
		foreach (ChronicleFunFactLevelEggTemplateData item2 in zoneTemplates)
		{
			if (item2.Data.FunFactData != null)
			{
				EggFunFactDataList.Add(item2.Data.FunFactData);
			}
			ScrollDataList.Add(item2);
		}
	}

	private int CompareCollectTemplate(ChronicleFunFactLevelCollectTemplateData left, ChronicleFunFactLevelCollectTemplateData right)
	{
		return CompareFunFactData(left.Data.FunFactData, right.Data.FunFactData);
	}

	private int CompareEggTemplate(ChronicleFunFactLevelEggTemplateData left, ChronicleFunFactLevelEggTemplateData right)
	{
		return CompareFunFactData(left.Data.FunFactData, right.Data.FunFactData);
	}

	private int CompareFunFactData(ChronicleFunFactData? left, ChronicleFunFactData? right)
	{
		if (left == null || right == null)
		{
			return 0;
		}
		int state = (int)left.State;
		int num = state.CompareTo((int)right.State);
		if (num == 0)
		{
			return left.FunFactId.CompareTo(right.FunFactId);
		}
		return num;
	}

	private ChronicleFunFactLevelTitleTemplateData CreateTitleTemplate(Nullable content)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		ChronicleFunFactLevelTitleTemplateData chronicleFunFactLevelTitleTemplateData = new ChronicleFunFactLevelTitleTemplateData();
		ChronicleFunFactLevelTitleItemData chronicleFunFactLevelTitleItemData = new ChronicleFunFactLevelTitleItemData();
		object obj;
		WanderingTrailsContent valueOrDefault;
		if (!content.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = content.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		chronicleFunFactLevelTitleItemData.Title = (string)obj;
		object obj2;
		if (!content.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = content.GetValueOrDefault();
			obj2 = valueOrDefault.Icon;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		chronicleFunFactLevelTitleItemData.Icon = (string)obj2;
		int showProgress;
		if (!content.HasValue)
		{
			showProgress = 1;
		}
		else
		{
			valueOrDefault = content.GetValueOrDefault();
			showProgress = ((valueOrDefault.Id != 50201) ? 1 : 0);
		}
		chronicleFunFactLevelTitleItemData.ShowProgress = (byte)showProgress != 0;
		chronicleFunFactLevelTitleTemplateData.Data = chronicleFunFactLevelTitleItemData;
		return chronicleFunFactLevelTitleTemplateData;
	}

	private ChronicleFunFactLevelCollectTemplateData CreateCollectTemplate(ChronicleFunFactData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Nullable funFactConfig = data.GetFunFactConfig();
		ChronicleFunFactLevelCollectTemplateData chronicleFunFactLevelCollectTemplateData = new ChronicleFunFactLevelCollectTemplateData();
		ChronicleFunFactCollectItemData chronicleFunFactCollectItemData = new ChronicleFunFactCollectItemData
		{
			FunFactData = data
		};
		object obj;
		WanderingTrailsFunFact valueOrDefault;
		if (!funFactConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = funFactConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		chronicleFunFactCollectItemData.Name = (string)obj;
		object obj2;
		if (!funFactConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = funFactConfig.GetValueOrDefault();
			obj2 = valueOrDefault.EnterImage;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		chronicleFunFactCollectItemData.Icon = (string)obj2;
		object obj3;
		if (!funFactConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = funFactConfig.GetValueOrDefault();
			obj3 = valueOrDefault.EnterBgImage;
		}
		if (obj3 == null)
		{
			obj3 = "";
		}
		chronicleFunFactCollectItemData.BgTexture = (string)obj3;
		chronicleFunFactLevelCollectTemplateData.Data = chronicleFunFactCollectItemData;
		chronicleFunFactLevelCollectTemplateData.OnCollectItemClick = OnClickCollectItem;
		return chronicleFunFactLevelCollectTemplateData;
	}

	private ChronicleFunFactLevelEggTemplateData CreateEggTemplate(ChronicleFunFactData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable funFactConfig = data.GetFunFactConfig();
		ChronicleFunFactLevelEggTemplateData chronicleFunFactLevelEggTemplateData = new ChronicleFunFactLevelEggTemplateData();
		ChronicleFunFactLevelEggItemData chronicleFunFactLevelEggItemData = new ChronicleFunFactLevelEggItemData
		{
			FunFactData = data
		};
		object obj;
		if (!funFactConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			WanderingTrailsFunFact valueOrDefault = funFactConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		chronicleFunFactLevelEggItemData.Name = (string)obj;
		chronicleFunFactLevelEggTemplateData.Data = chronicleFunFactLevelEggItemData;
		chronicleFunFactLevelEggTemplateData.OnEggItemClick = OnClickEggItem;
		return chronicleFunFactLevelEggTemplateData;
	}

	private void OnClickCollectItem(ChronicleFunFactCollectItemData collectItem)
	{
		if (collectItem.FunFactData != null)
		{
			ChronicleController.Instance.ReportFunFactClick(collectItem.FunFactData, 2);
			UiManager.Instance.OpenView(EUiViewName.ChronicleFunFactCollectPopupView, new ChronicleFunFactPopupViewParams
			{
				FunFactData = collectItem.FunFactData,
				FunFactDataList = NoLinq.ToList<ChronicleFunFactData>((IEnumerable<ChronicleFunFactData>)CollectFunFactDataList)
			});
		}
	}

	private void OnClickEggItem(ChronicleFunFactLevelEggItemData eggItem)
	{
		if (eggItem.FunFactData != null)
		{
			ChronicleController.Instance.ReportFunFactClick(eggItem.FunFactData, 2);
			UiManager.Instance.OpenView(EUiViewName.ChronicleFunFactPopupView, new ChronicleFunFactPopupViewParams
			{
				FunFactData = eggItem.FunFactData,
				FunFactDataList = NoLinq.ToList<ChronicleFunFactData>((IEnumerable<ChronicleFunFactData>)EggFunFactDataList)
			});
		}
	}
}
