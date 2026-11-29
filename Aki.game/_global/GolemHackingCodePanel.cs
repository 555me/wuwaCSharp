using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GolemHackingCodePanel : UiPanelBase
{
	private enum EDefine
	{
		PanelKeyList,
		TexBgSelectFrame,
		PanelHackingKeyGroup,
		PanelLevelIcon,
		SpriteLevel,
		PanelStateList,
		PanelStateBar,
		TxtKeyCount,
		PanelCodeGrid,
		CodeItem,
		BtnHelp,
		BtnReset
	}

	private const int SCAN_INTERNAL = 133;

	private const int SCAN_START = 9;

	private const int RESET_COOLDOWN = 400;

	protected GenericLayout<GolemHackingCodeKeyListItem, List<GolemHackingCodeGridInfo>> CodeLayout;

	protected GenericLayout<GolemHackingCodeIconItem, EGolemHackingBarState> IconLayout;

	protected GenericLayout<GolemHackingCodeKeyBarItem, EGolemHackingBarState> BarLayout;

	protected GenericLayout<GolemHackingCodeInputItem, GolemHackingInputInfo> InputLayout;

	protected int BarAnimCount = -1;

	private double ResetTimeRecord;

	protected GolemHackingGameProxy Proxy;

	public GolemHackingCodePanel(GolemHackingGameProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnClickedHelp));
		num++;
		span2[num] = (11, new Action(OnClickedReset));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitLayout();
		InitGamePlay();
		InitInfo();
	}

	protected void InitLayout()
	{
		CodeLayout = new GenericLayout<GolemHackingCodeKeyListItem, List<GolemHackingCodeGridInfo>>((UUILayoutBase)(object)GetVerticalLayout(0), CreateCodePanelItem);
		IconLayout = new GenericLayout<GolemHackingCodeIconItem, EGolemHackingBarState>((UUILayoutBase)(object)GetVerticalLayout(3), CreateIconItem);
		BarLayout = new GenericLayout<GolemHackingCodeKeyBarItem, EGolemHackingBarState>((UUILayoutBase)(object)GetVerticalLayout(5), CreateBarItem);
		InputLayout = new GenericLayout<GolemHackingCodeInputItem, GolemHackingInputInfo>((UUILayoutBase)(object)GetHorizontalLayout(8), CreateInputItem);
	}

	protected void InitGamePlay()
	{
		Proxy.ResetCodeCallback = OnResetCallBack;
		Proxy.HoverMatrixCallback = OnMatrixHoverCallBack;
		Proxy.UnHoverMatrixCallback = OnMatrixUnHoverCallBack;
		Proxy.EnterCodeCallback = OnMatrixEnterCallBack;
	}

	protected void InitInfo()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(Proxy.NeedHelpBtn());
		}
		Proxy.InitCodePanelInfo();
	}

	protected void RefreshEnterPanel(List<string> inputList, List<GolemHackingCodeEnterResult> codeParam)
	{
		int maxLength = Proxy.GetMaxLength();
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText($"{inputList.Count}/{maxLength}", true);
		}
		int num = Math.Min(inputList.Count, maxLength - 1);
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetAnchorOffsetX((float)(9 + num * 133));
		}
		List<GolemHackingInputInfo> inputDataList = GetInputDataList(inputList, codeParam);
		foreach (GolemHackingCodeKeyListItem layoutItem in CodeLayout.GetLayoutItemList())
		{
			layoutItem.OnMatrixUnHover();
		}
		InputLayout.RefreshByData(inputDataList);
	}

	protected List<GolemHackingInputInfo> GetInputDataList(List<string> inputList, List<GolemHackingCodeEnterResult> codeParam)
	{
		int maxLength = Proxy.GetMaxLength();
		List<GolemHackingInputInfo> list = new List<GolemHackingInputInfo>();
		bool isReset = Proxy.IsRestart && inputList.Count == 0;
		bool isFail = false;
		int num = 0;
		foreach (GolemHackingCodeEnterResult item in codeParam)
		{
			if (item.State == EGolemHackingBarState.Success)
			{
				num++;
			}
			else if (item.State == EGolemHackingBarState.Fail)
			{
				isFail = true;
				break;
			}
		}
		bool isSuccess = num == codeParam.Count;
		int animCount = 0;
		Action<GolemHackingInputInfo, int> action = (GolemHackingInputInfo data, int index) =>
		{
			if (isSuccess | isFail | isReset)
			{
				data.AnimIndex = index + 1;
				if (isReset)
				{
					data.AnimName = "Reset";
				}
				else if (isSuccess)
				{
					animCount++;
					data.AnimName = "Success";
				}
				else if (isFail)
				{
					animCount++;
					data.AnimName = "Fail";
				}
			}
		};
		for (int num2 = 0; num2 < 9; num2++)
		{
			GolemHackingInputInfo golemHackingInputInfo = new GolemHackingInputInfo
			{
				Code = "",
				State = EGolemHackingInputState.Block,
				AnimIndex = 0,
				AnimName = ""
			};
			if (num2 < inputList.Count)
			{
				golemHackingInputInfo.Code = inputList[num2];
				golemHackingInputInfo.State = EGolemHackingInputState.Occupy;
				action(golemHackingInputInfo, num2);
			}
			else if (num2 == inputList.Count && num2 < maxLength)
			{
				golemHackingInputInfo.State = EGolemHackingInputState.Enterring;
				action(golemHackingInputInfo, num2);
			}
			else if (num2 < maxLength)
			{
				golemHackingInputInfo.State = EGolemHackingInputState.Empty;
				action(golemHackingInputInfo, num2);
			}
			list.Add(golemHackingInputInfo);
		}
		if (animCount > 0)
		{
			BarAnimCount = animCount;
		}
		return list;
	}

	protected void RefreshCodePanel(List<GolemHackingCodeEnterResult> codeParam, bool needAnim)
	{
		List<EGolemHackingBarState> list = new List<EGolemHackingBarState>();
		List<List<GolemHackingCodeGridInfo>> list2 = new List<List<GolemHackingCodeGridInfo>>();
		int num = 0;
		int num2 = 0;
		foreach (GolemHackingCodeEnterResult item in codeParam)
		{
			list.Add(item.State);
			if (item.State != EGolemHackingBarState.Default)
			{
				num++;
			}
			if (item.State == EGolemHackingBarState.Fail)
			{
				num2++;
			}
			if (needAnim)
			{
				for (int i = 0; i < item.Code.Count; i++)
				{
					item.Code[i].AnimIndex = i + 1;
				}
			}
			list2.Add(item.Code);
		}
		if (num == codeParam.Count || num2 > 0)
		{
			if (BarAnimCount == -1)
			{
				BarAnimCount = 0;
			}
			BarAnimCount += ((num2 > 0) ? num2 : num);
			if (num2 > 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("IntrusionProtocol_InsufficientBufferTips");
			}
			UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		}
		else
		{
			BarAnimCount = -1;
		}
		CodeLayout.RefreshByData(list2);
		BarLayout.RefreshByData(list);
		IconLayout.RefreshByData(list);
	}

	private void OnClickedHelp()
	{
		List<GolemHackingTipsGirdInfo> helpTipsInfo = Proxy.GetHelpTipsInfo();
		UiManager.Instance.OpenView(EUiViewName.GolemHackingGameTipsPopView, helpTipsInfo);
	}

	private void OnClickedReset()
	{
		double now = Time.Instance.Now;
		if (!(now - ResetTimeRecord < 400.0))
		{
			ResetTimeRecord = now;
			Proxy.Reset();
		}
	}

	private void OnMatrixHoverCallBack(int curIndex, string code)
	{
		foreach (GolemHackingCodeKeyListItem layoutItem in CodeLayout.GetLayoutItemList())
		{
			layoutItem.OnMatrixHover(curIndex, code);
		}
		InputLayout.GetLayoutItemByIndex(curIndex)?.EnterInputCode(code);
	}

	private void OnMatrixUnHoverCallBack()
	{
		foreach (GolemHackingCodeKeyListItem layoutItem in CodeLayout.GetLayoutItemList())
		{
			layoutItem.OnMatrixUnHover();
		}
		foreach (GolemHackingCodeInputItem layoutItem2 in InputLayout.GetLayoutItemList())
		{
			layoutItem2.ClearInputCode();
		}
	}

	private void OnMatrixEnterCallBack(List<string> curEnter, List<GolemHackingCodeEnterResult> codeParam)
	{
		RefreshEnterPanel(curEnter, codeParam);
		RefreshCodePanel(codeParam, curEnter.Count == 0);
	}

	private void OnResetCallBack()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(Proxy.NeedHelpBtn());
		}
		Proxy.InitCodePanelInfo();
		UUITexture? texture = GetTexture(1);
		if (texture != null)
		{
			((UUIItem)texture).SetAnchorOffsetX(9f);
		}
		foreach (GolemHackingCodeKeyListItem layoutItem in CodeLayout.GetLayoutItemList())
		{
			layoutItem.OnMatrixUnHover();
		}
	}

	private void OnBarAnimEnd()
	{
		if (BarAnimCount != -1)
		{
			BarAnimCount--;
			if (BarAnimCount == 0)
			{
				Proxy.OnOneTurnEndAfterAnim();
				UiLayer.Instance.SetShowNormalMaskLayer(show: false);
				BarAnimCount = -1;
			}
		}
	}

	private GolemHackingCodeKeyListItem CreateCodePanelItem()
	{
		return new GolemHackingCodeKeyListItem(Proxy);
	}

	private GolemHackingCodeIconItem CreateIconItem()
	{
		return new GolemHackingCodeIconItem();
	}

	private GolemHackingCodeKeyBarItem CreateBarItem()
	{
		return new GolemHackingCodeKeyBarItem
		{
			OnAnimEndCallback = OnBarAnimEnd
		};
	}

	private GolemHackingCodeInputItem CreateInputItem()
	{
		return new GolemHackingCodeInputItem
		{
			OnBarAnimEnd = OnBarAnimEnd
		};
	}

	public GolemHackingCodeKeyListItem? GetHorizontalPanelByIndex(int index)
	{
		if (CodeLayout.IsLock)
		{
			return null;
		}
		return CodeLayout.GetLayoutItemByIndex(index);
	}
}
