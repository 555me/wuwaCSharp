using System;
using System.Diagnostics;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMonsterItem : LoopScrollMediumItemGrid<TrapDefenseMonsterData>
{
	protected TrapDefenseMonsterData BdBuffData;

	public Action<TrapDefenseMonsterData> OnSelectMonsterItemCallback;

	public Action<TrapDefenseMonsterData> OnClickMonsterItemCallback;

	public Func<TrapDefenseMonsterData, bool> CanExecuteChangeCallback;

	public Func<TrapDefenseMonsterData, string> OnShowNumCallback;

	public bool IsWave { get; set; }

	public TrapDefenseMonsterItem(bool isWave = false)
	{
		IsWave = isWave;
	}

	protected override void OnStart()
	{
		AllComponentLoadedCallback = OnAllComponentLoadedCallback;
	}

	[Conditional("WITH_EDITOR")]
	private void EditorShowActorLabel()
	{
	}

	protected override void OnRefresh(TrapDefenseMonsterData data, bool isSelected, int gridIndex)
	{
		BdBuffData = data;
		UpdateBuffInfo();
	}

	public void UpdateBuffInfo()
	{
		if (!IsAnyComponentLoading)
		{
			TrapDefenseMonsterData bdBuffData = BdBuffData;
			string rightTopValue = OnShowNumCallback?.Invoke(bdBuffData);
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				IconPath = bdBuffData.IconPath,
				QualityIcon = bdBuffData.GetQualityPathGrid(),
				TagPathList = bdBuffData.GetGridTagPathList().ToArray(),
				RightTopValue = rightTopValue,
				Data = bdBuffData
			};
			Apply(parameters);
		}
	}

	public void CheckWaveUpdate(TrapDefenseMonsterWaveData waveData)
	{
		if (IsWave)
		{
			bool flag = TrapDefenseModel.Instance.ViewModelMonster.IsSameWaveAndMonster(waveData, BdBuffData);
			if (IsSelected && !flag)
			{
				(ScrollViewDelegate as ScrollViewDelegate<IGridProxy<TrapDefenseMonsterData>, TrapDefenseMonsterData>)?.ClearSelectInfo();
			}
			SetSelected(flag);
		}
	}

	public override void OnSelected(bool _)
	{
		SetSelected(bSelected: true);
		OnSelectMonsterItemCallback?.Invoke(BdBuffData);
	}

	public override void OnDeselected(bool _)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
		else if (IsSelected)
		{
			SetSelected(bSelected: true);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return CanExecuteChangeCallback?.Invoke(BdBuffData) ?? true;
	}

	protected override void OnExtendToggleClicked()
	{
		OnClickMonsterItemCallback?.Invoke(BdBuffData);
	}

	private void OnAllComponentLoadedCallback()
	{
		if (BdBuffData != Data)
		{
			UpdateBuffInfo();
		}
	}
}
