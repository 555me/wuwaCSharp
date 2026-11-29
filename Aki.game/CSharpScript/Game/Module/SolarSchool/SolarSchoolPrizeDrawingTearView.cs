using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingTearView : UiTickViewBase, IKujiTearGamepadHandler
{
	private enum EComp
	{
		BtnBack,
		BtnSkip,
		BtnAgain,
		ScrollTear,
		TearRoot,
		PnlCoin,
		ActionTips,
		FadeInItem,
		FadeOutItem,
		NiagaraStand
	}

	private enum EState
	{
		Ready,
		InProgress,
		End
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGachaRequest_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingTearView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingTearView solarSchoolPrizeDrawingTearView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolPrizeDrawingTearView.BeforeGachaRequest();
					solarSchoolPrizeDrawingTearView.FadeInTearItem?.Reset();
					solarSchoolPrizeDrawingTearView.FadeInTearItem?.SetUiActive(visibility: true);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						solarSchoolPrizeDrawingTearView.RefreshTearItemAsync(),
						solarSchoolPrizeDrawingTearView.LevelSequencePlayer?.PlaySequenceAsync("Next", new CustomPromise<bool>(), blockClick: true) ?? UniTask.CompletedTask
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGachaRequest_003Ed__36>(ref val2, ref this);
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
				solarSchoolPrizeDrawingTearView.AfterGachaRequest();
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingTearView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingTearView solarSchoolPrizeDrawingTearView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					solarSchoolPrizeDrawingTearView.FunctionButton = new ActivityButtonItem();
					list.Add(solarSchoolPrizeDrawingTearView.FunctionButton.CreateThenShowByActorAsync(((UActorComponent)solarSchoolPrizeDrawingTearView.GetItem(2)).GetOwner()));
					solarSchoolPrizeDrawingTearView.FadeOutTearItem = new SolarSchoolPrizeDrawingTearCoverItemBase();
					list.Add(solarSchoolPrizeDrawingTearView.FadeOutTearItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolPrizeDrawingTearView.GetItem(8)).GetOwner()));
					solarSchoolPrizeDrawingTearView.FadeInTearItem = new SolarSchoolPrizeDrawingTearCoverItem();
					list.Add(solarSchoolPrizeDrawingTearView.FadeInTearItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolPrizeDrawingTearView.GetItem(7)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val2, ref this);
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
				UUIItem? item = solarSchoolPrizeDrawingTearView.GetItem(5);
				if (item != null)
				{
					((UActorComponent)item).SetActive(false, false);
				}
				solarSchoolPrizeDrawingTearView.FadeInTearItem.OpenedCallback = solarSchoolPrizeDrawingTearView.OnTearOpened;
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
	private struct _003CRefreshTearItemAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingTearView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingTearView solarSchoolPrizeDrawingTearView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e7;
				}
				ISolarSchoolPrizeAwardData solarSchoolPrizeAwardData = Center.Draw(solarSchoolPrizeDrawingTearView.ActivityId, solarSchoolPrizeDrawingTearView.CurrentCost);
				if (solarSchoolPrizeAwardData != null)
				{
					List<ISolarSchoolPrizeAwardData> rewards = new List<ISolarSchoolPrizeAwardData> { solarSchoolPrizeAwardData };
					ESolarSchoolTearType tearType = (solarSchoolPrizeDrawingTearView.LastTearType = ((solarSchoolPrizeAwardData.Rare == 0) ? ESolarSchoolTearType.Super : ((solarSchoolPrizeAwardData.Count > 1 || solarSchoolPrizeAwardData.Times > 1) ? ESolarSchoolTearType.SingleMultiple : ESolarSchoolTearType.Single)));
					solarSchoolPrizeDrawingTearView.FadeInTearItem.RefreshEffectVisible(solarSchoolPrizeDrawingTearView.GetFxLevel());
					UniTask val2 = solarSchoolPrizeDrawingTearView.FadeInTearItem.CreateTearItem(rewards, tearType);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTearItemAsync_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_00e7;
				}
				solarSchoolPrizeDrawingTearView.CloseMe();
				goto end_IL_000e;
				IL_00e7:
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

	private bool IsDragging;

	private ESolarSchoolTearType LastTearType;

	private SolarSchoolCostCurrency CurrentCost;

	private float CachedProgress;

	private TimerHandle? EndDelayTimerHandle;

	private ActivityButtonItem? FunctionButton;

	private UUIItem? ContentItem;

	private SolarSchoolPrizeDrawingTearCoverItemBase? FadeOutTearItem;

	private SolarSchoolPrizeDrawingTearCoverItem? FadeInTearItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private EState State;

	private bool IsGamepad;

	private bool GamepadCanPress;

	private bool IsGamepadHolding;

	private static SolarSchoolPrizeDrawingCenter Center => SolarSchoolPrizeDrawingCenter.Instance;

	private int ActivityId => Center.CurrentActivityId;

	public bool GetGamepadCanPress()
	{
		return GamepadCanPress;
	}

	public void SetGamepadCanPress(bool value)
	{
		GamepadCanPress = value;
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	public SolarSchoolPrizeDrawingTearView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBack));
		num++;
		span2[num] = (1, new Action(OnClickSkip));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		ContentItem = GetItem(4);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnStartDragging);
		}
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnStopDragging);
		}
		FunctionButton?.SetFunction(OnClickFunctionButton);
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		OnInputControllerChanged(Info.Instance.InputControllerType, Info.Instance.InputControllerType);
		CurrentCost = (OpenParam as SolarSchoolPrizeDrawingTearParam)?.FirstCost ?? Center.GetCostA();
		FirstGacha();
	}

	protected override void OnBeforeDestroy()
	{
		SolarSchoolGamePlayModel.Instance.SetRewardTipSuppress(suppress: false);
		LevelSequencePlayer?.Clear();
		if (EndDelayTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(EndDelayTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(EndDelayTimerHandle);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnOpenAnimationEvent);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<string>(EEventName.OnActivitySequenceEmitEvent, OnOpenAnimationEvent);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChanged);
	}

	private void OnInputControllerChanged(EInputControllerType oldController, EInputControllerType newController)
	{
		IsGamepad = Info.Instance.IsInGamepad();
		if (IsGamepad)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else if (State == EState.Ready)
		{
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
	}

	public void OnGamepadPress()
	{
		IsGamepadHolding = true;
		OnStartDragging(null);
	}

	public void OnGamepadRelease()
	{
		IsGamepadHolding = false;
		OnStopDragging(null);
	}

	public void OnGamepadHold(float percent)
	{
		float num = (CachedProgress = ((percent >= 1f) ? 1f : MathUtils.Instance.Lerp(CachedProgress, percent, 0.2f)));
		float offsetX = MathUtils.Instance.Lerp(0f, -100f, num);
		RotationTick(offsetX, 0f);
		FadeInTearItem?.OnTick(num);
	}

	protected override void OnTick(float delta)
	{
		if (!IsGamepadHolding)
		{
			CachedProgress = MathUtils.Instance.Lerp(CachedProgress, 0f, 0.2f);
			float anchorOffsetX = ContentItem.GetAnchorOffsetX();
			float anchorOffsetY = ContentItem.GetAnchorOffsetY();
			RotationTick(anchorOffsetX, anchorOffsetY);
			if (LevelSequencePlayer?.GetCurrentSequence() == null)
			{
				float val = MathUtils.Instance.Clamp((0f - anchorOffsetX) / 110f, 0f, 1f);
				FadeInTearItem?.OnTick(Math.Max(val, CachedProgress));
			}
		}
	}

	private void RotationTick(float offsetX, float offsetY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		FRotator relativeRotation = ((USceneComponent)ContentItem).RelativeRotation;
		float num = 0f;
		float num2 = 0f;
		if (IsDragging)
		{
			num2 = (0f - offsetY) / 10f;
			num = offsetX / 10f;
		}
		float num3 = MathUtils.Instance.Clamp(num, -20f, 20f);
		float num4 = MathUtils.Instance.Clamp(num2, -20f, 20f);
		relativeRotation.Roll = MathUtils.Instance.Lerp(relativeRotation.Roll, num4, 0.4f);
		relativeRotation.Pitch = MathUtils.Instance.Lerp(relativeRotation.Pitch, num3, 0.4f);
		ContentItem.SetUIRelativeRotation(ref relativeRotation);
	}

	private void FirstGacha()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BeforeGachaRequest();
		UniTaskExtensions.ContinueWith(RefreshTearItemAsync(), (Action)AfterGachaRequest);
	}

	[AsyncStateMachine(typeof(_003CGachaRequest_003Ed__36))]
	private UniTask GachaRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGachaRequest_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGachaRequest_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BeforeGachaRequest()
	{
		SolarSchoolGamePlayModel.Instance.SetRewardTipSuppress(suppress: true);
		RefreshByState(EState.Ready, controlAlpha: false);
	}

	private void AfterGachaRequest()
	{
		SetGamepadCanPress(value: true);
		RefreshButtonText();
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshTearItemAsync_003Ed__39))]
	private UniTask RefreshTearItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTearItemAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTearItemAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickFunctionButton()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolPrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
		if (fadeInTearItem != null && fadeInTearItem.IsUnOpened())
		{
			return;
		}
		if (Center.IsAllFinished(ActivityId))
		{
			CloseMe();
			return;
		}
		switch (Center.ResolveDrawCost())
		{
		case ESolarSchoolDrawCostCheck.UseA:
			CurrentCost = Center.GetCostA();
			GachaRequest();
			break;
		case ESolarSchoolDrawCostCheck.NeedConfirmB:
		{
			SolarSchoolCostCurrency costB = Center.GetCostB();
			SolarSchoolUtils.ShowCostConfirmPopup(Center.GetCostConfirmId(), costB.Num, () =>
			{
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				if (!Center.IsAllFinished(ActivityId) && Center.HasEnough(Center.GetCostB()))
				{
					CurrentCost = Center.GetCostB();
					GachaRequest();
				}
			});
			break;
		}
		case ESolarSchoolDrawCostCheck.NotEnough:
			CloseMe();
			break;
		}
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnClickSkip()
	{
		SolarSchoolPrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
		if (fadeInTearItem != null && fadeInTearItem.IsUnOpened())
		{
			FadeInTearItem.SetTearShadowActive(active: false);
			SetGamepadCanPress(value: false);
			string animName = SolarSchoolTearType2AnimName.GetAnimName(LastTearType);
			LevelSequencePlayer?.PlaySequencePurely(animName, blockClick: true);
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		switch (sequenceName)
		{
		case "SkipA":
		case "SkipB":
		case "SkipC":
			FadeInTearItem?.Open(playAudio: false);
			break;
		}
	}

	private void OnOpenAnimationEvent(string param)
	{
		if (param == "Reveal")
		{
			FadeInTearItem?.PlayRevelAnimation();
		}
	}

	private bool OnStartDragging(ULGUIPointerEventData? data)
	{
		IsDragging = true;
		SolarSchoolPrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
		if (fadeInTearItem != null && fadeInTearItem.IsUnOpened())
		{
			RefreshByState(EState.InProgress);
			FadeInTearItem?.OnStartDragging();
		}
		return true;
	}

	private bool OnStopDragging(ULGUIPointerEventData? data)
	{
		IsDragging = false;
		SolarSchoolPrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
		if (fadeInTearItem != null && fadeInTearItem.IsUnOpened())
		{
			RefreshByState(EState.Ready);
			FadeInTearItem?.OnStopDragging();
		}
		return true;
	}

	private void OnTearOpened()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		SetGamepadCanPress(value: false);
		if (GetFxLevel() != ESolarSchoolFxLevel.None)
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SetUiActiveNew(FadeInTearItem.GetFxControl(), active: false, controlAlpha: true, 0.5f);
			SetUiActiveNew(FadeInTearItem.GetFxControlMinor(), active: false, controlAlpha: true, 0.5f);
			if (EndDelayTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(EndDelayTimerHandle))
			{
				TimerSystem.GameplayTimeInstance.Remove(EndDelayTimerHandle);
			}
			EndDelayTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				AfterEndAnimationDelay();
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			AfterEndAnimationDelay();
		}
	}

	private void RefreshButtonText()
	{
		if (Center.IsAllFinished(ActivityId))
		{
			FunctionButton?.SetShowText("PrefabTextItem_1120255634_Text");
		}
		else if (!Center.HaveEnoughCoinToRoll())
		{
			FunctionButton?.SetShowText("Ichiban_Kuji_confirm");
		}
		else
		{
			FunctionButton?.SetShowText("Ichiban_Kuji_TearAgain");
		}
	}

	private void AfterEndAnimationDelay()
	{
		EndDelayTimerHandle = null;
		SolarSchoolPrizeDrawingTearItemBase tearItem = FadeInTearItem?.GetTearItem();
		FadeOutTearItem?.AttachTearItemToContent(tearItem);
		FadeInTearItem?.SetUiActive(visibility: false);
		FadeOutTearItem?.SetUiActive(visibility: true);
		RefreshByState(EState.End);
		LevelSequencePlayer?.PlaySequencePurely("Next");
		LevelSequencePlayer?.StopCurrentSequence();
		SolarSchoolGamePlayModel.Instance.SetRewardTipSuppress(suppress: false);
	}

	private void RefreshByState(EState state, bool controlAlpha = true)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		State = state;
		SetUiActiveNew(GetItem(6), state == EState.Ready && !IsGamepad, controlAlpha);
		SetUiActiveNew(((ULGUIBehaviour)GetButton(1)).RootUIComp.Get(), state == EState.Ready, controlAlpha);
		SetUiActiveNew(((ULGUIBehaviour)GetButton(0)).RootUIComp.Get(), state == EState.End, controlAlpha);
		SetUiActiveNew(FunctionButton.GetRootItem(), state == EState.End, controlAlpha);
	}

	private void SetUiActiveNew(UUIItem uiItem, bool active, bool controlAlpha, float? overrideDuration = null)
	{
		if (controlAlpha)
		{
			float num = (active ? 1f : 0f);
			bool flag = !uiItem.IsUIActiveInHierarchy() & active;
			if (flag)
			{
				uiItem.SetUIActive(true);
			}
			uiItem.PlayUIItemAlphaTween(flag ? 0f : uiItem.GetAlpha(), num, overrideDuration ?? 0.2f);
		}
		else
		{
			uiItem.SetUIActive(active);
			uiItem.SetAlpha(active ? 1f : 0f);
		}
		uiItem.SetRaycastTarget(active);
	}

	private ESolarSchoolFxLevel GetFxLevel()
	{
		return LastTearType switch
		{
			ESolarSchoolTearType.Single => ESolarSchoolFxLevel.None, 
			ESolarSchoolTearType.Super => ESolarSchoolFxLevel.Super, 
			ESolarSchoolTearType.Double => ESolarSchoolFxLevel.Minor, 
			ESolarSchoolTearType.SingleMultiple => ESolarSchoolFxLevel.Minor, 
			_ => ESolarSchoolFxLevel.None, 
		};
	}
}
