using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View.Util;

public sealed class MechaPopupBlurMask
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRestoreBlurAfterPopupAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int version;

		public MechaPopupBlurMask _003C_003E4__this;

		public UUIItem blurItem;

		public float alpha;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPopupBlurMask mechaPopupBlurMask = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.DelayFrame(2, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRestoreBlurAfterPopupAsync_003Ed__12>(ref val2, ref this);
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
				if (version == mechaPopupBlurMask.BlurRestoreVersion && mechaPopupBlurMask.Owner.IsShowOrShowing && mechaPopupBlurMask.Owner.ClosePromise == null)
				{
					mechaPopupBlurMask.HiddenBlurAlphas.Remove(blurItem);
					blurItem.SetAlpha(alpha);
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

	private readonly UiViewBase Owner;

	private readonly TsUiBlur? UiBlur;

	private readonly HashSet<int> BlurPopupIds = new HashSet<int>();

	private readonly Dictionary<UUIItem, float> HiddenBlurAlphas = new Dictionary<UUIItem, float>();

	private int BlurRestoreVersion;

	public MechaPopupBlurMask(UiViewBase owner)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		AActor? rootActor = owner.GetRootActor();
		UiBlur = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		EventSystem.Instance.Add(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnBlurPopupOpened));
		EventSystem.Instance.Add(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnBlurPopupClosed));
	}

	public void ApplyUiBlur(UUIItem? overrideItem)
	{
		if (UiBlur != null)
		{
			UiBlur.OverrideItem = ((overrideItem != null) ? ((UActorComponent)overrideItem).GetOwner() : null);
			UiBlur.EnableUiBlur = overrideItem != null;
			UpdatePopupBlurMask();
			Owner.RefreshUiBlurBehaviour();
		}
	}

	public void OnViewHidden()
	{
		ApplyUiBlur(null);
		RestoreHiddenAlphas();
	}

	public void OnDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnBlurPopupOpened));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnBlurPopupClosed));
		BlurRestoreVersion++;
		RestoreHiddenAlphas();
		BlurPopupIds.Clear();
	}

	private void OnBlurPopupOpened(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.HelpView || viewName == EUiViewName.ConfirmBoxView)
		{
			BlurPopupIds.Add(viewId);
			UpdatePopupBlurMask();
		}
	}

	private void OnBlurPopupClosed(EUiViewName _, int viewId)
	{
		if (BlurPopupIds.Remove(viewId) && BlurPopupIds.Count == 0)
		{
			UpdatePopupBlurMask();
		}
	}

	private void UpdatePopupBlurMask()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		int version = ++BlurRestoreVersion;
		if (BlurPopupIds.Count == 0 && HiddenBlurAlphas.Count == 0)
		{
			return;
		}
		TsUiBlur? uiBlur = UiBlur;
		object obj;
		if (uiBlur == null)
		{
			obj = null;
		}
		else
		{
			AActor? overrideItem = uiBlur.OverrideItem;
			obj = ((overrideItem != null) ? overrideItem.RootComponent : null);
		}
		UUIItem val = (UUIItem)((obj is UUIItem) ? obj : null);
		if (val != null)
		{
			if (!HiddenBlurAlphas.TryGetValue(val, out var value))
			{
				value = val.GetAlpha();
				HiddenBlurAlphas.Add(val, value);
				val.SetAlpha(0f);
			}
			if (BlurPopupIds.Count == 0)
			{
				UniTaskExtensions.Forget(RestoreBlurAfterPopupAsync(val, value, version));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRestoreBlurAfterPopupAsync_003Ed__12))]
	private UniTask RestoreBlurAfterPopupAsync(UUIItem blurItem, float alpha, int version)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRestoreBlurAfterPopupAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.blurItem = blurItem;
		obj.alpha = alpha;
		obj.version = version;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRestoreBlurAfterPopupAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RestoreHiddenAlphas()
	{
		foreach (var (val2, alpha) in HiddenBlurAlphas)
		{
			if (((UnrealObject)val2).IsValid())
			{
				val2.SetAlpha(alpha);
			}
		}
		HiddenBlurAlphas.Clear();
	}
}
