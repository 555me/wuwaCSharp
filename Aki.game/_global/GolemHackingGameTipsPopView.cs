using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GolemHackingGameTipsPopView(UiViewInfo info) : UiViewBase(info)
{
	private enum EDefine
	{
		BtnMask,
		TxtTipsDesc,
		PanelCodeTips,
		PanelHelpTipsItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GolemHackingGameTipsPopView _003C_003E4__this;

		private UUIItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GolemHackingGameTipsPopView golemHackingGameTipsPopView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIText? text = golemHackingGameTipsPopView.GetText(1);
					if (text != null)
					{
						text.ShowTextNew("IntrusionProtocol_ReminderTips");
					}
					List<GolemHackingTipsGirdInfo> list = (List<GolemHackingTipsGirdInfo>)golemHackingGameTipsPopView.OpenParam;
					List<UniTask> list2 = new List<UniTask>();
					_003Citem_003E5__2 = golemHackingGameTipsPopView.GetItem(3);
					List<GolemHackingTipsGirdInfo>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							GolemHackingTipsGirdInfo current = enumerator.Current;
							UUIItem item = golemHackingGameTipsPopView.GetItem(2);
							UUIItem val = LguiUtil.Instance.CopyItem(_003Citem_003E5__2, (USceneComponent?)(object)item);
							GolemHackingTipsPopGrid golemHackingTipsPopGrid = new GolemHackingTipsPopGrid(current);
							golemHackingGameTipsPopView.GridList.Add(golemHackingTipsPopGrid);
							list2.Add(golemHackingTipsPopGrid.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val3, ref this);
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
				_003Citem_003E5__2.SetUIActive(false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private const int INTERVAL_TIME = 250;

	protected List<GolemHackingTipsPopGrid> GridList = new List<GolemHackingTipsPopGrid>();

	protected TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedClose));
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

	protected override void OnAfterShow()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		int num = 2000 + GridList.Count * 250;
		for (int i = 0; i < GridList.Count; i++)
		{
			GridList[i].PlayAnim(i);
		}
		TimerHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			for (int j = 0; j < GridList.Count; j++)
			{
				GridList[j].PlayAnim(j);
			}
		}), (float)num, 1f, (Stat)null, (string)null, true);
	}

	private void OnClickedClose()
	{
		if (TimerHandle != null)
		{
			if (TimerHandle.Valid())
			{
				TimerSystem.Instance.Remove(TimerHandle);
			}
			TimerHandle = null;
		}
		CloseMe();
	}
}
