using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrRoadNetworkObservatoryMarkItem : UiPanelBase
{
	private class EChildType
	{
		public const int Toggle = 0;

		public const int PanelLock = 1;

		public const int PanelNor = 2;

		public const int TextStageName = 3;
	}

	private LevelSequencePlayer SeqPlayer;

	private bool NeedPlayFinishSeq;

	private Action OnClickToggleCb;

	private Action OnFinishPlayEnd;

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIText));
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
		Refresh();
	}

	protected override void OnAfterShow()
	{
		if (!NeedPlayFinishSeq)
		{
			SeqPlayer?.PlayLevelSequenceByName("Start");
		}
	}

	public void Refresh()
	{
		RefreshIcon();
		RefreshStageName();
	}

	private void RefreshIcon()
	{
		if (InfrastructureModel.Instance.FireLevel == InfrastructureConfig.Instance.GetMaxLevel())
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
	}

	private void RefreshStageName()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfigById = InfrastructureConfig.Instance.GetLevelConfigById(InfrastructureModel.Instance.FireLevel);
		if (levelConfigById.HasValue)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				InfrLevel value = levelConfigById.Value;
				text.ShowTextNew(value.Description);
			}
		}
		else
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
	}

	public void SetOnClickToggleCb(Action cb)
	{
		OnClickToggleCb = cb;
	}

	public void SetNeedPlayFinishSeq(bool needPlayFinishSeq)
	{
		NeedPlayFinishSeq = needPlayFinishSeq;
	}

	private void OnClickBtnToggle(EToggleState _)
	{
		OnClickToggleCb?.Invoke();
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
			OnClickToggleCb?.Invoke();
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Finish")
		{
			OnFinishPlayEnd?.Invoke();
			OnFinishPlayEnd = null;
		}
	}

	public void ShowMarkFinish(Action cb)
	{
		SeqPlayer?.PlayLevelSequenceByName("Finish");
		OnFinishPlayEnd = cb;
	}

	public void ShowLevelUpSeq()
	{
		SeqPlayer?.PlayLevelSequenceByName("LevelUp");
	}
}
