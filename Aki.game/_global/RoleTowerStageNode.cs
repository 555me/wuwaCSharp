using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerStageNode : UiPanelBase
{
	private static class EChildType
	{
		public const int TogItem = 0;

		public const int TexItemBg = 1;

		public const int TexItemBgRed = 2;

		public const int PnlLevelProgress = 3;

		public const int UiItemLevelProgressPoint = 4;

		public const int SprLevelNum = 5;

		public const int TxtLevelTime = 6;

		public const int PnlStateLock = 7;

		public const int PnlStateFinished = 8;

		public const int PnlStateCurr = 9;

		public const int TxtLevelName = 10;

		public const int TexItemBgGreen = 11;
	}

	private int StageSeq;

	private GenericLayout<RoleTowerWavePointItem, RoleTowerFloorPointData>? FloorPointLayout;

	private const string SequenceSelected = "Selected";

	private LevelSequencePlayer? SequencePlayer;

	private bool IsCentered;

	private bool IsSelected;

	public int StageId { get; private set; }

	public UUIItem? GetTogUiItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
		GetExtendToggle(0).OnPointDownCallBack.Bind((Action<EToggleState>)OnTogPointDown);
		FloorPointLayout = new GenericLayout<RoleTowerWavePointItem, RoleTowerFloorPointData>((UUILayoutBase)(object)GetHorizontalLayout(3), () => new RoleTowerWavePointItem());
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.OnPointDownCallBack).Unbind();
		}
	}

	public void Refresh(RoleTowerStageNodeData data, bool isSelected)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		StageId = data.StageId;
		StageSeq = data.StageSeq;
		Nullable stageCfg = RoleTowerModel.Instance.GetStageCfg(StageId);
		bool hasValue = stageCfg.HasValue;
		RoleTowerStageData stageState = RoleTowerModel.Instance.GetStageState(StageId);
		bool flag = stageState?.IsPassed ?? false;
		bool isChallengeable = data.IsChallengeable;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		if (isSelected && !IsSelected)
		{
			SequencePlayer?.PlayLevelSequenceByName("Selected");
		}
		IsSelected = isSelected;
		RefreshStageBg(hasValue, stageCfg);
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(isChallengeable);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(!isChallengeable & flag);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(!isChallengeable && !flag);
		}
		RefreshStageIcon(hasValue, stageCfg);
		if (hasValue)
		{
			RoleTowerStage value = stageCfg.Value;
			if (!string.IsNullOrEmpty(value.RoleTowerStageName))
			{
				UUIText? text = GetText(10);
				if (text != null)
				{
					value = stageCfg.Value;
					text.ShowTextNew(value.RoleTowerStageName);
				}
			}
		}
		RefreshFloorPoints(isSelected, flag);
		RefreshTimeDelta(flag, stageState);
	}

	public void SetCentered(bool isCentered)
	{
		if (IsCentered != isCentered)
		{
			IsCentered = isCentered;
			SequencePlayer?.StopSequenceByKey(isCentered ? "ActivateOut" : "Activate");
			SequencePlayer?.PlayLevelSequenceByName(isCentered ? "Activate" : "ActivateOut");
		}
	}

	private void RefreshStageBg(bool hasCfg, Nullable cfgOpt)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(2);
		UUITexture texture3 = GetTexture(11);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(false);
		}
		object obj;
		if (!hasCfg)
		{
			obj = null;
		}
		else
		{
			RoleTowerStage value = cfgOpt.Value;
			obj = value.RoleTowerStageIconBg;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text) && text != "0")
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
				SetTextureByPath(text, texture);
			}
			return;
		}
		bool flag = IsLastStage();
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!flag);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
	}

	private void RefreshStageIcon(bool hasCfg, Nullable cfgOpt)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(5);
		if (sprite != null)
		{
			object obj;
			if (!hasCfg)
			{
				obj = null;
			}
			else
			{
				RoleTowerStage value = cfgOpt.Value;
				obj = value.RoleTowerStageIcon;
			}
			string text = (string)obj;
			if (string.IsNullOrEmpty(text))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(text, sprite, setSize: false);
		}
	}

	private void RefreshFloorPoints(bool isSelected, bool stagePassed)
	{
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int count = RoleTowerModel.Instance.GetStageFloorPassedList(curSelectLevel, StageSeq).Count;
		List<RoleTowerFloorPointData> list = new List<RoleTowerFloorPointData>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(new RoleTowerFloorPointData
			{
				IsPassed = stagePassed
			});
		}
		FloorPointLayout?.RefreshByData(list);
	}

	private void RefreshTimeDelta(bool isPassed, RoleTowerStageData? state)
	{
		UUIText text = GetText(6);
		if (text != null)
		{
			if (isPassed && state != null)
			{
				((UUIItem)text).SetUIActive(true);
				text.SetText(RoleTowerTimeUtil.Format(state.PassRemainTime), true);
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
	}

	private bool IsLastStage()
	{
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		IReadOnlyList<RoleTowerStage> stageCfgListByLevel = RoleTowerModel.Instance.GetStageCfgListByLevel(curSelectLevel);
		if (stageCfgListByLevel.Count > 0)
		{
			return StageSeq >= stageCfgListByLevel.Count;
		}
		return false;
	}

	private void OnClickTog(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1)
		{
			RoleTowerModel.Instance.SelectStage(StageId);
		}
	}

	private void OnTogPointDown(EToggleState state)
	{
		if (StageId == RoleTowerModel.Instance.CurSelectStage)
		{
			RoleTowerModel.Instance.SelectStage(StageId);
		}
	}
}
