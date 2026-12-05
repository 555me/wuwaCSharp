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

public class AvignonActivityMainView : UiViewBase
{
	private class EComponents
	{
		public const int ItemCaption = 0;

		public const int ItemStage1 = 1;

		public const int ItemStage2 = 2;

		public const int ItemStage3 = 3;

		public const int BtnQuest = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AvignonActivityMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AvignonActivityMainView avignonActivityMainView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					avignonActivityMainView.AvignonProtocolData = avignonActivityMainView.OpenParam as AvignonProtocolData;
					avignonActivityMainView.CaptionItem = new PopupCaptionItem(avignonActivityMainView.GetItem(0));
					avignonActivityMainView.CaptionItem.SetTitle(avignonActivityMainView.AvignonProtocolData.GetTitle());
					avignonActivityMainView.CaptionItem.SetHelpBtnActive(state: false);
					avignonActivityMainView.CaptionItem.SetCloseCallBack(avignonActivityMainView.OnCloseBtnClick);
					IReadOnlyList<AvignonStage> stageConfigAll = AvignonConfig.Instance.GetStageConfigAll();
					if (stageConfigAll == null)
					{
						goto IL_013b;
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < stageConfigAll.Count; i++)
					{
						AvignonStageItem avignonStageItem = new AvignonStageItem();
						AActor owner = ((UActorComponent)avignonActivityMainView.GetItem(1 + i)).GetOwner();
						AvignonStage val = stageConfigAll[i];
						list.Add(avignonStageItem.CreateThenShowByActorAsync(owner, val.Id));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto IL_013b;
				IL_013b:
				bool flag = avignonActivityMainView.AvignonProtocolData.IsAllStagesUnlock();
				UUIButtonComponent? button = avignonActivityMainView.GetButton(4);
				if (button != null)
				{
					((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
				}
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

	protected AvignonProtocolData AvignonProtocolData;

	private PopupCaptionItem CaptionItem;

	public AvignonActivityMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnQuestBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnQuestBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView, AvignonProtocolData?.GetCurrentLockQuestId());
	}
}
