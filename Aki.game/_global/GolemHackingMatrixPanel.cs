using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GolemHackingMatrixPanel : UiPanelBase
{
	private enum EDefine
	{
		PanelProgressEmpty,
		PanelHackingTime,
		TxtTime,
		SpriteProgressFill,
		TexBgSelFrameH,
		TexBgSelFrameV,
		PanelHorizon,
		PanelVerticalItem
	}

	private const int GRID_WIDTH = 136;

	private const string TIME_STRING = "{0}:{1}:{2}";

	protected GenericLayout<GolemHackingMatrixVerticalPanel, List<GolemHackingGridInfo>> Layout;

	protected bool NeedTick;

	protected GolemHackingGameProxy Proxy;

	public GolemHackingMatrixPanel(GolemHackingGameProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<GolemHackingMatrixVerticalPanel, List<GolemHackingGridInfo>>((UUILayoutBase)(object)GetHorizontalLayout(6), CreateVertical);
		InitCallback();
		InitGamePlay();
		((UUIItem)GetTexture(5)).SetUIActive(false);
	}

	protected void InitCallback()
	{
		Proxy.ResetMatrixCallback = ResetMatrixCallback;
		Proxy.StartMatrixTickCallback = () =>
		{
			SetNeedTick(value: true);
		};
		Proxy.StopMatrixTickCallback = () =>
		{
			SetNeedTick(value: false);
		};
		Proxy.HoverCodeCallback = HoverCodeCallback;
		Proxy.UnHoverCodeCallback = UnHoverCodeCallback;
		Proxy.OnGetHelpTips = OnGetHelpTips;
	}

	protected void InitGamePlay()
	{
		bool needTick = Proxy.GetNeedTick();
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!needTick);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(needTick);
		}
		if (needTick)
		{
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				sprite.SetFillAmount(1f);
			}
			SetTimeTxt(Proxy.GetMaxTime());
		}
		List<List<GolemHackingGridInfo>> gridInfoMatrix = Proxy.GetGridInfoMatrix();
		Layout.RefreshByData(gridInfoMatrix, () =>
		{
			UpdateBtnActiveState();
		});
	}

	protected void UpdateBtnActiveState()
	{
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.UpdateBtnActiveState();
		}
	}

	protected void OnUnHoverFakeHide(int index, bool reset = false)
	{
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnUnHoverFakeHide(index, reset);
		}
	}

	protected void OnHoverFakeVisible(int index)
	{
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnHoverFakeVisible(index);
		}
	}

	private void SetTimeTxt(double second)
	{
		int num = (int)Math.Floor(Math.Floor(second) / 60.0);
		int num2 = (int)Math.Floor(second) % 60;
		int num3 = (int)Math.Floor(second * 100.0) % 100;
		string text = ((num >= 10) ? num.ToString() : $"0{num}");
		string text2 = ((num2 >= 10) ? num2.ToString() : $"0{num2}");
		string text3 = ((num3 >= 10) ? num3.ToString() : $"0{num3}");
		string text4 = StringUtils.Format("{0}:{1}:{2}", new string[3] { text, text2, text3 });
		UUIText? text5 = GetText(2);
		if (text5 != null)
		{
			text5.SetText(text4, true);
		}
	}

	public void SetNeedTick(bool value)
	{
		NeedTick = value;
	}

	public GolemHackingMatrixCodeButton? GetCodeButtonByIndex(int index)
	{
		if (Layout.IsLock)
		{
			return null;
		}
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			GolemHackingMatrixCodeButton codeButtonByIndex = layoutItem.GetCodeButtonByIndex(index);
			if (codeButtonByIndex != null)
			{
				return codeButtonByIndex;
			}
		}
		return null;
	}

	public UUIItem? GetCodeButtonNavListenerByIndex(int index)
	{
		return GetCodeButtonByIndex(index)?.GetFirstUiItemWithNavListener();
	}

	public GolemHackingMatrixVerticalPanel? GetVerticalPanelByIndex(int index)
	{
		if (Layout.IsLock)
		{
			return null;
		}
		return Layout.GetLayoutItemByIndex(index);
	}

	public void OnTick(float delta)
	{
		if (!NeedTick)
		{
			return;
		}
		var (num, num2) = Proxy.AddCurrentTime(delta);
		if (!(num2 <= 0.0))
		{
			SetTimeTxt(num);
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				sprite.SetFillAmount((float)(num / num2));
			}
			if (num <= 0.0)
			{
				SetNeedTick(value: false);
			}
		}
	}

	private GolemHackingMatrixVerticalPanel CreateVertical()
	{
		return new GolemHackingMatrixVerticalPanel(Proxy)
		{
			OnHoverCallback = OnHoveredGrid,
			OnUnHoverCallback = OnUnHoveredGrid,
			OnClickedCallback = OnClickedGrid
		};
	}

	private void OnHoveredGrid(int index)
	{
		var (num, flag) = Proxy.GetIndexPos(index);
		OnHoverFakeVisible(index);
		((UUIItem)GetTexture(5)).SetUIActive(true);
		((UUIItem)GetTexture(4)).SetUIActive(true);
		if (flag)
		{
			((UUIItem)GetTexture(5)).SetAnchorOffsetX((float)(1 + 136 * num));
		}
		else
		{
			((UUIItem)GetTexture(4)).SetAnchorOffsetY((float)(-1 * (1 + 136 * num)));
		}
		UpdateBtnActiveState();
		Proxy.OnHoveredMatrixGrid(index);
	}

	private void OnUnHoveredGrid(int index)
	{
		bool item = Proxy.GetIndexPos(index).Item2;
		OnUnHoverFakeHide(index);
		if (item)
		{
			((UUIItem)GetTexture(5)).SetUIActive(false);
		}
		else
		{
			((UUIItem)GetTexture(4)).SetUIActive(false);
		}
		Proxy.OnUnHoveredMatrixGrid();
	}

	private void OnClickedGrid(int index)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		(int, bool) tuple = Proxy.OnClickedGrid(index);
		int item = tuple.Item1;
		bool item2 = tuple.Item2;
		UUITexture texture = GetTexture(4);
		UUITexture texture2 = GetTexture(5);
		((UUIItem)texture).SetHierarchyIndex((!item2) ? 1 : 0);
		((UUIItem)texture2).SetHierarchyIndex(item2 ? 1 : 0);
		FColor changeColor = ((UUIItem)texture).changeColor;
		FColor changeColor2 = ((UUIItem)texture2).changeColor;
		if (Info.Instance.IsMobileInputModel() && !Info.Instance.IsInGamepad())
		{
			((UUIItem)texture).SetUIActive(item2);
			((UUIItem)texture2).SetUIActive(!item2);
		}
		bool flag = !item2;
		Nullable val = changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		bool flag2 = item2;
		val = changeColor2;
		((UUIItem)texture2).SetChangeColor(flag2, ref val);
		if (!item2)
		{
			((UUIItem)texture2).SetAnchorOffsetX((float)(1 + 136 * item));
		}
		else
		{
			((UUIItem)texture).SetAnchorOffsetY((float)(-1 * (1 + 136 * item)));
		}
	}

	private void ResetMatrixCallback()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		SetNeedTick(value: false);
		UUITexture texture = GetTexture(4);
		UUITexture? texture2 = GetTexture(5);
		((UUIItem)texture).SetUIActive(true);
		((UUIItem)texture2).SetUIActive(false);
		((UUIItem)texture).SetAnchorOffsetY(-1f);
		((UUIItem)texture).SetHierarchyIndex(0);
		((UUIItem)texture2).SetHierarchyIndex(1);
		FColor changeColor = ((UUIItem)texture).changeColor;
		FColor changeColor2 = ((UUIItem)texture2).changeColor;
		Nullable val = changeColor;
		((UUIItem)texture).SetChangeColor(false, ref val);
		val = changeColor2;
		((UUIItem)texture2).SetChangeColor(true, ref val);
		List<List<GolemHackingGridInfo>> gridInfoMatrix = Proxy.GetGridInfoMatrix();
		Layout.RefreshByData(gridInfoMatrix, () =>
		{
			UpdateBtnActiveState();
		});
		OnUnHoverFakeHide(0, reset: true);
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			sprite.SetFillAmount(1f);
		}
		SetTimeTxt(Proxy.GetMaxTime());
	}

	private void HoverCodeCallback(string value)
	{
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnCodeHover(value);
		}
	}

	private void UnHoverCodeCallback()
	{
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.OnCodeUnHover();
		}
	}

	private List<GolemHackingTipsGirdInfo> OnGetHelpTips()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, GolemHackingMatrixCodeButton> dictionary = new Dictionary<int, GolemHackingMatrixCodeButton>();
		foreach (GolemHackingMatrixVerticalPanel layoutItem in Layout.GetLayoutItemList())
		{
			foreach (GolemHackingMatrixCodeButton item2 in layoutItem.GetAllGrid())
			{
				dictionary[item2.CurData.Index] = item2;
			}
		}
		List<GolemHackingTipsGirdInfo> list = new List<GolemHackingTipsGirdInfo>();
		int padSize = Proxy.GetPadSize();
		for (int i = 0; i < Proxy.OfficialAnswer.Count; i++)
		{
			int num = Proxy.OfficialAnswer[i];
			GolemHackingMatrixCodeButton golemHackingMatrixCodeButton = dictionary[num];
			FVector lGUISpaceAbsolutePosition = golemHackingMatrixCodeButton.GetRootItem().GetLGUISpaceAbsolutePosition();
			GolemHackingTipsGirdInfo item = new GolemHackingTipsGirdInfo
			{
				Index = num,
				NextIndex = ((i < Proxy.OfficialAnswer.Count - 1) ? Proxy.OfficialAnswer[i + 1] : (-1)),
				Size = padSize,
				Code = golemHackingMatrixCodeButton.CurData.Code,
				PosX = lGUISpaceAbsolutePosition.X,
				PosY = lGUISpaceAbsolutePosition.Y,
				PosZ = lGUISpaceAbsolutePosition.Z
			};
			list.Add(item);
		}
		return list;
	}
}
