using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BeginnerCarnivalRoleTaskView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BeginnerCarnivalRoleTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BeginnerCarnivalRoleTaskView CS_0024_003C_003E8__locals11 = _003C_003E4__this;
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
						goto IL_0143;
					}
					CS_0024_003C_003E8__locals11.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals11.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals11.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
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
				CS_0024_003C_003E8__locals11.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals11.CloseMe();
				});
				CS_0024_003C_003E8__locals11.ScrollView = new GenericScrollViewNew<BeginnerCarnivalTaskItem, int>(CS_0024_003C_003E8__locals11.GetScrollViewWithScrollbar(6), CS_0024_003C_003E8__locals11.CreateItem);
				UUIItem item = CS_0024_003C_003E8__locals11.GetItem(8);
				CS_0024_003C_003E8__locals11.RoleDescribeComponent = new ActivityRoleDescribeComponent();
				val2 = CS_0024_003C_003E8__locals11.RoleDescribeComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0143;
				IL_0143:
				val.GetResult();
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

	private const int ROLE_TYPE_ID = 5;

	private const int ABU_ID = 1000;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<BeginnerCarnivalTaskItem, int>? ScrollView;

	private readonly Dictionary<int, BeginnerCarnivalSpineItem> SpineItemMap = new Dictionary<int, BeginnerCarnivalSpineItem>();

	private ActivityRoleDescribeComponent? RoleDescribeComponent;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickSwitchBtn)),
			(5, new Action(OnClickGetBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshBeginnerCarnivalChoseRole, (Action)OnRefreshBeginnerCarnivalChoseRole);
		EventSystem.Instance.Add(EEventName.RefreshBeginnerCarnivalTask, (Delegate)new Action<int>(RefreshBeginnerCarnivalTask));
		EventSystem.Instance.Add(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshBeginnerCarnivalChoseRole, (Action)OnRefreshBeginnerCarnivalChoseRole);
		EventSystem.Instance.Remove(EEventName.RefreshBeginnerCarnivalTask, (Delegate)new Action<int>(RefreshBeginnerCarnivalTask));
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private BeginnerCarnivalTaskItem CreateItem()
	{
		return new BeginnerCarnivalTaskItem();
	}

	protected override void OnStart()
	{
		BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		int choseRoleId = beginnerCarnivalData.ChoseRoleId;
		if (!beginnerCarnivalData.GetHaveChoseRoleViewEnter() && choseRoleId <= 0)
		{
			OnClickSwitchBtn();
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Invalid comparison between Unknown and I4
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Invalid comparison between Unknown and I4
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Invalid comparison between Unknown and I4
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		BeginnerCarnivalData data = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		List<int> taskIdListByTypeId = data.GetTaskIdListByTypeId(5);
		taskIdListByTypeId.Sort((int a, int b) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Invalid comparison between Unknown and I4
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Invalid comparison between Unknown and I4
			ActivityTaskState status = data.GetTaskDataById(a).Status;
			ActivityTaskState status2 = data.GetTaskDataById(b).Status;
			if (status == status2)
			{
				return a - b;
			}
			int num = (((int)status != 1) ? (((int)status != 2) ? 1 : 2) : 0);
			int num2 = (((int)status2 != 1) ? (((int)status2 != 2) ? 1 : 2) : 0);
			return num - num2;
		});
		ScrollView.RefreshByData(taskIdListByTypeId);
		int choseRoleId = data.ChoseRoleId;
		bool flag = choseRoleId > 0;
		RoleDescribeComponent.SetUiActive(flag);
		if (flag)
		{
			RoleDescribeComponent.Update(choseRoleId);
		}
		NewbieCarnivalRole value = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalRole(flag ? choseRoleId : 1000).Value;
		foreach (KeyValuePair<int, BeginnerCarnivalSpineItem> item3 in SpineItemMap)
		{
			item3.Value.SetUiActive(visibility: false);
		}
		if (!SpineItemMap.TryGetValue(choseRoleId, out BeginnerCarnivalSpineItem item) || item == null)
		{
			item = new BeginnerCarnivalSpineItem();
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(item.CreateThenShowByResourceIdAsync(value.RoleViewSpineItem, GetItem(1)), (Action)(() =>
			{
				item.SetAnimation(0, ESpineAnimation.Idle.ToString(), loop: true);
			})));
			SpineItemMap[choseRoleId] = item;
		}
		else
		{
			item.SetUiActive(visibility: true);
			item.SetAnimation(0, ESpineAnimation.Idle.ToString(), loop: true);
		}
		string? text;
		if (data.ChoseRoleId == 0)
		{
			text = string.Empty;
		}
		else
		{
			TextConfig instance = TextConfig.Instance;
			RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(data.ChoseRoleId).Value;
			text = instance.GetMultiTextByKey(value2.Name);
		}
		string item2 = text;
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "BeginnerCarnivalGetRoleDes", new _003C_003Ez__ReadOnlySingleElementList<object>(item2));
		ActivityTask taskDataById = data.GetTaskDataById(data.GetRoleTaskId);
		if (taskDataById != null)
		{
			bool flag2 = (int)taskDataById.Status == 2;
			bool uIActive = (int)taskDataById.Status == 1;
			bool uIActive2 = (int)taskDataById.Status == 0;
			GetItem(10).SetUIActive(flag2);
			GetItem(11).SetUIActive(uIActive2);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(uIActive);
			GetItem(13).SetUIActive(uIActive);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "BeginnerCarnivalCurrentProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { taskDataById.Current, taskDataById.Target }));
			GetSprite(4).SetFillAmount((taskDataById.Target == 0) ? 0f : ((float)(taskDataById.Current / taskDataById.Target)));
			((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(!flag2);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "BeginnerCarnivalAllCount", new _003C_003Ez__ReadOnlySingleElementList<object>(BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().GetCurrentItemCount()));
		}
	}

	private void OnRefreshBeginnerCarnivalChoseRole()
	{
		RefreshView();
	}

	private void RefreshBeginnerCarnivalTask(int index)
	{
		RefreshView();
	}

	private void OnClickSwitchBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalChoseRoleView, null, (bool success, int viewId) =>
		{
			AddChildViewById(viewId);
		});
	}

	private void OnClickGetBtn()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		BeginnerCarnivalData data = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		if (data.ChoseRoleId > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BeginnerCarnivalGetRole);
			TextConfig instance = TextConfig.Instance;
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(data.ChoseRoleId).Value;
			string multiTextByKey = instance.GetMultiTextByKey(value.Name);
			confirmBoxDataNew.SetTextArgs(multiTextByKey ?? string.Empty);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				BeginnerCarnivalController.Instance.NewbieCarnivalAwardRequest(data.GetRoleTaskId);
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.BeginnerCarnivalNoRole);
		confirmBoxDataNew2.FunctionMap.Add(2, () =>
		{
			UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalChoseRoleView, null, (bool success, int viewId) =>
			{
				AddChildViewById(viewId);
			});
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(BeginnerCarnivalController.Instance.ActivityId))
		{
			Action value = () =>
			{
				UiManager.Instance.ResetToBattleView();
			};
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap.Add(1, value);
			confirmBoxDataNew.FunctionMap.Add(0, value);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}
}
