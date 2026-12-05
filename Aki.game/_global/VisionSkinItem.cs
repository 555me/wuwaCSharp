using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class VisionSkinItem : LoopScrollSmallItemGrid<int>
{
	private Action<int, UUIExtendToggle>? OnClickCallBack;

	private Func<int, bool>? OnCanToggleClicked;

	private int ItemId = -1;

	protected override void OnRefresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		ItemId = data;
		bool value = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.VisionSkin, data);
		PhantomItem value2 = PhantomBattleConfig.Instance.GetPhantomItemById(data).Value;
		bool value3 = value2.ParentMonsterId != 0 && !PhantomBattleModel.Instance.GetSkinIsUnlock(data);
		PhantomSmallItemGrid parameters = new PhantomSmallItemGrid
		{
			Data = data,
			ItemConfigId = data,
			IsLockVisibleBlack = value3,
			IsNewVisible = value,
			IsQualityHidden = true
		};
		Apply(parameters);
		if ((int)GetItemGridExtendToggle().ToggleState != 0)
		{
			SetSelected(bSelected: false, bForce: true);
		}
	}

	protected override void OnStart()
	{
		BindOnExtendToggleStateChanged(OnClickEvent);
		UUIExtendToggle itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)GetItemGridExtendToggle().ToggleState != 1)
		{
			SetSelected(bSelected: true, bForce: true);
		}
	}

	private void OnClickEvent(MediumItemGridExtendCallback _)
	{
		OnClickCallBack?.Invoke(ItemId, GetItemGridExtendToggle());
		SetNewFlagVisible(false);
		NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.VisionSkin, ItemId);
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.VisionSkin);
	}

	public void SetClickToggleEvent(Action<int, UUIExtendToggle> call)
	{
		OnClickCallBack = call;
	}

	public void BindCanToggleExecuteChange(Func<int, bool> toggle)
	{
		OnCanToggleClicked = toggle;
	}

	private bool CanToggleExecuteChange()
	{
		if (OnCanToggleClicked != null)
		{
			return OnCanToggleClicked(ItemId);
		}
		return true;
	}
}
