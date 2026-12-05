using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotographTab : UiPanelBase
{
	private enum EChildType
	{
		RedDot = 1
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUIItem)) };
	}

	protected override void OnBeforeShow()
	{
		RefreshRedDot();
	}

	public void RefreshRedDot()
	{
		ServerStorageBoolean serverStorageBoolean = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)21) as ServerStorageBoolean;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(serverStorageBoolean.Get() ?? true);
		}
	}
}
