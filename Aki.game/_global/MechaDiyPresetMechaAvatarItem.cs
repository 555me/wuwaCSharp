using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPresetMechaAvatarItem : UiPanelBase
{
	private enum EComponents
	{
		IconSprite,
		MechaTxt,
		BannerTexture,
		MechaAvatarTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
	}

	public void Refresh(int modelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		object obj;
		if (!mechaModelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
			obj = valueOrDefault.ModelSprite;
		}
		string path = (string)obj;
		TrySetTextureByPath(path, GetTexture(3));
	}
}
