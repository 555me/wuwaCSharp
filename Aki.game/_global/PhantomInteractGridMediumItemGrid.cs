using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class PhantomInteractGridMediumItemGrid : MediumItemGrid
{
	private Action<IPhantomInteractGridViewModel, int>? OnClickCallBack;

	private int CurrentIndex = -1;

	private IPhantomInteractGridViewModel? CurrentData;

	private bool CurrentRedDot;

	public void Refresh(IPhantomInteractGridViewModel data, bool select, int gridIndex)
	{
		CurrentIndex = gridIndex;
		CurrentData = data;
		EMediumItemGridPhantomSpecialSkill value = EMediumItemGridPhantomSpecialSkill.Hide;
		if (data.IsSpecial)
		{
			value = (data.IsInArea ? EMediumItemGridPhantomSpecialSkill.ShowAvailable : EMediumItemGridPhantomSpecialSkill.ShowUnavailable);
		}
		CurrentRedDot = PhantomInteractModel.Instance.CheckPhantomInteractUnlockRedDot(data.MonsterId) && data.InSlotIndex < 0;
		PhantomMediumItemGrid parameters = new PhantomMediumItemGrid
		{
			Data = data,
			MonsterId = data.MonsterInfoId,
			BottomTextId = data.Name,
			Level = data.Cost,
			IsLevelTextUseChangeColor = true,
			SpecialSkill = value,
			IsDisable = !data.IsUnlocked,
			SortNum = data.InSlotIndex + 1,
			IsRedDotVisible = CurrentRedDot,
			QualityId = 1
		};
		SetUseFixedAsync(bUseFixedAsync: true);
		Apply(parameters);
	}

	protected override void OnStart()
	{
		BindOnExtendToggleStateChanged(OnClickEvent);
	}

	private void OnClickEvent(MediumItemGridExtendCallback callback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if ((int)callback.State != 1)
		{
			GetItemGridExtendToggle().SetToggleState((EToggleState)1, false, false, false);
		}
		else if (OnClickCallBack != null && CurrentData != null)
		{
			OnClickCallBack(CurrentData, CurrentIndex);
		}
	}

	public void SetOnClickCallBack(Action<IPhantomInteractGridViewModel, int> call)
	{
		OnClickCallBack = call;
	}
}
