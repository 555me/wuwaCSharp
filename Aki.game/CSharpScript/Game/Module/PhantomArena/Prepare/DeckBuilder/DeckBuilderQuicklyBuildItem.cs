using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderQuicklyBuildItem : GridProxyAbstract<DeckInfo>
{
	private static class EComponents
	{
		public const int ItemToggle = 0;

		public const int DeckNameText = 1;

		public const int CardCountText = 2;

		public const int ElementTexture1 = 3;

		public const int ElementTexture2 = 4;
	}

	protected DeckInfo? Data;

	protected List<UUITexture> CardTextureList = new List<UUITexture>();

	public Action<int>? OnToggleStateChange;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChangeInternal)) };
	}

	protected override void OnStart()
	{
		for (int i = 3; i <= 4; i++)
		{
			CardTextureList.Add(GetTexture(i));
		}
	}

	public override void Refresh(DeckInfo data, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GetText(1).SetText(data.GetDeckName(), true);
		RefreshCountText();
		GetExtendToggle(0).SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		List<ECardElement> elementList = data.GetElementList();
		if (elementList.Count > CardTextureList.Count)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "元素数量超过上限", default(ReadOnlySpan<(string, object)>));
			return;
		}
		for (int i = 0; i < elementList.Count; i++)
		{
			((UUIItem)CardTextureList[i]).SetUIActive(true);
			PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig((int)elementList[i]);
			SetTextureByPath(phantomBattleElementConfig.QuicklyBuildFilterIcon, CardTextureList[i]);
		}
		for (int j = elementList.Count; j < CardTextureList.Count; j++)
		{
			((UUIItem)CardTextureList[j]).SetUIActive(false);
		}
	}

	public void RefreshCountText()
	{
		if (Data != null)
		{
			int unlockCardCountInDeck = PhantomArenaModel.Instance.GetUnlockCardCountInDeck(Data);
			int totalCardCount = Data.GetTotalCardCount();
			if (unlockCardCountInDeck == totalCardCount)
			{
				GetText(2).SetText($"{unlockCardCountInDeck}/{totalCardCount}", true);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(2), "PhantomBattle_1078", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { unlockCardCountInDeck, totalCardCount }));
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	private void OnToggleStateChangeInternal(EToggleState toggleState)
	{
		if (OnToggleStateChange != null)
		{
			OnToggleStateChange(GridIndex);
		}
	}
}
