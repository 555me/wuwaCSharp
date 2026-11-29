using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;

public class PinballMainView : PinballMainChildViewBase<PinballMainViewModel>
{
	private enum EComponent
	{
		ChapterScroll,
		ChapterItem,
		TowerChapterItem,
		PermanentRewardItem,
		LimitRewardItem,
		ShopItem,
		RoleItem,
		BtnDailyLevel,
		DailyRewardProgressLayout,
		DailyRewardCheckMarkItem,
		TxtDailyRewardProgress,
		DailyRewardItem,
		BtnNewTowerLevel,
		TxtDailyTitle
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllChapterItems_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballMainView pinballMainView = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<PinballChapterData> mainChapterList = pinballMainView.ActivityData.GetMainChapterList();
					for (int i = 0; i < mainChapterList.Count; i++)
					{
						UUIItem val = pinballMainView.CreateChapterUiItem();
						pinballMainView.ChapterUiItemList.Add(val);
						PinballMainChapterItem pinballMainChapterItem = new PinballMainChapterItem
						{
							OnClickChapterBack = pinballMainView.OnClickChapterBack,
							OnPointerEnterChapterBack = pinballMainView.OnPointEnterChapterBack
						};
						list.Add(pinballMainChapterItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
						pinballMainView.ChapterItemList.Add(pinballMainChapterItem);
					}
					UUIItem val2 = pinballMainView.CreateChapterUiItem(isTower: true);
					pinballMainView.ChapterUiItemList.Add(val2);
					PinballTowerChapterItem pinballTowerChapterItem = new PinballTowerChapterItem
					{
						OnClickTowerBack = pinballMainView.OnClickTowerBack,
						OnPointerEnterChapterBack = pinballMainView.OnPointEnterChapterBack
					};
					list.Add(pinballTowerChapterItem.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
					pinballMainView.TowerChapterItem = pinballTowerChapterItem;
					UniTask val3 = UniTask.WhenAll(list.ToArray());
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllChapterItems_003Ed__49>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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
	private struct _003CCreateButtons_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballMainView pinballMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<IPinballMainButtonConfig>.Enumerator enumerator = pinballMainView.ButtonConfigList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IPinballMainButtonConfig current = enumerator.Current;
							if (!pinballMainView.ButtonItems.ContainsKey(current.Type))
							{
								PinballMainButtonItem pinballMainButtonItem = new PinballMainButtonItem();
								pinballMainButtonItem.SetConfigData(current);
								pinballMainView.ButtonItems[current.Type] = pinballMainButtonItem;
								list.Add(pinballMainButtonItem.CreateThenShowByActorAsync(((UActorComponent)pinballMainView.GetItem(current.UiRegisterId)).GetOwner()));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateButtons_003Ed__47>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadCurveResource_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMainView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num != 0)
				{
					PinballMainView pinballMainView = _003C_003E4__this;
					CustomPromise<UCurveFloat> scrollCurvePromise = new CustomPromise<UCurveFloat>();
					string resourcePath = UiResourceConfig.Instance.GetResourcePath("PinballChapterScrollCurve");
					ResourceSystem.Instance.LoadAsync<UCurveFloat>(resourcePath, (Action<UCurveFloat, string>)((UCurveFloat? result, string _) =>
					{
						pinballMainView.ChapterScrollCurve = result;
						scrollCurvePromise.SetResult(pinballMainView.ChapterScrollCurve);
					}), 100, "js_undefined");
					val = scrollCurvePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadCurveResource_003Ed__46>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballMainView _003C_003E4__this;

		private UUIScrollViewWithScrollbarComponent _003Cscroll_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballMainView pinballMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val4;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01d9;
					}
					pinballMainView.ActivityData = PinballModel.Instance.ActivityData;
					pinballMainView.InitButtonConfigs();
					pinballMainView.GetItem(1).SetUIActive(false);
					pinballMainView.GetItem(2).SetUIActive(false);
					_003Cscroll_003E5__2 = pinballMainView.GetScrollViewWithScrollbar(0);
					AUIBaseActor val2 = ((UUIScrollViewComponent)_003Cscroll_003E5__2).Content.Get();
					UUIItem val3 = (pinballMainView.ContentItem = ((val2 != null) ? val2.GetUIItem() : null));
					float num2 = (pinballMainView.ContentWidth = val3.GetWidth());
					pinballMainView.ContentHeight = val3.GetHeight();
					pinballMainView.ViewportWidth = _003Cscroll_003E5__2.GetViewport().GetUIItem().GetWidth();
					pinballMainView.ViewPortStretchLeft = _003Cscroll_003E5__2.GetViewport().GetUIItem().GetStretchLeft();
					pinballMainView.TotalCurveWidth = num2 + pinballMainView.ViewPortStretchLeft;
					pinballMainView.HorizontalOffsetOriX = 0f - pinballMainView.ViewPortStretchLeft;
					pinballMainView.HorizontalOffsetOriY = pinballMainView.ContentHeight / 2f;
					val4 = pinballMainView.LoadCurveResource();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val4 = UniTask.WhenAll(new UniTask[2]
				{
					pinballMainView.CreateButtons(),
					pinballMainView.CreateAllChapterItems()
				});
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__41>(ref val, ref this);
					return;
				}
				goto IL_01d9;
				IL_01d9:
				val.GetResult();
				pinballMainView.BindAllButtonRedDot();
				pinballMainView.BindScrollProgressTween();
				pinballMainView.UpdateChapterItemsByCurve(0f);
				((UUIScrollViewComponent)_003Cscroll_003E5__2).OnScrollValueChange.Bind((Action<FVector2D>)pinballMainView.OnScrollValueChange);
				pinballMainView.AddScrollTick();
				UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)_003Cscroll_003E5__2).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				UUIInturnAnimController scrollAnimController = (UUIInturnAnimController)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				pinballMainView.ScrollAnimController = scrollAnimController;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscroll_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscroll_003E5__2 = null;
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

