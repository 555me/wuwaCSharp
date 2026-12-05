using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityVersionPreheatSubView : ActivitySubViewBase
{
	internal class EComponent
	{
		public const int PreheatItem1 = 0;

		public const int PreheatItem2 = 1;

		public const int PreheatItem3 = 2;

		public const int PreheatItem4 = 3;

		public const int PreheatItem5 = 4;

		public const int PreheatItem6 = 5;

		public const int BonusItem = 6;

		public const int ActivityInfoItem = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityVersionPreheatSubView _003C_003E4__this;

		private List<UniTask> _003CpromiseCache_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityVersionPreheatSubView activityVersionPreheatSubView = _003C_003E4__this;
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
						goto IL_0185;
					}
					_003CpromiseCache_003E5__2 = new List<UniTask>();
					int[] preheatItemIndexList = activityVersionPreheatSubView.PreheatItemIndexList;
					foreach (int name in preheatItemIndexList)
					{
						VersionPreheatQuestItem versionPreheatQuestItem = new VersionPreheatQuestItem();
						UUIItem item = activityVersionPreheatSubView.GetItem(name);
						_003CpromiseCache_003E5__2.Add(versionPreheatQuestItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
						activityVersionPreheatSubView.QuestItemList.Add(versionPreheatQuestItem);
					}
					activityVersionPreheatSubView.BonusItem = new VersionPreheatBonusItem();
					val2 = activityVersionPreheatSubView.BonusItem.CreateThenShowByActorAsync(((UActorComponent)activityVersionPreheatSubView.GetItem(6)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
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
				activityVersionPreheatSubView.ActivityInfoItem = new VersionPreheatActivityItem();
				_003CpromiseCache_003E5__2.Add(activityVersionPreheatSubView.ActivityInfoItem.CreateThenShowByActorAsync(((UActorComponent)activityVersionPreheatSubView.GetItem(7)).GetOwner()));
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003CpromiseCache_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0185;
				IL_0185:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpromiseCache_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpromiseCache_003E5__2 = null;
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

	private List<VersionPreheatQuestItem> QuestItemList = new List<VersionPreheatQuestItem>();

	private VersionPreheatBonusItem BonusItem;

	private VersionPreheatActivityItem ActivityInfoItem;

	private readonly int[] PreheatItemIndexList = new int[6] { 0, 1, 2, 3, 4, 5 };

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	protected override void OnBeforeDestroy()
	{
		QuestItemList.Clear();
	}

	protected override void OnStart()
	{
	}

	protected override void OnRefreshView()
	{
		RefreshQuests();
		RefreshActivityInfo();
		RefreshBonus();
	}

	protected override void OnTimer(float gap)
	{
		var (isShow, text, _) = GetTimeVisibleAndRemainTime();
		ActivityInfoItem.RefreshSubTitleExternal(isShow, text);
	}

	private void RefreshQuests()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		List<VersionPreheatQuestData> list = VersionPreheatModel.Instance.BuildQuestDataList();
		if (QuestItemList.Count != list.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("item count", QuestItemList.Count);
			buffer[1] = ("data count", list.Count);
			instance.Error((ELogModule)235, (ELogAuthor)65, "任务数据个数与任务ui个数不匹配，隐藏全部任务面板", (ReadOnlySpan<(string, object)>)buffer);
			{
				foreach (VersionPreheatQuestItem questItem in QuestItemList)
				{
					questItem.SetUiActive(visibility: false);
				}
				return;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			VersionPreheatQuestData data = list[i];
			QuestItemList[i].RefreshExternalAsync(data);
		}
	}

	private void RefreshActivityInfo()
	{
		VersionPreheatActivityInfoData data = VersionPreheatModel.Instance.BuildActivityInfoData();
		ActivityInfoItem.RefreshExternal(data);
	}

	private void RefreshBonus()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		VersionPreheatModel instance = VersionPreheatModel.Instance;
		bool isBonusAvailable = instance.IsBonusAvailable;
		BonusItem.SetUiActive(isBonusAvailable);
		if (isBonusAvailable)
		{
			VersionPreheatBonusData data = instance.BuildBonusQuestData();
			BonusItem.RefreshExternalAsync(data);
		}
	}
}
