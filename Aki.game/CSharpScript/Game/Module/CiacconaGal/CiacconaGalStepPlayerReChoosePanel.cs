using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepPlayerReChoosePanel : UiPanelBase
{
	public class EMainComponentDefine
	{
		public const int ItemChoiceTop = 1;

		public const int ItemPlainTextBottom = 2;

		public const int ItemChoiceListBottom = 3;

		public const int ItemPlainTextTop = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepPlayerReChoosePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalStepPlayerReChoosePanel ciacconaGalStepPlayerReChoosePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					ciacconaGalStepPlayerReChoosePanel.PlainTextTop = new CiacconaGalReChoosePlainTextItem();
					ciacconaGalStepPlayerReChoosePanel.ChoiceTop = new CiacconaGalReChooseChoiceItem();
					ciacconaGalStepPlayerReChoosePanel.PlainTextBottom = new CiacconaGalReChoosePlainTextItem();
					ciacconaGalStepPlayerReChoosePanel.ChoiceListBottom = new CiacconaGalReChooseChoiceList();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>(4)
					{
						ciacconaGalStepPlayerReChoosePanel.PlainTextTop.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalStepPlayerReChoosePanel.GetItem(4)).GetOwner()),
						ciacconaGalStepPlayerReChoosePanel.ChoiceTop.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalStepPlayerReChoosePanel.GetItem(1)).GetOwner()),
						ciacconaGalStepPlayerReChoosePanel.PlainTextBottom.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalStepPlayerReChoosePanel.GetItem(2)).GetOwner()),
						ciacconaGalStepPlayerReChoosePanel.ChoiceListBottom.CreateThenShowByActorAsync(((UActorComponent)ciacconaGalStepPlayerReChoosePanel.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CiacconaGalStepPlayerReChoosePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CiacconaGalStepPlayerReChoosePanel ciacconaGalStepPlayerReChoosePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (ciacconaGalStepPlayerReChoosePanel.SeqPlayer == null)
					{
						goto IL_0090;
					}
					UniTask val = ciacconaGalStepPlayerReChoosePanel.SeqPlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseAsync_003Ed__11>(ref val2, ref this);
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
				goto IL_0090;
				IL_0090:
				ciacconaGalStepPlayerReChoosePanel.SetActive(visibility: false);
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

	private CiacconaGalReChoosePlainTextItem? PlainTextTop;

	private CiacconaGalReChooseChoiceItem? ChoiceTop;

	private CiacconaGalReChoosePlainTextItem? PlainTextBottom;

	private CiacconaGalReChooseChoiceList? ChoiceListBottom;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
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

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	public void Refresh(CiacconaGalStepData stepData, CiacconaGalChoiceData choiceData)
	{
		PlainTextTop.Refresh(stepData.Content);
		PlainTextTop.SetUiActive(!StringUtils.IsEmpty(stepData.Content));
		CiacconaGalReChooseChoiceParam data = new CiacconaGalReChooseChoiceParam
		{
			Text = choiceData.Content,
			TogState = (EToggleState)2,
			IconResId = "T_PlotReasoningIcon03"
		};
		ChoiceTop.Refresh(data, isSelected: false, 0);
		ChoiceTop.SetInteractive(isInteractive: false);
		PlainTextBottom.Refresh("Xkjsx_Option_Title");
		ChoiceListBottom.Refresh(() =>
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaReChooseConfirm, stepData, choiceData);
		}, () =>
		{
			EventSystem.Instance.Emit(EEventName.OnCiacconaReChooseCancel);
		});
	}

	public void PlayStart()
	{
		SeqPlayer?.PlayLevelSequenceByName("Start");
	}

	[AsyncStateMachine(typeof(_003CPlayCloseAsync_003Ed__11))]
	public UniTask PlayCloseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
