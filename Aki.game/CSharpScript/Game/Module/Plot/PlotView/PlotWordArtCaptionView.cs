using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotWordArtCaptionView : UiViewBase
{
	private enum EComponentDefine
	{
		Text,
		TweenClose,
		TweenStart
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotWordArtCaptionView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotWordArtCaptionView plotWordArtCaptionView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (plotWordArtCaptionView.TweenCloseComp != null)
				{
					plotWordArtCaptionView.TweenClosePromise = new CustomPromise<bool>();
					plotWordArtCaptionView.TweenCloseComp.Play();
					val = plotWordArtCaptionView.TweenClosePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeHideAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
				val.GetResult();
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

	private ULGUIPlayTweenComponent? TweenStartComp;

	private ULGUIPlayTweenComponent? TweenCloseComp;

	private FLGUIPlayTweenCompleteDynamicDelegate? TweenCloseEndDelegate;

	private FLGUIDelegateHandleWrapper? TweenCloseEndDelegateWrapper;

	private CustomPromise<bool>? TweenClosePromise;

	public PlotWordArtCaptionView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is PlotWordArtCaptionViewParams plotWordArtCaptionViewParams && !string.IsNullOrEmpty(plotWordArtCaptionViewParams.TidSubtitleText))
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.ShowTextNew(plotWordArtCaptionViewParams.TidSubtitleText);
			}
		}
		else
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
		}
		UActorComponent componentByClass = ((UActorComponent)GetItem(2)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TweenStartComp = (ULGUIPlayTweenComponent?)(object)((componentByClass is ULGUIPlayTweenComponent) ? componentByClass : null);
		ULGUIPlayTweenComponent? tweenStartComp = TweenStartComp;
		if (tweenStartComp != null)
		{
			tweenStartComp.Stop();
		}
		UActorComponent componentByClass2 = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TweenCloseComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		if (TweenCloseComp != null)
		{
			TweenCloseComp.Stop();
			TweenCloseEndDelegate = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)new Action(OnTweenCloseEnd));
			TweenCloseEndDelegateWrapper = TweenCloseComp.GetPlayTween().RegisterOnComplete(ref TweenCloseEndDelegate);
		}
	}

	protected override void OnAfterShow()
	{
		ULGUIPlayTweenComponent? tweenStartComp = TweenStartComp;
		if (tweenStartComp != null)
		{
			tweenStartComp.Play();
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__10))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (TweenCloseEndDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action(OnTweenCloseEnd));
			TweenCloseEndDelegate = null;
		}
		if ((UnrealScriptStructProxy)(object)TweenCloseEndDelegateWrapper != (UnrealScriptStructProxy)null)
		{
			TweenCloseComp.GetPlayTween().UnregisterOnComplete(ref TweenCloseEndDelegateWrapper);
			TweenCloseEndDelegateWrapper = null;
		}
	}

	private void OnTweenCloseEnd()
	{
		TweenClosePromise?.SetResult(true);
		TweenClosePromise = null;
	}
}
