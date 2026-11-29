using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt.GenericPromptSubViews;

public class PromptForFloatLineView : UiPanelBase
{
	private class ECompDefine
	{
		public const int MainTextItem = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeHideAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PromptForFloatLineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PromptForFloatLineView promptForFloatLineView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				promptForFloatLineView.Duration = 0.0;
				CustomPromise<bool> stopPromise = new CustomPromise<bool>();
				if (promptForFloatLineView.LevelSequencePlayer != null)
				{
					UniTask val2 = promptForFloatLineView.LevelSequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_009b;
				}
				goto end_IL_000e;
				IL_009b:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnShowAsyncImplementImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PromptForFloatLineView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PromptForFloatLineView promptForFloatLineView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				CustomPromise<bool> stopPromise = new CustomPromise<bool>();
				if (promptForFloatLineView.LevelSequencePlayer != null)
				{
					UniTask val2 = promptForFloatLineView.LevelSequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_008c:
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

	private UUIEffectTextAnimation? TextAnimDataComp;

	private ULGUIPlayTweenComponent? TextPlayTweenComp;

	private LevelSequencePlayer? LevelSequencePlayer;

	public IPromptParamHub? ParamHub;

	private double Duration;

	private float TickTime;

	private THideDelegate? HideCallback;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UActorComponent componentByClass = ((UActorComponent)GetText(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectTextAnimation.StaticClass()));
		TextAnimDataComp = (UUIEffectTextAnimation?)(object)((componentByClass is UUIEffectTextAnimation) ? componentByClass : null);
		UActorComponent componentByClass2 = ((UActorComponent)GetText(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		TextPlayTweenComp = (ULGUIPlayTweenComponent?)(object)((componentByClass2 is ULGUIPlayTweenComponent) ? componentByClass2 : null);
		UUIEffectTextAnimation? textAnimDataComp = TextAnimDataComp;
		if (textAnimDataComp != null)
		{
			textAnimDataComp.SetSelectorOffset(1f);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		GenericPromptConfig instance = GenericPromptConfig.Instance;
		int typeId = ParamHub.TypeId;
		Nullable promptTypeMainTextColor = instance.GetPromptTypeMainTextColor(typeId);
		if (promptTypeMainTextColor.HasValue)
		{
			SetMainTextColor(promptTypeMainTextColor.Value);
		}
		UUIEffectTextAnimation? textAnimDataComp = TextAnimDataComp;
		if (textAnimDataComp != null)
		{
			textAnimDataComp.SetSelectorOffset(1f);
		}
		if (TextPlayTweenComp == null)
		{
			return;
		}
		int? num;
		if (typeId == 0)
		{
			Nullable promptTypeInfo = GenericPromptConfig.Instance.GetPromptTypeInfo(typeId);
			if (!promptTypeInfo.HasValue)
			{
				num = null;
			}
			else
			{
				GenericPromptTypes valueOrDefault = promptTypeInfo.GetValueOrDefault();
				num = valueOrDefault.Duration;
			}
		}
		else
		{
			Nullable promptInfo = GenericPromptConfig.Instance.GetPromptInfo(typeId);
			if (!promptInfo.HasValue)
			{
				num = null;
			}
			else
			{
				GenericPrompt valueOrDefault2 = promptInfo.GetValueOrDefault();
				num = valueOrDefault2.Duration;
			}
		}
		float? num2 = 0.5f * (float?)num;
		ULGUIPlayTween playTween = TextPlayTweenComp.GetPlayTween();
		if (playTween != null)
		{
			playTween.duration = ((playTween.duration > num2) ? num2 : new float?(playTween.duration)).GetValueOrDefault();
		}
		ULGUIPlayTweenComponent? textPlayTweenComp = TextPlayTweenComp;
		if (textPlayTweenComp != null)
		{
			textPlayTweenComp.Play();
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__11))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__12))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterHide()
	{
		HideCallback?.Invoke(this);
	}

	private void SetMainTextColor(FColor color)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetText(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIEffectOutline.StaticClass()));
		UUIEffectOutline val = (UUIEffectOutline)(object)((componentByClass is UUIEffectOutline) ? componentByClass : null);
		if (val != null)
		{
			val.SetOutlineColor(color);
		}
		else
		{
			((UUIItem)GetText(0)).SetColor(color);
		}
	}

	private void SetMainTextUi(TableTextArgNew mainTextObj, params IReadOnlyList<object> parameters)
	{
		UUIText text = GetText(0);
		if (ParamHub.PromptId != 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, mainTextObj.TextKey, parameters);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, mainTextObj.TextKey, parameters);
		}
	}

	private void SetMainTextParam()
	{
		GenericPromptConfig instance = GenericPromptConfig.Instance;
		IPromptParamHub paramHub = ParamHub;
		IReadOnlyList<object> readOnlyList = paramHub.MainTextParams ?? Array.Empty<object>();
		TableTextArgNew tableTextArgNew = paramHub.MainTextObj;
		int valueOrDefault = paramHub.PromptId.GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			if (tableTextArgNew == null)
			{
				tableTextArgNew = instance.GetPromptMainTextObj(valueOrDefault);
			}
		}
		else if (tableTextArgNew == null)
		{
			tableTextArgNew = instance.GetPromptTypeMainTextObj(paramHub.TypeId);
		}
		if (readOnlyList.Count == 0)
		{
			SetMainTextUi(tableTextArgNew);
		}
		if (tableTextArgNew == null && valueOrDefault == 0 && readOnlyList.Count > 0)
		{
			if (!string.IsNullOrEmpty(readOnlyList[0] as string))
			{
				GetText(0).SetText(readOnlyList[0] as string, true);
			}
		}
		else
		{
			SetMainTextUi(tableTextArgNew, readOnlyList);
		}
	}

	public void SetPromptHub(IPromptParamHub promptParamHub)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		ParamHub = promptParamHub;
		GenericPromptConfig instance = GenericPromptConfig.Instance;
		TickTime = 0f;
		if (promptParamHub.Duration.HasValue && promptParamHub.Duration > 0f)
		{
			Duration = TimeUtil.Instance.SetTimeMillisecond(promptParamHub.Duration.Value);
		}
		else
		{
			TimeUtil instance2 = TimeUtil.Instance;
			Nullable promptTypeInfo = instance.GetPromptTypeInfo(ParamHub.TypeId);
			int num;
			if (!promptTypeInfo.HasValue)
			{
				num = 0;
			}
			else
			{
				GenericPromptTypes valueOrDefault = promptTypeInfo.GetValueOrDefault();
				num = valueOrDefault.Duration;
			}
			Duration = instance2.SetTimeMillisecond(num);
		}
		ApplyPromptText();
	}

	private void ApplyPromptText()
	{
		SetMainTextParam();
		RootItem.SetAsLastHierarchy();
	}

	public void SetHideCallback(THideDelegate? callback)
	{
		HideCallback = callback;
	}

	public void ShowView()
	{
		if (IsShowOrShowing)
		{
			if (LevelSequencePlayer?.GetCurrentSequence() != null)
			{
				LevelSequencePlayer.ReplaySequenceByKey("Start".ToString());
			}
			else
			{
				LevelSequencePlayer.PlaySequencePurely("Start".ToString());
			}
		}
		else
		{
			SetActive(visibility: true);
		}
	}

	public void HideView()
	{
		if (IsShowOrShowing)
		{
			SetActive(visibility: false);
		}
	}

	public void Tick(float delta)
	{
		if (!(Duration <= 0.0))
		{
			TickTime += delta;
			if ((double)TickTime > Duration)
			{
				SetActive(visibility: false);
			}
		}
	}
}
