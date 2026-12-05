using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityLinkageSubView : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TextureBg = 0;

		public const int TextureImage = 1;

		public const int TextStartDate = 2;

		public const int TextEndDate = 3;

		public const int TextLeftTime = 4;

		public const int LayoutTabList = 5;

		public const int ButtonGoto = 6;

		public const int LayoutReward = 7;

		public const int TextTitle = 8;

		public const int ListAnimController = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityLinkageSubView _003C_003E4__this;

		private List<ActivityLinkageTabData> _003CtabInfoList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityLinkageSubView activityLinkageSubView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0289;
					}
					activityLinkageSubView.ButtonItem = new ActivityButtonItem();
					val2 = activityLinkageSubView.ButtonItem.CreateThenShowByActorAsync(((UActorComponent)activityLinkageSubView.GetButton(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				activityLinkageSubView.ButtonItem.SetFunction(activityLinkageSubView.OnClickGotoBtn);
				if (activityLinkageSubView.ActivityData != null)
				{
					activityLinkageSubView.ActivityData.ReadRedDot();
					Nullable config = ConfigActivityById.GetConfig(activityLinkageSubView.ActivityData.Id, true);
					if (config.HasValue)
					{
						LguiUtil instance = LguiUtil.Instance;
						UUIText? text = activityLinkageSubView.GetText(8);
						Activity value = config.Value;
						instance.SetLocalTextNew(text, value.Desc);
						DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(activityLinkageSubView.ActivityData.BeginOpenTime);
						UUIText? text2 = activityLinkageSubView.GetText(2);
						if (text2 != null)
						{
							text2.SetText($"{dataFromTimeStamp.Month}/{dataFromTimeStamp.Day}", true);
						}
						DateTime dataFromTimeStamp2 = TimeUtil.Instance.GetDataFromTimeStamp(activityLinkageSubView.ActivityData.EndOpenTime);
						UUIText? text3 = activityLinkageSubView.GetText(3);
						if (text3 != null)
						{
							text3.SetText($"{dataFromTimeStamp2.Month}/{dataFromTimeStamp2.Day}", true);
						}
						activityLinkageSubView.RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)activityLinkageSubView.GetHorizontalLayout(7), activityLinkageSubView.InitGridItem);
						activityLinkageSubView.TabLayout = new GenericScrollViewNew<ActivityLinkageTabItem, ActivityLinkageTabData>(activityLinkageSubView.GetScrollViewWithScrollbar(5), activityLinkageSubView.InitActivityLinkageTabItem);
						_003CtabInfoList_003E5__2 = activityLinkageSubView.ActivityData.GetTabInfoList();
						val2 = activityLinkageSubView.TabLayout.RefreshByDataAsync(_003CtabInfoList_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_0289;
					}
				}
				goto end_IL_000e;
				IL_0289:
				val.GetResult();
				activityLinkageSubView.TabLayout.SelectGridProxy(0);
				activityLinkageSubView.RefreshUi(_003CtabInfoList_003E5__2[0]);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtabInfoList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtabInfoList_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected ActivityLinkageData? ActivityData { get; set; }

	private ActivityButtonItem? ButtonItem { get; set; }

	private int TabId { get; set; }

	private ActivityLinkageTabData? TabData { get; set; }

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout { get; set; }

	private GenericScrollViewNew<ActivityLinkageTabItem, ActivityLinkageTabData>? TabLayout { get; set; }

	private Nullable UrlConfig { get; set; }

	protected override void OnSetData()
	{
		ActivityData = (ActivityLinkageData)ActivityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UTexture));
		num2++;
		span[num2] = (1, typeof(UTexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIInturnAnimController));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshRedDot));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__33))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => ActivityData.IsReceiveReward(TabId)
		};
	}

	private ActivityLinkageTabItem InitActivityLinkageTabItem()
	{
		ActivityLinkageTabItem activityLinkageTabItem = new ActivityLinkageTabItem();
		activityLinkageTabItem.SetToggleCallBack(TabItemToggleClick);
		return activityLinkageTabItem;
	}

	protected override void OnBeforeShow()
	{
		UUIInturnAnimController? uiInturnAnimController = GetUiInturnAnimController(9);
		if (uiInturnAnimController != null)
		{
			uiInturnAnimController.Play("", -1, false);
		}
	}

	public void TabItemToggleClick(int gridIndex, ActivityLinkageTabData tabData)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		PlaySubViewSequence("Switch");
		TabLayout.SelectGridProxy(gridIndex);
		RefreshUi(tabData);
		LinkageSwitchModuleEvent linkageSwitchModuleEvent = new LinkageSwitchModuleEvent();
		linkageSwitchModuleEvent.i_activity_id = ActivityData.Id;
		linkageSwitchModuleEvent.i_activity_type = (int)ActivityData.Type;
		linkageSwitchModuleEvent.i_id = tabData.TabId;
		linkageSwitchModuleEvent.i_if_finish = (tabData.IsReceive ? 1 : 0);
		LogReportController.Instance.LogReport(linkageSwitchModuleEvent);
	}

	private void RefreshUi(ActivityLinkageTabData tabData)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		TabData = tabData;
		TabId = tabData.TabId;
		Nullable config = ConfigActivityLinkageById.GetConfig(TabId, true);
		if (!config.HasValue)
		{
			return;
		}
		ActivityLinkage value = config.Value;
		SetTextureByPath(value.BgImage, GetTexture(0));
		RefreshTimerText();
		List<TItem> list = new List<TItem>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = config.Value;
			if (num2 >= value.RewardLength)
			{
				break;
			}
			value = config.Value;
			DicIntInt value2 = value.Reward(num).Value;
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(value2.Key, 0);
			value = config.Value;
			value2 = value.Reward(num).Value;
			list.Add(new TItem(itemData, value2.Value));
			num++;
		}
		RewardLayout?.RefreshByData(list);
		RefreshButtonRedDot();
		int languageType = LanguageSystem.Instance.GetLanguageDefineByCode(LanguageSystem.Instance.PackageLanguage).LanguageType;
		Nullable config2 = ConfigActivityLinkageInfoByIdAndLanguage.GetConfig(TabId, languageType, true);
		if (config2.HasValue)
		{
			ActivityLinkageInfo value3 = config2.Value;
			SetTextureByPath(value3.BigImage, GetTexture(1));
			bool flag = !KuroSdkController.Instance.GetIfGlobalSdk();
			UrlConfig = ConfigActivityLinkageUrlByIdAndIsNational.GetConfig(TabId, flag, true);
		}
	}

	private void RefreshTimerText()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		ActivityLinkage value = ConfigActivityLinkageById.GetConfig(TabId, true).Value;
		bool show = value.Show;
		UUIText text = GetText(4);
		((UUIItem)text).SetUIActive(show);
		if (show)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
			string text2 = ActivityModel.Instance.GetRemainTimeText(TabData.EndTimeStamp / 1000, localTextNew) ?? "";
			text.SetText(text2, true);
		}
	}

	private void OnRefreshRedDot(int id)
	{
		if (id == ActivityData.Id)
		{
			RewardLayout.RefreshWithoutDataSync();
			RefreshButtonRedDot();
		}
	}

	private void RefreshButtonRedDot()
	{
		bool redDotVisible = !ActivityData.IsReceiveReward(TabId);
		ButtonItem?.SetRedDotVisible(redDotVisible);
	}

	protected override void OnTimer(float gap)
	{
		if (ActivityData.IsNeedShowTabsChange())
		{
			List<ActivityLinkageTabData> tabInfoList = ActivityData.GetTabInfoList();
			TabLayout.RefreshByData(tabInfoList);
			TabLayout.SelectGridProxy(0);
			RefreshUi(tabInfoList[0]);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData.Id);
		}
		RefreshTimerText();
	}

	private void OnClickGotoBtn()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected I4, but got Unknown
		ActivityLinkageUrl value = UrlConfig.Value;
		if (string.IsNullOrEmpty(value.LinkUrl))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)72, "联动页链接为空", new ReadOnlySpan<(string, object)>(("tabId", (object)TabId)));
			return;
		}
		string text = PublicUtil.Instance.OverridePackageId ?? KuroSdkController.Instance.GetPackageId();
		value = UrlConfig.Value;
		string text2 = value.LinkUrl + "?packageId=" + text;
		value = UrlConfig.Value;
		if (value.IsNeedToken)
		{
			text2 = text2 + "&" + PublicUtil.Instance.GetPublicInfo();
		}
		value = UrlConfig.Value;
		bool isNational = value.IsNational;
		if (!isNational)
		{
			text2 = text2 + "&language=" + LanguageSystem.Instance.PackageLanguage;
		}
		PublicUtil instance = PublicUtil.Instance;
		string originUrl = text2;
		value = UrlConfig.Value;
		text2 = instance.GetExtendExternalUrl(originUrl, value.IsInternalLink);
		string platformStr = KuroSdkModel.Instance.GetPlatformStr();
		text2 = text2 + "&platform=" + platformStr;
		value = UrlConfig.Value;
		if (value.IsInternalLink)
		{
			KuroSdkController.Instance.SdkOpenUrlWnd("", text2);
		}
		else
		{
			KuroSdkController.Instance.OpenExternalUrl(text2);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("url", text2);
		buffer[1] = ("是否为国内包体", isNational);
		instance2.Info((ELogModule)199, (ELogAuthor)72, "联动页打开链接", (ReadOnlySpan<(string, object)>)buffer);
		LinkageClickGoEvent linkageClickGoEvent = new LinkageClickGoEvent();
		linkageClickGoEvent.i_activity_id = ActivityData.Id;
		linkageClickGoEvent.i_activity_type = (int)ActivityData.Type;
		linkageClickGoEvent.i_id = TabId;
		LogReportController.Instance.LogReport(linkageClickGoEvent);
		ActivityLinkageData? activityData = ActivityData;
		if (activityData == null || !activityData.IsReceiveReward(TabId))
		{
			ActivityLinkageController.Instance.RequestReward(TabId);
		}
	}
}
