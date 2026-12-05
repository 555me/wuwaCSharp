using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageProgressPanel : UiPanelBase
{
	private class ENode
	{
		public const int TextCurrentScore = 0;

		public const int TextNextScore = 1;

		public const int SpriteProgressBar = 2;

		public const int BtnGetScore = 3;

		public const int ItemProgressBar = 4;

		public const int ItemFinished = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpPageProgressPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpPageProgressPanel CS_0024_003C_003E8__locals7 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals7.GetItem(3);
					CS_0024_003C_003E8__locals7.GetScoreBtn = new TotalTopUpPageGetScoreBtnItem();
					UniTask val = CS_0024_003C_003E8__locals7.GetScoreBtn.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals7.GetScoreBtn.OnClickCallback = () =>
				{
					ActivityController.Instance.JumpAndLog(CS_0024_003C_003E8__locals7.PageViewModel.ActData, () =>
					{
						CS_0024_003C_003E8__locals7.PageViewModel?.GotoStore();
					});
				};
				CS_0024_003C_003E8__locals7.GetScoreBtn.SetUiActive(visibility: true);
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

	private TotalTopUpPageViewModel? PageViewModel;

	private TotalTopUpPageGetScoreBtnItem? GetScoreBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(TotalTopUpPageViewModel viewModel)
	{
		PageViewModel = viewModel;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(viewModel.CurrentScore.ToString(), true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(viewModel.NextScore.ToString(), true);
		}
		UUISprite? sprite = GetSprite(2);
		float progressPercent = viewModel.ProgressPercent;
		if (sprite != null)
		{
			sprite.SetFillAmount(progressPercent);
		}
		bool flag = viewModel.ProgressPercent >= 1f;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
	}
}
