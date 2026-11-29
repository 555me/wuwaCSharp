using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorPhantomExhibitGrid : GridProxyAbstract<SpringManorPhantomDisplayItem>
{
	private SpringManorPhantomExhibitIconItem? MonsterItem;

	public Func<int, bool>? CanToggleChange;

	public Action<int, int>? OnToggleClick;

	private SpringManorPhantomDisplayItem? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => CanToggleChange == null || CanToggleChange(GridIndex)));
		}
		MonsterItem = new SpringManorPhantomExhibitIconItem();
		MonsterItem.CreateThenShowByActor(((UActorComponent)GetItem(1)).GetOwner());
		MonsterItem.SetToggleInteractive(state: false);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(SpringManorPhantomDisplayItem data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		MonsterItem.Refresh(data);
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(data.PhantomId);
		object obj;
		if (!phantomItemById.HasValue)
		{
			obj = null;
		}
		else
		{
			PhantomItem valueOrDefault = phantomItemById.GetValueOrDefault();
			obj = valueOrDefault.MonsterName;
		}
		if (obj == null)
		{
			obj = "";
		}
		string text = (string)obj;
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.ShowTextNew(text);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.IsSelected);
		}
	}

	private void ToggleClick(EToggleState state)
	{
		if (Data != null)
		{
			OnToggleClick?.Invoke(Data.PhantomId, GridIndex);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}
}
