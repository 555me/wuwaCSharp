using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightGridMediumItemGrid : MediumItemGrid
{
	public Action<MotorFightItemData> OnClickCallBack = delegate
	{
	};

	public new MotorFightItemData Data => base.Data as MotorFightItemData;

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
		BindOnExtendToggleStateChanged(OnClickToggle);
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	public void Refresh(MotorFightItemData data)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		base.Data = data;
		Nullable motorFightQuality = MotorFightConfig.Instance.GetMotorFightQuality(data.Quality);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		MotorFightQuality value = motorFightQuality.Value;
		propMediumItemGrid.QualityIcon = value.SmallGridBg;
		propMediumItemGrid.IconPath = data.Icon;
		propMediumItemGrid.BottomTextId = data.Name;
		propMediumItemGrid.IsLockVisible = !data.IsUnLock;
		propMediumItemGrid.IsDisable = !data.IsUnLock;
		propMediumItemGrid.IsNewVisible = data.HasItemRedDot;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
	}

	private void OnClickToggle(MediumItemGridExtendCallback _)
	{
		Data.ReadItemRedDot();
		SetNewVisible(false);
		OnClickCallBack(Data);
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetItemGridExtendToggle().SetToggleState(val, false, false, false);
	}
}
