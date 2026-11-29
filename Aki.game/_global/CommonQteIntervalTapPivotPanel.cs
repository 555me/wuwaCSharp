using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class CommonQteIntervalTapPivotPanel : UiPanelBase
{
	private enum EChildType
	{
		TexControl
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public void SetFillAmount(float fillAmount)
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			texture.SetFillAmount(fillAmount);
		}
	}
}
