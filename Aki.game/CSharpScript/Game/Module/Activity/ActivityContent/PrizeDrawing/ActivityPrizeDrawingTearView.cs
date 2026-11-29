using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.Components.TearItem;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing;

public class ActivityPrizeDrawingTearView : UiTickViewBase, IKujiTearGamepadHandler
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
	private struct _003CGachaRequest_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPrizeDrawingTearView _003C_003E4__this;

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
			ActivityPrizeDrawingTearView activityPrizeDrawingTearView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activityPrizeDrawingTearView.BeforeGachaRequest();
					activityPrizeDrawingTearView.FadeInTearItem?.Reset();
					activityPrizeDrawingTearView.FadeInTearItem?.SetUiActive(visibility: true);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						activityPrizeDrawingTearView.RefreshTearItemAsync(),
						activityPrizeDrawingTearView.LevelSequencePlayer?.PlaySequenceAsync("Next", new CustomPromise<bool>(), blockClick: true) ?? UniTask.CompletedTask
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGachaRequest_003Ed__33>(ref val2, ref this);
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
				activityPrizeDrawingTearView.AfterGachaRequest();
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPrizeDrawingTearView _003C_003E4__this;

		private CommonCurrencyItem _003CcurrencyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPrizeDrawingTearView activityPrizeDrawingTearView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					activityPrizeDrawingTearView.FunctionButton = new ActivityButtonItem();
					list.Add(activityPrizeDrawingTearView.FunctionButton.CreateThenShowByActorAsync(((UActorComponent)activityPrizeDrawingTearView.GetItem(2)).GetOwner()));
					_003CcurrencyItem_003E5__2 = new CommonCurrencyItem();
					list.Add(_003CcurrencyItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_Cost", activityPrizeDrawingTearView.GetItem(5)));
					activityPrizeDrawingTearView.FadeOutTearItem = new PrizeDrawingTearCoverItemBase();
					list.Add(activityPrizeDrawingTearView.FadeOutTearItem.CreateThenShowByActorAsync(((UActorComponent)activityPrizeDrawingTearView.GetItem(8)).GetOwner()));
					activityPrizeDrawingTearView.FadeInTearItem = new PrizeDrawingTearCoverItem();
					list.Add(activityPrizeDrawingTearView.FadeInTearItem.CreateThenShowByActorAsync(((UActorComponent)activityPrizeDrawingTearView.GetItem(7)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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
				_003CcurrencyItem_003E5__2.RefreshTemp(activityPrizeDrawingTearView.ActivityData.GetCostCoinId());
				_003CcurrencyItem_003E5__2.SetButtonActive(bActive: false);
				activityPrizeDrawingTearView.FadeInTearItem.OpenedCallback = activityPrizeDrawingTearView.OnTearOpened;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurrencyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurrencyItem_003E5__2 = null;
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
	private struct _003CRefreshTearItemAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityPrizeDrawingTearView _003C_003E4__this;

		private Awaiter<WuWuKujiGachaResponse?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityPrizeDrawingTearView activityPrizeDrawingTearView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<WuWuKujiGachaResponse> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_028c;
					}
					val2 = ActivityPrizeDrawingController.Instance.GachaRequest().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<WuWuKujiGachaResponse>, _003CRefreshTearItemAsync_003Ed__36>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				WuWuKujiGachaResponse result = val2.GetResult();
				if (result != null)
				{
					List<IKujiAwardData> list = new List<IKujiAwardData>();
					IEnumerator<SingleGachaAwardPb> enumerator = result.Awards.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SingleGachaAwardPb current = enumerator.Current;
							Nullable kujiAwardsGroupById = ActivityPrizeDrawingConfig.Instance.GetKujiAwardsGroupById(current.GroupId);
							RewardConfig instance = RewardConfig.Instance;
							KujiAwardsGroup value = kujiAwardsGroupById.Value;
							List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.RewardId);
							if (dropPackagePreviewItemList == null || dropPackagePreviewItemList.Count <= 0)
							{
								continue;
							}
							TItem tItem = dropPackagePreviewItemList[0];
							MapField<int, int> itemMap = current.ItemMap;
							int count = 0;
							if (itemMap != null && itemMap.Count > 0)
							{
								IEnumerator<KeyValuePair<int, int>> enumerator2 = itemMap.GetEnumerator();
								try
								{
									if (enumerator2.MoveNext())
									{
										count = enumerator2.Current.Value;
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator2?.Dispose();
									}
								}
							}
							KujiAwardData kujiAwardData = new KujiAwardData
							{
								ItemId = tItem.ItemData.ItemId,
								Count = count,
								Times = current.Times
							};
							value = ActivityPrizeDrawingConfig.Instance.GetKujiAwardsGroupById(current.GroupId).Value;
							kujiAwardData.Rare = value.Rank;
							list.Add(kujiAwardData);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					ref ETearType lastTearType = ref activityPrizeDrawingTearView.LastTearType;
					ETearType eTearType;
					if (result.TrickType == 1)
					{
						eTearType = ETearType.Double;
					}
					else
					{
						eTearType = ((list.Count > 0 && list[0].Rare == 0) ? ETearType.Super : ((list.Count > 0 && list[0].Times > 1) ? ETearType.SingleMultiple : ETearType.Single));
					}
					ETearType tearType = (lastTearType = eTearType);
					activityPrizeDrawingTearView.FadeInTearItem.RefreshEffectVisible(activityPrizeDrawingTearView.GetFxLevel());
					UniTask val3 = activityPrizeDrawingTearView.FadeInTearItem.CreateTearItem(list, tearType);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTearItemAsync_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_028c;
				}
				activityPrizeDrawingTearView.CloseMe();
				goto end_IL_000e;
				IL_028c:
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

	private ETearType LastTearType;

	private float CachedProgress;

	private TimerHandle? EndDelayTimerHandle;

	private ActivityButtonItem? FunctionButton;

	private UUIItem? ContentItem;

	private PrizeDrawingTearCoverItemBase? FadeOutTearItem;

	private PrizeDrawingTearCoverItem? FadeInTearItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private EState State;

	private bool IsGamepad;

	private bool GamepadCanPress;

	private bool IsGamepadHolding;

	private ActivityPrizeDrawingData ActivityData => ActivityPrizeDrawingController.Instance.ActivityData;

	public bool GetGamepadCanPress()
	{
		return GamepadCanPress;
	}

	public void SetGamepadCanPress(bool value)
	{
		GamepadCanPress = value;
		UiNavigationViewManager.Instance.RefreshCurrentHotKey();
	}

	public ActivityPrizeDrawingTearView(UiViewInfo viewInfo)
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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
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
		FirstGacha();
	}

	protected override void OnBeforeDestroy()
	{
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

	[AsyncStateMachine(typeof(_003CGachaRequest_003Ed__33))]
	private UniTask GachaRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGachaRequest_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGachaRequest_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BeforeGachaRequest()
	{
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

	[AsyncStateMachine(typeof(_003CRefreshTearItemAsync_003Ed__36))]
	private UniTask RefreshTearItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTearItemAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTearItemAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickFunctionButton()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		PrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
		if (fadeInTearItem == null || !fadeInTearItem.IsUnOpened())
		{
			if (ActivityData.IsAllFinished() || !ActivityData.HaveEnoughCoinToRoll())
			{
				CloseMe();
			}
			else
			{
				GachaRequest();
			}
		}
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnClickSkip()
	{
		PrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
		if (fadeInTearItem != null && fadeInTearItem.IsUnOpened())
		{
			FadeInTearItem.SetTearShadowActive(active: false);
			SetGamepadCanPress(value: false);
			string animName = TearType2AnimName.GetAnimName(LastTearType);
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
		PrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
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
		PrizeDrawingTearCoverItem? fadeInTearItem = FadeInTearItem;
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
		if (GetFxLevel() != EFxLevel.None)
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
		if (ActivityData.IsAllFinished())
		{
			FunctionButton?.SetShowText("PrefabTextItem_1120255634_Text");
		}
		else if (!ActivityData.HaveEnoughCoinToRoll())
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
		PrizeDrawingTearItemBase tearItem = FadeInTearItem?.GetTearItem();
		FadeOutTearItem?.AttachTearItemToContent(tearItem);
		FadeInTearItem?.SetUiActive(visibility: false);
		FadeOutTearItem?.SetUiActive(visibility: true);
		RefreshByState(EState.End);
		LevelSequencePlayer?.PlaySequencePurely("Next");
		LevelSequencePlayer?.StopCurrentSequence();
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
		SetUiActiveNew(GetItem(5), state != EState.InProgress, controlAlpha);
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

	private EFxLevel GetFxLevel()
	{
		return LastTearType switch
		{
			ETearType.Single => EFxLevel.None, 
			ETearType.Super => EFxLevel.Super, 
			ETearType.Double => EFxLevel.Minor, 
			ETearType.SingleMultiple => EFxLevel.Minor, 
			_ => EFxLevel.None, 
		};
	}
}
