using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRoleDescribeComponent : UiPanelBase
{
	private class EComponent
	{
		public const int RoleNameText = 0;

		public const int UpItem = 1;

		public const int StarLayout = 2;

		public const int AttrTexture = 3;

		public const int AttrBgSprite = 4;

		public const int AttrSprite = 5;
	}

	private int RoleId;

	private LevelSequencePlayer? LevelSequencePlayer;

	private SimpleGenericLayout? StarLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
		StarLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(2));
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		GetItem(1).SetUIActive(false);
	}

	public void Update(int roleId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(RoleId);
		if (roleInfoById.HasValue)
		{
			UUIText? text = GetText(0);
			RoleInfo value = roleInfoById.Value;
			text.ShowTextNew(value.Name);
			CommonConfig instance = CommonConfig.Instance;
			value = roleInfoById.Value;
			Nullable elementConfig = instance.GetElementConfig(value.ElementId);
			UUITexture texture = GetTexture(3);
			UUISprite sprite = GetSprite(4);
			ElementInfo value2 = elementConfig.Value;
			SetTextureByPath(value2.Icon, texture);
			value2 = elementConfig.Value;
			SetSpriteByPath(value2.GachaElementBgSpritePath, sprite, setSize: false);
			value = roleInfoById.Value;
			UpdateQuality(value.QualityId);
		}
	}

	private void UpdateQuality(int quality)
	{
		StarLayout.RebuildLayout(quality);
	}
}
