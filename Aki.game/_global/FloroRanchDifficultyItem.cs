using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchDifficultyItem : GridProxyAbstract<FloroRanchSubDungeonData>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int TextTitle = 1;

		public const int SpriteFinished = 2;

		public const int SpriteLock = 3;

		public const int ItemRedDot = 4;
	}

	private FloroRanchSubDungeonData Data;

	protected Action<FloroRanchSubDungeonData>? OnToggleCallBack;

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
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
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

	public override void Refresh(FloroRanchSubDungeonData data, bool isSelected, int gridIndex)
	{
		Data = data;
		EFloroRanchDifficulty difficulty = (EFloroRanchDifficulty)data.Difficulty;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), FloroRanchDefine.FloroRanchDifficultyTextId[difficulty]);
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsUnLock);
		}
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.IsFinished);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.HasRedDot);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(Data);
		}
	}

	public void SetToggleCallBack(Action<FloroRanchSubDungeonData> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override object GetKey(FloroRanchSubDungeonData data, int displayIndex)
	{
		return data.Id;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		if (Data.HasRedDot)
		{
			FloroRanchController.Instance.RequestSubDungeonRead(Data.Id);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}
}
