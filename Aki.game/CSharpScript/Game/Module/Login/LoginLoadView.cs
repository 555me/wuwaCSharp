using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginLoadView : UiPanelBase
{
	private UUIText ProgressText;

	private UUIText DownLoadTipsText;

	public LoginLoadView(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ProgressText = GetText(1);
		DownLoadTipsText = GetText(2);
	}

	public void SetDownLoadTipsTextActive(bool value)
	{
		UUIText downLoadTipsText = DownLoadTipsText;
		if (downLoadTipsText != null)
		{
			((UUIItem)downLoadTipsText).SetUIActive(value);
		}
	}

	public void SetDownLoadTipsText(string textId)
	{
		LguiUtil.Instance.SetLocalText(DownLoadTipsText, textId);
	}

	public void SetProgressSprite(float value)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			sprite.SetFillAmount(value);
		}
	}

	public void SetProgressText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalText(ProgressText, textId, args);
	}
}
