using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleBuffItem : GridProxyAbstract<RogueResGainData>
{
	private RogueResGainData? Data;

	public Action<int>? OnSelectCallback;

	public Action<int>? OnClickBtnDetailCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action<EToggleState>(OnClickExtendToggle)),
			(5, new Action(OnClickBtnDetail))
		};
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.RogueBattleDescModeChange, (Action)RefreshDescText);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RogueBattleDescModeChange, (Action)RefreshDescText);
	}

	private void OnClickExtendToggle(EToggleState state)
	{
		OnSelectCallback?.Invoke(GridIndex);
	}

	private void OnClickBtnDetail()
	{
		OnClickBtnDetailCallback?.Invoke(GridIndex);
	}

	public override void Refresh(RogueResGainData data, bool isSelected, int gridIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable rogueResCharacterBuff = RogueBattleConfig.Instance.GetRogueResCharacterBuff(data.RogueResRoleBuff.ConfigId);
		if (!rogueResCharacterBuff.HasValue)
		{
			return;
		}
		RefreshDescText();
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		RogueResCharacterBuff value = rogueResCharacterBuff.Value;
		instance.SetLocalTextNew(text, value.AffixTitle);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		value = rogueResCharacterBuff.Value;
		SetSpriteByPath(value.AffixIcon, GetSprite(2), setSize: false, null, (bool result) =>
		{
			if (result)
			{
				((UUIItem)GetSprite(2)).SetUIActive(true);
			}
		});
		GetItem(4).SetUIActive(data.RogueResRoleBuff.IsNew);
	}

	private void RefreshDescText()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		Nullable rogueResCharacterBuff = RogueBattleConfig.Instance.GetRogueResCharacterBuff(Data.RogueResRoleBuff.ConfigId);
		if (rogueResCharacterBuff.HasValue)
		{
			RogueResCharacterBuff value;
			if (RogueBattleModel.Instance.DescMode == EDescModel.SIMPLE)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(1);
				value = rogueResCharacterBuff.Value;
				instance.SetLocalTextNew(text, value.AffixDescSimple);
			}
			else
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(1);
				value = rogueResCharacterBuff.Value;
				string affixDesc = value.AffixDesc;
				value = rogueResCharacterBuff.Value;
				instance2.SetLocalTextNew(text2, affixDesc, value.AffixDescParam());
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstBuffDetail")
		{
			UUIItem item = GetItem(5);
			if (item == null)
			{
				return null;
			}
			return new UUIItem[2] { item, item };
		}
		return null;
	}
}
