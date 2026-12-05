using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;

public class PhantomArenaBattleDetailsFieldItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Icon = 0;

		public const int Button = 1;
	}

	protected PhantomArenaBattleDetailsViewProxy Proxy;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClick)) };
	}

	private void OnClick()
	{
	}

	public void Refresh(PhantomArenaFieldData fieldData)
	{
	}

	public void RegisterProxy(PhantomArenaBattleDetailsViewProxy proxy)
	{
		Proxy = proxy;
	}
}
