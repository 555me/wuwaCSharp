using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueDungeonDataItem : AutoAttachItem<int>
{
	private int Data;

	private readonly ULGUICanvas? Canvas;

	public Action<RogueDungeonDataItem>? OnToggleClick;

	public Action<int>? OnSelectCall;

	public Func<int, bool>? CheckToggleCanClick;

	public const int SORT_MAX = 1;

	public const int SORT_EMPTY = 0;

	public RogueDungeonDataItem(AActor? uiItem = null)
		: base((AActor?)null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = uiItem.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		Canvas = (ULGUICanvas?)(object)((componentByClass is ULGUICanvas) ? componentByClass : null);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(SelectedItem)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CheckCanClick);
		}
	}

	public override void OnSelect()
	{
		if (OnSelectCall != null && Data != 0)
		{
			OnSelectCall(Data);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		Canvas.SetSortOrder(1, true);
	}

	protected override void OnUnSelect()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		Canvas.SetSortOrder(0, true);
	}

	protected override void OnRefreshItem(int data)
	{
		Data = data;
		RefreshCover();
		RefreshState();
	}

	protected override void OnMoveItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void RefreshCover()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (Data == 0)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_SelectLevelPixEmpty");
			SetTextureByPath(resourcePath, GetTexture(1));
			return;
		}
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(Data, true);
		if (config.HasValue)
		{
			RogueResDungeonConfig value;
			string text;
			if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Female)
			{
				value = config.Value;
				text = value.IconM;
			}
			else
			{
				value = config.Value;
				text = value.IconF;
			}
			string path = text;
			SetTextureByPath(path, GetTexture(1));
		}
	}

	private void RefreshState()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (Data == 0)
		{
			((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(false);
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		((UUISelectableComponent)GetExtendToggle(0)).SetSelfInteractive(true);
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(Data, true);
		if (config.HasValue)
		{
			RogueResDungeonConfig value = config.Value;
			RogueResTheme value2 = ConfigRogueResThemeById.GetConfig(value.SeasonId, true).Value;
			bool flag = ListExtensions.IndexOf<int>((IReadOnlyList<int>)value2.Insts(), Data) == 0;
			ERogueResInstState instDungeonState = ActivityPermanentRogueModel.Instance.GetInstDungeonState(Data);
			UUIItem? item3 = GetItem(3);
			if (item3 != null)
			{
				item3.SetUIActive(!flag && instDungeonState == ERogueResInstState.Lock);
			}
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(instDungeonState == ERogueResInstState.Finished);
			}
		}
	}

	private void SelectedItem(EToggleState toggleState)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		OnToggleClick?.Invoke(this);
	}

	private bool CheckCanClick()
	{
		if (CheckToggleCanClick != null)
		{
			return CheckToggleCanClick(Data);
		}
		return true;
	}

	public int? GetData()
	{
		return Data;
	}

	public void UnSelectWhenEnter()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		Canvas.SetSortOrder(0, true);
	}
}
