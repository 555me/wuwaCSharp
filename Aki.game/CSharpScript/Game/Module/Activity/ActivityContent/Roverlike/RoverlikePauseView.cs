using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikePauseView : UiViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int BtnQuit = 1;

		public const int BtnSettle = 2;

		public const int BtnSetting = 3;

		public const int BtnClose = 4;

		public const int ItemLevelTips = 5;

		public const int SvInfo = 6;

		public const int ItemSkillTips = 7;

		public const int TxtTitle = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikePauseView CS_0024_003C_003E8__locals9 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals9.Caption = new PopupCaptionItem(CS_0024_003C_003E8__locals9.GetItem(0));
					CS_0024_003C_003E8__locals9.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals9.CloseMe();
					});
					CS_0024_003C_003E8__locals9.InfoList = new RoverlikeLevelInfoList(CS_0024_003C_003E8__locals9.GetScrollViewWithScrollbar(6));
					CS_0024_003C_003E8__locals9.LevelTips = new RoverlikeLevelTipsItem();
					UniTask val = CS_0024_003C_003E8__locals9.LevelTips.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals9.GetItem(5)).GetOwner());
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

	private PopupCaptionItem? Caption;

	private RoverlikeLevelTipsItem? LevelTips;

	private RoverlikeLevelInfoList? InfoList;

	public RoverlikePauseView(UiViewInfo info)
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
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickQuit));
		num++;
		span2[num] = (2, new Action(OnClickSettle));
		num++;
		span2[num] = (3, new Action(OnClickSetting));
		num++;
		span2[num] = (4, new Action(OnClickClose));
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
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeInstanceData instanceData = RoverlikeModel.Instance.InstanceData;
		if (instanceData != null)
		{
			RefreshTitle(instanceData);
			RefreshLevelTips(instanceData);
			int instanceId = CreatureModel.Instance.GetInstanceId();
			Nullable insConfig = RoverlikeConfig.Instance.GetInsConfig(instanceId);
			if (insConfig.HasValue)
			{
				InfoList?.RefreshByConfig(insConfig.Value);
			}
		}
	}

	private void RefreshTitle(RoverlikeInstanceData instanceData)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "RoverRogue_ProcessingStage", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { instanceData.CurLayer, instanceData.MaxLayer }));
	}

	private void RefreshLevelTips(RoverlikeInstanceData instanceData)
	{
		LevelTips?.Refresh(instanceData, combinationText: true);
	}

	private void OnClickQuit()
	{
		int? currentActivityId = RoverlikeActivityController.Instance.GetCurrentActivityId();
		if (currentActivityId.HasValue)
		{
			RoverlikeController.Instance.RoverRogueQuitRequest(currentActivityId.Value);
		}
	}

	private void OnClickSettle()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoverlikeResultConfirm);
		confirmBoxDataNew.FunctionMap[2] = settle;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void settle()
		{
			int? currentActivityId = RoverlikeActivityController.Instance.GetCurrentActivityId();
			int instanceId = CreatureModel.Instance.GetInstanceId();
			if (currentActivityId.HasValue)
			{
				RoverlikeController.Instance.RoverRogueResultRequest(currentActivityId.Value, instanceId, (bool success) =>
				{
					if (success)
					{
						CloseMe();
					}
				});
			}
		}
	}

	private void OnClickSetting()
	{
		UiManager.Instance.OpenView(EUiViewName.MenuView);
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
