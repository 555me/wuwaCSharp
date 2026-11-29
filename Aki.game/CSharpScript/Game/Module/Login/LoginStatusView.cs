using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginStatusView : UiViewBase
{
	public enum ELoginStatusCom
	{
		MySelf
	}

	public LoginStatusView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.LoginStatusChange, (Action)RefreshStatus);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LoginStatusChange, (Action)RefreshStatus);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RefreshStatus();
	}

	private void RefreshStatus()
	{
		LoginDefine.ELoginStatus loginStatus = LoginModel.Instance.GetLoginStatus();
		LoginDefine.ELoginStatus? lastFailStatus = LoginModel.Instance.GetLastFailStatus();
		string text = ((!lastFailStatus.HasValue) ? $"登录状态:{loginStatus}" : $"登录状态:{loginStatus}, 上一次失败:{lastFailStatus}");
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}
}
