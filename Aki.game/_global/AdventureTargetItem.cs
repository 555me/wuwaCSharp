using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AdventureTargetItem : GridProxyAbstract<AdventureTaskRecord>
{
	private enum EAdventureItemNode
	{
		ItemText,
		RewardItem,
		RedirectBtn,
		RewardLayout,
		RedPointItem,
		ProgressText,
		RewardScroll,
		DoingText,
		FinishItem,
		GetButton,
		TextureActiveBg,
		TextureDoneBg,
		ContentItem
	}

	private GenericLayout<CommonItemSmallItemGrid, TItem>? Layout;

	public int AdventureId;

	private AdventureTaskRecord? Data;

	private UUIExtendToggle? ExtendToggle;

	private Action<int>? ClickGetButtonCb;

	private bool Clicking;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnRedirectBtnClick));
		num++;
		span2[num] = (9, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Layout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(3), OnRewardLayoutUpdater);
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		ExtendToggle = (UUIExtendToggle?)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
		ExtendToggle.OnPostAudioEvent.Bind((Action<string>)((string eventPath) =>
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				PostClickAudioEvent(eventPath);
			}
		}));
		ExtendToggle.OnPostAudioStateEvent.Bind((Action<EToggleAudioTransitionState, string>)((EToggleAudioTransitionState state, string eventPath) =>
		{
			if (!string.IsNullOrEmpty(eventPath))
			{
				PostClickAudioEvent(eventPath);
			}
		}));
	}

	private CommonItemSmallItemGrid OnRewardLayoutUpdater()
	{
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.SetUseFixedAsync(bUseFixedAsync: true);
		commonItemSmallItemGrid.ShowReceivedCallBack = (TItem _) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			AdventureTaskRecord? data = Data;
			return data != null && (int)data.Status == 2;
		};
		return commonItemSmallItemGrid;
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)ExtendToggle.OnPostAudioEvent).Unbind();
		((FScriptDelegate)ExtendToggle.OnPostAudioStateEvent).Unbind();
	}

	public override void Refresh(AdventureTaskRecord data, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Invalid comparison between Unknown and I4
		Clicking = false;
		Data = data;
		AdventureTask adventureTaskBase = data.AdventureTaskBase;
		AdventureId = data.AdventureTaskBase.Id;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), adventureTaskBase.TaskText);
		GetItem(1).SetUIActive(false);
		int totalNum = data.GetTotalNum();
		int num = ((Array.IndexOf(AdventureGuideModel.Instance.GetRewardChaptersList(), data.AdventureTaskBase.ChapterId) >= 0) ? totalNum : data.Progress);
		UUIText text = GetText(5);
		if (totalNum != 0)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "Wandering_Log_Task_Prograss", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, totalNum }));
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
		List<TItem> list = new List<TItem>();
		Dictionary<int, int> dropShowInfo = AdventureGuideConfig.Instance.GetDropShowInfo(adventureTaskBase.DropIds);
		foreach (KeyValuePair<int, int> item2 in dropShowInfo)
		{
			int key = item2.Key;
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(key, 0);
			TItem item = new TItem(itemData, dropShowInfo[key]);
			list.Add(item);
		}
		Layout.RefreshByData(list, () =>
		{
			GetScrollViewWithScrollbar(6).ScrollTo(Layout.GetGrid(0), false);
		});
		RootItem.SetUIActive(true);
		SetBtnStatusByTargetState(data.Status, Data.AdventureTaskBase.JumpToLength != 0);
		bool flag = (int)data.Status == 2;
		GetItem(10).SetUIActive(!flag);
		GetItem(11).SetUIActive(flag);
		GetItem(12).SetAlpha(flag ? 0.5f : 1f);
	}

	public void SetClickGetButtonCb(Action<int> cb)
	{
		ClickGetButtonCb = cb;
	}

	private void SetBtnStatusByTargetState(AdventreTaskSate status, bool showRedirect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		RefreshFinishItem(status);
		RefreshGetButton(status);
		RefreshRedirectButton(status, showRedirect);
		RefreshRedItem(status);
		RefreshDoingText(status, showRedirect);
	}

	private void RefreshDoingText(AdventreTaskSate state, bool showRedirect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetItem(7).SetUIActive((int)state == 0 && !showRedirect);
	}

	private void RefreshFinishItem(AdventreTaskSate state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		GetItem(8).SetUIActive((int)state == 2);
	}

	private void RefreshGetButton(AdventreTaskSate state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive((int)state == 1);
	}

	private void RefreshRedirectButton(AdventreTaskSate state, bool showRedirect)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(((int)state == 0) & showRedirect);
	}

	private void RefreshRedItem(AdventreTaskSate state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		GetItem(4).SetUIActive((int)state == 1);
	}

	private void OnClickGetButton()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)Data.Status == 1)
		{
			ClickGetButtonCb?.Invoke(AdventureId);
		}
	}

	private void OnRedirectBtnClick()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!Clicking)
		{
			Clicking = true;
			if ((int)Data.Status == 0)
			{
				HandleJump();
				Clicking = false;
			}
		}
	}

	private void HandleJump()
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		AdventureTaskRecord? data = Data;
		if (((data != null) ? data.AdventureTaskBase.JumpTo() : null) == null)
		{
			return;
		}
		int? num = null;
		string text = null;
		foreach (KeyValuePair<int, string> item in Data.AdventureTaskBase.JumpTo())
		{
			num = item.Key;
			text = item.Value;
		}
		if (!num.HasValue || string.IsNullOrEmpty(text))
		{
			return;
		}
		switch (num.Value)
		{
		case 1:
			UiManager.Instance.OpenView(EUiViewName.QuestView, int.Parse(text));
			break;
		case 2:
		{
			Nullable val = MapConfig.Instance?.GetConfigMark(int.Parse(text));
			if (!val.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Id: ", Data.AdventureTaskBase.Id);
				buffer2[1] = ("Parma: ", text);
				instance2.Error((ELogModule)163, (ELogAuthor)5, "配置了错误的开拓任务跳转参数", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
				MapMark value = val.Value;
				worldMapViewOpenParams.MarkType = (EMarkType)value.ObjectType;
				value = val.Value;
				worldMapViewOpenParams.MarkId = value.MarkId;
				worldMapViewOpenParams.OpenFogId = 0;
				WorldMapViewOpenParams data2 = worldMapViewOpenParams;
				WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false, data2);
			}
			break;
		}
		case 3:
			if (text == EUiViewName.RoleRootView.ToString())
			{
				RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal);
			}
			else
			{
				UiManager.Instance.OpenView((EUiViewName)text);
			}
			break;
		case 4:
		{
			string text2 = text;
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, 0, new List<int>(), (EUiTabViewName)text2);
			break;
		}
		case 5:
		{
			CalabashRootViewData param = new CalabashRootViewData
			{
				TabViewName = (EUiTabViewName)text,
				Param = null
			};
			UiManager.Instance.OpenView(EUiViewName.CalabashRootView, param);
			break;
		}
		case 9:
			ProcessChallengeTabOpen(int.Parse(text));
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id: ", Data.AdventureTaskBase.Id);
			buffer[1] = ("type: ", num);
			instance.Error((ELogModule)163, (ELogAuthor)5, "配置了错误的开拓任务跳转类型", (ReadOnlySpan<(string, object)>)buffer);
			break;
		}
		}
	}

	private void ProcessChallengeTabOpen(int jumpParma)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow((EDungeonType)jumpParma))
		{
			AdventureGuideConfig instance = AdventureGuideConfig.Instance;
			int? num;
			if (instance == null)
			{
				num = null;
			}
			else
			{
				Nullable secondaryGuideDataConf = instance.GetSecondaryGuideDataConf(jumpParma);
				if (!secondaryGuideDataConf.HasValue)
				{
					num = null;
				}
				else
				{
					SecondaryGuideData valueOrDefault = secondaryGuideDataConf.GetValueOrDefault();
					num = valueOrDefault.ConditionGroupId;
				}
			}
			int? num2 = num;
			int valueOrDefault2 = num2.GetValueOrDefault();
			if (valueOrDefault2 > 0)
			{
				Nullable config = ConfigConditionGroupById.GetConfig(valueOrDefault2, true);
				object obj;
				if (!config.HasValue)
				{
					obj = null;
				}
				else
				{
					ConditionGroup valueOrDefault3 = config.GetValueOrDefault();
					obj = valueOrDefault3.HintText;
				}
				string text = (string)obj;
				if (text != null && !StringUtils.IsEmpty(text))
				{
					string text2 = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? "";
					GenericPromptController.Instance.ShowPromptByCode("UnlockCondition", text2);
				}
				else
				{
					GenericPromptController.Instance.ShowPromptByCode("NotOpen");
				}
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			}
		}
		else
		{
			AdventureGuideViewOpenData openData = AdventureGuideController.Instance.CreateChallengeGuideViewOpenData(jumpParma);
			AdventureGuideController.Instance.OpenGuideViewWithOpenData(openData);
		}
	}
}
