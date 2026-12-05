using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeExitTips : UiViewBase
{
	private class ERoguelikeExitTipsDefine
	{
		public const int TxtCurRoom = 0;

		public const int BtnSettle = 1;

		public const int BtnExit = 2;

		public const int TxtTips = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeExitTips _003C_003E4__this;

		private void MoveNext()
		{
			RoguelikeExitTips roguelikeExitTips = _003C_003E4__this;
			try
			{
				roguelikeExitTips.ButtonItemSettle = new ButtonItem(roguelikeExitTips.GetItem(1));
				roguelikeExitTips.ButtonItemExit = new ButtonItem(roguelikeExitTips.GetItem(2));
				roguelikeExitTips.ButtonItemSettle.SetFunction(roguelikeExitTips.OnClickBtnSettle);
				roguelikeExitTips.ButtonItemExit.SetFunction(roguelikeExitTips.OnClickBtnExit);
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

	private ButtonItem? ButtonItemSettle;

	private ButtonItem? ButtonItemExit;

	public RoguelikeExitTips(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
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

	protected override void OnStart()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoguelikeExitTipsCurRoom", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			RoguelikeModel.Instance.CurRoomCount,
			RoguelikeModel.Instance.TotalRoomCount
		}));
		((ULGUIBehaviour)ButtonItemSettle.GetBtn()).RootUIComp.Get().SetUIActive(!RoguelikeModel.Instance.CheckIsGuideDungeon());
	}

	private void OnClickBtnSettle(int _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool success) =>
		{
			RoguelikeController.Instance.RoguelikeResultRequest(0);
		});
	}

	private void OnClickBtnExit(int _)
	{
		UiManager.Instance.CloseView(ViewInfo.Name, (bool success) =>
		{
			RoguelikeController.Instance.RoguelikeQuitRequest();
		});
	}
}
