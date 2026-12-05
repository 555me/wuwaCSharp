using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ArtemisQteRingSingleAreaItem : UiPanelBase
{
	private class EComponents
	{
		public const int TextureArea = 0;

		public const int TextureAreaHighLight = 1;
	}

	private FName ProgressParamName = new FName("Progress");

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture))
		};
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ProgressParamName = FName.op_Implicit((string)null);
	}

	public void SetFillAmount(float amount)
	{
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			texture.SetFillAmount(amount);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			texture2.SetFillAmount(amount);
		}
	}

	public void SetCustomMaterialScalarParameter(float amount)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetCustomMaterialScalarParameter(ProgressParamName, amount);
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIBatchGeometryRenderable)texture2).SetCustomMaterialScalarParameter(ProgressParamName, amount);
		}
	}

	public void SetHighLight(bool isHighLight)
	{
		((UUIItem)GetTexture(0)).SetUIActive(!isHighLight);
		((UUIItem)GetTexture(1)).SetUIActive(isHighLight);
	}

	public ArtemisQteRingSingleAreaItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
