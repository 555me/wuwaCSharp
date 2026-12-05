using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeActivityView(UiViewInfo info) : UiTickViewBase(info)
{
	private class ERoguelikeActivityViewDefine
	{
		public const int CaptionItem = 0;

		public const int TxtTitle = 1;

		public const int BtnSkillTree = 2;

		public const int BtnDoor = 3;

		public const int BtnConfirm = 4;

		public const int TexBg = 5;

		public const int BtnRewardShop = 6;

		public const int TxtRewardShopProgress = 7;

		public const int SkillRedItem = 8;

		public const int AchievementRedItem = 9;

		public const int ShopRedItem = 10;

		public const int TxtSubTitle = 11;

		public const int ActivityTimeText = 12;

		public const int ActivityEndItem = 13;

		public const int BlackFlowerItem = 14;

		public const int BtnBossChallenge = 15;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRequest_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeActivityView _003C_003E4__this;

		private UniTask<RoguelikeLastInfoResponse?> _003ClastInfoTask_003E5__2;

		private UniTask<RogueInstExtraInfoResponse> _003CextraInfoTask_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<(RoguelikeLastInfoResponse, RogueInstExtraInfoResponse)> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeActivityView roguelikeActivityView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e8;
				}
				Awaiter<(RoguelikeLastInfoResponse, RogueInstExtraInfoResponse)> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0155;
				}
				RogueSeasonData val3 = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
				if (val3 != null)
				{
					UniTask val4 = RoguelikeController.Instance.RoguelikeTalentInfoRequest(val3.SeasonId);
					_003ClastInfoTask_003E5__2 = RoguelikeController.Instance.RoguelikeLastInfoRequestAsync();
					_003CextraInfoTask_003E5__3 = RoguelikeController.Instance.RoguelikeInstExtraInfoRequest();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRequest_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_00e8;
				}
				Log.Instance.Error((ELogModule)217, (ELogAuthor)38, "肉鸽赛季数据不存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00e8:
				val.GetResult();
				val2 = UniTask.WhenAll<RoguelikeLastInfoResponse, RogueInstExtraInfoResponse>(_003ClastInfoTask_003E5__2, _003CextraInfoTask_003E5__3).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(RoguelikeLastInfoResponse, RogueInstExtraInfoResponse)>, _003CInitRequest_003Ed__32>(ref val2, ref this);
					return;
				}
				goto IL_0155;
				IL_0155:
				var (val5, val6) = val2.GetResult();
				if (val6 == null)
				{
					Log.Instance.Error((ELogModule)217, (ELogAuthor)38, "RoguelikeInstExtraInfoRequest失败,RoguelikeActivityView界面初始化失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					RepeatedField<int> unlockedPhantomIds = val6.RogueInstExtraInfo.UnlockedPhantomIds;
					roguelikeActivityView.NewUnlockPhantomList = roguelikeActivityView.GetNewUnlockPhantomList((IReadOnlyList<int>)unlockedPhantomIds);
					if (val5 != null && val5.HasData)
					{
						roguelikeActivityView.LastInfo = val5.RoguelikeLastInfos[0];
					}
					if (val5 != null)
					{
						RogueArchiveInfo tempRogueArchiveInfo = val5.TempRogueArchiveInfo;
						if (((tempRogueArchiveInfo != null) ? new bool?(tempRogueArchiveInfo.HasData) : ((bool?)null)) == true)
						{
							roguelikeActivityView.TempAchieveInfo = ((val5 != null) ? val5.TempRogueArchiveInfo : null);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClastInfoTask_003E5__2 = default;
				_003CextraInfoTask_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClastInfoTask_003E5__2 = default;
			_003CextraInfoTask_003E5__3 = default;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeActivityView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeActivityView roguelikeActivityView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					roguelikeActivityView.ActivityRogueData = ActivityRogueController.Instance.GetCurrentActivityData();
					if (roguelikeActivityView.ActivityRogueData != null)
					{
						val2 = roguelikeActivityView.InitRequest();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "RoguelikeActivityView没有活动数据", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0145;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ee;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0222:
					roguelikeActivityView.NormalInstButton = new RoguelikeActivityNormalInstButton();
					val2 = roguelikeActivityView.NormalInstButton.CreateThenShowByActorAsync(((UActorComponent)roguelikeActivityView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0145:
					val.GetResult();
					roguelikeActivityView.AddChild(roguelikeActivityView.BlackFlowerComponent);
					goto IL_0168;
					IL_01ee:
					val.GetResult();
					roguelikeActivityView.BossChallengeButton.SetButtonCallback(roguelikeActivityView.OnBtnBossChallengeClick);
					roguelikeActivityView.RefreshBossChallengeButton();
					goto IL_0222;
					IL_00b8:
					val.GetResult();
					if (RoguelikeModel.Instance.HasBlackFlowerDrop())
					{
						roguelikeActivityView.BlackFlowerComponent = new RoguelikeBlackFlowerItem();
						val2 = roguelikeActivityView.BlackFlowerComponent.CreateByActorAsync(((UActorComponent)roguelikeActivityView.GetItem(14)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0145;
					}
					roguelikeActivityView.GetItem(14).SetUIActive(false);
					goto IL_0168;
					IL_0168:
					if (RoguelikeModel.Instance.HasBossChallengeMode())
					{
						roguelikeActivityView.BossChallengeButton = new RoguelikeChallengeButtonItem();
						val2 = roguelikeActivityView.BossChallengeButton.CreateThenShowByActorAsync(((UActorComponent)roguelikeActivityView.GetItem(15)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_01ee;
					}
					roguelikeActivityView.GetItem(15).SetUIActive(false);
					goto IL_0222;
				}
				val.GetResult();
				roguelikeActivityView.NormalInstButton.SetButtonCallback(roguelikeActivityView.OnBtnConfirmClick);
				roguelikeActivityView.RefreshLastInfo();
				end_IL_000e:;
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

	protected PopupCaptionItem? CaptionItem;

	private ActivityRogueData? ActivityRogueData;

	private RoguelikeBlackFlowerItem? BlackFlowerComponent;

	private RoguelikeChallengeButtonItem? BossChallengeButton;

	private RoguelikeActivityNormalInstButton? NormalInstButton;

	private RoguelikeLastInfo? LastInfo;

	private RogueArchiveInfo? TempAchieveInfo;

	private List<int> NewUnlockPhantomList = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnSkillTreeClick));
		num++;
		span2[num] = (3, new Action(OnBtnDoorClick));
		num++;
		span2[num] = (6, new Action(OnBtnShop));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		});
		Nullable localConfig = ActivityRogueData.LocalConfig;
		if (localConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(11);
			Activity value = localConfig.Value;
			instance.SetLocalTextNew(text, value.DescTheme);
			RefreshUi();
			if (NewUnlockPhantomList.Count > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.RoguelikePhantomNewUnlockView, NewUnlockPhantomList);
			}
			EventSystem.Instance.Add<int>(EEventName.RoguelikeArchiveSaved, ClearTempAchieveInfo);
		}
	}

	protected override void OnBeforeShow()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RogueSkillUnlock, GetItem(8));
		RedDotController.Instance.BindRedDot(ERedDotName.RoguelikeAchievement, GetItem(9));
		RedDotController.Instance.BindRedDot(ERedDotName.RoguelikeShop, GetItem(10), (bool newState, int _) =>
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(newState);
			}
		});
	}

	protected override void OnBeforeHide()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.RogueSkillUnlock);
		RedDotController.Instance.UnBindRedDot(ERedDotName.RoguelikeAchievement);
		RedDotController.Instance.UnBindRedDot(ERedDotName.RoguelikeShop);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoguelikeCurrencyUpdate, (Action)RefreshUi);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoguelikeCurrencyUpdate, (Action)RefreshUi);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoguelikeArchiveSaved, ClearTempAchieveInfo);
	}

	protected override void OnTick(float delta)
	{
		RefreshRemainTime();
	}

	protected void OnBtnShop()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityRogueData.GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
			return;
		}
		RogueSeasonData seasonData = ActivityRogueData.SeasonData;
		if (seasonData != null)
		{
			Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(seasonData.SeasonId);
			RogueSeason value = rogueSeasonConfigById.Value;
			if (value.ShopId != 0)
			{
				PayShopViewData payShopViewData = new PayShopViewData();
				int num = 1;
				List<int> list = new List<int>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<int> span = CollectionsMarshal.AsSpan(list);
				int index = 0;
				ref int reference = ref span[index];
				value = rogueSeasonConfigById.Value;
				reference = value.ShopId;
				payShopViewData.ShowShopIdList = list;
				value = rogueSeasonConfigById.Value;
				payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)value.ShopId;
				RoguelikeModel.Instance.RecordRoguelikeShopRedDot();
				PayShopController.Instance.OpenPayShopView(payShopViewData);
			}
		}
	}

	protected void OnBtnSkillTreeClick()
	{
		if (ActivityRogueData.GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
			return;
		}
		RogueSeasonData val = ActivityRogueData?.SeasonData;
		if (val != null)
		{
			RoguelikeController.Instance.OpenRoguelikeSkillView(val.SeasonId);
		}
	}

	protected void OnBtnDoorClick()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityRogueData.GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
			return;
		}
		RogueSeasonData val = ActivityRogueData?.SeasonData;
		if (val != null)
		{
			RogueSeason value = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId).Value;
			if (value.Achievement != 0)
			{
				UiManager.Instance.OpenView(EUiViewName.RoguelikeAchievementView);
			}
		}
	}

	private void RefreshLastInfo()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		RoguelikeLastInfo? lastInfo = LastInfo;
		bool processingState = lastInfo != null && (int)lastInfo.ModeType == 1;
		RoguelikeLastInfo? lastInfo2 = LastInfo;
		bool processingState2 = lastInfo2 != null && (int)lastInfo2.ModeType == 2;
		BossChallengeButton?.SetProcessingState(processingState2);
		NormalInstButton?.SetProcessingState(processingState);
	}

	private void RefreshBossChallengeButton()
	{
		BossChallengeButton?.SetTxtScore(ActivityRogueData.SeasonData.TowerTrialBestClearCount);
	}

	private bool CheckTempAchieveExist()
	{
		if (TempAchieveInfo == null)
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoguelikeTempArchiveProcessConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		Action<bool> clearTempAchieveInfo = (bool isSuccess) =>
		{
			if (isSuccess)
			{
				ClearTempAchieveInfo(0);
			}
		};
		Action value = () =>
		{
			RoguelikeController.Instance.RoguelikeAchieveGiveUpRequest(clearTempAchieveInfo);
		};
		Action value2 = () =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			RogueArchiveInfoData rogueArchiveInfoData = new RogueArchiveInfoData();
			rogueArchiveInfoData.Update(TempAchieveInfo);
			RoguelikeAchieveViewInfo viewInfo = new RoguelikeAchieveViewInfo
			{
				Mode = ERoguelikeAchieveViewMode.Archive,
				TempRecordInfo = rogueArchiveInfoData
			};
			UniTaskExtensions.Forget(RoguelikeController.Instance.OpenRoguelikeAchieveView(viewInfo));
		};
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[2] = value2;
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	private bool CheckLastInfoExist()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		if (LastInfo == null || LastInfo.InstId == 0)
		{
			return false;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(((int)LastInfo.ModeType == 2) ? EConfirmBoxConfigId.RoguelikeBossChallengeLeaveArchiveConfirm : EConfirmBoxConfigId.RoguelikeNormalLeaveArchiveConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		if ((int)LastInfo.ModeType == 1)
		{
			confirmBoxDataNew.SetTextArgs(LastInfo.CurLayer.ToString(), LastInfo.MaxLayer.ToString());
		}
		Action<bool> clearLastInfo = (bool isSuccess) =>
		{
			if (isSuccess)
			{
				ClearLastInfo();
				RefreshBossChallengeButton();
			}
		};
		Action value = () =>
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Invalid comparison between Unknown and I4
			RoguelikeLastInfo? lastInfo = LastInfo;
			if (lastInfo != null && (int)lastInfo.ModeType == 1)
			{
				RoguelikeController.Instance.RoguelikeResultRequest(LastInfo.InstId, clearLastInfo);
			}
			RoguelikeLastInfo? lastInfo2 = LastInfo;
			if (lastInfo2 != null && (int)lastInfo2.ModeType == 2)
			{
				RoguelikeController.Instance.RoguelikeBossChallengeResultRequest(LastInfo.InstId, clearLastInfo);
			}
		};
		Action value2 = () =>
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Invalid comparison between Unknown and I4
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Invalid comparison between Unknown and I4
			if (RoleController.Instance.IsInRoleTrial())
			{
				GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
			}
			else
			{
				RoguelikeLastInfo? lastInfo = LastInfo;
				if (lastInfo != null && (int)lastInfo.ModeType == 1)
				{
					UniTaskExtensions.Forget<bool>(RoguelikeController.Instance.RoguelikeStartRequest(isContinue: true, LastInfo.InstId, new List<int>(), 0));
				}
				RoguelikeLastInfo? lastInfo2 = LastInfo;
				if (lastInfo2 != null && (int)lastInfo2.ModeType == 2)
				{
					RoguelikeController.Instance.RoguelikeBossChallengeStartRequest(LastInfo.InstId, 0);
				}
			}
		};
		confirmBoxDataNew.FunctionMap[1] = value;
		confirmBoxDataNew.FunctionMap[2] = value2;
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		return true;
	}

	protected void OnBtnConfirmClick()
	{
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
		}
		else if (ActivityRogueData.GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
		}
		else if (!CheckTempAchieveExist() && !CheckLastInfoExist())
		{
			RoguelikeController.Instance.EnterCurrentRogueEntrance();
		}
	}

	protected void OnBtnBossChallengeClick()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (RoleController.Instance.IsInRoleTrial())
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleDungeonsLimit");
		}
		else if (ActivityRogueData.GetRogueActivityState() == ERogueActivityState.Close)
		{
			ScrollingTipsController.Instance.ShowTipsById("Rogue_Function_End_Tip");
		}
		else if (!CheckTempAchieveExist() && !CheckLastInfoExist())
		{
			RoguelikeAchieveViewInfo viewInfo = new RoguelikeAchieveViewInfo
			{
				Mode = ERoguelikeAchieveViewMode.UseArchive
			};
			UniTaskExtensions.Forget(RoguelikeController.Instance.OpenRoguelikeAchieveView(viewInfo));
		}
	}

	private void ClearTempAchieveInfo(int slotId)
	{
		TempAchieveInfo = null;
	}

	private void ClearLastInfo()
	{
		LastInfo = null;
		RefreshLastInfo();
	}

	protected void RefreshUi()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueData?.SeasonData;
		if (val != null)
		{
			Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
			int num;
			if (!paramConfigBySeasonId.HasValue)
			{
				num = 1;
			}
			else
			{
				RogueParam valueOrDefault = paramConfigBySeasonId.GetValueOrDefault();
				num = valueOrDefault.WeekTokenMaxCount;
			}
			int num2 = num;
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "Roguelike_ActivityMain_ScoreProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { val.TokenItemCount, num2 }));
		}
		RefreshRemainTime();
	}

	protected void RefreshRemainTime()
	{
		UUIItem item = GetItem(13);
		UUIText text = GetText(12);
		switch (ActivityRogueData.GetRogueActivityState())
		{
		case ERogueActivityState.Open:
		{
			NormalInstButton?.SetActive(visibility: true);
			BossChallengeButton?.SetActive(visibility: true);
			item.SetUIActive(false);
			double remainTime = (double)ActivityRogueData.EndOpenTime - TimeUtil.Instance.GetServerTime();
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
			text.SetText(remainTimeDataFormat.CountDownText, true);
			break;
		}
		case ERogueActivityState.ReceiveReward:
			NormalInstButton?.SetActive(visibility: false);
			BossChallengeButton?.SetActive(visibility: false);
			item.SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "Rogue_Function_End_Tip");
			break;
		default:
			NormalInstButton?.SetActive(visibility: false);
			BossChallengeButton?.SetActive(visibility: false);
			item.SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "Rogue_Function_End_Tip");
			break;
		}
	}

	[AsyncStateMachine(typeof(_003CInitRequest_003Ed__32))]
	private UniTask InitRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRequest_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRequest_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<int> GetNewUnlockPhantomList(IReadOnlyList<int> unlockPhantomList)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)35) as ServerStorageSet;
		foreach (int unlockPhantom in unlockPhantomList)
		{
			Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(unlockPhantom);
			if (roguePhantomConfig.HasValue)
			{
				RoguePokemon value = roguePhantomConfig.Value;
				if (value.UnlockInst != 0 && !serverStorageSet.Has(unlockPhantom))
				{
					serverStorageSet.Add(unlockPhantom);
					list.Add(unlockPhantom);
				}
			}
		}
		return list;
	}
}
