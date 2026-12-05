using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt.GenericPromptSubViews;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt;

public class GenericPromptView : UiTickViewBase
{
	private class ECompDefine
	{
		public const int FloatTipsParentItem = 0;

		public const int FloatTipsItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GenericPromptView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GenericPromptView genericPromptView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					genericPromptView.PromptView = new PromptForFloatLineView();
					genericPromptView.PromptView.SetHideCallback(genericPromptView.HidePromptViewCallback);
					UniTask val = genericPromptView.PromptView.CreateByActorAsync(((UActorComponent)genericPromptView.GetItem(1)).GetOwner());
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
				genericPromptView.SetVerticalOffset();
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

	public Dictionary<string, IPromptParamHub> CanCancelPromptMap = new Dictionary<string, IPromptParamHub>();

	private readonly PriorityQueue<IPromptParamHub> WaitingTipsList;

	private PromptForFloatLineView? PromptView;

	private int Compare(IPromptParamHub prompt1, IPromptParamHub prompt2)
	{
		GenericPromptConfig instance = GenericPromptConfig.Instance;
		int priority = instance.GetPriority(prompt1);
		return instance.GetPriority(prompt2) - priority;
	}

	public GenericPromptView(UiViewInfo info)
		: base(info)
	{
		WaitingTipsList = new PriorityQueue<IPromptParamHub>((Comparison<IPromptParamHub>)Compare);
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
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

	protected override void OnTick(float delta)
	{
		PromptView.Tick(delta);
	}

	protected override void OnBeforeDestroy()
	{
		PromptView.SetHideCallback(null);
		WaitingTipsList.Clear();
		CanCancelPromptMap.Clear();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IPromptParamHub>(EEventName.InsertFloatTips, InsertFloatTips);
		EventSystem.Instance.Add<string>(EEventName.RemoveFloatTips, RemoveFloatTips);
		EventSystem.Instance.Add<bool>(EEventName.OnPreparePhotoScreenShot, OnPreparePhotoScreenShot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IPromptParamHub>(EEventName.InsertFloatTips, InsertFloatTips);
		EventSystem.Instance.Remove<string>(EEventName.RemoveFloatTips, RemoveFloatTips);
		EventSystem.Instance.Remove<bool>(EEventName.OnPreparePhotoScreenShot, OnPreparePhotoScreenShot);
	}

	private void InsertFloatTips(IPromptParamHub promptParamHub)
	{
		if (!string.IsNullOrEmpty(promptParamHub.PromptKey))
		{
			CanCancelPromptMap[promptParamHub.PromptKey] = promptParamHub;
		}
		WaitingTipsList.Push(promptParamHub);
		InvokeShow();
	}

	private void RemoveFloatTips(string promptKey)
	{
		if (CanCancelPromptMap.TryGetValue(promptKey, out IPromptParamHub value))
		{
			WaitingTipsList.Remove(value);
			CanCancelPromptMap.Remove(promptKey);
		}
		else if (!string.IsNullOrEmpty(PromptView?.ParamHub?.PromptKey) && PromptView.ParamHub.PromptKey == promptKey)
		{
			PromptView.HideView();
		}
	}

	private void SetVerticalOffset()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable promptTypeInfo = GenericPromptConfig.Instance.GetPromptTypeInfo(9);
		GenericPromptTypes value = promptTypeInfo.Value;
		if (value.OffsetY != 0f)
		{
			UUIItem? item = GetItem(0);
			float anchorOffsetY = item.GetAnchorOffsetY();
			value = promptTypeInfo.Value;
			item.SetAnchorOffsetY(anchorOffsetY + value.OffsetY);
		}
	}

	private void HidePromptViewCallback(PromptForFloatLineView promptView)
	{
		if (!WaitingTipsList.Empty)
		{
			Log.Instance.Info((ELogModule)100, (ELogAuthor)10, "获取下一个显示数据", default(ReadOnlySpan<(string, object)>));
			InvokeShow();
		}
	}

	private void ShowByType(IPromptParamHub promptParamHub)
	{
		PromptView.SetPromptHub(promptParamHub);
		PromptView.ShowView();
	}

	private void InvokeShow()
	{
		IPromptParamHub promptParamHub = WaitingTipsList.Pop();
		if (!string.IsNullOrEmpty(promptParamHub.PromptKey))
		{
			CanCancelPromptMap.Remove(promptParamHub.PromptKey);
		}
		ShowByType(promptParamHub);
	}

	private void OnPreparePhotoScreenShot(bool _)
	{
		PromptForFloatLineView? promptView = PromptView;
		if (promptView != null)
		{
			UUIItem? rootItem = promptView.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
		PromptForFloatLineView? promptView2 = PromptView;
		if (promptView2 != null && promptView2.IsShowOrShowing)
		{
			PromptView?.SetActive(visibility: false);
		}
	}
}
