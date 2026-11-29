using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattleLevelInfoView : UiPanelBase
{
	private enum EComponent
	{
		Scroll,
		LevelDesc,
		PnlLevelTarget,
		TextTargetTitle,
		LevelTargetLayout,
		LevelTargetLayoutItem
	}

	private GenericLayout<PinballBattleLevelInfoTargetItem, PinballBattleLevelInfoTargetData>? StarLayout;

	public new IPinballBattleLevelInfoViewParam OpenParam { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
		Func<PinballBattleLevelInfoTargetItem> gridProxyCreateFunction = InitStarItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		StarLayout = new GenericLayout<PinballBattleLevelInfoTargetItem, PinballBattleLevelInfoTargetData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private PinballBattleLevelInfoTargetItem InitStarItem()
	{
		return new PinballBattleLevelInfoTargetItem();
	}

	protected override void OnBeforeShow()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(OpenParam.LevelId);
		if (!pinballLevelConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)88, "找不到关卡配置", new ReadOnlySpan<(string, object)>(("LevelId", (object)OpenParam.LevelId)));
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		PinballLevelConfig value = pinballLevelConfigById.Value;
		instance.TrySetLocalTextNew(text, value.Desc);
		switch (OpenParam.LevelType)
		{
		case EPinballLevelShowType.Normal:
		case EPinballLevelShowType.Tower:
		{
			GetItem(2).SetUIActive(true);
			List<PinballBattleLevelInfoTargetData> list2 = new List<PinballBattleLevelInfoTargetData>();
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				value = pinballLevelConfigById.Value;
				if (num4 >= value.StarCondLength)
				{
					break;
				}
				value = pinballLevelConfigById.Value;
				int targetId = value.StarCond(num3);
				Nullable pinballLevelTargetConfigById = PinballConfig.Instance.GetPinballLevelTargetConfigById(targetId);
				PinballBattleLevelInfoTargetData pinballBattleLevelInfoTargetData = new PinballBattleLevelInfoTargetData
				{
					IsSpecial = false
				};
				PinballLevelTarget value3 = pinballLevelTargetConfigById.Value;
				bool isFinish;
				if (value3.CondType != 2)
				{
					isFinish = OpenParam.StarInfo[num3] > 0;
				}
				else
				{
					int score = OpenParam.Score;
					value3 = pinballLevelTargetConfigById.Value;
					isFinish = score >= value3.NeedNum;
				}
				pinballBattleLevelInfoTargetData.IsFinish = isFinish;
				value3 = pinballLevelTargetConfigById.Value;
				pinballBattleLevelInfoTargetData.Desc = value3.CondDesc;
				value3 = pinballLevelTargetConfigById.Value;
				pinballBattleLevelInfoTargetData.Value = value3.NeedNum;
				PinballBattleLevelInfoTargetData item2 = pinballBattleLevelInfoTargetData;
				list2.Add(item2);
				num3++;
			}
			StarLayout?.RefreshByData(list2);
			break;
		}
		case EPinballLevelShowType.Cow:
		{
			GetItem(2).SetUIActive(true);
			List<PinballBattleLevelInfoTargetData> list = new List<PinballBattleLevelInfoTargetData>();
			int num = 0;
			while (true)
			{
				int num2 = num;
				value = pinballLevelConfigById.Value;
				if (num2 >= value.ScoreLevelRewardLength)
				{
					break;
				}
				value = pinballLevelConfigById.Value;
				Nullable val = value.ScoreLevelReward(num);
				if (val.HasValue)
				{
					DicIntInt value2 = val.Value;
					int key = value2.Key;
					PinballBattleLevelInfoTargetData item = new PinballBattleLevelInfoTargetData
					{
						IsSpecial = true,
						IsFinish = (OpenParam.Score >= key),
						Desc = "Pinball_Level_Conditon04",
						Value = key
					};
					list.Add(item);
				}
				num++;
			}
			StarLayout?.RefreshByData(list);
			break;
		}
		case EPinballLevelShowType.Daily:
			GetItem(2).SetUIActive(false);
			break;
		}
	}
}
