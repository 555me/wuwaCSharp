using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipQuickSelectLevelGirdItemTitleData : MultiTemplateGridDataBase<RhythmShipQuickSelectLevelData, RhythmShipQuickSelectLevelGirdItemTitle>
{
	public class RhythmShipQuickSelectLevelGirdItemLevel : SyncGridProxyAbstract<RhythmShipQuickSelectLevelData>
	{
		public Action<int>? OnClickButtonCallBack;

		private RhythmShipQuickSelectLevelGirdItemLevelPanel? RhythmShipQuickSelectLevelGirdItemLevelPanel;

		protected override void OnRegisterComponent()
		{
			ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
		}

		protected override void OnStart()
		{
			RhythmShipQuickSelectLevelGirdItemLevelPanel = new RhythmShipQuickSelectLevelGirdItemLevelPanel();
			RhythmShipQuickSelectLevelGirdItemLevelPanel.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
			RhythmShipQuickSelectLevelGirdItemLevelPanel.OnClickButtonCallBack = OnClickButtonCallBack;
		}

		public override void Refresh(RhythmShipQuickSelectLevelData data)
		{
			RhythmShipQuickSelectLevelGirdItemLevelPanel?.RefreshPanelByLevelId(data.LevelConfig);
		}
	}

	public class RhythmShipQuickSelectLevelGirdItemLevelData : MultiTemplateGridDataBase<RhythmShipQuickSelectLevelData, RhythmShipQuickSelectLevelGirdItemLevel>
	{
		public Action<int>? OnClickButtonCallBack;

		public RhythmShipQuickSelectLevelGirdItemLevelData(RhythmShipQuickSelectLevelData data)
		{
			Data = data;
		}

		public override int GetTemplateIndex()
		{
			return 1;
		}

		public override RhythmShipQuickSelectLevelGirdItemLevel CreateProxy()
		{
			return new RhythmShipQuickSelectLevelGirdItemLevel
			{
				OnClickButtonCallBack = OnClickButtonCallBack
			};
		}
	}

	public class RhythmShipQuickSelectLevelGirdItemLevelPanel : UiPanelBase
	{
		public Action<int>? OnClickButtonCallBack;

		private int LevelId;

		private readonly List<RhythmShipQuickSelectStarItem> StarItemList = new List<RhythmShipQuickSelectStarItem>();

		protected override void OnRegisterComponent()
		{
			ComponentRegisterInfos = new List<(int, Type)>
			{
				(0, typeof(UUITexture)),
				(1, typeof(UUIArtText)),
				(2, typeof(UUIItem)),
				(3, typeof(UUIItem)),
				(4, typeof(UUIItem)),
				(5, typeof(UUIText)),
				(6, typeof(UUIText)),
				(7, typeof(UUIText)),
				(8, typeof(UUIButtonComponent)),
				(9, typeof(UUIItem))
			};
			BtnBindInfo = new List<(int, Delegate)> { (8, new Action(OnClickButton)) };
		}

		protected override void OnStart()
		{
			RhythmShipQuickSelectStarItem rhythmShipQuickSelectStarItem = new RhythmShipQuickSelectStarItem();
			rhythmShipQuickSelectStarItem.CreateThenShowByActor(((UActorComponent)GetItem(2)).GetOwner());
			RhythmShipQuickSelectStarItem rhythmShipQuickSelectStarItem2 = new RhythmShipQuickSelectStarItem();
			rhythmShipQuickSelectStarItem2.CreateThenShowByActor(((UActorComponent)GetItem(3)).GetOwner());
			RhythmShipQuickSelectStarItem rhythmShipQuickSelectStarItem3 = new RhythmShipQuickSelectStarItem();
			rhythmShipQuickSelectStarItem3.CreateThenShowByActor(((UActorComponent)GetItem(4)).GetOwner());
			StarItemList.AddRange(new RhythmShipQuickSelectStarItem[3] { rhythmShipQuickSelectStarItem, rhythmShipQuickSelectStarItem2, rhythmShipQuickSelectStarItem3 });
		}

		public void RefreshPanelByLevelId(int levelId)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			LevelId = levelId;
			Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
			if (!rhythmShipLevelById.HasValue)
			{
				return;
			}
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(5);
			RhythmShipLevel value = rhythmShipLevelById.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(6);
			value = rhythmShipLevelById.Value;
			instance2.SetLocalTextNew(text2, value.DesName);
			value = rhythmShipLevelById.Value;
			SetTextureByPath(value.IconTexture, GetTexture(0));
			UUIText? text3 = GetText(7);
			value = rhythmShipLevelById.Value;
			text3.SetText(value.TimeText, true);
			UUIArtText? artText = GetArtText(1);
			value = rhythmShipLevelById.Value;
			artText.SetText("0" + value.SortNumber);
			if (RhythmShipModel.Instance.ActivityData == null)
			{
				return;
			}
			RhythmShipModel.Instance.LevelSubLevelInfoMap.TryGetValue(LevelId, out List<int> value2);
			value2 = value2 ?? new List<int>();
			Dictionary<int, RhythmSubLevelPb> subLevelInfoMapByLevelId = RhythmShipModel.Instance.GetSubLevelInfoMapByLevelId(levelId);
			for (int i = 0; i < StarItemList.Count; i++)
			{
				RhythmShipQuickSelectStarItem rhythmShipQuickSelectStarItem = StarItemList[i];
				bool flag = i < value2.Count;
				rhythmShipQuickSelectStarItem.SetUiActive(flag);
				if (flag)
				{
					RhythmSubLevelPb value3 = null;
					subLevelInfoMapByLevelId?.TryGetValue(value2[i], out value3);
					bool light = value3 != null && value3.Cleared;
					rhythmShipQuickSelectStarItem.SetLight(light);
				}
			}
			bool levelIsUnlock = RhythmShipModel.Instance.GetLevelIsUnlock(LevelId);
			GetItem(9).SetUIActive(!levelIsUnlock);
		}

		private void OnClickButton()
		{
			OnClickButtonCallBack?.Invoke(LevelId);
		}
	}

	private class RhythmShipQuickSelectStarItem : UiPanelBase
	{
		protected override void OnRegisterComponent()
		{
			ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUIItem)) };
		}

		public void SetLight(bool value)
		{
			GetItem(1).SetUIActive(value);
		}
	}

	public RhythmShipQuickSelectLevelGirdItemTitleData(RhythmShipQuickSelectLevelData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override RhythmShipQuickSelectLevelGirdItemTitle CreateProxy()
	{
		return new RhythmShipQuickSelectLevelGirdItemTitle();
	}
}
