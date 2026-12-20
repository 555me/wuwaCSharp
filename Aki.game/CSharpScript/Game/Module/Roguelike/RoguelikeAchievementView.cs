using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchievementView(UiViewInfo info) : UiViewBase(info)
{
	private class ERoguelikeAchievementViewDefine
	{
		public const int CaptionItem = 0;

		public const int PanelContent = 1;

		public const int ScrollViewItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeAchievementView _003C_003E4__this;

		private int _003Clength_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeAchievementView roguelikeAchievementView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<CommonTabItemData> list;
				RogueSeasonData val3;
				switch (num)
				{
				default:
					val2 = AchievementController.Instance.RequestUpdateAchievementInfo();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0210;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0210:
					val.GetResult();
					list = new List<CommonTabItemData>();
					for (int i = 0; i < _003Clength_003E5__2; i++)
					{
						AchievementGroupData groupData = roguelikeAchievementView.AchievementGroupDataList[i];
						list.Add(roguelikeAchievementView.CreateTabItemData(groupData));
					}
					val2 = roguelikeAchievementView.TabComponent.RefreshTabItemAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					break;
					IL_007f:
					val.GetResult();
					val3 = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
					if (val3 != null)
					{
						Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val3.SeasonId);
						AchievementModel instance = AchievementModel.Instance;
						RogueSeason value = rogueSeasonConfigById.Value;
						roguelikeAchievementView.AchievementGroupDataList = instance.GetAchievementCategoryGroups(value.Achievement);
						if (roguelikeAchievementView.AchievementGroupDataList.Count > 0)
						{
							CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(roguelikeAchievementView.ProxyCreate, roguelikeAchievementView.ToggleCallBack, roguelikeAchievementView.GetCommonData);
							roguelikeAchievementView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(roguelikeAchievementView.GetItem(0), data, roguelikeAchievementView.CloseClick);
							roguelikeAchievementView.AchievementScrollView = new GenericScrollViewNew<RoguelikeAchievementItem, AchievementData>(roguelikeAchievementView.GetScrollViewWithScrollbar(2), roguelikeAchievementView.CreateAchievementItem);
							_003Clength_003E5__2 = roguelikeAchievementView.AchievementGroupDataList.Count;
							val2 = roguelikeAchievementView.TabComponent.RefreshTabItemByLengthAsync(_003Clength_003E5__2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
								return;
							}
							goto IL_0210;
						}
						Log instance2 = Log.Instance;
						value = rogueSeasonConfigById.Value;
						instance2.Error((ELogModule)220, (ELogAuthor)59, "RoguelikeAchievementView成就id无效", new ReadOnlySpan<(string, object)>(("AchievementId", (object)value.Achievement.ToString())));
					}
					goto end_IL_000e;
				}
				val.GetResult();
				roguelikeAchievementView.TabComponent.SelectToggleByIndex(0);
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

	public TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	public List<AchievementGroupData> AchievementGroupDataList = new List<AchievementGroupData>();

	public GenericScrollViewNew<RoguelikeAchievementItem, AchievementData>? AchievementScrollView;

	private int CurrentGroupId;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnAchievementDataWithIdNotify, OnAchievementDataWithIdNotify);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnAchievementDataWithIdNotify, OnAchievementDataWithIdNotify);
	}

	protected void OnAchievementDataWithIdNotify(int id)
	{
		ToggleCallBack(TabComponent.GetSelectedIndex());
	}

	private RoguelikeAchievementItem CreateAchievementItem()
	{
		return new RoguelikeAchievementItem
		{
			OnBtnRewardClick = OnBtnRewardClick
		};
	}

	private void OnBtnRewardClick()
	{
		List<int> list = new List<int>();
		foreach (AchievementData groupAchievement in AchievementModel.Instance.GetGroupAchievements(CurrentGroupId))
		{
			if (groupAchievement.GetFinishState() == EAchievementStateEnum.CanGetReward && groupAchievement.GetRewards().Count > 0)
			{
				list.Add(groupAchievement.GetId());
			}
		}
		if (list.Count > 0)
		{
			AchievementController.Instance.RequestGetMultiAchievementReward(list.ToArray(), Array.Empty<int>());
		}
	}

	protected void CloseClick()
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		AchievementGroupData groupData = AchievementGroupDataList[index];
		RefreshAchievementList(groupData);
	}

	private CommonTabData GetCommonData(int index)
	{
		AchievementGroupData groupData = AchievementGroupDataList[index];
		return CreateCommonTabData(groupData);
	}

	private CommonTabItemData CreateTabItemData(AchievementGroupData groupData)
	{
		return new CommonTabItemData
		{
			RedDotName = ERedDotName.RoguelikeAchievementGroup,
			RedDotUid = groupData.GetId(),
			Data = CreateCommonTabData(groupData)
		};
	}

	private CommonTabData CreateCommonTabData(AchievementGroupData groupData)
	{
		return new CommonTabData(groupData.GetTexture(), new CommonTabTitleData(groupData.GetTitleId()));
	}

	public void RefreshAchievementList(AchievementGroupData groupData)
	{
		CurrentGroupId = groupData.GetId();
		List<AchievementData> groupAchievements = AchievementModel.Instance.GetGroupAchievements(CurrentGroupId);
		groupAchievements.Sort((AchievementData a, AchievementData b) => b.GetFinishSort() - a.GetFinishSort());
		AchievementScrollView.RefreshByData(groupAchievements, () =>
		{
			RoguelikeAchievementItem scrollItemByIndex = AchievementScrollView.GetScrollItemByIndex(0);
			if (scrollItemByIndex != null)
			{
				AchievementScrollView.LateScrollTo(scrollItemByIndex.GetRootItem());
			}
		});
	}
}
