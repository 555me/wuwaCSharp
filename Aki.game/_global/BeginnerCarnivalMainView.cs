using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BeginnerCarnivalMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BeginnerCarnivalMainView _003C_003E4__this;

		private BeginnerCarnivalTaskType _003CtaskType1_003E5__2;

		private BeginnerCarnivalTaskType _003CtaskType2_003E5__3;

		private BeginnerCarnivalTaskType _003CtaskType3_003E5__4;

		private BeginnerCarnivalTaskType _003CtaskType4_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BeginnerCarnivalMainView CS_0024_003C_003E8__locals10 = _003C_003E4__this;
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
						goto IL_01b4;
					}
					CS_0024_003C_003E8__locals10.CaptionItem = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals10.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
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
				CS_0024_003C_003E8__locals10.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals10.CloseMe();
				});
				_003CtaskType1_003E5__2 = new BeginnerCarnivalTaskType();
				_003CtaskType2_003E5__3 = new BeginnerCarnivalTaskType();
				_003CtaskType3_003E5__4 = new BeginnerCarnivalTaskType();
				_003CtaskType4_003E5__5 = new BeginnerCarnivalTaskType();
				val2 = UniTask.WhenAll(new UniTask[4]
				{
					_003CtaskType1_003E5__2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(1)).GetOwner()),
					_003CtaskType2_003E5__3.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(2)).GetOwner()),
					_003CtaskType3_003E5__4.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(3)).GetOwner()),
					_003CtaskType4_003E5__5.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals10.GetItem(4)).GetOwner())
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_01b4;
				IL_01b4:
				val.GetResult();
				CS_0024_003C_003E8__locals10.TaskTypeList.AddRange(new BeginnerCarnivalTaskType[4] { _003CtaskType1_003E5__2, _003CtaskType2_003E5__3, _003CtaskType3_003E5__4, _003CtaskType4_003E5__5 });
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtaskType1_003E5__2 = null;
				_003CtaskType2_003E5__3 = null;
				_003CtaskType3_003E5__4 = null;
				_003CtaskType4_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtaskType1_003E5__2 = null;
			_003CtaskType2_003E5__3 = null;
			_003CtaskType3_003E5__4 = null;
			_003CtaskType4_003E5__5 = null;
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

	private const int ROLE_TAB_INDEX = 5;

	private PopupCaptionItem? CaptionItem;

	private readonly Dictionary<int, BeginnerCarnivalSpineItem> SpineItemMap = new Dictionary<int, BeginnerCarnivalSpineItem>();

	private readonly List<BeginnerCarnivalTaskType> TaskTypeList = new List<BeginnerCarnivalTaskType>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(10, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickSelectRoleBtn)),
			(5, new Action(OnClickChoseRoleBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshBeginnerCarnivalChoseRole, (Action)OnRefreshBeginnerCarnivalChoseRole);
		EventSystem.Instance.Add(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshBeginnerCarnivalChoseRole, (Action)OnRefreshBeginnerCarnivalChoseRole);
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	private void OnRefreshBeginnerCarnivalChoseRole()
	{
		RefreshView();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		int choseRoleId = beginnerCarnivalData.ChoseRoleId;
		if (!beginnerCarnivalData.GetHaveChoseRoleViewEnter() && choseRoleId <= 0)
		{
			OnClickChoseRoleBtn();
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (BeginnerCarnivalTaskType taskType in TaskTypeList)
		{
			num++;
			taskType.RefreshItem(num);
		}
		BeginnerCarnivalData beginnerCarnivalData = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		ActivityTask taskDataById = beginnerCarnivalData.GetTaskDataById(beginnerCarnivalData.GetRoleTaskId);
		if (taskDataById == null)
		{
			return;
		}
		bool flag = (int)taskDataById.Status == 2;
		int choseRoleId = beginnerCarnivalData.ChoseRoleId;
		bool flag2 = choseRoleId > 0;
		GetItem(8).SetUIActive(!flag2);
		if (flag2)
		{
			NewbieCarnivalRole value = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalRole(choseRoleId).Value;
			foreach (KeyValuePair<int, BeginnerCarnivalSpineItem> item2 in SpineItemMap)
			{
				item2.Value.SetUiActive(visibility: false);
			}
			if (!SpineItemMap.TryGetValue(choseRoleId, out BeginnerCarnivalSpineItem item) || item == null)
			{
				item = new BeginnerCarnivalSpineItem();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(item.CreateThenShowByResourceIdAsync(value.MainViewSpineItem, GetItem(7)), (Action)(() =>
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
		}
		Nullable newbieCarnivalParam = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalParam(BeginnerCarnivalController.Instance.ActivityId);
		UUIText? text = GetText(10);
		string text2 = beginnerCarnivalData.GetCurrentItemCount().ToString();
		int? num2;
		if (!newbieCarnivalParam.HasValue)
		{
			num2 = null;
		}
		else
		{
			NewbieCarnivalParam valueOrDefault = newbieCarnivalParam.GetValueOrDefault();
			num2 = valueOrDefault.AllCount;
		}
		int? num3 = num2;
		text.SetText("<color=#f5cf47>" + text2 + "</color>/" + num3, true);
		GetItem(9).SetUIActive(beginnerCarnivalData.GetRoleGetTaskTabRedDotShow(5));
		((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(!flag);
	}

	private void OnClickSelectRoleBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalRoleTaskView);
	}

	private void OnClickChoseRoleBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.BeginnerCarnivalChoseRoleView, null, (bool success, int viewId) =>
		{
			AddChildViewById(viewId);
		});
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
