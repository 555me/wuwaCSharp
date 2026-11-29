using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DailyActivityTaskItem : GridProxyAbstract<DailyActiveTaskData>
{
	private enum EActiveTaskComponent
	{
		TxtDescription,
		TxtProcess,
		TxtStatus,
		PanelFinished,
		RewardItem,
		JumpButton,
		RewardButton,
		PanelMask,
		TxtValue,
		TextureActiveBg,
		TextureDoneBg,
		ContentItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayRewardAnimAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DailyActivityTaskItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DailyActivityTaskItem dailyActivityTaskItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dailyActivityTaskItem.LevelSequencePlayer.PlaySequenceAsync("Get", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayRewardAnimAsync_003Ed__15>(ref val2, ref this);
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

	private int TaskId;

	private bool IsFunctionUnlock;

	private int RewardItemId;

	private int JumpId;

	private Action? ClickReceiveCb;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickItem)),
			(5, new Action(OnClickJumpToBtn)),
			(6, new Action(OnClickTakeRewardBtn))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
	}

	private void OnClickTakeRewardBtn()
	{
		if (TaskId != 0)
		{
			ClickReceiveCb?.Invoke();
		}
	}

	private void OnClickJumpToBtn()
	{
		if (TaskId != 0)
		{
			if (!IsFunctionUnlock)
			{
				GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			}
			else
			{
				SkipTaskManager.RunByConfigId(JumpId);
			}
		}
	}

	private void OnClickItem()
	{
		if (TaskId != 0 && RewardItemId != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItemId);
		}
	}

	public override void Refresh(DailyActiveTaskData data, bool isSelected, int gridIndex)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		TaskId = data.TaskId.Value;
		IsFunctionUnlock = data.IsFunctionUnlock;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "DailyTask_ProgressText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			data.CurrentProgress.ToString(),
			data.TargetProgress.ToString()
		}));
		LivenessTask value = DailyActivityConfig.Instance.GetActivityTaskConfigById(TaskId).Value;
		string taskName = value.TaskName;
		int updateType = value.UpdateType;
		List<string> list = new List<string>();
		if (updateType == 2)
		{
			int areaId = DailyActivityModel.Instance.AreaId;
			if (areaId > 0)
			{
				Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
				if (areaInfo.HasValue)
				{
					Area value2 = areaInfo.Value;
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.Title, (string)null);
					if (localTextNew != null)
					{
						list.Add(localTextNew);
					}
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), taskName, list.ToArray());
		JumpId = value.AccessId;
		TItem tItem = data.RewardItemList[0];
		RewardItemId = tItem.ItemData.ItemId;
		GetText(8).SetText("+" + tItem.Count, true);
		switch (data.TaskState)
		{
		case EDailyActiveState.Unfinished:
		{
			bool flag = JumpId != 0;
			((UUIItem)GetText(2)).SetUIActive(!flag);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(flag);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			GetItem(3).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			break;
		}
		case EDailyActiveState.FinishedAndNotTaken:
			((UUIItem)GetText(2)).SetUIActive(false);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
			GetItem(3).SetUIActive(false);
			GetItem(7).SetUIActive(false);
			break;
		case EDailyActiveState.FinishedAndTaken:
			((UUIItem)GetText(2)).SetUIActive(false);
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			GetItem(3).SetUIActive(true);
			GetItem(7).SetUIActive(true);
			break;
		}
		bool flag2 = data.TaskState == EDailyActiveState.FinishedAndTaken;
		GetItem(9).SetUIActive(!flag2);
		GetItem(10).SetUIActive(flag2);
		GetItem(11).SetAlpha(flag2 ? 0.5f : 1f);
	}

	public void SetClickReceiveCb(Action cb)
	{
		ClickReceiveCb = cb;
	}

	[AsyncStateMachine(typeof(_003CPlayRewardAnimAsync_003Ed__15))]
	public UniTask PlayRewardAnimAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRewardAnimAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRewardAnimAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