	private const int ITEM_OFFSET_X = 95;

	private const int ITEM_OFFSET_Y = 100;

	private const float CHAPTER_CURVE_PROGRESS_MIN = 0.1f;

	private const float CHAPTER_CURVE_PROGRESS_MAX = 0.9f;

	private const float CHAPTER_ITEM_X_SPACING_SCALE = 1f;

	private const float CHAPTER_LAST_ITEM_X_GAP_RATIO = 1.125f;

	private const float CHAPTER_INITIAL_SCROLL_TWEEN_DURATION = 1f;

	private const float CHAPTER_GAMEPAD_SCROLL_TWEEN_DURATION = 0.3f;

	private const int CHAPTER_LAST_ITEM_RIGHT_MARGIN = 80;

	private const int AUTO_REFRESH_CHAPTER_ITEMS_INTERVAL = 1000;

	private PinballActivityData? ActivityData;

	private List<IPinballMainButtonConfig> ButtonConfigList = new List<IPinballMainButtonConfig>();

	private readonly Dictionary<EPinballMainButtonFunctionType, PinballMainButtonItem> ButtonItems = new Dictionary<EPinballMainButtonFunctionType, PinballMainButtonItem>();

	private readonly List<PinballMainChapterItem> ChapterItemList = new List<PinballMainChapterItem>();

	private readonly Dictionary<IPinballChapterItem, PinballChapterData> NeedPlayTweenChapterItemMap = new Dictionary<IPinballChapterItem, PinballChapterData>();

	private PinballTowerChapterItem? TowerChapterItem;

	private readonly List<UUIItem> ChapterUiItemList = new List<UUIItem>();

	private UUIItem? ContentItem;

	private readonly Vector2D UiOffset = Vector2D.Create();

	private UCurveFloat? ChapterScrollCurve;

