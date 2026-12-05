using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlEventInfoPanel : UiPanelBase
{
	private enum EComponents
	{
		BtnEventInfo,
		TexIconEvent1,
		TexIconEvent2,
		EventTipsItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlEventInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlEventInfoPanel dangoBrawlEventInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dangoBrawlEventInfoPanel.EventTips = new DangoBrawlEventTips();
					UniTask val = dangoBrawlEventInfoPanel.EventTips.CreateByActorAsync(((UActorComponent)dangoBrawlEventInfoPanel.GetItem(3)).GetOwner());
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
				dangoBrawlEventInfoPanel.EventTips.SetUiActive(visibility: false);
				DangoBrawlEventTips? eventTips = dangoBrawlEventInfoPanel.EventTips;
				UUIButtonComponent? button = dangoBrawlEventInfoPanel.GetButton(0);
				eventTips.SetKeepOpenItem((button != null) ? ((ULGUIBehaviour)button).GetRootComponent() : null);
				dangoBrawlEventInfoPanel.EventTips.OnTipsClosed = dangoBrawlEventInfoPanel.OnEventTipsClosed;
				UUIButtonComponent? button2 = dangoBrawlEventInfoPanel.GetButton(0);
				if (button2 != null)
				{
					button2.OnPointEnterCallBack.Bind((Action)dangoBrawlEventInfoPanel.OnPointEnter);
				}
				if (button2 != null)
				{
					button2.OnPointExitCallBack.Bind((Action)dangoBrawlEventInfoPanel.OnPointExit);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlEventInfoPanel _003C_003E4__this;

		public IReadOnlyList<int> eventIds;

		private UUITexture _003CtexIconEvent1_003E5__2;

		private UUITexture _003CtexIconEvent2_003E5__3;

		private List<int> _003CshowTipsEventIds_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlEventInfoPanel dangoBrawlEventInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CtexIconEvent1_003E5__2 = dangoBrawlEventInfoPanel.GetTexture(1);
					_003CtexIconEvent2_003E5__3 = dangoBrawlEventInfoPanel.GetTexture(2);
					((UUIItem)_003CtexIconEvent1_003E5__2).SetUIActive(false);
					((UUIItem)_003CtexIconEvent2_003E5__3).SetUIActive(false);
					UUITexture[] array = new UUITexture[2] { _003CtexIconEvent1_003E5__2, _003CtexIconEvent2_003E5__3 };
					_003CshowTipsEventIds_003E5__4 = new List<int>();
					List<UniTask> list = new List<UniTask>();
					IEnumerator<int> enumerator = eventIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							Nullable shopEvtConfigById = DangoBrawlConfig.Instance.GetShopEvtConfigById(current);
							if (!shopEvtConfigById.HasValue)
							{
								continue;
							}
							DangoBrawlShopEvt value = shopEvtConfigById.Value;
							if (value.IsShowTips)
							{
								int count = _003CshowTipsEventIds_003E5__4.Count;
								_003CshowTipsEventIds_003E5__4.Add(current);
								if (count < array.Length)
								{
									value = shopEvtConfigById.Value;
									list.Add(dangoBrawlEventInfoPanel.SetTextureAsync(value.Icon, array[count]));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__8>(ref val2, ref this);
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
				int count2 = _003CshowTipsEventIds_003E5__4.Count;
				dangoBrawlEventInfoPanel.ShowingEventIds.Clear();
				dangoBrawlEventInfoPanel.ShowingEventIds.AddRange(_003CshowTipsEventIds_003E5__4);
				bool uIActive = count2 > 0;
				((UUIItem)_003CtexIconEvent1_003E5__2).SetUIActive(uIActive);
				bool uIActive2 = count2 > 1;
				((UUIItem)_003CtexIconEvent2_003E5__3).SetUIActive(uIActive2);
				dangoBrawlEventInfoPanel.EventTips.Refresh(_003CshowTipsEventIds_003E5__4.ToArray());
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtexIconEvent1_003E5__2 = null;
				_003CtexIconEvent2_003E5__3 = null;
				_003CshowTipsEventIds_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtexIconEvent1_003E5__2 = null;
			_003CtexIconEvent2_003E5__3 = null;
			_003CshowTipsEventIds_003E5__4 = null;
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

	private DangoBrawlEventTips? EventTips;

	private bool IsLocked;

	private TimerHandle? HoverTipsHideTimer;

	private readonly List<int> ShowingEventIds = new List<int>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnClickEventInfo));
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

	protected override void OnBeforeDestroy()
	{
		CancelHoverTipsHideTimer();
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointEnterCallBack).Unbind();
		}
		if (button != null)
		{
			((FScriptDelegate)button.OnPointExitCallBack).Unbind();
		}
		if (EventTips != null)
		{
			EventTips.OnTipsClosed = null;
		}
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__8))]
	public UniTask Refresh(IReadOnlyList<int> eventIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.eventIds = eventIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public Nullable GetLatestEventIconAbsPos(int selectedEventId, out int iconIndex)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		iconIndex = -1;
		if (ShowingEventIds.Count != 0)
		{
			List<int> showingEventIds = ShowingEventIds;
			if (showingEventIds[showingEventIds.Count - 1] == selectedEventId)
			{
				iconIndex = ShowingEventIds.Count - 1;
				UUITexture val = iconIndex switch
				{
					0 => GetTexture(1), 
					1 => GetTexture(2), 
					_ => (UUITexture)null, 
				};
				if (val == null || !((UnrealObject)val).IsValid())
				{
					iconIndex = -1;
					return null;
				}
				return ((UUIItem)val).GetLGUISpaceAbsolutePosition();
			}
		}
		return null;
	}

	public void HideTips()
	{
		CancelHoverTipsHideTimer();
		IsLocked = false;
		DangoBrawlEventTips? eventTips = EventTips;
		if (eventTips != null && eventTips.GetActive())
		{
			EventTips.Hide();
		}
	}

	private static bool CanHoverTips()
	{
		return !Info.Instance.IsMobileInputModel();
	}

	private void OnPointEnter()
	{
		if (CanHoverTips() && !IsLocked)
		{
			CancelHoverTipsHideTimer();
			EventTips?.Show(locked: false);
		}
	}

	private void OnPointExit()
	{
		if (CanHoverTips() && !IsLocked)
		{
			ScheduleHideHoverTips();
		}
	}

	private void ScheduleHideHoverTips()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelHoverTipsHideTimer();
		HoverTipsHideTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			HoverTipsHideTimer = null;
			if (!IsLocked)
			{
				EventTips?.Hide();
			}
		}), 50f, (Stat)null, (string)null, true, 1f);
	}

	private void CancelHoverTipsHideTimer()
	{
		TimerHandle? hoverTipsHideTimer = HoverTipsHideTimer;
		if (hoverTipsHideTimer != null)
		{
			hoverTipsHideTimer.Remove();
		}
		HoverTipsHideTimer = null;
	}

	private void OnBtnClickEventInfo()
	{
		CancelHoverTipsHideTimer();
		if (IsLocked)
		{
			IsLocked = false;
			EventTips?.Hide();
		}
		else
		{
			IsLocked = true;
			EventTips?.Show(locked: true);
		}
	}

	private void OnEventTipsClosed()
	{
		IsLocked = false;
		CancelHoverTipsHideTimer();
	}
}
