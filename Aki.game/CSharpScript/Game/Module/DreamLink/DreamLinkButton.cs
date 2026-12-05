using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkButton : UiPanelBase
{
	private class EButtonDefine
	{
		public const int Toggle = 0;

		public const int RedDot = 1;

		public const int PanelDone = 2;

		public const int PanelLock = 3;

		public const int SpriteIcon = 4;
	}

	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => false));
		GetExtendToggle(0).OnPointUpCallBack.Bind((Action<EToggleState>)OnClickButton);
	}

	public void SetRedDotState(bool bVisible)
	{
		GetItem(1).SetUIActive(bVisible);
	}

	public void SetFinishedState(bool isFinished)
	{
		GetItem(2).SetUIActive(isFinished);
	}

	public void BindButtonFunction(Action func)
	{
		ButtonFunction = func;
	}

	public void SetToggleEnable(bool bEnable)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)((!bEnable) ? 2 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
		GetItem(3).SetUIActive(!bEnable);
		UUISprite sprite = GetSprite(4);
		bool flag = !bEnable;
		Nullable val2 = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val2);
	}

	private void OnClickButton(EToggleState _)
	{
		ButtonFunction?.Invoke();
	}
}
