using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivitySevenDaySignView : ActivitySubViewBase
{
	private class EMainSignInComponents
	{
		public const int TxtTitle = 0;

		public const int TxtTime = 1;

		public const int TxtInfo = 2;

		public const int BtnLook = 3;

		public const int ItemOne = 4;

		public const int ItemTwo = 5;

		public const int ItemThree = 6;

		public const int ItemFour = 7;

		public const int ItemFive = 8;

		public const int ItemSix = 9;

		public const int ItemSeven = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySevenDaySignView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySevenDaySignView activitySevenDaySignView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					activitySevenDaySignView.ItemList = new SignRewardItemBase[7];
					int importantItemIndex = activitySevenDaySignView.ActivitySignData.GetImportantItemIndex();
					for (int i = 0; i < 7; i++)
					{
						UUIItem item = activitySevenDaySignView.GetItem(4 + i);
						SignRewardItemBase signRewardItemBase;
						if (importantItemIndex >= 0 && importantItemIndex == i)
						{
							signRewardItemBase = new ImportantRewardItem();
							((ImportantRewardItem)signRewardItemBase).BigIconPath = activitySevenDaySignView.ActivitySignData?.GetBigRewardIcon(activitySevenDaySignView.ActivitySignData.Id) ?? "";
							activitySevenDaySignView.ItemList[i] = signRewardItemBase;
						}
						else
						{
							signRewardItemBase = new NormalRewardItem();
							activitySevenDaySignView.ItemList[i] = signRewardItemBase;
						}
						signRewardItemBase.SkipDestroyActor = true;
						signRewardItemBase.OnClickToGet = activitySevenDaySignView.OnClickToGetReward;
						list.Add(signRewardItemBase.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	private const int ITEM_START_INDEX = 4;

	private const int SIGN_DAY_COUNT = 7;

	private SignRewardItemBase[]? ItemList;

	private ActivitySevenDaySignData? ActivitySignData;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickLook));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		SignRewardItemBase[] itemList = ItemList;
		foreach (SignRewardItemBase child in itemList)
		{
			AddChild(child);
		}
	}

	protected override void OnSetData()
	{
		ActivitySignData = ActivityBaseData as ActivitySevenDaySignData;
	}

	protected override void OnTimer(float gap)
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		((UUIItem)GetText(1)).SetUIActive(flag);
		if (flag)
		{
			GetText(1).SetText(text, true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		SignRewardItemBase[] itemList = ItemList;
		foreach (SignRewardItemBase child in itemList)
		{
			AddChild(child);
		}
	}

	private string GetDesc()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Activity value = ActivitySignData.LocalConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
	}

	protected override void OnRefreshView()
	{
		GetText(0).SetText(ActivitySignData.GetTitle(), true);
		GetText(2).SetText(GetDesc(), true);
		RefreshReward();
	}

	private void RefreshReward()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		OnTimer(1f);
		for (int i = 0; i < 7; i++)
		{
			OneItemConfig[]? rewardByDay = ActivitySignData.GetRewardByDay(i);
			Nullable rewardStateByDay = ActivitySignData.GetRewardStateByDay(i);
			OneItemConfig data = rewardByDay[0];
			ItemList[i]?.RefreshByData(data, rewardStateByDay.Value, i);
		}
		bool flag = ActivitySignData.GetImportantRewardType() != 0;
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		UUIButtonComponent? button2 = GetButton(3);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetRaycastTarget(flag);
		}
	}

	private bool IsRewardCanGet(int day)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		return (int)ActivitySignData.GetRewardStateByDay(day).GetValueOrDefault() == 1;
	}

	private void OnClickToGetReward(int index)
	{
		if (IsRewardCanGet(index))
		{
			ActivitySevenDaySignController.Instance.GetRewardByDay(ActivitySignData.Id, index);
		}
		else if (index == ActivitySignData.GetImportantItemIndex())
		{
			OnClickLook();
		}
	}

	private void OnClickLook()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(ActivitySignData.Id);
		ActivitySign value = activitySignById.Value;
		switch (value.ImportantRewardType)
		{
		case 1:
		{
			RoleController instance = RoleController.Instance;
			value = activitySignById.Value;
			instance.OpenRoleMainView(ERoleAgentType.Preview, 0, new List<int>(value.PreviewListIter()));
			break;
		}
		case 2:
		{
			List<WeaponTrialData> list = new List<WeaponTrialData>();
			value = activitySignById.Value;
			int[] array = value.PreviewList();
			foreach (int trialId in array)
			{
				WeaponTrialData weaponTrialData = new WeaponTrialData();
				weaponTrialData.SetTrialId(trialId);
				list.Add(weaponTrialData);
			}
			WeaponPreviewViewParam weaponPreviewViewParam = new WeaponPreviewViewParam();
			WeaponDataBase[] weaponDataList = list.ToArray();
			weaponPreviewViewParam.WeaponDataList = weaponDataList;
			weaponPreviewViewParam.SelectedIndex = 0;
			WeaponPreviewViewParam param = weaponPreviewViewParam;
			UiManager.Instance.OpenView(EUiViewName.WeaponPreviewView, param);
			break;
		}
		}
	}
}
