using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Kurotato.Data;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyDetailBookGridItem : LoopScrollMediumItemGrid<KurotatoEnemyData>
{
	public new KurotatoEnemyData? Data;

	public Action<KurotatoEnemyData>? OnItemClickCallback;

	public Func<KurotatoEnemyData, bool>? CanExecuteChangeCb;

	protected override void OnRefresh(KurotatoEnemyData data, bool isSelected, int gridIndex)
	{
		Data = data;
		SetSelected(isSelected, bForce: true);
		UpdateView();
	}

	public void UpdateView()
	{
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			IconPath = Data.IconPath,
			QualityIcon = Data.GetQualityPathGrid(),
			TagPathList = Data.GetGridTagPathList().ToArray(),
			RightTopValue = ((Data.CountNum > 1) ? $"×{Data.CountNum}" : ""),
			Data = Data
		};
		Apply(parameters);
	}

	protected override void OnExtendToggleClicked()
	{
		OnItemClickCallback?.Invoke(Data);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	protected override bool OnCanExecuteChange()
	{
		if (CanExecuteChangeCb == null)
		{
			return true;
		}
		return CanExecuteChangeCb(Data);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnExtendToggleClicked();
		}
		else if (IsSelected)
		{
			SetSelected(bSelected: true);
		}
	}
}
