using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlEventTips : UiPanelBase
{
	private enum EComponents
	{
		PnlListEvent1,
		PnlLine,
		PnlListEvent2
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlEventTips _003C_003E4__this;

		private DangoBrawlEventTipsItem _003CeventTipsItem1_003E5__2;

		private DangoBrawlEventTipsItem _003CeventTipsItem2_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlEventTips dangoBrawlEventTips = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CeventTipsItem1_003E5__2 = new DangoBrawlEventTipsItem();
					_003CeventTipsItem2_003E5__3 = new DangoBrawlEventTipsItem();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						_003CeventTipsItem1_003E5__2.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlEventTips.GetItem(0)).GetOwner()),
						_003CeventTipsItem2_003E5__3.CreateThenShowByActorAsync(((UActorComponent)dangoBrawlEventTips.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				dangoBrawlEventTips.EventTipsItemList.Add(_003CeventTipsItem1_003E5__2);
				dangoBrawlEventTips.EventTipsItemList.Add(_003CeventTipsItem2_003E5__3);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CeventTipsItem1_003E5__2 = null;
				_003CeventTipsItem2_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CeventTipsItem1_003E5__2 = null;
			_003CeventTipsItem2_003E5__3 = null;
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

	private List<DangoBrawlEventTipsItem> EventTipsItemList = new List<DangoBrawlEventTipsItem>();

	private UiBehaviorLevelSequence? TipsSequence;

	private bool TipsWantVisible;

	private UUIItem? KeepOpenItem;

	public Action? OnTipsClosed;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		TipsSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(TipsSequence);
		TipsSequence.AddSequenceStartEvent("Start", OnTipsStartSequenceStart);
		TipsSequence.AddSequenceFinishEvent("Close", OnTipsCloseSequenceFinish);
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

	protected override void OnBeforeDestroy()
	{
		UnbindGlobalInput();
		OnTipsClosed = null;
	}

	public void SetKeepOpenItem(UUIItem? item)
	{
		KeepOpenItem = item;
	}

	public void Show(bool locked)
	{
		if (!TipsWantVisible)
		{
			TipsWantVisible = true;
			TipsSequence?.StopSequenceByKey("Close");
			TipsSequence?.PlaySequence("Start");
		}
		if (locked)
		{
			BindGlobalInput();
		}
		else
		{
			UnbindGlobalInput();
		}
	}

	public void Hide()
	{
		if (!TipsWantVisible)
		{
			UnbindGlobalInput();
			SetUiActive(visibility: false);
			return;
		}
		TipsWantVisible = false;
		UnbindGlobalInput();
		TipsSequence?.PlaySequence("Close");
		OnTipsClosed?.Invoke();
	}

	public void Refresh(int[] eventIds)
	{
		int num = eventIds.Length;
		if (num > 0)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(num > 1);
			}
			UUIItem? item2 = GetItem(2);
			if (item2 != null)
			{
				item2.SetUIActive(num > 1);
			}
			for (int i = 0; i < num; i++)
			{
				EventTipsItemList[i].Refresh(eventIds[i]);
			}
		}
	}

	private void OnTipsStartSequenceStart(string _)
	{
		SetUiActive(visibility: true);
	}

	private void OnTipsCloseSequenceFinish(string _)
	{
		if (!TipsWantVisible)
		{
			SetUiActive(visibility: false);
		}
	}

	private void BindGlobalInput()
	{
		InputDistributeController.Instance.BindActionIgnoreLimit("UI左键点击", OnGlobalClickAction);
	}

	private void UnbindGlobalInput()
	{
		InputDistributeController.Instance.UnBindActionIgnoreLimit("UI左键点击", OnGlobalClickAction);
	}

	private void OnGlobalClickAction(string _, InputDistributeDefine.EActionType actionType, InputIdentification __)
	{
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			UUIItem nowHitComponent = LguiEventSystemManager.Instance.GetNowHitComponent();
			if (!IsHitOnSelfOrKeepOpen(nowHitComponent))
			{
				Hide();
			}
		}
	}

	private bool IsHitOnSelfOrKeepOpen(UUIItem? hit)
	{
		if (hit == null)
		{
			return false;
		}
		UUIItem val = hit;
		int num = 0;
		while (val != null && num < 32)
		{
			if (val == RootItem || val == KeepOpenItem)
			{
				return true;
			}
			val = val.GetParentAsUIItem();
			num++;
		}
		return false;
	}
}
