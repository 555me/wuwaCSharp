using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.TemporaryTeleportPanel;

public class TemporaryTeleportPanel : WorldMapSecondaryUiLayoutB
{
	public static class EComponents
	{
		public const int TemporaryTeleportPanel = 0;
	}

	private TemporaryTeleportMarkItem? SelectedMarkItem;

	public override string GetResourceId()
	{
		return "UiItem_TemporaryTeleportPanel_Prefab";
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetRaycastTarget(false);
		}
		base.OnStart();
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		if (param.Length != 0 && param[0] is TemporaryTeleportMarkItem temporaryTeleportMarkItem)
		{
			LayoutContext.MarkItem = temporaryTeleportMarkItem;
			SelectedMarkItem = temporaryTeleportMarkItem;
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(StringUtils.Format("{0}{1}/{2}", new string[3]
				{
					SelectedMarkItem.GetTitleText() ?? "",
					MapModel.Instance.GetMarkCountByType(EMarkType.TemporaryTeleport).ToString(),
					ConfigCommonParamById.GetIntConfig("TemporaryTeleportCountLimit").ToString()
				}), true);
			}
			RightConfirmBtn?.SetUiActive(visibility: false);
			LeftConfirmBtn?.SetUiActive(visibility: false);
			MiddleCenterBtn?.SetUiActive(visibility: true);
			SetDelBtnActive(active: true);
			SetSpriteByPath(SelectedMarkItem.IconPath, GetSprite(0), setSize: false);
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(SelectedMarkItem.GetDescText() ?? "", true);
			}
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(false);
			}
			UUIItem? item = GetItem(5);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UpdateButtonState();
			UpdateMultiMap();
		}
	}

	protected override void OnMiddleCenterBtnClick(int index)
	{
		if (SelectedMarkItem != null)
		{
			MapController.Instance?.RequestTeleportToTargetByTemporaryTeleport(SelectedMarkItem.TeleportId);
			Close();
		}
	}

	protected override void OnDelBtnClick()
	{
		OpenSureRemoveTemporaryTeleport();
	}

	private void OpenSureRemoveTemporaryTeleport()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DestroyTemporaryTeleport);
		confirmBoxDataNew.FunctionMap[2] = RemoveTemporaryTeleport;
		ConfirmBoxController.Instance?.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RemoveTemporaryTeleport()
	{
		if (SelectedMarkItem != null)
		{
			MapExploreToolController.Instance?.RemoveTemporaryTeleportRequest(SelectedMarkItem.TeleportId, SelectedMarkItem.MarkId);
			Close();
		}
	}

	private void UpdateButtonState()
	{
		MiddleCenterBtn?.SetLocalText("TeleportFastMove");
		OnlineModel instance = OnlineModel.Instance;
		if (instance != null && instance.GetIsTeamModel())
		{
			SetDelBtnActive(OnlineModel.Instance.GetIsMyTeam());
		}
		else
		{
			SetDelBtnActive(active: true);
		}
		ButtonItem? middleCenterBtn = MiddleCenterBtn;
		if (middleCenterBtn != null)
		{
			TemporaryTeleportMarkItem? selectedMarkItem = SelectedMarkItem;
			middleCenterBtn.SetEnableClick(selectedMarkItem == null || !selectedMarkItem.IsServerDisable);
		}
	}

	private void UpdateMultiMap()
	{
		if (SelectedMarkItem != null)
		{
			bool flag = SelectedMarkItem.ShowSecondaryUiMultiMapIcon();
			UUISprite? sprite = GetSprite(11);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			string resourceId = (flag ? "SP_MarkMultiMapSelect" : "SP_MarkTime");
			string path = UiResourceConfig.Instance?.GetResourcePath(resourceId);
			SetSpriteByPath(path, GetSprite(11), setSize: false);
		}
	}
}
