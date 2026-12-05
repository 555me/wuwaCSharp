using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class WeeklyRogueTokenInfoGrid : LoopScrollMediumItemGrid<int>
{
	public Action<int, bool>? OnSelectedChange;

	public new int Data
	{
		get
		{
			return (int)base.Data;
		}
		set
		{
			base.Data = value;
		}
	}

	public WeeklyRogueTokenInfoGrid()
	{
		Data = 0;
	}

	protected override void OnRefresh(int data, bool isSelected, int gridIndex)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (data == 0)
		{
			PhantomMediumItemGrid parameters = new PhantomMediumItemGrid
			{
				Data = data,
				IsPhantomLock = true,
				BottomTextId = "WeRogueMisssingToken"
			};
			Apply(parameters);
			SetToggleInteractive(state: false);
			return;
		}
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(data);
		if (rogueWeeklyBuffPool.HasValue)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data
			};
			RogueWeeklyBuffPool value = rogueWeeklyBuffPool.Value;
			propMediumItemGrid.IconPath = value.BuffIcon;
			value = rogueWeeklyBuffPool.Value;
			propMediumItemGrid.QualityId = value.Quality;
			propMediumItemGrid.QualityType = (EQualityIconType)3;
			value = rogueWeeklyBuffPool.Value;
			propMediumItemGrid.BottomTextId = value.BuffName;
			PropMediumItemGrid parameters2 = propMediumItemGrid;
			Apply(parameters2);
			SetToggleInteractive(state: true);
		}
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		OnSelectedChange?.Invoke(Data, (int)state == 1);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
		if (fireEvent)
		{
			OnSelectedChange?.Invoke(Data, arg2: true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	public override object GetKey(int data, int gridIndex)
	{
		return Data;
	}
}
