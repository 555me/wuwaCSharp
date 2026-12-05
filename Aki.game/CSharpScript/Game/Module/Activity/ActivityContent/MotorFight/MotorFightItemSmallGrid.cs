using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightItemSmallGrid : LoopScrollSmallItemGrid<MotorFightItemData>
{
	private class EComponents
	{
		public const int SpriteQuality = 0;

		public const int TextureIcon = 1;

		public const int ItemTextPanel = 2;

		public const int TextNum = 3;

		public const int SpriteBg = 4;

		public const int ItemBottomAddPanel = 5;

		public const int ItemAddPanel = 6;

		public const int ToggleRoot = 7;
	}

	public new MotorFightItemData? Data => base.Data as MotorFightItemData;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnRefresh(MotorFightItemData data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		base.Data = data;
		Nullable motorFightQuality = MotorFightConfig.Instance.GetMotorFightQuality(data.Quality);
		MotorFightQuality value = motorFightQuality.Value;
		SetSpriteByPath(value.SmallGridBg, GetSprite(0), setSize: false);
		SetTextureByPath(data.Icon, GetTexture(1));
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.Count.ToString(), true);
		}
		Nullable motorFightItemType = MotorFightConfig.Instance.GetMotorFightItemType(data.Type);
		MotorFightItemType value2 = motorFightItemType.Value;
		SetLeftTopIconVisible(value2.Icon);
	}

	private void OnClickToggle(EToggleState _)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(7);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		UiManager.Instance.OpenView(EUiViewName.MotorFightItemTips, Data);
	}
}
