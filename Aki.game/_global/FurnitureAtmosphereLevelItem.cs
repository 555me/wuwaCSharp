using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureAtmosphereLevelItem : UiPanelBase
{
	private IFurnitureAtmosphereLevelData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIText)),
			(5, typeof(UUISliderComponent)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnItemButtonClick)) };
	}

	public void Refresh(IFurnitureAtmosphereLevelData data)
	{
		Data = data;
		RefreshAtmosphereArt();
		RefreshProgress();
		RefreshBg(Data.Level);
	}

	private void RefreshAtmosphereArt()
	{
		if (Data != null)
		{
			GetArtText(3).SetText(Data.Level.ToString());
		}
	}

	private void RefreshProgress()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			Nullable val = SpringManorConfig.Instance?.GetLevelConfigById(Data.Level);
			if (!val.HasValue)
			{
				Log.Instance.Error((ELogModule)321, (ELogAuthor)91, $"获取不到等级配置！{Data.Level}", default(ReadOnlySpan<(string, object)>));
				return;
			}
			MathUtils instance = MathUtils.Instance;
			int curLevelAtmosphere = Data.CurLevelAtmosphere;
			AtmosphereLevel value = val.Value;
			int num = curLevelAtmosphere - value.AtmosphereNeed;
			value = val.Value;
			int num2 = instance.Clamp(num / value.AtmosphereNext, 0, 1);
			GetSlider(5).SetValue((float)num2, true);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "Spring26_MainHud_PassProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { Data.CurLevelAtmosphere, Data.CurLevelMaxAtmosphere }));
		}
	}

	public void RefreshBg(int level)
	{
		int num = 1;
		foreach (int atmosphereLevel in SpringManorDefine.atmosphereLevelList)
		{
			if (level < atmosphereLevel)
			{
				break;
			}
			num++;
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(num == 1);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(num == 2);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(num == 3);
		}
	}

	private void OnItemButtonClick()
	{
		UiManager.Instance.OpenView(EUiViewName.SpringManorAtmosphereLevelView);
	}
}
