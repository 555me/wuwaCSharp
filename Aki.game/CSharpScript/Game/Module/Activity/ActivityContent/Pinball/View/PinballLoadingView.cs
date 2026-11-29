using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;

public class PinballLoadingView : LoadingViewBase
{
	private enum EComponent
	{
		Slider,
		TextProgress,
		Scroll,
		ScrollItem,
		TexDecoration
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitLoopAutoScrollViewAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLoadingView pinballLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = pinballLoadingView.GetScrollViewWithScrollbar(2);
					UUIItem uIItem = scrollViewWithScrollbar.GetViewport().GetUIItem();
					UUITexture texture = pinballLoadingView.GetTexture(3);
					UUIItem uIItem2 = ((UUIScrollViewComponent)scrollViewWithScrollbar).GetContent().GetUIItem();
					float num2 = ((UUIItem)texture).GetWidth() / ((UUIItem)texture).GetHeight();
					((UUIItem)texture).SetHeight(UiLayer.Instance.UiRootItem.GetHeight() - ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().GetStretchTop() - ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().GetStretchBottom());
					((UUIItem)texture).SetWidth(((UUIItem)texture).GetHeight() * num2);
					pinballLoadingView.LoopAutoScrollView = new LoopAutoScrollView<PinballLoadingTexView, string>(uIItem, (UUIItem)(object)texture, uIItem2, pinballLoadingView.CreateGrid);
					IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("PinballLoadingTex");
					List<string> list = new List<string>();
					if (stringArrayConfig != null)
					{
						IEnumerator<string> enumerator = stringArrayConfig.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								list.Add(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					UniTask val = pinballLoadingView.LoopAutoScrollView.ReloadItems(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLoopAutoScrollViewAsync_003Ed__5>(ref val2, ref this);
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
				pinballLoadingView.LoopAutoScrollView.StartAutoScroll(0.5f);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLoadingView pinballLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballLoadingView.SetDecorationTexture();
					UniTask val = pinballLoadingView.InitLoopAutoScrollViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private LoopAutoScrollView<PinballLoadingTexView, string>? LoopAutoScrollView;

	public PinballLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISliderComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitLoopAutoScrollViewAsync_003Ed__5))]
	private UniTask InitLoopAutoScrollViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLoopAutoScrollViewAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLoopAutoScrollViewAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private PinballLoadingTexView CreateGrid()
	{
		return new PinballLoadingTexView();
	}

	protected override void UpdateProgressRate(float rate)
	{
		UUISliderComponent? slider = GetSlider(0);
		if (slider != null)
		{
			slider.SetValue(rate, true);
		}
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(1, value, "%");
	}

	private void SetDecorationTexture()
	{
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("PinballLoadingDecorationTex");
		List<string> list = new List<string>();
		if (stringArrayConfig != null)
		{
			foreach (string item in stringArrayConfig)
			{
				list.Add(item);
			}
		}
		string randomItem = MathUtils.Instance.GetRandomItem<string>((IReadOnlyList<string>)list);
		TrySetTextureByPath(randomItem, GetTexture(4), EUiViewName.PinballLoadingView);
	}

	protected override void OnBeforeDestroy()
	{
		LoopAutoScrollView?.StopAutoScroll();
		LoopAutoScrollView = null;
	}
}
