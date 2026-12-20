using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventToggleMapMarkState : LevelEventBase
{
	public LevelEventToggleMapMarkState(int id)
		: base(id)
	{
	}

	private void OnCloseMapView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.WorldMapView)
		{
			Finish();
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseMapView));
		}
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		ToggleMapMarkState val = (ToggleMapMarkState)(object)((inParams is ToggleMapMarkState) ? inParams : null);
		if (val == null)
		{
			Finish();
			return;
		}
		EMapMarkState type = val.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				IHideMapMark val2 = (IHideMapMark)(object)((val is IHideMapMark) ? val : null);
				ConditionMarkId(val2.MarkId);
			}
		}
		else
		{
			IShowMapMark val3 = (IShowMapMark)(object)((val is IShowMapMark) ? val : null);
			if (ConditionMarkId(val3.MarkId) && val3.IsFocusOnFirstShow == true)
			{
				IMarkShowState markExtraShowState = MapModel.Instance.GetMarkExtraShowState(val3.MarkId);
				if ((int)markExtraShowState.ShowFlag != 0 && markExtraShowState.NeedFocus)
				{
					markExtraShowState.NeedFocus = false;
					Nullable configMark = MapConfig.Instance.GetConfigMark(val3.MarkId);
					if (!configMark.HasValue)
					{
						Log.Instance.Error((ELogModule)59, (ELogAuthor)50, "缺少MapMark表缺少地图配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)val3.MarkId)));
						Finish();
						return;
					}
					WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
					{
						MarkId = val3.MarkId
					};
					MapMark value = configMark.Value;
					worldMapViewOpenParams.MarkType = (EMarkType)value.ObjectType;
					worldMapViewOpenParams.IsNotFocusTween = true;
					WorldMapViewOpenParams param = worldMapViewOpenParams;
					UiManager.Instance.OpenView(EUiViewName.WorldMapView, param, (bool _, int _) =>
					{
						LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "LevelEventToggleMapMarkState");
						if (!IsAsync)
						{
							EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseMapView);
						}
					});
					if (!IsAsync)
					{
						return;
					}
				}
			}
		}
		Finish();
	}

	private bool ConditionMarkId(int markId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		MapMark valueOrDefault = configMark.GetValueOrDefault();
		return valueOrDefault.ShowCondition == -1;
	}
}
