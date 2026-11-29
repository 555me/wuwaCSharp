using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrRoadNetworkMarkItem : UiPanelBase
{
	private class EChildType
	{
		public const int Toggle = 0;

		public const int PanelIcon = 1;

		public const int PanelNor = 2;

		public const int SpriteTarget = 3;

		public const int SpriteRecommend = 4;

		public const int SpriteStar = 5;

		public const int PanelDone = 6;

		public const int NiagaraUnlock = 7;

		public const int PanelLock = 8;

		public const int PanelUpgrade = 9;
	}

	private int RoadId;

	private bool NeedPlayFinishSeq;

	private int FinishId;

	private LevelSequencePlayer SeqPlayer;

	private Action<int> OnClickToggleCb;

	private Action OnFinishPlayEnd;

	private Action OnUnlockPlayEnd;

	private InfrRoadBuild Config
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			return InfrastructureConfig.Instance.GetRoadConfigById(RoadId).Value;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickBtnToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnAfterShow()
	{
		if (!NeedPlayFinishSeq)
		{
			SeqPlayer?.PlayLevelSequenceByName("Start");
		}
	}

	public void Refresh(int roadId)
	{
		RoadId = roadId;
		RefreshDifficulty();
		RefreshTopRightIcon();
		RefreshPanel();
	}

	private void RefreshDifficulty()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureDefine.IInfrRoadData? roadDataByRoadId = InfrastructureModel.Instance.GetRoadDataByRoadId(RoadId);
		if (roadDataByRoadId == null || (int)roadDataByRoadId.Status != 1)
		{
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		InfrRoadBuild config = Config;
		int difficulty = config.Difficulty;
		Nullable resourceConfig = UiResourceConfig.Instance.GetResourceConfig(InfrastructureDefine.difficultySpriteResourceId[difficulty]);
		object obj;
		if (!resourceConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			UiResource valueOrDefault = resourceConfig.GetValueOrDefault();
			obj = valueOrDefault.Path;
		}
		string path = (string)obj;
		SetSpriteByPath(path, GetSprite(5), setSize: true);
	}

	private void RefreshTopRightIcon()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		InfrastructureModel instance = InfrastructureModel.Instance;
		InfrastructureDefine.IInfrRoadData roadDataByRoadId = instance.GetRoadDataByRoadId(RoadId);
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		if (roadDataByRoadId == null || (roadDataByRoadId != null && (int)roadDataByRoadId.Status == 0))
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			SeqPlayer?.PlayLevelSequenceByName("LockState");
		}
		else if (instance.TracedRoadId == RoadId)
		{
			UUISprite? sprite3 = GetSprite(3);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(true);
			}
		}
		else if (instance.RecommendRoadId == RoadId)
		{
			UUISprite? sprite4 = GetSprite(4);
			if (sprite4 != null)
			{
				((UUIItem)sprite4).SetUIActive(true);
			}
		}
	}

	private void RefreshPanel()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Invalid comparison between Unknown and I4
		InfrastructureDefine.IInfrRoadData? roadDataByRoadId = InfrastructureModel.Instance.GetRoadDataByRoadId(RoadId);
		InfrStatusPb val = (InfrStatusPb)((roadDataByRoadId != null) ? ((int)roadDataByRoadId.Status) : 0);
		if ((int)val == 0)
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUINiagara? uiNiagara = GetUiNiagara(7);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
			}
		}
		else if ((int)val == 2)
		{
			if (!NeedPlayFinishSeq || FinishId != RoadId)
			{
				UUIItem? item2 = GetItem(8);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				UUIItem? item3 = GetItem(2);
				if (item3 != null)
				{
					item3.SetUIActive(true);
				}
				UUIItem? item4 = GetItem(1);
				if (item4 != null)
				{
					item4.SetUIActive(true);
				}
				UUINiagara? uiNiagara2 = GetUiNiagara(7);
				if (uiNiagara2 != null)
				{
					((UUIItem)uiNiagara2).SetUIActive(true);
				}
				UUIItem? item5 = GetItem(6);
				if (item5 != null)
				{
					item5.SetUIActive(true);
				}
			}
		}
		else
		{
			UUIItem? item6 = GetItem(8);
			if (item6 != null)
			{
				item6.SetUIActive(false);
			}
			UUINiagara? uiNiagara3 = GetUiNiagara(7);
			if (uiNiagara3 != null)
			{
				((UUIItem)uiNiagara3).SetUIActive(true);
			}
		}
		bool roadMaterialEnough = InfrastructureModel.Instance.GetRoadMaterialEnough(RoadId);
		UUIItem? item7 = GetItem(9);
		if (item7 != null)
		{
			item7.SetUIActive(roadMaterialEnough && (int)val == 1);
		}
	}

	public void SetOnClickToggleCb(Action<int> cb)
	{
		OnClickToggleCb = cb;
	}

	private void OnClickBtnToggle(EToggleState _)
	{
		OnClickToggleCb?.Invoke(RoadId);
	}

	public void SetSelected(bool selected)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(selected ? 1 : 0), false, false, false);
		}
		if (selected)
		{
			OnClickToggleCb?.Invoke(RoadId);
		}
	}

	public void SetNeedPlayFinishSeq(bool needPlayFinishSeq, int finishId)
	{
		NeedPlayFinishSeq = needPlayFinishSeq;
		FinishId = finishId;
	}

	public void ShowMarkFinish(Action cb)
	{
		NeedPlayFinishSeq = false;
		RefreshPanel();
		SeqPlayer?.PlayLevelSequenceByName("Finish");
		OnFinishPlayEnd = cb;
	}

	public void ShowMarkUnlock(Action cb)
	{
		InfrastructureModel.Instance.SetUnlockRoadMarkPlaySeq(RoadId);
		SeqPlayer?.PlayLevelSequenceByName("Unlock");
		OnUnlockPlayEnd = cb;
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Finish")
		{
			OnFinishPlayEnd?.Invoke();
			OnFinishPlayEnd = null;
		}
		else if (sequenceName == "Unlock")
		{
			OnUnlockPlayEnd?.Invoke();
			OnUnlockPlayEnd = null;
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
