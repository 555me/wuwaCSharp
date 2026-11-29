using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsRoleTabView : SurvivorsTabViewBase<SurvivorsRoleTabItem, SurvivorsHandbookItemDataBase>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSubComponents_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRoleTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRoleTabView survivorsRoleTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					survivorsRoleTabView.RoleDetailItem = new SurvivorsRoleTabDetail();
					list.Add(survivorsRoleTabView.RoleDetailItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRoleTabView.GetItem(4)).GetOwner()));
					survivorsRoleTabView.PanelLock = new FunctionalPanelConditionLock();
					list.Add(survivorsRoleTabView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)survivorsRoleTabView.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSubComponents_003Ed__8>(ref val2, ref this);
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

	private SurvivorsRoleTabDetail? RoleDetailItem;

	private FunctionalPanelConditionLock? PanelLock;

	private const int SHOW_ATTRIBUTE_NUM = 6;

	protected override ESurvivorsRogueItemType ItemType => ESurvivorsRogueItemType.Character;

	protected override int GetLoopItemIndex()
	{
		return 3;
	}

	protected override int GetLoopScrollComponentIndex()
	{
		return 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003CInitSubComponents_003Ed__8))]
	protected override UniTask InitSubComponents()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSubComponents_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSubComponents_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTriggerSequenceStartEvent()
	{
		RoleDetailItem?.Refresh(CurrentItemId.Value, playGridAnim: true, 6);
	}

	protected override void OnBeforeShow()
	{
		(UiSceneManager.Instance.GetRoleSystemRoleActor().Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: true);
		UiSceneManager.Instance.ShowRoleSystemRoleActor();
	}

	protected override void OnHideUiTabViewBase(bool fromToggle)
	{
		UiSceneManager.Instance.HideRoleSystemRoleActor();
		if (UiSceneManager.Instance.HasRoleSystemRoleActor())
		{
			(UiSceneManager.Instance.GetRoleSystemRoleActor().Model?.CheckGetComponent<UiModelLoadingIconComponent>())?.SetLoadingOpen(isOpen: false);
		}
	}

	protected override void OnStart()
	{
		PanelLock.SetButtonVisible(bVisible: false);
	}

	protected override SurvivorsRoleTabItem CreateLoopItem()
	{
		SurvivorsRoleTabItem survivorsRoleTabItem = new SurvivorsRoleTabItem();
		survivorsRoleTabItem.BindOnCanExecuteChange(OnCanClickItem);
		survivorsRoleTabItem.OnClickCallBack = OnItemClick;
		return survivorsRoleTabItem;
	}

	protected override IReadOnlyList<SurvivorsHandbookItemDataBase> GenerateItemUiDataList()
	{
		SurvivorsRogueModel instance = SurvivorsRogueModel.Instance;
		SurvivorsActivityData activityData = instance.ActivityData;
		if (activityData == null)
		{
			return Array.Empty<SurvivorsHandbookItemDataBase>();
		}
		List<SurvivorsHandbookItemDataBase> list = new List<SurvivorsHandbookItemDataBase>();
		List<int> showRoleList = activityData.GetShowRoleList();
		for (int i = 0; i < showRoleList.Count; i++)
		{
			int id = showRoleList[i];
			SurvivorsHandbookItemDataBase item = new SurvivorsHandbookItemDataBase
			{
				Id = id,
				LockState = instance.GetItemIsLock(ItemType, id),
				IsNew = instance.GetItemIsNew(ItemType, id)
			};
			list.Add(item);
		}
		return list;
	}

	protected override void OnSelectItem(SurvivorsHandbookItemDataBase data, bool isFromClick)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsRole value = SurvivorsRogueConfig.Instance.GetSurvivorsRole(data.Id).Value;
		PanelLock?.SetUiActive(data.LockState == true);
		if (data.LockState == true)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.UnlockConditionId);
			PanelLock?.SetTextByTextId(conditionGroupHintText ?? string.Empty);
		}
		RoleDetailItem.Refresh(data.Id, isFromClick, 6);
		RefreshDisplayModel(value.TrialRoleId);
		if (isFromClick)
		{
			UiViewSequence?.StopSequenceByKey("Switch");
			UiViewSequence?.PlaySequence("Switch");
		}
	}

	private void RefreshDisplayModel(int trialRoleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(trialRoleId);
		if (roleDataById != null)
		{
			RoleController instance = RoleController.Instance;
			RoleInfo roleConfig = roleDataById.GetRoleConfig();
			instance.OnSelectedRoleChangeByConfig(roleConfig.Id, roleDataById.GetRoleSkinId());
		}
	}
}
