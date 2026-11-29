using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerHardLevelStarItem : UiPanelBase
{
	private class EComponent
	{
		public const int LookBtn = 0;

		public const int StartNumText = 1;

		public const int DiffColorBg = 2;

		public const int DiffColorText = 3;

		public const int DeBuffNumText = 4;

		public const int NameText = 5;
	}

	private Action? LookBtnClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnLookBtnClick));
		BtnBindInfo = list2;
	}

	public void SetLookBtnClickCallback(Action callback)
	{
		LookBtnClickCallback = callback;
	}

	public void RefreshStar(int starNumber)
	{
		UUIArtText artText = GetArtText(1);
		if (artText != null)
		{
			artText.SetText(((starNumber < 10) ? "0" : "") + starNumber);
		}
	}

	public void SetDifficultyBg(string colorHex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			FColor color = FColor.FromHex(colorHex);
			((UUIItem)sprite).SetColor(color);
		}
	}

	public void SetDifficultyText(string difficultyTextKey)
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, difficultyTextKey);
		}
	}

	public void SetDeBuffNum(int deBuffCount)
	{
		UUIText text = GetText(4);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "Babel_fuhe", new _003C_003Ez__ReadOnlySingleElementList<object>(deBuffCount));
		}
	}

	public void SetNameText(string nameTextKey)
	{
		UUIText text = GetText(5);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, nameTextKey);
		}
	}

	private void OnLookBtnClick()
	{
		LookBtnClickCallback?.Invoke();
	}
}
