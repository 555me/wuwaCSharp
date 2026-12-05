using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventInfoPanel : UiPanelBase
{
	private sealed class ResultText : UiPanelBase
	{
		private class EComponents
		{
			public const int TxtResultDesc = 0;

			public const int EffectTextAnimation = 1;

			public const int TweenText = 2;
		}

		private PlotTextWriterComponent? WriterComp;

		private readonly Action OnFinishedCallback;

		private bool HasFiredFinished;

		public ResultText(Action onFinished)
		{
			OnFinishedCallback = onFinished;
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
			span[num2] = (1, typeof(UUIEffectTextAnimation));
			num2++;
			span[num2] = (2, typeof(ULGUIPlayTweenComponent));
			ComponentRegisterInfos = list;
		}

		protected override void OnStart()
		{
			UUIText text = GetText(0);
			UUIEffectTextAnimation uIEffectTextAnimation = GetUIEffectTextAnimation(1);
			ULGUIPlayTweenComponent tween = GetTween(2);
			if (text != null && uIEffectTextAnimation != null && tween != null)
			{
				WriterComp = new PlotTextWriterComponent();
				WriterComp.Init(new PlotTextWriterComponentContext
				{
					TextComponent = text,
					TextAnimComp = uIEffectTextAnimation,
					TweenComp = tween,
					OnAnimCompleteDelegate = FireFinished
				});
			}
		}

		public void SetTxtActive(bool active)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(active);
			}
		}

		public void SetText(string? descKey, bool useChangeColor)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			WriterComp?.Stop();
			UUIText text = GetText(0);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, descKey);
			if (text != null)
			{
				bool flag = useChangeColor;
				Nullable val = ((UUIItem)text).changeColor;
				((UUIItem)text).SetChangeColor(flag, ref val);
			}
		}

		public void Play()
		{
			HasFiredFinished = false;
			UUIText text = GetText(0);
			if (text == null || WriterComp == null)
			{
				FireFinished();
				return;
			}
			int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
			int paramInt = SolarSchoolConfig.Instance.GetParamInt(activityId, "TextAnimSpeed");
			if (paramInt <= 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("activityId", activityId);
				buffer[1] = ("speed", paramInt);
				instance.Error((ELogModule)352, (ELogAuthor)38, "SolarSchoolEventInfoPanel 打字机速度参数无效", (ReadOnlySpan<(string, object)>)buffer);
				SkipToEnd();
			}
			else
			{
				float num = (float)text.GetDisplayCharLength() / (float)paramInt;
				if (num <= 0f)
				{
					SkipToEnd();
					return;
				}
				WriterComp?.SetPlayDuration(num);
				WriterComp?.Play();
			}
		}

		public void SkipToEnd()
		{
			if (!HasFiredFinished)
			{
				WriterComp?.JumpToEnd();
				FireFinished();
			}
		}

		protected override void OnBeforeDestroy()
		{
			WriterComp?.Clear();
			WriterComp = null;
		}

		private void FireFinished()
		{
			if (!HasFiredFinished)
			{
				HasFiredFinished = true;
				OnFinishedCallback();
			}
		}
	}

	private class EComponents
	{
		public const int SprSuccess = 0;

		public const int SprFail = 1;

		public const int TxtDesc = 2;

		public const int ChoiceLayout = 3;

		public const int ChoiceItem = 4;

		public const int TxtResultDesc = 5;

		public const int BtnConfirm = 6;

		public const int TexInfo = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEventInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEventInfoPanel solarSchoolEventInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolEventInfoPanel.ResultDescText = new ResultText(solarSchoolEventInfoPanel.OnResultDescTypingComplete);
					UniTask val = solarSchoolEventInfoPanel.ResultDescText.CreateThenShowByActorAsync(((UActorComponent)solarSchoolEventInfoPanel.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				solarSchoolEventInfoPanel.ResultDescText.SetTxtActive(active: false);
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

	public Action<int>? OnChoiceSelected;

	public Action? OnConfirmClick;

	public Action? OnResultDescTypingFinished;

	private GenericLayout<SolarSchoolEventChoiceItem, int>? ChoiceLayout;

	private ResultText? ResultDescText;

	private bool ChoiceInteractable = true;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnBtnConfirmClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
		Func<SolarSchoolEventChoiceItem> gridProxyCreateFunction = CreateChoiceItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		ChoiceLayout = new GenericLayout<SolarSchoolEventChoiceItem, int>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		SetConfirmActive(active: false);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshEvent(SolarSchoolEventCheck evt, IReadOnlyList<int> optionIds)
	{
		ChoiceInteractable = true;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), evt.DescKey);
		SetTextureByPath(evt.BgImage, GetTexture(7));
		ChoiceLayout.RefreshByData(optionIds, null, playGridAnim: true);
	}

	public void SetChoiceInteractable(bool interactable)
	{
		ChoiceInteractable = interactable;
	}

	public void SetConfirmActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	public void SetResultMark(bool success)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(success);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(!success);
		}
	}

	public void SetResultDesc(string? descKey, bool useChangeColor = false)
	{
		ChoiceLayout?.SetActive(bActive: false);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		ResultDescText?.SetText(descKey, useChangeColor);
	}

	public void PlayResultDescTyping()
	{
		ResultDescText?.Play();
	}

	public void SkipResultDescTyping()
	{
		ResultDescText?.SkipToEnd();
	}

	private SolarSchoolEventChoiceItem CreateChoiceItem()
	{
		return new SolarSchoolEventChoiceItem
		{
			OnClickChoiceBack = OnChoiceItemClicked,
			CanSelectFunc = () => ChoiceInteractable
		};
	}

	private void OnChoiceItemClicked(int gridIndex, int optionId)
	{
		ChoiceLayout?.SelectGridProxy(gridIndex);
		OnChoiceSelected?.Invoke(optionId);
	}

	private void OnBtnConfirmClick()
	{
		OnConfirmClick?.Invoke();
	}

	private void OnResultDescTypingComplete()
	{
		OnResultDescTypingFinished?.Invoke();
	}
}
