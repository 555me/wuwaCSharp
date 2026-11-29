using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AchievementGroupDataItem : UiPanelBase
{
	private enum EComponents
	{
		ItemScroller,
		ItemPrefab
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AchievementGroupDataItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AchievementGroupDataItem achievementGroupDataItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = achievementGroupDataItem.CreateByActorAsync(((UActorComponent)achievementGroupDataItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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

	private LoopScrollView<AchievementDataItem, AchievementData>? ScrollView;

	private readonly UUIItem? SourceItem;

	public AchievementGroupDataItem(UUIItem uiItem)
	{
		SourceItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		ScrollView = new LoopScrollView<AchievementDataItem, AchievementData>(GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)GetItem(1)).GetOwner(), CreateItem);
	}

	public void Update(AchievementGroupData groupData)
	{
		List<AchievementData> groupAchievements = AchievementModel.Instance.GetGroupAchievements(groupData.GetId());
		groupAchievements.Sort(AchievementModel.Instance.SortByTabIndex);
		RefreshScroller(groupAchievements);
	}

	private void RefreshScroller(List<AchievementData> dataList)
	{
		ScrollView.RefreshByData(dataList, keepContentPosition: true);
		if (dataList.Count > 0)
		{
			int selectAchievementIndex = GetSelectAchievementIndex(dataList);
			ScrollView.ScrollToGridIndex(selectAchievementIndex);
		}
	}

	private int GetSelectAchievementIndex(List<AchievementData> dataList)
	{
		if (AchievementModel.Instance.CurrentSelectAchievementId == -1)
		{
			return 0;
		}
		int result = 0;
		int count = dataList.Count;
		for (int i = 0; i < count; i++)
		{
			if (AchievementModel.Instance.CurrentSelectAchievementId == dataList[i].GetId())
			{
				result = i;
				break;
			}
		}
		AchievementModel.Instance.CurrentSelectAchievementId = -1;
		return result;
	}

	private AchievementDataItem CreateItem()
	{
		return new AchievementDataItem();
	}
}
