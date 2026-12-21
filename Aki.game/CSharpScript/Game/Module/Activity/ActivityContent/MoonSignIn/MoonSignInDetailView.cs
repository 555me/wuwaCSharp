using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

public class MoonSignInDetailView : UiViewBase
{
	private class EComponentDefine
	{
		public const int GoOnBtn = 0;

		public const int PreviousBtn = 1;

		public const int NextBtn = 2;

		public const int IllustratedUnLockItem = 3;

		public const int IllustratedLockItem = 4;

		public const int WishingItem = 5;

		public const int BackBtn = 6;

		public const int NextBtnItem = 10;

		public const int PreviousBtnItem = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoonSignInDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoonSignInDetailView CS_0024_003C_003E8__locals15 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals15.IllustratedUnLockItem = new IllustratedUnLockItem();
					list.Add(CS_0024_003C_003E8__locals15.IllustratedUnLockItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(3)).GetOwner()));
					CS_0024_003C_003E8__locals15.IllustratedLockItem = new IllustratedLockItem();
					list.Add(CS_0024_003C_003E8__locals15.IllustratedLockItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals15.WishingItem = new WishingItem();
					list.Add(CS_0024_003C_003E8__locals15.WishingItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				CS_0024_003C_003E8__locals15.LevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals15.RootItem);
				CS_0024_003C_003E8__locals15.LevelSequencePlayer.BindSequenceCloseEvent((string name) =>
				{
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					if (name == "Start01")
					{
						((ULGUIBehaviour)CS_0024_003C_003E8__locals15.GetButton(0)).RootUIComp.Get().SetUIActive(true);
					}
				});
				CS_0024_003C_003E8__locals15.IllustratedUnLockItem.SetNextAndBackBtnUiActive = CS_0024_003C_003E8__locals15.SetNextAndBackBtnUiActive;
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

	private int CurrentMoonId;

	private IllustratedUnLockItem? IllustratedUnLockItem;

	private IllustratedLockItem? IllustratedLockItem;

	private WishingItem? WishingItem;

	private int HandleWishingReward;

	private LevelSequencePlayer? LevelSequencePlayer;

	public MoonSignInDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickGoOnBtn));
		num++;
		span2[num] = (1, new Action(OnClickPreviousBtn));
		num++;
		span2[num] = (2, new Action(OnClickNextBtn));
		num++;
		span2[num] = (6, new Action(OnClickBackBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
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
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IMoonSignInDetailViewOpenData moonSignInDetailViewOpenData = OpenParam as IMoonSignInDetailViewOpenData;
		CurrentMoonId = moonSignInDetailViewOpenData.MoonId;
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		if (moonSignInDetailViewOpenData.Wishing.HasValue && moonSignInDetailViewOpenData.Wishing.Value)
		{
			OpenWishingPanel();
			return;
		}
		OpenIllustratedPanel();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start02");
	}

	private void OpenWishingPanel()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		IllustratedUnLockItem?.SetUiActive(visibility: true);
		IllustratedLockItem?.SetUiActive(visibility: false);
		IllustratedUnLockItem?.RefreshItem(CurrentMoonId);
		Nullable phaseOfMoonById = MoonSignInConfig.Instance.GetPhaseOfMoonById(CurrentMoonId);
		int handleWishingReward;
		if (!phaseOfMoonById.HasValue)
		{
			handleWishingReward = 0;
		}
		else
		{
			PhaseOfMoon valueOrDefault = phaseOfMoonById.GetValueOrDefault();
			handleWishingReward = valueOrDefault.Reward;
		}
		HandleWishingReward = handleWishingReward;
		WishingItem?.RefreshItem(CurrentMoonId);
		WishingItem?.SetUiActive(visibility: true);
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
		LevelSequencePlayer?.PlayLevelSequenceByName("Start01");
	}

	private void CloseWishingPanel()
	{
		WishingItem?.SetUiActive(visibility: false);
	}

	private void OpenIllustratedPanel()
	{
		CloseWishingPanel();
		MoonSignInData data = MoonSignInController.Instance.GetData();
		if (data != null)
		{
			bool flag = data.CheckPhaseLock(CurrentMoonId);
			IllustratedUnLockItem?.SetUiActive(!flag);
			IllustratedLockItem?.SetUiActive(flag);
			if (flag)
			{
				IllustratedLockItem?.RefreshItem(CurrentMoonId);
			}
			else
			{
				IllustratedUnLockItem?.RefreshItem(CurrentMoonId);
			}
			GetItem(10).SetUIActive(true);
			GetItem(11).SetUIActive(true);
		}
	}

	private void OpenHandleRewardView()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		CloseWishingPanel();
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(HandleWishingReward);
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			RewardItemData item = new RewardItemData(item2.ItemData.ItemId, item2.Count);
			list.Add(item);
		}
		ItemRewardController.Instance.OpenCommonRewardView(1009, list);
		HandleWishingReward = 0;
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(false);
		GetItem(10).SetUIActive(true);
		GetItem(11).SetUIActive(true);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
		LevelSequencePlayer?.PlayLevelSequenceByName("Next");
		IllustratedUnLockItem?.RefreshShareBtn();
	}

	private void OnClickGoOnBtn()
	{
		if (HandleWishingReward != 0)
		{
			OpenHandleRewardView();
		}
	}

	private void OnClickPreviousBtn()
	{
		if (HandleWishingReward != 0)
		{
			OpenHandleRewardView();
		}
		else
		{
			CurrentMoonId--;
			if (CurrentMoonId <= 0)
			{
				CurrentMoonId = 10;
			}
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private void OnClickNextBtn()
	{
		if (HandleWishingReward != 0)
		{
			OpenHandleRewardView();
		}
		else
		{
			CurrentMoonId++;
			if (CurrentMoonId > 10)
			{
				CurrentMoonId = 1;
			}
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnActivitySequenceEmitEvent(string name)
	{
		if (name == "Enter")
		{
			OpenIllustratedPanel();
		}
	}

	private void SetNextAndBackBtnUiActive(bool active)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		GetItem(10).SetUIActive(active);
		GetItem(11).SetUIActive(active);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(active);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}
}
