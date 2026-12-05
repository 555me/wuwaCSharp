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

public class RoverlikeBlessingReplaceView : RoverlikeActionViewBase
{
	private class EComponents
	{
		public const int ItemCurBlessing = 0;

		public const int ItemNewBlessing = 1;

		public const int BtnKeep = 2;

		public const int BtnReplace = 3;

		public const int TxtTitle = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeBlessingReplaceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeBlessingReplaceView roverlikeBlessingReplaceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roverlikeBlessingReplaceView.CurBlessingItem = new RoverlikeBlessingCardItem();
					roverlikeBlessingReplaceView.NewBlessingItem = new RoverlikeBlessingCardItem();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						roverlikeBlessingReplaceView.CurBlessingItem.CreateThenShowByActorAsync(((UActorComponent)roverlikeBlessingReplaceView.GetItem(0)).GetOwner()),
						roverlikeBlessingReplaceView.NewBlessingItem.CreateThenShowByActorAsync(((UActorComponent)roverlikeBlessingReplaceView.GetItem(1)).GetOwner())
					});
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

	protected RoverlikeBlessingCardItem? CurBlessingItem;

	protected RoverlikeBlessingCardItem? NewBlessingItem;

	private IRoverlikeBlessingReplaceParam? Param;

	public RoverlikeBlessingReplaceView(UiViewInfo info)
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBtnReplaceClick));
		num++;
		span2[num] = (2, new Action(OnBtnKeepClick));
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

	private void OnBtnReplaceClick()
	{
		TryInteractAction(() =>
		{
			Param?.OnConfirm?.Invoke();
			CloseMe();
		});
	}

	private void OnBtnKeepClick()
	{
		CloseMe();
	}

	private void RefreshBlessingCards()
	{
		if (Param != null)
		{
			bool flag = Param.Type == ERoverlikeBlessingReplaceType.Replace;
			IRoverlikeBlessingItemData data = new RoverlikeBlessingItemData
			{
				BlessId = Param.CurBlessId,
				AllowToggleInteract = false
			};
			IRoverlikeBlessingItemData data2 = new RoverlikeBlessingItemData
			{
				BlessId = Param.NewBlessId,
				AllowToggleInteract = false,
				ShowRecommend = !flag
			};
			CurBlessingItem?.Refresh(data, isSelected: false, 0);
			NewBlessingItem?.Refresh(data2, isSelected: false, 1);
		}
	}

	protected override void OnBeforeShow()
	{
		CurBlessingItem?.RefreshDescMode();
		NewBlessingItem?.RefreshDescMode();
	}

	protected override void OnStart()
	{
		if (OpenParam is IRoverlikeBlessingReplaceParam roverlikeBlessingReplaceParam)
		{
			Param = roverlikeBlessingReplaceParam;
			RefreshBlessingCards();
			string textStringId = ((roverlikeBlessingReplaceParam.Type == ERoverlikeBlessingReplaceType.Enhance) ? "RoverRogue_BlessingUpgrade" : "RoverRogue_BlessingReplace");
			LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Param = null;
	}
}
