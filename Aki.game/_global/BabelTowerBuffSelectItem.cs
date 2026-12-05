using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerBuffSelectItem : GridProxyAbstract<IBabelTowerBuffInfo>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int NameText = 1;

		public const int DesText = 2;

		public const int IconTexture = 3;

		public const int RecommendItem = 4;
	}

	public int BuffId;

	public int LevelId;

	public Action<int>? OnClickToggleCallBack;

	public Action<int>? OnCancelClickToggleCallBack;

	public Func<int, bool>? CanClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			if ((int)GetExtendToggle(0).GetToggleState() == 1)
			{
				return true;
			}
			return CanClickCallBack == null || CanClickCallBack(BuffId);
		}));
		GetExtendToggle(0).OnUndeterminedClicked.Add((Action)OnUndeterminedClicked);
	}

	public override void Refresh(IBabelTowerBuffInfo data, bool isSelected, int gridIndex)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		BuffId = data.Id;
		LevelId = data.LevelId.GetValueOrDefault();
		Nullable config = ConfigBabelTowerBuffById.GetConfig(BuffId, true);
		if (config.HasValue)
		{
			BabelTowerBuff value = config.Value;
			UUIText text = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(text, value.NameText);
			SetTextureByPath(value.Texture, GetTexture(3));
			GetItem(4).SetUIActive(data.IsRecommend);
			RefreshState(data.State);
		}
	}

	public void RefreshState(EBabelTowerBuffState state)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		((UUIItem)text2).SetUIActive(state != EBabelTowerBuffState.Normal);
		bool flag = state != EBabelTowerBuffState.Normal;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag, ref val);
		bool flag2 = state != EBabelTowerBuffState.Normal;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		switch (state)
		{
		case EBabelTowerBuffState.Use:
			LguiUtil.Instance.SetLocalTextNew(text2, "BabelTowerBuffUse");
			break;
		case EBabelTowerBuffState.Lock:
			LguiUtil.Instance.SetLocalTextNew(text2, "BabelTowerBuffLock");
			break;
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickToggleCallBack?.Invoke(BuffId);
		}
		else
		{
			OnCancelClickToggleCallBack?.Invoke(BuffId);
		}
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, false, false, false);
	}

	private void OnUndeterminedClicked()
	{
		BabelTowerItemInfoViewInfo param = new BabelTowerItemInfoViewInfo
		{
			IsDeTerm = false,
			ConfigId = BuffId,
			ShowWays = true
		};
		UiManager.Instance.OpenView(EUiViewName.BabelTowerItemInfoView, param);
	}
}