	private UUIInturnAnimController? ScrollAnimController;

	private readonly LguiFloatTween ScrollProgressTween = new LguiFloatTween();

	protected UiMask ViewMask = new UiMask();

	private Action? ScrollTweenCallback;

	private float ViewPortStretchLeft;

	private float ContentWidth;

	private float ContentHeight;

	private float ViewportWidth;

	private float TotalCurveWidth;

	private float HorizontalOffsetOriX;

	private float HorizontalOffsetOriY;

	private bool IsInitialChapterScroll;

	private bool IsScrollAnimating;

	private float DisplayScrollProgress;

	private int LastGamepadChapterIndex;

	private int ScrollTickId;

	private float AllChaptersRefreshTime;

	private float LimitRewardButtonRefreshTime;

	private string OldPlanetPath = "";

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnBtnDailyLevelClick));
		num++;
		span2[num] = (12, new Action(OnBtnNewTowerLevelClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__41))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		LastGamepadChapterIndex = -1;
		SetCaptionInfo();
		RefreshAllChapterItems();
		RefreshNormalButtonStates();
		InitChapterScrollTween();
		UUIInturnAnimController? scrollAnimController = ScrollAnimController;
		if (scrollAnimController != null)
		{
			scrollAnimController.Play("", -1, false);
		}
		StartScrollTick();
	}

	protected override void OnBeforeHide()
	{
		StopScrollTick();
		ScrollProgressTween.KillTween();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveScrollTick();
		ScrollProgressTween.Destroy();
		foreach (PinballMainButtonItem value in ButtonItems.Values)
		{
			value.Clear();
		}
		ButtonItems.Clear();
		ButtonConfigList = new List<IPinballMainButtonConfig>();
	}

	private void InitButtonConfigs()
	{
		if (ButtonConfigList.Count <= 0)
		{
			ButtonConfigList = new List<IPinballMainButtonConfig>();
			PinballMainButtonConfig item = new PinballMainButtonConfig
			{
				Type = EPinballMainButtonFunctionType.PermanentReward,
				UiRegisterId = 3,
				OnClickCallback = OnBtnPermanentReward,
				SetTextCallback = OnBtnPermanentRewardProgress,
				ShowRedDot = OnShowPermanentRewardRedDot
			};
			PinballMainButtonConfig item2 = new PinballMainButtonConfig
			{
				Type = EPinballMainButtonFunctionType.LimitReward,
				UiRegisterId = 4,
				OnClickCallback = OnBtnLimitReward,
				SetTextCallback = OnBtnLimitRewardProgress,
				ShowRedDot = OnShowLimitRewardRedDot,
				ShowCallback = OnShowLimitRewardButton
			};
			PinballMainButtonConfig item3 = new PinballMainButtonConfig
			{
				FunctionId = 10153,
				Type = EPinballMainButtonFunctionType.Shop,
				UiRegisterId = 5,
				OnClickCallback = OnBtnShop,
				ShowRedDot = OnShowShopRedDot
			};
			PinballMainButtonConfig item4 = new PinballMainButtonConfig
			{
				FunctionId = 10152,
				Type = EPinballMainButtonFunctionType.Role,
				UiRegisterId = 6,
				OnClickCallback = OnBtnRole,
				RedDotName = ERedDotName.RedDotPinballRoleFunction
			};
			ButtonConfigList.Add(item);
			ButtonConfigList.Add(item2);
			ButtonConfigList.Add(item3);
			ButtonConfigList.Add(item4);
		}
	}

	[AsyncStateMachine(typeof(_003CLoadCurveResource_003Ed__46))]
	private UniTask LoadCurveResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadCurveResource_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadCurveResource_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateButtons_003Ed__47))]
	private UniTask CreateButtons()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateButtons_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateButtons_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private UUIItem CreateChapterUiItem(bool isTower = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = (isTower ? GetItem(2) : GetItem(1));
		UUIItem uIItem = ((UUIScrollViewComponent)GetScrollViewWithScrollbar(0)).Content.Get().GetUIItem();
		return LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)uIItem);
	}

	[AsyncStateMachine(typeof(_003CCreateAllChapterItems_003Ed__49))]
	private UniTask CreateAllChapterItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllChapterItems_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllChapterItems_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetChapterItemOffset(UUIItem item, int index, int totalCount, float stepOffset = 0f, float contentOffsetX = 0f)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		int num = totalCount - 1;
		float num2 = 0.79999995f / (float)num;
		float num3 = HorizontalOffsetOriX + 95f;
		float num4 = 0.1f + ((float)index - stepOffset) * num2;
		float num5 = ((num > 0 && index == num) ? (num2 * 0.125f) : 0f);
		float num6 = num4 + num5;
		float floatValue = ChapterScrollCurve.GetFloatValue(num4);
		float num7 = num6 * TotalCurveWidth * 1f;
		float num8 = num3 + num7 - contentOffsetX;
		float num9 = ContentHeight * floatValue - HorizontalOffsetOriY - 100f;
		UiOffset.Set((double)num8, (double)num9);
		item.SetAnchorOffset(UiOffset.ToUeVector2D(false));
	}

	private void SetCaptionInfo()
	{
		if (ViewModel != null)
		{
			ViewModel.SetViewTitle?.Invoke("Pinball_Main_Ttile");
			ViewModel.SetViewHelpId?.Invoke(555);
			ViewModel.SetOverrideCloseFunc(OnBtnBackClick);
		}
	}

	private void RefreshLimitRewardMainButton()
	{
		ButtonItems.TryGetValue(EPinballMainButtonFunctionType.LimitReward, out PinballMainButtonItem value);
		value?.SetButtonState();
		value?.SetProgressText();
		value?.SetRedDot();
	}

	private void RefreshNormalButtonStates()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		foreach (PinballMainButtonItem value3 in ButtonItems.Values)
		{
			value3.SetButtonState();
			value3.SetProgressText();
			value3.SetRedDot();
		}
		Nullable pinballActivityConfigByActivityId = PinballConfig.Instance.GetPinballActivityConfigByActivityId(ActivityData.Id);
		FunctionModel instance = FunctionModel.Instance;
		PinballActivity value = pinballActivityConfigByActivityId.Value;
		bool uIActive = instance.IsOpen(value.DailyLevelFuncId);
		GetItem(11).SetUIActive(uIActive);
		GetItem(9).SetUIActive(false);
		((UUIItem)GetText(10)).SetUIActive(false);
		PinballChapterData dailyChapterData = ActivityData.GetDailyChapterData();
		if (dailyChapterData != null)
		{
			Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(dailyChapterData.ChapterId);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(13);
			PinballChapterConfig value2 = pinballChapterConfigById.Value;
			instance2.SetLocalTextNew(text, value2.Name);
		}
	}

	private void BindAllButtonRedDot()
	{
		foreach (PinballMainButtonItem value in ButtonItems.Values)
		{
			value.BindRedDot();
		}
	}

	private void RefreshAllChapterItems()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		NeedPlayTweenChapterItemMap.Clear();
		List<PinballChapterData> mainChapterList = ActivityData.GetMainChapterList();
		for (int i = 0; i < mainChapterList.Count; i++)
		{
			PinballChapterData pinballChapterData = mainChapterList[i];
			PinballMainChapterItem pinballMainChapterItem = ChapterItemList[i];
			bool flag = ActivityData.IsNewChapterUnlocked(pinballChapterData.ChapterId);
			pinballMainChapterItem.Refresh(pinballChapterData, flag);
			if (flag)
			{
				NeedPlayTweenChapterItemMap[pinballMainChapterItem] = pinballChapterData;
			}
		}
		PinballChapterData towerChapterData = ActivityData.GetTowerChapterData();
		if (towerChapterData == null)
		{
			return;
		}
		bool flag2 = ActivityData.IsNewChapterUnlocked(towerChapterData.ChapterId);
		TowerChapterItem.Refresh(towerChapterData, flag2);
		if (flag2)
		{
			NeedPlayTweenChapterItemMap[TowerChapterItem] = towerChapterData;
		}
		bool flag3 = false;
		if (ActivityData.GetChapterLockStatus(towerChapterData.ChapterId) == EPinballChapterLevelLockStatus.Activated)
		{
			int[] levelIds = towerChapterData.LevelIds;
			foreach (int levelId in levelIds)
			{
				bool flag4 = ActivityData.IsLevelPassed(levelId);
				bool flag5 = ActivityData.GetLevelLockStatus(levelId) == EPinballChapterLevelLockStatus.Activated;
				if (!flag4 & flag5)
				{
					flag3 = true;
					break;
				}
			}
		}
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(flag3);
		if (flag3)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "PinballNewTowerLevelBtn");
		}
	}

	private void InitChapterScrollTween()
	{
		if (IsInitialChapterScroll || ChapterUiItemList.Count <= 0 || GetScrollViewWithScrollbar(0) == null)
		{
			return;
		}
		int targetIndex = GetLatestUnlockedChapterIndex();
		float scrollProgressByIndex = GetScrollProgressByIndex(targetIndex);
		float num = (DisplayScrollProgress = GetEntranceProgress());
		SyncScrollProgress(num);
		UpdateChapterItemsByCurve(num);
		PlayScrollProgressTween(num, scrollProgressByIndex, 1f, () =>
		{
			if (Info.Instance.IsInGamepad())
			{
				UUIItem val = ((targetIndex == ChapterUiItemList.Count - 1) ? TowerChapterItem.GetChapterButtonUiItem() : ChapterItemList[targetIndex].GetChapterButtonUiItem());
				if (val != null)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(val);
				}
			}
			PlayChapterUnlockTween();
		});
	}

	private void PlayChapterUnlockTween()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (NeedPlayTweenChapterItemMap.Count <= 0)
		{
			return;
		}
		List<UniTask> list = new List<UniTask>();
		foreach (var (pinballChapterItem2, data) in NeedPlayTweenChapterItemMap)
		{
			pinballChapterItem2.Refresh(data);
			list.Add(pinballChapterItem2.PlayUnlockTweenAsync());
		}
		UniTaskExtensions.Forget(UniTask.WhenAll(list.ToArray()));
	}

	private void AddScrollTick()
	{
		ScrollTickId = TickSystem.Instance.Add((Action<float>)OnScrollTick, "PinballMainViewChapterScroll", (ETickingGroup)0, true, 0, true).Id;
	}

	private void StartScrollTick()
	{
		if (ScrollTickId != -1)
		{
			TickSystem.Instance.Resume(ScrollTickId);
		}
	}

	private void StopScrollTick()
	{
		if (ScrollTickId != -1)
		{
			TickSystem.Instance.Pause(ScrollTickId);
		}
	}

	private void RemoveScrollTick()
	{
		if (ScrollTickId != -1)
		{
			TickSystem.Instance.Remove(ScrollTickId);
			ScrollTickId = -1;
		}
	}

	private void OnScrollTick(float deltaTime)
	{
		LimitRewardButtonRefreshTime += deltaTime;
		if (LimitRewardButtonRefreshTime >= 1000f)
		{
			LimitRewardButtonRefreshTime = 0f;
			RefreshLimitRewardMainButton();
		}
		if (IsInitialChapterScroll && ChapterUiItemList.Count > 0)
		{
			OnRefreshAllChapterItemsTick(deltaTime);
		}
	}

	private void OnRefreshAllChapterItemsTick(float deltaTime)
	{
		AllChaptersRefreshTime += deltaTime;
		if (AllChaptersRefreshTime >= 1000f)
		{
			AllChaptersRefreshTime = 0f;
			RefreshAllChapterItems();
			PlayChapterUnlockTween();
		}
	}

	private int GetLatestUnlockedChapterIndex()
	{
		List<PinballChapterData> mainChapterList = ActivityData.GetMainChapterList();
		PinballActivityData activityData = ActivityData;
		int result = 0;
		bool flag = true;
		for (int i = 0; i < mainChapterList.Count; i++)
		{
			if (activityData.GetChapterLockStatus(mainChapterList[i].ChapterId) == EPinballChapterLevelLockStatus.Activated)
			{
				result = i;
			}
			if (!activityData.IsChapterPassed(mainChapterList[i].ChapterId))
			{
				flag = false;
			}
		}
		if (flag)
		{
			PinballChapterData towerChapterData = activityData.GetTowerChapterData();
			if (activityData.GetChapterLockStatus(towerChapterData.ChapterId) == EPinballChapterLevelLockStatus.Activated)
			{
				result = ChapterUiItemList.Count - 1;
			}
		}
		return result;
	}

	private float GetEntranceProgress()
	{
		int num = ChapterUiItemList.Count - 1;
		if (num <= 0)
		{
			return 0f;
		}
		float maxStepOffset = GetMaxStepOffset(num);
		float num2 = HorizontalOffsetOriX + 95f;
		UUIItem val = ChapterUiItemList[0];
		float num3 = ((val != null) ? (val.GetWidth() / 2f) : 0f);
		float num4 = ViewportWidth / 2f + num3;
		float num5 = TotalCurveWidth * 1f;
		float num6 = (num4 - num2) / num5;
		return (float)(-num) * num6 / maxStepOffset;
	}

	private float GetScrollProgressByIndex(int targetIndex)
	{
		int num = ChapterUiItemList.Count - 1;
		float num2 = HorizontalOffsetOriX + 95f;
		float num3 = TotalCurveWidth * 1f;
		float num4 = (0f - num2) / num3;
		float num5 = (float)targetIndex - (float)num * num4;
		float maxStepOffset = GetMaxStepOffset(num);
		return MathUtils.Instance.Clamp(num5 / maxStepOffset, 0f, 1f);
	}

	private float GetMaxStepOffset(int totalStepCount)
	{
		float num = 0.79999995f / (float)totalStepCount;
		float num2 = HorizontalOffsetOriX + 95f;
		float num3 = TotalCurveWidth * 1f;
		float num4 = ChapterUiItemList[ChapterUiItemList.Count - 1].GetWidth() / 2f;
		float num5 = Math.Max(0f, (ContentWidth - ViewportWidth) / 2f);
		float num6 = (ViewportWidth / 2f - num4 + 80f + num5 - num2) / num3;
		float num7 = MathUtils.Instance.Clamp(num6, 0.1f, 1f);
		float num8 = ((totalStepCount > 0) ? (num * 0.125f) : 0f);
		float num9 = num7 - num8;
		float num10 = (float)totalStepCount - (num9 - 0.1f) / num;
		return MathUtils.Instance.Clamp(num10, 0f, (float)totalStepCount);
	}

	private void PlayScrollProgressTween(float startProgress, float endProgress, float duration, Action? finishedCallBack = null)
	{
		ScrollProgressTween.PlayTween(startProgress, endProgress, duration);
		ScrollTweenCallback = finishedCallBack;
	}

	private void BindScrollProgressTween()
	{
		ScrollProgressTween.BindStartTween(OnScrollProgressTweenStart);
		ScrollProgressTween.BindUpdateTween(OnScrollProgressTweenUpdate);
		ScrollProgressTween.BindCompleteTween(OnScrollProgressTweenComplete);
	}

	private void OnScrollProgressTweenStart()
	{
		IsScrollAnimating = true;
		ViewMask.SetMask("PinballMainScrollMoveTween", value: true);
	}

	private void OnScrollProgressTweenUpdate(float value)
	{
		DisplayScrollProgress = value;
		if (IsScrollAnimating)
		{
			SyncScrollProgress(value);
		}
		UpdateChapterItemsByCurve(DisplayScrollProgress);
	}

	private void OnScrollProgressTweenComplete()
	{
		IsScrollAnimating = false;
		ViewMask.SetMask("PinballMainScrollMoveTween", value: false);
		IsInitialChapterScroll = true;
		ScrollTweenCallback?.Invoke();
	}

	private void SyncScrollProgress(float scrollProgress)
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		if (scrollViewWithScrollbar != null)
		{
			float num = MathUtils.Instance.Clamp(scrollProgress, 0f, 1f);
			float scrollProgress2 = (((UUIScrollViewComponent)scrollViewWithScrollbar).Horizontal ? (1f - num) : num);
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(scrollProgress2);
		}
	}

	private void OnScrollValueChange(FVector2D progress)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (ChapterScrollCurve != null && ChapterUiItemList.Count > 0 && !Info.Instance.IsInGamepad())
		{
			UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
			if (scrollViewWithScrollbar != null)
			{
				float num = MathUtils.Instance.Clamp(((UUIScrollViewComponent)scrollViewWithScrollbar).Horizontal ? progress.X : progress.Y, 0f, 1f);
				UpdateChapterItemsByCurve(DisplayScrollProgress = 1f - num);
			}
		}
	}

	private void UpdateChapterItemsByCurve(float scrollProgress)
	{
		int totalStepCount = ChapterUiItemList.Count - 1;
		float maxStepOffset = GetMaxStepOffset(totalStepCount);
		float stepOffset = scrollProgress * Math.Max(maxStepOffset, 0f);
		float anchorOffsetX = ContentItem.GetAnchorOffsetX();
		for (int i = 0; i < ChapterUiItemList.Count; i++)
		{
			UUIItem item = ChapterUiItemList[i];
			SetChapterItemOffset(item, i, ChapterUiItemList.Count, stepOffset, anchorOffsetX);
		}
	}

	private void OnBtnPermanentReward()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballPermanentRewardView, ActivityData);
	}

	private void OnBtnLimitReward()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballLimitedRewardView, ActivityData);
	}

	private void OnBtnShop()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballShopView);
	}

	private void OnBtnRole()
	{
		UiManager.Instance.OpenView(EUiViewName.PinballRoleView);
	}

	private void OnBtnPermanentRewardProgress(UUIText? item)
	{
		var (value, value2) = ActivityData.GetPermanentTaskProgress();
		if (item != null)
		{
			item.SetText($"{value}/{value2}", true);
		}
	}

	private void OnBtnLimitRewardProgress(UUIText? item)
	{
		var (value, value2) = ActivityData.GetTimeLimitTaskProgress();
		if (item != null)
		{
			item.SetText($"{value}/{value2}", true);
		}
	}

	private bool OnShowPermanentRewardRedDot()
	{
		foreach (PinballTaskData permanentTask in ActivityData.GetPermanentTaskList())
		{
			if (permanentTask.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private bool OnShowLimitRewardRedDot()
	{
		if (!ActivityData.CheckIfInRewardTime())
		{
			return false;
		}
		foreach (PinballTaskData timeLimitTask in ActivityData.GetTimeLimitTaskList())
		{
			if (timeLimitTask.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private bool OnShowLimitRewardButton()
	{
		return ActivityData?.CheckIfInRewardTime() ?? false;
	}

	private bool OnShowShopRedDot()
	{
		return ActivityData?.IsShopEntranceHasRedDot() ?? false;
	}

	private void OnClickChapterBack(PinballChapterData chapterData, List<PinballLevelRecordData> levelDataList)
	{
		ActivityData?.CheckToSetChapterRedDotAsRead(chapterData.ChapterId);
		ViewModel.SetLevelDataList(levelDataList);
		ViewModel.SetChapterData(chapterData);
		OpenChildView("PinballLevelView");
	}

	private void OnClickTowerBack(PinballChapterData chapterData, List<PinballLevelRecordData> levelDataList)
	{
		ActivityData?.CheckToSetChapterRedDotAsRead(chapterData.ChapterId);
		ViewModel.SetLevelDataList(levelDataList);
		ViewModel.SetChapterData(chapterData);
		OpenChildView("PinballTowerLevelView");
	}

	private void OnPointEnterChapterBack(string planetPath, string planetMaskPath, int chapterId)
	{
		if (Info.Instance.IsInGamepad())
		{
			OnGamepadEnterChapter(chapterId);
		}
		if (!(OldPlanetPath == planetPath))
		{
			ViewModel.ChangePlanetTexture?.Invoke(planetPath);
			ViewModel.ChangePlanetMaskTexture?.Invoke(planetMaskPath);
			ViewModel.ChangePlanetSwitchTexture?.Invoke(planetPath);
			PlayRootSequence("Switch");
			OldPlanetPath = planetPath;
		}
	}

	private void OnGamepadEnterChapter(int chapterId)
	{
		if (IsInitialChapterScroll && ActivityData != null)
		{
			int chapterIndexById = GetChapterIndexById(chapterId);
			if (chapterIndexById >= 0 && chapterIndexById != LastGamepadChapterIndex)
			{
				LastGamepadChapterIndex = chapterIndexById;
				float scrollProgressByIndex = GetScrollProgressByIndex(chapterIndexById);
				PlayScrollProgressTween(DisplayScrollProgress, scrollProgressByIndex, 0.3f);
			}
		}
	}

	private int GetChapterIndexById(int chapterId)
	{
		List<PinballChapterData> mainChapterList = ActivityData.GetMainChapterList();
		for (int i = 0; i < mainChapterList.Count; i++)
		{
			if (mainChapterList[i].ChapterId == chapterId)
			{
				return i;
			}
		}
		PinballChapterData towerChapterData = ActivityData.GetTowerChapterData();
		if (towerChapterData != null && towerChapterData.ChapterId == chapterId)
		{
			return ChapterUiItemList.Count - 1;
		}
		return -1;
	}

	private void OnBtnDailyLevelClick()
	{
		OpenChildView("PinballDailyLevelView");
	}

	private void OnBtnNewTowerLevelClick()
	{
		PlayScrollProgressTween(DisplayScrollProgress, 1f, 1f, () =>
		{
			if (Info.Instance.IsInGamepad())
			{
				UUIItem chapterButtonUiItem = TowerChapterItem.GetChapterButtonUiItem();
				if (chapterButtonUiItem != null)
				{
					UiNavigationNewController.Instance.SetNavigationFocusForView(chapterButtonUiItem);
				}
			}
			PinballChapterData towerChapterData = ActivityData.GetTowerChapterData();
			List<PinballLevelRecordData> list = new List<PinballLevelRecordData>();
			int[] levelIds = towerChapterData.LevelIds;
			foreach (int levelId in levelIds)
			{
				list.Add(ActivityData.GetLevelData(levelId));
			}
			ViewModel.SetLevelDataList(list);
			ViewModel.SetChapterData(towerChapterData);
			ActivityData?.CheckToSetChapterRedDotAsRead(towerChapterData.ChapterId);
			OpenChildView("PinballTowerLevelView");
		});
	}

	private void OnBtnBackClick()
	{
		BackToLastView();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] != "ChapterBtn")
		{
			return null;
		}
		if (configParams.Length < 2)
		{
			return null;
		}
		if (!int.TryParse(configParams[1], out var result))
		{
			return null;
		}
		if (result < 0 || result >= ChapterItemList.Count)
		{
			return null;
		}
		UUIItem val = ChapterItemList[result]?.GetChapterButtonUiItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
