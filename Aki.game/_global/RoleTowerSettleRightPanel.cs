using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerSettleRightPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int PnlBuffOffset = 0;

		public const int BuffItemScroll = 1;

		public const int UiItemItemBaseA = 2;

		public const int BtnLook = 3;

		public const int TxtCurrLevel = 4;

		public const int TxtNextLevel = 5;

		public const int TxtAllExp = 6;

		public const int TexFillY = 7;

		public const int TexFillW = 8;

		public const int TxtAddExp = 9;

		public const int UpgradeDescScroll = 10;

		public const int UiItemNewLevelBuffDesc = 11;

		public const int ArrowItem = 12;

		public const int TxtEchoTip = 13;
	}

	private GenericScrollViewNew<RoleTowerSettleTokenItem, RoleTowerBuffDetailItemData>? BuffList;

	private GenericScrollViewNew<RoleTowerSettleUpgradeItem, RoleTowerFeatureData>? UpgradeList;

	private const float ECHO_EXP_TWEEN_TIME = 0.5f;

	private ULTweener? EchoExpTweener;

	private FLTweenFloatSetterDynamic? EchoExpSetter;

	private Action? PendingEchoExpAnim;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUIText)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickLook)) };
	}

	protected override void OnStart()
	{
		BuffList = new GenericScrollViewNew<RoleTowerSettleTokenItem, RoleTowerBuffDetailItemData>(GetScrollViewWithScrollbar(1), () =>
		{
			RoleTowerSettleTokenItem roleTowerSettleTokenItem = new RoleTowerSettleTokenItem();
			roleTowerSettleTokenItem.SetClickCallback(OnClickBuffItem);
			return roleTowerSettleTokenItem;
		});
		UpgradeList = new GenericScrollViewNew<RoleTowerSettleUpgradeItem, RoleTowerFeatureData>(GetScrollViewWithScrollbar(10), () => new RoleTowerSettleUpgradeItem());
		EchoExpSetter = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(SetEchoExpFill));
	}

	protected override void OnBeforeDestroy()
	{
		KillEchoExpTweener();
		PendingEchoExpAnim = null;
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(SetEchoExpFill));
		EchoExpSetter = null;
	}

	public void Refresh(bool playEchoAnim = true)
	{
		RefreshBuffs();
		RefreshEcho(playEchoAnim);
	}

	private void RefreshBuffs()
	{
		IReadOnlyList<RoleTowerTokenCount> lastSettleGainTokens = RoleTowerModel.Instance.GetLastSettleGainTokens();
		bool flag = lastSettleGainTokens.Count > 0;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (!flag)
		{
			BuffList?.RefreshByData(new List<RoleTowerBuffDetailItemData>());
			return;
		}
		List<RoleTowerBuffDetailItemData> list = new List<RoleTowerBuffDetailItemData>();
		foreach (RoleTowerTokenCount item2 in lastSettleGainTokens)
		{
			list.Add(new RoleTowerBuffDetailItemData
			{
				TokenId = item2.TokenId,
				Count = item2.Count
			});
		}
		BuffList?.RefreshByData(list);
	}

	private void OnClickBuffItem(int tokenId)
	{
		RoleTowerModel.Instance.OpenBuffDetailView(tokenId);
	}

	private void RefreshEcho(bool playEchoAnim)
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		int curEchoLevel = RoleTowerModel.Instance.GetCurEchoLevel();
		int curEchoExp = RoleTowerModel.Instance.GetCurEchoExp();
		int lastSettleEchoOldLevel = RoleTowerModel.Instance.GetLastSettleEchoOldLevel();
		int lastSettleEchoOldExp = RoleTowerModel.Instance.GetLastSettleEchoOldExp();
		bool flag = curEchoLevel > lastSettleEchoOldLevel;
		bool flag2 = curEchoLevel >= RoleTowerModel.Instance.GetMaxEchoLevelIndex();
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag && !flag2);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(13), flag ? "RoleTowerSettleEchoUpgradeDes" : "RoleTowerSettleEchoNoUpgradeDes", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { lastSettleEchoOldLevel, curEchoLevel }));
		if (flag)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText($"Lv {lastSettleEchoOldLevel}", true);
			}
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText($"Lv {curEchoLevel}", true);
			}
		}
		else
		{
			UUIText? text4 = GetText(4);
			if (text4 != null)
			{
				text4.SetText($"Lv {curEchoLevel}", true);
			}
			UUIText? text5 = GetText(5);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(false);
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		RoleTowerFeatureData roleTowerFeatureData = null;
		foreach (RoleTowerEchoLevel echoLevelCfg in RoleTowerModel.Instance.GetEchoLevelCfgList())
		{
			RoleTowerEchoLevel current = echoLevelCfg;
			dictionary[current.LevelIndex] = current.Exp;
			if (current.LevelIndex == curEchoLevel)
			{
				roleTowerFeatureData = new RoleTowerFeatureData
				{
					Desc = current.Desc,
					DescParams = current.DescParam()
				};
			}
		}
		int num = (dictionary.TryGetValue(curEchoLevel, out var value) ? value : 0);
		int value2 = ComputeAddExp(dictionary, lastSettleEchoOldLevel, lastSettleEchoOldExp, curEchoLevel, curEchoExp);
		UUIText? text6 = GetText(9);
		if (text6 != null)
		{
			text6.SetText($"+{value2}", true);
		}
		bool flag3 = lastSettleEchoOldLevel >= RoleTowerModel.Instance.GetMaxEchoLevelIndex();
		int num2 = (dictionary.TryGetValue(lastSettleEchoOldLevel, out var value3) ? value3 : 0);
		KillEchoExpTweener();
		PendingEchoExpAnim = null;
		if (flag2 & flag3)
		{
			UUIText? text7 = GetText(6);
			if (text7 != null)
			{
				text7.SetText("-/-", true);
			}
			UUITexture? texture = GetTexture(7);
			if (texture != null)
			{
				texture.SetFillAmount(0f);
			}
			UUITexture? texture2 = GetTexture(8);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(true);
			}
			UUITexture? texture3 = GetTexture(8);
			if (texture3 != null)
			{
				texture3.SetFillAmount(1f);
			}
		}
		else if (flag2)
		{
			UUIText? text8 = GetText(6);
			if (text8 != null)
			{
				text8.SetText($"{value2}/-", true);
			}
			float oldFill = ((num2 > 0) ? Math.Clamp((float)lastSettleEchoOldExp / (float)num2, 0f, 1f) : 0f);
			UUITexture? texture4 = GetTexture(8);
			if (texture4 != null)
			{
				((UUIItem)texture4).SetUIActive(true);
			}
			UUITexture? texture5 = GetTexture(8);
			if (texture5 != null)
			{
				texture5.SetFillAmount(oldFill);
			}
			if (playEchoAnim)
			{
				SetEchoExpFill(oldFill);
				PendingEchoExpAnim = () =>
				{
					PlayEchoExpTween(oldFill, 1f, null);
				};
			}
			else
			{
				SetEchoExpFill(1f);
			}
		}
		else
		{
			UUIText? text9 = GetText(6);
			if (text9 != null)
			{
				text9.SetText($"{curEchoExp}/{num}", true);
			}
			RefreshEchoExpBar(flag, curEchoExp, lastSettleEchoOldExp, num, num2, playEchoAnim);
		}
		List<RoleTowerFeatureData> list = new List<RoleTowerFeatureData>();
		if (flag && roleTowerFeatureData != null && !string.IsNullOrEmpty(roleTowerFeatureData.Desc))
		{
			list.Add(roleTowerFeatureData);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 0);
			}
		}
		UpgradeList?.RefreshByData(list);
	}

	private void RefreshEchoExpBar(bool hasUpgrade, int curExp, int oldExp, int needExp, int oldNeed, bool playEchoAnim)
	{
		float curFill = ((needExp > 0) ? Math.Clamp((float)curExp / (float)needExp, 0f, 1f) : 0f);
		if (!hasUpgrade)
		{
			float oldFill = ((needExp > 0) ? Math.Clamp((float)oldExp / (float)needExp, 0f, 1f) : 0f);
			UUITexture? texture = GetTexture(8);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			UUITexture? texture2 = GetTexture(8);
			if (texture2 != null)
			{
				texture2.SetFillAmount(oldFill);
			}
			if (!playEchoAnim)
			{
				SetEchoExpFill(curFill);
				return;
			}
			SetEchoExpFill(oldFill);
			PendingEchoExpAnim = () =>
			{
				PlayEchoExpTween(oldFill, curFill, null);
			};
			return;
		}
		if (!playEchoAnim)
		{
			UUITexture? texture3 = GetTexture(8);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(false);
			}
			SetEchoExpFill(curFill);
			return;
		}
		float oldLevelFill = ((oldNeed > 0) ? Math.Clamp((float)oldExp / (float)oldNeed, 0f, 1f) : 0f);
		UUITexture? texture4 = GetTexture(8);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(true);
		}
		UUITexture? texture5 = GetTexture(8);
		if (texture5 != null)
		{
			texture5.SetFillAmount(oldLevelFill);
		}
		SetEchoExpFill(oldLevelFill);
		PendingEchoExpAnim = () =>
		{
			PlayEchoExpTween(oldLevelFill, 1f, () =>
			{
				UUITexture? texture6 = GetTexture(8);
				if (texture6 != null)
				{
					((UUIItem)texture6).SetUIActive(false);
				}
				PlayEchoExpTween(0f, curFill, null);
			});
		};
	}

	public void PlayEchoExpAnim()
	{
		Action? pendingEchoExpAnim = PendingEchoExpAnim;
		PendingEchoExpAnim = null;
		pendingEchoExpAnim?.Invoke();
	}

	private void PlayEchoExpTween(float start, float end, Action? onComplete)
	{
		KillEchoExpTweener();
		SetEchoExpFill(start);
		EchoExpTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, EchoExpSetter, start, end, 0.5f, 0f, (LTweenEase)0);
		EchoExpTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			EchoExpTweener = null;
			onComplete?.Invoke();
		}));
	}

	private void SetEchoExpFill(float value)
	{
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			texture.SetFillAmount(value);
		}
	}

	private void KillEchoExpTweener()
	{
		if (EchoExpTweener != null)
		{
			EchoExpTweener.Kill(false);
			EchoExpTweener = null;
		}
	}

	private static int ComputeAddExp(Dictionary<int, int> levelExp, int oldLevel, int oldExp, int curLevel, int curExp)
	{
		if (curLevel <= oldLevel)
		{
			return Math.Max(0, curExp - oldExp);
		}
		int num = 0;
		if (levelExp.TryGetValue(oldLevel, out var value))
		{
			num += Math.Max(0, value - oldExp);
		}
		for (int i = oldLevel + 1; i < curLevel; i++)
		{
			if (levelExp.TryGetValue(i, out var value2))
			{
				num += value2;
			}
		}
		return num + curExp;
	}

	private void OnClickLook()
	{
		RoleTowerModel.Instance.OpenStarEchoView(ERoleTowerStarEchoTab.Echo);
	}
}
