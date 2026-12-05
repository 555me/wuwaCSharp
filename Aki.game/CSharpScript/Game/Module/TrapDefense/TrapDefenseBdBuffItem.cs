using System;
using System.Diagnostics;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdBuffItem : LoopScrollMediumItemGrid<TrapDefenseBdBuffData>
{
	protected TrapDefenseBdBuffData BdBuffData;

	public Action<TrapDefenseBdBuffData, TrapDefenseBdBuffItem> OnSelectBuffItemCallback;

	public Action<TrapDefenseBdBuffData> OnClickBuffItemCallback;

	public Func<TrapDefenseBdBuffData, bool> CanExecuteChangeCallback;

	public Func<TrapDefenseBdBuffData, bool> OnIsShowBdBuffLockStateCallback;

	public Func<TrapDefenseBdBuffData, bool> OnIsNewTagStateCallback;

	public Func<TrapDefenseBdBuffData, TrapDefenseBdBuff> OnGetBdBuffConfig;

	private bool IsNeedUpdate;

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
		AllComponentLoadedCallback = OnAllComponentLoadedCallback;
	}

	protected override void OnRefresh(TrapDefenseBdBuffData data, bool isSelected, int gridIndex)
	{
		BdBuffData = data;
		UpdateBuffInfo();
	}

	public void UpdateBuffInfo()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (IsAnyComponentLoading)
		{
			IsNeedUpdate = true;
			return;
		}
		TrapDefenseBdBuffData bdBuffData = BdBuffData;
		bool flag = OnIsShowBdBuffLockStateCallback?.Invoke(bdBuffData) ?? false;
		TrapDefenseBdBuff config = OnGetBdBuffConfig?.Invoke(bdBuffData) ?? bdBuffData.BdBuffConfig;
		string bottomTextId = (flag ? ETrapDefenseTextKey.BdBuffLockShowName.ToString() : config.Name);
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			IconPath = config.Icon,
			QualityId = bdBuffData.Config.Quality,
			IsLockVisible = flag,
			IsDisable = flag,
			BottomTextId = bottomTextId,
			IsUpGrade = bdBuffData.IsStrengthen(config),
			IsNewVisible = OnIsNewTagStateCallback?.Invoke(bdBuffData),
			SubIconPath = config.SubIcon,
			Data = bdBuffData
		};
		Apply(parameters);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
		OnSelectBuffItemCallback?.Invoke(BdBuffData, this);
	}

	public override void OnDeselected(bool fireEvent)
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
		OnClickBuffItemCallback?.Invoke(BdBuffData);
	}

	private void OnAllComponentLoadedCallback()
	{
		if (IsNeedUpdate)
		{
			IsNeedUpdate = false;
			UpdateBuffInfo();
		}
	}

	[Conditional("WITH_EDITOR")]
	private void EditorShowActorLabel()
	{
	}
}
