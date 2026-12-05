using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BeginnerCarnivalTaskView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BeginnerCarnivalTaskView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BeginnerCarnivalTaskView CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals8.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals8.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals8.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals8.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals8.CloseMe();
				});
				CS_0024_003C_003E8__locals8.ScrollView = new GenericScrollViewNew<BeginnerCarnivalTaskItem, int>(CS_0024_003C_003E8__locals8.GetScrollViewWithScrollbar(2), CS_0024_003C_003E8__locals8.CreateItem);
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

	private const int MAX_TYPE = 4;

	private const int MIN_TYPE = 1;

	private int TypeId;

	private PopupCaptionItem? CaptionItem;

	private double NextCanClickTime;

	private GenericScrollViewNew<BeginnerCarnivalTaskItem, int>? ScrollView;

	public BeginnerCarnivalTaskView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickLeftBtn)),
			(4, new Action(OnClickRightBtn))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshBeginnerCarnivalTask, (Delegate)new Action<int>(RefreshBeginnerCarnivalTask));
		EventSystem.Instance.Add(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
	}

	protected override void OnRemoveEventListener()
	{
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
		TypeId = (int)OpenParam;
	}

	protected override void OnBeforeShow()
	{
		RefreshViewByType(TypeId);
	}

	private void RefreshViewByType(int type)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		BeginnerCarnivalData data = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData();
		List<int> taskIdListByTypeId = data.GetTaskIdListByTypeId(type);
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
		ScrollView.PlayTurnAnimation();
		(int, int) progress = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().GetProgress(type);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "BeginnerCarnivalCurrentProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { progress.Item1, progress.Item2 }));
		Nullable newbieCarnivalTaskType = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalTaskType(type);
		PopupCaptionItem? captionItem = CaptionItem;
		if (captionItem != null)
		{
			object obj;
			if (!newbieCarnivalTaskType.HasValue)
			{
				obj = null;
			}
			else
			{
				NewbieCarnivalTaskType valueOrDefault = newbieCarnivalTaskType.GetValueOrDefault();
				obj = valueOrDefault.Title;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			captionItem.SetTitleByTextIdAndArgNew((string)obj);
		}
		GetItem(6).SetUIActive(TypeId == 1);
		GetItem(7).SetUIActive(TypeId == 2);
		GetItem(8).SetUIActive(TypeId == 3);
		GetItem(9).SetUIActive(TypeId == 4);
	}

	private void OnClickLeftBtn()
	{
		if (!(TimeUtil.Instance.GetServerTimeStamp() < NextCanClickTime))
		{
			TypeId--;
			if (TypeId < 1)
			{
				TypeId = 4;
			}
			RefreshViewByType(TypeId);
			NextCanClickTime = TimeUtil.Instance.GetServerTimeStamp() + 100.0;
			UiViewSequence?.StopSequenceByKey("Switch");
			UiViewSequence?.PlaySequence("Switch");
		}
	}

	private void OnClickRightBtn()
	{
		if (!(TimeUtil.Instance.GetServerTimeStamp() < NextCanClickTime))
		{
			TypeId++;
			if (TypeId > 4)
			{
				TypeId = 1;
			}
			RefreshViewByType(TypeId);
			NextCanClickTime = TimeUtil.Instance.GetServerTimeStamp() + 100.0;
			UiViewSequence?.StopSequenceByKey("Switch");
			UiViewSequence?.PlaySequence("Switch");
		}
	}

	private void RefreshBeginnerCarnivalTask(int index)
	{
		RefreshViewByType(index);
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
