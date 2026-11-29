using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorBrochureDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTeleportPlayerToEntity_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int configId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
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
						goto IL_00e5;
					}
					val2 = BlackScreenController.Instance.AddBlackScreenAsync("None", "SpringManorBrochureDetailView");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerToEntity_003Ed__31>(ref val, ref this);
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
				val2 = SpringManorModel.Instance.TeleportPlayerToEntity(configId);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportPlayerToEntity_003Ed__31>(ref val, ref this);
					return;
				}
				goto IL_00e5;
				IL_00e5:
				val.GetResult();
				BlackScreenController.Instance.RemoveBlackScreen("Close", "SpringManorBrochureDetailView");
				UiManager.Instance.ResetToBattleView();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardItemLayout;

	private GenericLayout<SpringManorBrochureDetailPointItem, int>? BottomPointLayout;

	private bool IsRewarded;

	private int CurrentDetailPointIndex;

	private readonly List<int> DetailIds = new List<int>();

	private int ActivityId;

	private bool IsHideReward;

	private LevelSequencePlayer? SequencePlayer;

	private int GetCurDetailConfigId
	{
		get
		{
			int currentDetailPointIndex = CurrentDetailPointIndex;
			if (currentDetailPointIndex < 0 || currentDetailPointIndex >= DetailIds.Count)
			{
				return 0;
			}
			return DetailIds[currentDetailPointIndex];
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIScrollViewWithScrollbarComponent)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(12, new Action(OnClickBtnBrochureNext)),
			(13, new Action(OnClickBtnBrochurePre)),
			(11, new Action(OnClickBtnTracking)),
			(14, new Action(OnClickRewardBtn))
		};
	}

	protected override void OnStart()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			rootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		}
		SequencePlayer = new LevelSequencePlayer(RootItem);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		RewardItemLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(9), InitGridItem);
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(5);
		BottomPointLayout = new GenericLayout<SpringManorBrochureDetailPointItem, int>((UUILayoutBase)(object)horizontalLayout, InitPointItem);
	}

	protected override void OnBeforeShow()
	{
		SpringManorBrochureDetailViewOpenParam springManorBrochureDetailViewOpenParam = OpenParam as SpringManorBrochureDetailViewOpenParam;
		ActivityId = springManorBrochureDetailViewOpenParam?.ActivityId ?? 0;
		CurrentDetailPointIndex = springManorBrochureDetailViewOpenParam?.StartIndex ?? 0;
		IsHideReward = springManorBrochureDetailViewOpenParam?.IsHideReward ?? false;
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(ActivityId);
		CaptionItem?.SetTitle(activityById?.GetTitle());
		CaptionItem?.SetHelpCallBack(OnClickMoreButton);
		InitDetailData();
		RefreshPage();
		UpdateArrowBtnVisible();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnBrochureBookItemStateUpdate, (Action)OnBrochureBookItemStateUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnBrochureBookItemStateUpdate, (Action)OnBrochureBookItemStateUpdate);
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "Sequence_Switch_Left" || eventName == "Sequence_Switch_Right")
		{
			BottomPointLayout?.SelectGridProxy(CurrentDetailPointIndex);
			RefreshPage();
		}
	}

	private void OnBrochureBookItemStateUpdate()
	{
		RefreshPage();
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsRewarded
		};
	}

	private SpringManorBrochureDetailPointItem InitPointItem()
	{
		return new SpringManorBrochureDetailPointItem();
	}

	private void OnClickMoreButton()
	{
		int helpId = ActivityModel.Instance.GetActivityById(ActivityId).GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void OnClickRewardBtn()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		int getCurDetailConfigId = GetCurDetailConfigId;
		BookItemInfo val = SpringManorModel.Instance.ActivityData?.GetBookItemDataById(getCurDetailConfigId);
		if (val != null && (int)val.BookItemState == 1)
		{
			SpringManorController.Instance.RequestBrochureReward(ActivityId, EBrochureType.Brochure, getCurDetailConfigId);
		}
	}

	private void InitDetailData()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		DetailIds.Clear();
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(ActivityId, EBrochureType.Brochure);
		if (!val.HasValue)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			Brochure value = val.Value;
			if (num2 >= value.BookItemIdsLength)
			{
				break;
			}
			value = val.Value;
			int num3 = value.BookItemIds(num);
			list.Add(num3);
			if ((SpringManorConfig.Instance?.GetSpringManorBookItemById(num3)).HasValue)
			{
				DetailIds.Add(num3);
			}
			num++;
		}
		BottomPointLayout?.RefreshByData(list, () =>
		{
			BottomPointLayout?.SelectGridProxy(CurrentDetailPointIndex);
		});
	}

	private void RefreshPage()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int getCurDetailConfigId = GetCurDetailConfigId;
		SetDetailInfo(getCurDetailConfigId);
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(ActivityId, EBrochureType.Brochure);
		if (!val.HasValue)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			Brochure value = val.Value;
			if (num2 >= value.BookItemIdsLength)
			{
				break;
			}
			value = val.Value;
			list.Add(value.BookItemIds(num));
			num++;
		}
		BottomPointLayout?.RefreshByData(list, () =>
		{
			BottomPointLayout?.SelectGridProxy(CurrentDetailPointIndex);
		});
	}

	private void SetDetailInfo(int configId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(configId);
		if (!val.HasValue)
		{
			return;
		}
		BookItemState val2 = (BookItemState)2;
		if (!IsHideReward)
		{
			BookItemInfo val3 = SpringManorModel.Instance.ActivityData?.GetBookItemDataById(configId);
			if (val3 == null)
			{
				return;
			}
			val2 = val3.BookItemState;
		}
		bool flag = (int)val2 == 0;
		bool flag2 = (int)val2 == 2;
		bool uIActive = (int)val2 == 1;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		BookItem value;
		if (flag)
		{
			value = val.Value;
			SetTextureByPath(value.ScreenIconPath, GetTexture(1));
			UUIText? text = GetText(3);
			if (text != null)
			{
				value = val.Value;
				text.ShowTextNew(value.GuideText);
			}
			value = val.Value;
			string text2;
			if (!StringUtils.IsBlank(value.DescriptionTitle))
			{
				value = val.Value;
				text2 = value.DescriptionTitle;
			}
			else
			{
				value = val.Value;
				text2 = value.GuideTitle;
			}
			string text3 = text2;
			UUIText? text4 = GetText(4);
			if (text4 != null)
			{
				text4.ShowTextNew(text3);
			}
		}
		else
		{
			UUIText? text5 = GetText(3);
			if (text5 != null)
			{
				value = val.Value;
				text5.ShowTextNew(value.DescriptionText);
			}
			value = val.Value;
			SetTextureByPath(value.ScreenIconDonePath, GetTexture(1));
			UUIText? text6 = GetText(4);
			if (text6 != null)
			{
				value = val.Value;
				text6.ShowTextNew(value.DescriptionTitle);
			}
		}
		SpringManorConfig instance = SpringManorConfig.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			value = val.Value;
			obj = instance.GetRewardItem(value.DroptId);
		}
		List<TItem> rewardItems = (List<TItem>)obj;
		SetRewardItems(rewardItems, flag2);
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		UUIButtonComponent? button2 = GetButton(14);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(flag2);
		}
	}

	public void SetRewardItems(List<TItem>? rewardItems, bool isRewarded)
	{
		IsRewarded = isRewarded;
		bool flag = !IsHideReward && rewardItems != null && rewardItems.Count > 0;
		RewardItemLayout?.SetActive(flag);
		if (flag)
		{
			RewardItemLayout?.RefreshByData(rewardItems);
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	private void OnClickBtnBrochurePre()
	{
		if (CurrentDetailPointIndex > 0)
		{
			SequencePlayer.PlayLevelSequenceByName("Switch_Left");
			CurrentDetailPointIndex--;
			UpdateArrowBtnVisible();
		}
	}

	private void OnClickBtnBrochureNext()
	{
		if (CurrentDetailPointIndex < DetailIds.Count - 1)
		{
			SequencePlayer.PlayLevelSequenceByName("Switch_Right");
			CurrentDetailPointIndex++;
			UpdateArrowBtnVisible();
		}
	}

	private void UpdateArrowBtnVisible()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		int currentDetailPointIndex = CurrentDetailPointIndex;
		UUIButtonComponent? button = GetButton(12);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (val.HasValue)
		{
			UUIItem val2 = val.GetValueOrDefault().Get();
			if (val2 != null)
			{
				val2.SetUIActive(currentDetailPointIndex < DetailIds.Count - 1);
			}
		}
		UUIButtonComponent? button2 = GetButton(13);
		Nullable val3 = ((button2 != null) ? new Nullable(((ULGUIBehaviour)button2).RootUIComp) : ((Nullable)null));
		if (val3.HasValue)
		{
			UUIItem val4 = val3.GetValueOrDefault().Get();
			if (val4 != null)
			{
				val4.SetUIActive(currentDetailPointIndex > 0);
			}
		}
	}

	private void OnClickBtnTracking()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBookItemById(GetCurDetailConfigId);
		if (val.HasValue)
		{
			BookItem value = val.Value;
			if (value.TeleportEntityId > 0)
			{
				UniTaskExtensions.Forget(TeleportPlayerToEntity(GetCurDetailConfigId));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTeleportPlayerToEntity_003Ed__31))]
	private UniTask TeleportPlayerToEntity(int configId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportPlayerToEntity_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.configId = configId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportPlayerToEntity_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
