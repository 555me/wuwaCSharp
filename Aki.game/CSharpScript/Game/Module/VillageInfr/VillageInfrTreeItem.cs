using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

internal class VillageInfrTreeItem : UiPanelBase
{
	public int Id;

	public EVillageInfrSelectType SelectType;

	private bool IsSelected;

	private Action<int, EVillageInfrSelectType>? SelectCb;

	private LevelSequencePlayer? SeqPlayer;

	private Action? OnGetSeqEnd;

	private bool NeedPlayFinish;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIText)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUITexture)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTreeItem)) };
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	public void PlayLevelSequenceByName(string name)
	{
		SeqPlayer?.PlayLevelSequenceByName(name);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "GetL" || sequenceName == "GetR")
		{
			NeedPlayFinish = false;
			RefreshFinish();
			OnGetSeqEnd?.Invoke();
		}
	}

	private void OnClickTreeItem(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectCb?.Invoke(Id, SelectType);
			SetSelected(isSelected: true);
		}
	}

	public void Refresh(int id, EVillageInfrSelectType type, IVillageInfrBuildFinishTipParam? param = null)
	{
		Id = id;
		SelectType = type;
		NeedPlayFinish = param != null && param.SelectType == EVillageInfrSelectType.Tree && param.SelectId == id;
		RefreshName();
		RefreshFinish();
		RefreshLevelUp();
		RefreshLock();
	}

	private void RefreshName()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(Id);
			UUIText? text = GetText(7);
			InfrV2TreeBuild value = infrTreeBuild.Value;
			text.ShowTextNew(value.Name);
			((UUIItem)GetSprite(11)).SetUIActive(Id == VillageInfrModel.Instance.GetTraceTreeId());
		}
		else
		{
			((UUIItem)GetSprite(11)).SetUIActive(false);
		}
	}

	private bool IsFinish()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			IVillageInfrTreeData? treeData = VillageInfrModel.Instance.GetTreeData(Id);
			if (treeData == null)
			{
				return false;
			}
			return (int)treeData.Status == 2;
		}
		int infrMaxLevel = VillageInfrConfig.Instance.GetInfrMaxLevel();
		return Id >= infrMaxLevel;
	}

	private void RefreshFinish()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsFinish();
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			GetItem(4).SetUIActive(flag);
		}
		else
		{
			GetItem(4).SetUIActive(flag);
			UUISprite? sprite = GetSprite(6);
			bool flag2 = flag;
			Nullable val = ((UUIItem)GetSprite(6)).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		RefreshLineVisible();
	}

	private void RefreshLineVisible()
	{
		bool flag = IsFinish();
		if (NeedPlayFinish)
		{
			flag = !flag;
		}
		bool isSelected = IsSelected;
		((UUIItem)GetTexture(1)).SetUIActive(!isSelected && !flag);
		((UUIItem)GetTexture(2)).SetUIActive(!isSelected & flag);
		((UUIItem)GetTexture(8)).SetUIActive(isSelected && !flag);
		((UUIItem)GetTexture(9)).SetUIActive(isSelected & flag);
		((UUIItem)GetTexture(10)).SetUIActive(NeedPlayFinish);
	}

	private void RefreshLevelUp()
	{
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			((UUIItem)GetSprite(5)).SetUIActive(VillageInfrModel.Instance.GetCanTreeLevelUp(Id));
		}
		else
		{
			((UUIItem)GetSprite(5)).SetUIActive(VillageInfrModel.Instance.GetCanVillageLevelUp());
		}
	}

	private void RefreshLock()
	{
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			GetItem(3).SetUIActive(!VillageInfrModel.Instance.GetTreeIsUnlock(Id));
		}
		else
		{
			GetItem(3).SetUIActive(false);
		}
	}

	public void SetSelectCb(Action<int, EVillageInfrSelectType> cb)
	{
		SelectCb = cb;
	}

	public void SetOnGetSeqEnd(Action cb)
	{
		OnGetSeqEnd = cb;
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		IsSelected = isSelected;
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		RefreshLineVisible();
	}
}
