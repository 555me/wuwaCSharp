using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KurotatoWavePointItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int SpriteLight = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public void SetLightVisible(bool visible)
	{
		((UUIItem)GetSprite(0)).SetUIActive(visible);
	}
}
