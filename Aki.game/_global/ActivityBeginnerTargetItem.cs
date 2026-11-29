using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityBeginnerTargetItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int BgUnfinishItem = 0;

		public const int BgFinishItem = 1;

		public const int RewardItem = 2;

		public const int RewardFinishItem = 3;

		public const int JumpButton = 4;

		public const int TitleText = 5;

		public const int DesText = 6;
	}

	private (int, string) JumpParam = (-1, "");

	private bool EnableJump;

	private int Condition = -1;

	public int DataId = -1;

	private SmallItemGrid? Grid;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnJumpClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Grid = new SmallItemGrid();
		Grid.Initialize(((UActorComponent)GetItem(2)).GetOwner());
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		DataId = data;
		WorldNewJourney activityBeginnerConfig = ActivityBeginnerBookConfig.Instance.GetActivityBeginnerConfig(data);
		RefreshGrid(activityBeginnerConfig);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), activityBeginnerConfig.SourceTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), activityBeginnerConfig.SourceDesc);
		Condition = activityBeginnerConfig.ConditionId;
		if (activityBeginnerConfig.JumpToLength <= 0)
		{
			return;
		}
		foreach (DicIntString item in activityBeginnerConfig.JumpToIter())
		{
			DicIntString current = item;
			JumpParam = (current.Key, current.Value);
		}
	}

	private void RefreshGrid(WorldNewJourney config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		switch (config.SourceType)
		{
		case 1:
		{
			Nullable trialWeaponConfig = WeaponConfig.Instance.GetTrialWeaponConfig(config.SourceId);
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
			{
				Data = null
			};
			int? itemConfigId;
			if (!trialWeaponConfig.HasValue)
			{
				itemConfigId = null;
			}
			else
			{
				TrialWeaponInfo valueOrDefault = trialWeaponConfig.GetValueOrDefault();
				itemConfigId = valueOrDefault.WeaponId;
			}
			propSmallItemGrid.ItemConfigId = itemConfigId;
			PropSmallItemGrid parameters4 = propSmallItemGrid;
			Grid?.Apply(parameters4);
			Grid?.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				WeaponTrialData weaponTrialData = new WeaponTrialData();
				weaponTrialData.SetTrialId(config.SourceId);
				WeaponPreviewViewParam param = new WeaponPreviewViewParam
				{
					WeaponDataList = new WeaponDataBase[1] { weaponTrialData },
					SelectedIndex = 0
				};
				UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
			});
			break;
		}
		case 3:
		{
			PropSmallItemGrid parameters2 = new PropSmallItemGrid
			{
				Data = null,
				ItemConfigId = config.SourceId
			};
			Grid?.Apply(parameters2);
			Grid?.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				ItemController.Instance.OpenItemTipsByItemId(config.SourceId);
			});
			break;
		}
		case 0:
		{
			CharacterSmallItemGrid parameters3 = new CharacterSmallItemGrid
			{
				Data = null,
				ItemConfigId = config.SourceId
			};
			Grid?.Apply(parameters3);
			Grid?.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				List<int> roleIdList = new List<int> { config.SourceId };
				RoleController.Instance.OpenRoleMainView(ERoleAgentType.Preview, 0, roleIdList);
			});
			break;
		}
		case 2:
		{
			PhantomSmallItemGrid parameters = new PhantomSmallItemGrid
			{
				Data = null,
				ItemConfigId = config.SourceId
			};
			Grid?.Apply(parameters);
			Grid?.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
			{
				ItemController.Instance.OpenItemTipsByItemId(config.SourceId);
			});
			break;
		}
		}
	}

	public void SetEnableJump(bool enable)
	{
		EnableJump = enable;
	}

	public void SetFinish(bool isFinish)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!isFinish);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(isFinish);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(isFinish);
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!isFinish);
		}
	}

	private void OnJumpClick()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		if (!EnableJump)
		{
			ConditionGroup value = ConditionConfig.Instance.GetConditionGroupConfig(Condition).Value;
			string hintText = value.HintText;
			ScrollingTipsController.Instance.ShowTipsById(hintText);
			return;
		}
		switch (JumpParam.Item1)
		{
		case 1:
			UiManager.Instance.OpenView(EUiViewName.QuestView, JumpParam.Item2);
			break;
		case 2:
		{
			int markId = (int.TryParse(JumpParam.Item2, out var result3) ? result3 : (-1));
			Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
			if (!configMark.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Type: ", JumpParam.Item1);
				buffer2[1] = ("Parma: ", JumpParam.Item2);
				instance2.Error((ELogModule)202, (ELogAuthor)5, "配置了错误的鸣域新程", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
				MapMark value3 = configMark.Value;
				worldMapViewOpenParams.MarkType = (EMarkType)value3.ObjectType;
				value3 = configMark.Value;
				worldMapViewOpenParams.MarkId = value3.MarkId;
				worldMapViewOpenParams.OpenFogId = 0;
				WorldMapViewOpenParams data = worldMapViewOpenParams;
				WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false, data);
			}
			break;
		}
		case 3:
			if (JumpParam.Item2 == EUiViewName.RoleRootView.ToString())
			{
				RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal);
			}
			else
			{
				UiManager.Instance.OpenView((EUiViewName)JumpParam.Item2);
			}
			break;
		case 4:
		{
			EUiTabViewName value2 = (EUiTabViewName)JumpParam.Item2;
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, 0, new List<int>(), value2);
			break;
		}
		case 5:
		{
			CalabashRootViewData param = new CalabashRootViewData
			{
				TabViewName = (EUiTabViewName)JumpParam.Item2,
				Param = null
			};
			UiManager.Instance.OpenView(EUiViewName.CalabashRootView, param);
			break;
		}
		case 6:
		{
			PayShopController.Instance.OpenPayShopViewWithTab(int.TryParse(JumpParam.Item2, out var result2) ? ((PayShopDefine.EPayShopTabType)result2) : PayShopDefine.EPayShopTabType.Default, 0);
			break;
		}
		case 7:
		{
			ActivityController.Instance.OpenActivityById(int.TryParse(JumpParam.Item2, out var result) ? result : 0);
			break;
		}
		case 8:
			AdventureGuideController.Instance.OpenGuideView((EUiTabViewName)JumpParam.Item2);
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Type: ", JumpParam.Item1);
			buffer[1] = ("Param: ", JumpParam.Item2);
			instance.Error((ELogModule)202, (ELogAuthor)5, "配置了错误的鸣域新程", (ReadOnlySpan<(string, object)>)buffer);
			break;
		}
		}
	}
}
