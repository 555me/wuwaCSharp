using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueFloatTipsView : UiViewBase
{
	protected IRogueTipsData? Data;

	public MapRogueFloatTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		Data = OpenParam as IRogueTipsData;
		if (Data != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.TextId, Data.TextParam);
		}
	}

	protected override void OnAfterShow()
	{
		CloseMe((bool _) =>
		{
			Data?.FinishCallback?.Invoke();
		});
	}
}
