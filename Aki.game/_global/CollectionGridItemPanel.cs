using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class CollectionGridItemPanel : LoopScrollSmallItemGrid<MotorcycleArrowCollectionItemData>
{
	private static class EComponents
	{
		public const int SpriteQuality = 0;

		public const int TextureIcon = 1;

		public const int ItemText = 2;

		public const int TextName = 3;

		public const int SpriteBg = 4;

		public const int ItemAddPanel = 5;

		public const int ItemBottomAddPanel = 6;

		public const int ToggleRoot = 7;

		public const int SpriteSkinQuality = 8;

		public const int ItemAdditionBottomA = 9;
	}

	public bool NeedSelectedState = true;

	public Action<MotorcycleArrowCollectionItemData> OnClickCallBack = (MotorcycleArrowCollectionItemData _) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnRefresh(MotorcycleArrowCollectionItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(MotorcycleArrowCollectionItemData data)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		MotorFightItem config = data.Config;
		Nullable config2 = ConfigMotorFightQualityById.GetConfig(config.Quality, true);
		MotorFightQuality value = config2.Value;
		SetSpriteByPath(value.SmallGridBg, GetSprite(0), setSize: false);
		SetTextureByPath(config.Icon, GetTexture(1));
		GetText(3).SetText("x" + data.Num, true);
		Nullable config3 = ConfigMotorFightItemTypeById.GetConfig(config.Type, true);
		MotorFightItemType value2 = config3.Value;
		SetLeftTopIconVisible(value2.Icon);
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickCallBack(Data as MotorcycleArrowCollectionItemData);
		if (!NeedSelectedState)
		{
			SetToggleState(state: false);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(7).SetToggleState(val, false, false, false);
	}
}
