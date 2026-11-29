using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingKeyBuffFloatView : UiViewBase
{
	private enum EDefine
	{
		Tex,
		Txt
	}

	public BossPilingKeyBuffFloatView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceFinishEvent("Start", OnStartAnimEnd);
		RefreshBuffInfo();
	}

	protected bool RefreshBuffInfo()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (BossPilingModel.Instance.InstKeyBuffList.Count == 0)
		{
			CloseMe();
			return false;
		}
		int id = BossPilingModel.Instance.InstKeyBuffList[0];
		BossPilingModel.Instance.InstKeyBuffList.RemoveAt(0);
		BossPilingBuff value = BossPilingConfig.Instance.GetBuffInfo(id).Value;
		SetTextureByPath(value.Icon, GetTexture(0));
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(value.Name);
		}
		return true;
	}

	private void OnStartAnimEnd(string _)
	{
		if (RefreshBuffInfo())
		{
			UiViewSequence?.PlayOrReplaySequenceByName("Start");
		}
	}
}
