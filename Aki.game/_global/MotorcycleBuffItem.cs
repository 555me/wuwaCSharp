using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleBuffItem : UiPanelBase
{
	private static class EBuffItemComponentDefine
	{
		public const int Self = 0;

		public const int BgSprite = 1;

		public const int IconTexture = 2;

		public const int DescText = 3;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText))
		};
	}

	public void SetDesc(IBuffGateDesc buffInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		Nullable buffGateConfigById = MotorcycleArrowConfig.Instance.GetBuffGateConfigById(buffInfo.BuffGateId);
		if (buffGateConfigById.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			MotorFightBuffGate value = buffGateConfigById.Value;
			instance.SetLocalTextNew(text, value.DetailDesc, new _003C_003Ez__ReadOnlySingleElementList<object>(buffInfo.Desc.Item1));
			value = buffGateConfigById.Value;
			Nullable config = ConfigMotorFightQualityById.GetConfig(value.Quality, true);
			MotorcycleArrowConfig instance2 = MotorcycleArrowConfig.Instance;
			value = buffGateConfigById.Value;
			Nullable collectionTypeConfigById = instance2.GetCollectionTypeConfigById(value.Type);
			MotorFightItemType value2 = collectionTypeConfigById.Value;
			SetTextureByPath(value2.TextureIcon, GetTexture(2));
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				MotorFightQuality value3 = config.Value;
				((UUIItem)sprite).SetColor(FColor.FromHex(value3.BgColor));
			}
		}
	}
}
