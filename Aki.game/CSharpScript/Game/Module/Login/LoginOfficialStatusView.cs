using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Login;

public class LoginOfficialStatusView : UiViewBase
{
	public LoginOfficialStatusView(UiViewInfo viewInfo)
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
		int loginStatus = (int)LoginModel.Instance.GetLoginStatus();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "ELoginStatus", new _003C_003Ez__ReadOnlySingleElementList<object>(loginStatus));
	}
}
