using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class GeographMapTipsPanel : UiPanelBase
{
	private enum EPanelState
	{
		Open,
		Close,
		CloseComplete
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GeographMapTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GeographMapTipsPanel CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				UUIItem item = CS_0024_003C_003E8__locals5.GetItem(1);
				if (item != null)
				{
					CS_0024_003C_003E8__locals5.Content = new GeographMapTipsContent();
					UniTask val2 = CS_0024_003C_003E8__locals5.Content.CreateThenShowByResourceIdAsync("UiItem_PhotoActivityMapTips", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				CS_0024_003C_003E8__locals5.Content.RequestCloseCallBack = () =>
				{
					CS_0024_003C_003E8__locals5.Close();
				};
				end_IL_000e:;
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

	private GeographMapTipsContent? Content;

	private UiSequencePlayer? SequencePlayer;

	private EPanelState PanelState = EPanelState.CloseComplete;

	public Action? BaseCloseCallBack;

	private Action? ExtraCloseCallBack;

	public bool IsUiCloseComplete => PanelState == EPanelState.CloseComplete;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBack));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(GetRootItem());
		SequencePlayer.BindOnEndSequenceEvent(FinishSequenceEvent);
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			HandleClose();
		}
	}

	private void OnClickBack()
	{
		Close();
	}

	public void ShowPanel(int levelId, BaseMap? map, MarkItem? answerMarkItem)
	{
		Content?.Refresh(levelId, map, answerMarkItem);
		if (PanelState != EPanelState.Open)
		{
			SetActive(visibility: true);
			PanelState = EPanelState.Open;
			UiSequencePlayer? sequencePlayer = SequencePlayer;
			if (sequencePlayer != null && sequencePlayer.IsSequenceInPlaying("Start"))
			{
				SequencePlayer?.ReplaySequence("Start");
			}
			else
			{
				SequencePlayer?.PlaySequence("Start");
			}
			EventSystem.Instance.Emit(EEventName.SetWorldMapCursorButtonVisible, p1: false);
		}
	}

	public void Close(Action? callback = null, bool playSequence = true)
	{
		ExtraCloseCallBack = callback;
		PanelState = EPanelState.Close;
		if (playSequence)
		{
			SequencePlayer?.PlaySequence("Close");
		}
		else
		{
			HandleClose();
		}
	}

	private void HandleClose()
	{
		SetActive(visibility: false);
		PanelState = EPanelState.CloseComplete;
		BaseCloseCallBack?.Invoke();
		ExtraCloseCallBack?.Invoke();
		ExtraCloseCallBack = null;
		EventSystem.Instance.Emit(EEventName.SetWorldMapCursorButtonVisible, p1: true);
	}
}
