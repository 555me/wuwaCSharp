using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class PhantomManagerConfigNewPropItem : GridProxyAbstract<IPhantomManagerConfigNewSettingDetailInfo>
{
	private enum EItem
	{
		BtnSetProp,
		TexIcon,
		TxtName,
		PanelPreviewState,
		SpriteLock,
		SpriteDiscard,
		PanelEdit,
		ToggleDiscard,
		ToggleLock
	}

	protected IPhantomManagerConfigNewSettingDetailInfo CurData = new PhantomManagerConfigNewSettingDetailInfo();

	protected LevelSequencePlayer? LevelSequence;

	protected EPhantomManagerConfigState CurState;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequence = new LevelSequencePlayer(GetRootItem());
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnClickedDiscard);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(8);
		if (extendToggle2 != null)
		{
			extendToggle2.OnStateChange.Add((Action<EToggleState>)OnClickedLock);
		}
	}

	public override void Refresh(IPhantomManagerConfigNewSettingDetailInfo data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(data.MainPropId);
		CurData = data;
		UUIText? text = GetText(2);
		PropertyIndex value = propertyIndexInfo.Value;
		text.ShowTextNew(value.Name);
		value = propertyIndexInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		RefreshState(data.IsEdit);
	}

	public void RefreshState(bool isEdit, bool needAnim = false)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(isEdit);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!isEdit);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(isEdit);
		}
		EPhantomManagerConfigState propCurrentState = PhantomBattleModel.Instance.GetPhantomConfigData().GetPropCurrentState(CurData);
		if (needAnim && propCurrentState != CurState)
		{
			LevelSequence?.PlayOrReplaySequenceByName("Refresh");
		}
		CurState = propCurrentState;
		if (isEdit)
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(8);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)(propCurrentState == EPhantomManagerConfigState.Lock), false, false, false);
			}
			UUIExtendToggle? extendToggle2 = GetExtendToggle(7);
			if (extendToggle2 != null)
			{
				extendToggle2.SetToggleState((EToggleState)(propCurrentState == EPhantomManagerConfigState.Discard), false, false, false);
			}
		}
		else
		{
			UUISprite? sprite = GetSprite(4);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(propCurrentState == EPhantomManagerConfigState.Lock);
			}
			UUISprite? sprite2 = GetSprite(5);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(propCurrentState == EPhantomManagerConfigState.Discard);
			}
		}
	}

	private void OnClickedDiscard(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		PhantomManagerConfigData phantomConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
		if ((int)state == 0)
		{
			phantomConfigData.SetPropCurrentState(CurData, EPhantomManagerConfigState.Default, isCache: true);
			CurState = EPhantomManagerConfigState.Default;
			return;
		}
		EPhantomManagerConfigState propCurrentState = phantomConfigData.GetPropCurrentState(CurData);
		ScrollingTipsController.Instance.ShowTipsByTextId((propCurrentState == EPhantomManagerConfigState.Default) ? "PhantomProject_ModifyPlan_Des_3" : "PhantomProject_ModifyPlan_Des_5");
		UUIExtendToggle? extendToggle = GetExtendToggle(8);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		phantomConfigData.SetPropCurrentState(CurData, EPhantomManagerConfigState.Discard, isCache: true);
		CurState = EPhantomManagerConfigState.Discard;
	}

	private void OnClickedLock(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		PhantomManagerConfigData phantomConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
		if ((int)state == 0)
		{
			phantomConfigData.SetPropCurrentState(CurData, EPhantomManagerConfigState.Default, isCache: true);
			CurState = EPhantomManagerConfigState.Default;
			return;
		}
		EPhantomManagerConfigState propCurrentState = phantomConfigData.GetPropCurrentState(CurData);
		ScrollingTipsController.Instance.ShowTipsByTextId((propCurrentState == EPhantomManagerConfigState.Default) ? "PhantomProject_ModifyPlan_Des_2" : "PhantomProject_ModifyPlan_Des_4");
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		phantomConfigData.SetPropCurrentState(CurData, EPhantomManagerConfigState.Lock, isCache: true);
		CurState = EPhantomManagerConfigState.Lock;
	}
}
