using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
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

	private const string PLACE_MECHA_AVATAR_PATH = "/Game/Aki/UI/UIEditor/UiMecha/Image/MechaDIY/MechaAvatar/T_MechaAvatar_01.T_MechaAvatar_01";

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
		TrySetTextureByPath("/Game/Aki/UI/UIEditor/UiMecha/Image/MechaDIY/MechaAvatar/T_MechaAvatar_01.T_MechaAvatar_01", GetTexture(3));
	}
}
