using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapPanel : SolarSchoolChildViewBase
{
	private class EComponents
	{
		public const int PnlMapTile = 0;

		public const int PnlMap = 1;

		public const int PnlSolarSchoolScore = 2;

		public const int PnlDayTimeFg = 3;

		public const int PnlDuskTimeFg = 4;

		public const int PnlArrowArea = 5;

		public const int PnlArrowItem = 6;

		public const int QuestInfoItem = 7;

		public const int BtnGoHome = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAcquireArrowAsync_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SolarSchoolMapArrowItem> _003C_003Et__builder;

		public SolarSchoolMapPanel _003C_003E4__this;

		private SolarSchoolMapArrowItem _003Carrow_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapPanel solarSchoolMapPanel = _003C_003E4__this;
			SolarSchoolMapArrowItem result;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIItem val = LguiUtil.Instance.CopyItem(solarSchoolMapPanel.GetItem(6), (USceneComponent?)(object)solarSchoolMapPanel.GetItem(5));
					val.SetUIActive(false);
					_003Carrow_003E5__2 = new SolarSchoolMapArrowItem();
					solarSchoolMapPanel.Arrows.Add(_003Carrow_003E5__2);
					UniTask val2 = _003Carrow_003E5__2.CreateByActorAsync(((UActorComponent)val).GetOwner());
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAcquireArrowAsync_003Ed__61>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				result = _003Carrow_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Carrow_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Carrow_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapPanel solarSchoolMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014e;
					}
					List<UniTask> list = new List<UniTask>();
					solarSchoolMapPanel.ScorePanel = new SolarSchoolAttrPanel();
					list.Add(solarSchoolMapPanel.ScorePanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMapPanel.GetItem(2)).GetOwner()));
					solarSchoolMapPanel.TilePanel = new SolarSchoolMapTilePanel();
					list.Add(solarSchoolMapPanel.TilePanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolMapPanel.GetItem(1)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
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
				solarSchoolMapPanel.QuestInfoItem = new SolarSchoolQuestInfoItem();
				val2 = solarSchoolMapPanel.QuestInfoItem.CreateByActorAsync(((UActorComponent)solarSchoolMapPanel.GetItem(7)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_014e;
				IL_014e:
				val.GetResult();
				solarSchoolMapPanel.AddChild(solarSchoolMapPanel.QuestInfoItem);
				UUIDraggableComponent draggable = solarSchoolMapPanel.GetDraggable(0);
				solarSchoolMapPanel.MapMoveComponent = new BuildingMapMoveComponent(draggable, bindDrag: true, bindScroll: false, bindEndDrag: true);
				solarSchoolMapPanel.MapMoveComponent.MapMovedCallback = solarSchoolMapPanel.UpdateArrowTransforms;
				int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
				float moveSpeed = (float)SolarSchoolConfig.Instance.GetParamInt(activityId, "MapMoveSpeed") / 10000f;
				solarSchoolMapPanel.MapMoveComponent.MoveSpeed = moveSpeed;
				solarSchoolMapPanel.TilePanel.MapItemClickCallback = solarSchoolMapPanel.OnMapItemClicked;
				solarSchoolMapPanel.TilePanel.MapItemPointerDownCallback = solarSchoolMapPanel.OnMapItemPointerDown;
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
	private struct _003CPlayUnlockAnimationAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMapUnlockPanelParam openParam;

		public SolarSchoolMapPanel _003C_003E4__this;

		private UniTask _003CunlockIconAnimationTask_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<bool[]> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapPanel solarSchoolMapPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val3;
				Awaiter<bool[]> val2;
				Awaiter val;
				bool result;
				switch (num)
				{
				default:
					openParam.OnUnlockStarted?.Invoke();
					solarSchoolMapPanel.CancelAnimTimer();
					if (solarSchoolMapPanel.MapMoveComponent == null || solarSchoolMapPanel.TilePanel == null)
					{
						openParam.OnUnlockFinished?.Invoke(obj: false);
					}
					else if (!solarSchoolMapPanel.TryFocusOnUnlockLocations(openParam.UnlockLocationIds))
					{
						openParam.OnUnlockFinished?.Invoke(obj: false);
					}
					else
					{
						if (solarSchoolMapPanel.PrepareUnlockLocations(openParam.UnlockLocationIds))
						{
							CustomPromise<bool> val4 = (solarSchoolMapPanel.UnlockIconEventPromise = new CustomPromise<bool>());
							_003CunlockIconAnimationTask_003E5__2 = solarSchoolMapPanel.SequencePlayer.PlaySequenceAsync("Unlock_Icon", new CustomPromise<bool>(), blockClick: true);
							val3 = val4.Promise.GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUnlockAnimationAsync_003Ed__46>(ref val3, ref this);
								return;
							}
							goto IL_0155;
						}
						openParam.OnUnlockFinished?.Invoke(obj: false);
					}
					goto end_IL_000e;
				case 0:
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0155;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026e;
				case 2:
					{
						val = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_026e:
					val2.GetResult();
					val = _003CunlockIconAnimationTask_003E5__2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__3 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUnlockAnimationAsync_003Ed__46>(ref val, ref this);
						return;
					}
					break;
					IL_0155:
					result = val3.GetResult();
					solarSchoolMapPanel.UnlockIconEventPromise = null;
					if (result)
					{
						List<UniTask<bool>> list = new List<UniTask<bool>>(openParam.UnlockLocationIds.Count);
						IEnumerator<int> enumerator = openParam.UnlockLocationIds.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								SolarSchoolMapItem mapItem = solarSchoolMapPanel.TilePanel.GetMapItem(current);
								if (mapItem != null)
								{
									list.Add(mapItem.PlayUnlockAnimationAsync(current, "Unlock", blockClick: false));
									continue;
								}
								openParam.OnUnlockFinished?.Invoke(obj: false);
								goto end_IL_000e;
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						val2 = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CPlayUnlockAnimationAsync_003Ed__46>(ref val2, ref this);
							return;
						}
						goto IL_026e;
					}
					openParam.OnUnlockFinished?.Invoke(obj: false);
					goto end_IL_000e;
				}
				val.GetResult();
				openParam.OnUnlockFinished?.Invoke(obj: true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CunlockIconAnimationTask_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CunlockIconAnimationTask_003E5__2 = default;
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
	private struct _003CRefreshArrowsAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolMapPanel _003C_003E4__this;

		private List<int> _003CtargetIds_003E5__2;

		private Awaiter<SolarSchoolMapArrowItem> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolMapPanel solarSchoolMapPanel = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CtargetIds_003E5__2 = new List<int>();
					SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
					List<int>.Enumerator enumerator = instance.GetMapVisibleLocations().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							if (instance.HasLocationNormalRedPoint(current))
							{
								_003CtargetIds_003E5__2.Add(current);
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
					goto IL_00e3;
				}
				Awaiter<SolarSchoolMapArrowItem> val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00ce;
				IL_00ce:
				val.GetResult();
				if (solarSchoolMapPanel.MapMoveComponent != null)
				{
					goto IL_00e3;
				}
				goto end_IL_000e;
				IL_00e3:
				if (solarSchoolMapPanel.Arrows.Count < _003CtargetIds_003E5__2.Count)
				{
					val = solarSchoolMapPanel.AcquireArrowAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SolarSchoolMapArrowItem>, _003CRefreshArrowsAsync_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_00ce;
				}
				for (int i = 0; i < solarSchoolMapPanel.Arrows.Count; i++)
				{
					int locationId = ((i < _003CtargetIds_003E5__2.Count) ? _003CtargetIds_003E5__2[i] : 0);
					solarSchoolMapPanel.Arrows[i].SetLocationId(locationId);
					solarSchoolMapPanel.Arrows[i].SetUiActive(visibility: false);
				}
				solarSchoolMapPanel.UpdateArrowTransforms();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtargetIds_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtargetIds_003E5__2 = null;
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

	private const double FOCUS_TWEEN_TIME = 0.5;

	private const double RAD_2_DEG = 180.0 / Math.PI;

	private const string ANIM_TO_DAY = "ToDay";

	private const string ANIM_TO_DUSK = "ToDusk";

	private const string ANIM_TIPS = "Tips";

	private const string ANIM_UNLOCK = "Unlock";

	private const string EVENT_MAP_ICON = "Sequence_Map_Icon";

	private const string UNLOCK_ANIM_NAME = "Unlock_Icon";

	public const double HomeFocusTweenTime = 0.75;

	private SolarSchoolAttrPanel? ScorePanel;

	private SolarSchoolMapTilePanel? TilePanel;

	private SolarSchoolQuestInfoItem? QuestInfoItem;

	private int HomeLocationId;

	private BuildingMapMoveComponent? MapMoveComponent;

	private string? DayTransitionSeqName;

	private int CacheTransitionDayIndex = -1;

	private TimerHandle? AnimTimer;

	private readonly List<SolarSchoolMapArrowItem> Arrows = new List<SolarSchoolMapArrowItem>();

	private CustomPromise<bool>? UnlockIconEventPromise;

	public override bool BackgroundVisible => false;

	private ESolarSchoolMapTimePhase? MapTimePhase
	{
		get
		{
			return SolarSchoolViewModel.LastShownMapPhase;
		}
		set
		{
			SolarSchoolViewModel.LastShownMapPhase = value;
		}
	}

	protected override SolarSchoolRootUiParams CreateRootUiParams()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		return new SolarSchoolRootUiParams
		{
			Caption = new SolarSchoolCaptionParams
			{
				SetVisible = true,
				TipCostVisible = true,
				OverviewVisible = true,
				BackpackVisible = true,
				HelpGroupId = 732
			},
			FestivalTips = (instance.IsFestivalInstance ? new SolarSchoolFestivalTipsParams(instance.FestivalName) : null),
			ShopButtonVisible = instance.ShouldShowShopEntryTip(),
			InvitationTagVisible = instance.ShouldShowInvitationTag()
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnBtnGoHomeClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__27))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnEventSequence);
		if (SolarSchoolGamePlayModel.Instance.TimeData.DisplayMapTimePhase == ESolarSchoolMapTimePhase.Dusk)
		{
			SequencePlayer.PlaySequence("ToDusk");
			SequencePlayer.StopSequenceByKey("ToDusk", needEvent: false, toLastFrame: true);
		}
		ApplyOpenParam();
	}

	public override void OnReopen()
	{
		RefreshLocations();
		QuestInfoItem?.Refresh();
		RefreshHomeButton();
		SolarSchoolViewModel.RefreshInvitationTag();
		SolarSchoolViewModel.RefreshFestivalTips();
		ApplyOpenParam();
	}

	protected override void OnBeforeShow()
	{
		ScorePanel?.RefreshAttr();
		if (OpenParam is SolarSchoolMapUnlockPanelParam solarSchoolMapUnlockPanelParam)
		{
			PrepareUnlockLocations(solarSchoolMapUnlockPanelParam.UnlockLocationIds);
		}
		TilePanel?.RefreshLocations();
		RefreshHomeButton();
		ApplyTimePhase();
		SolarSchoolViewModel.RefreshLocationRole();
	}

	public override void OnTick(float delta)
	{
		MapMoveComponent?.TickMove();
	}

	protected override void OnAfterShow()
	{
		RefreshArrows();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolLocationUnlocked, OnSolarSchoolLocationUnlocked);
		EventSystem.Instance.Add(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
		EventSystem.Instance.Add<ECommonChildViewName>(EEventName.OnCommonChildViewShowDone, OnChildViewShowDone);
		MapMoveComponent?.AddGamepadEvent();
		MapMoveComponent?.AddMoveListener(bOn: true, bCheckMask: true);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolLocationUnlocked, OnSolarSchoolLocationUnlocked);
		EventSystem.Instance.Remove(EEventName.SolarSchoolTimeChanged, (Action)OnTimeChanged);
		EventSystem.Instance.Remove<ECommonChildViewName>(EEventName.OnCommonChildViewShowDone, OnChildViewShowDone);
		MapMoveComponent?.RemoveGamepadEvent();
		MapMoveComponent?.RemoveMoveListener();
	}

	private void OnTimeChanged()
	{
		ApplyTimePhase();
		RefreshHomeButton();
		SolarSchoolViewModel.RefreshInvitationTag();
		SolarSchoolViewModel.RefreshFestivalTips();
		if (CacheTransitionDayIndex != -1 && CacheTransitionDayIndex != SolarSchoolGamePlayModel.Instance.TimeData.DayIndex)
		{
			CacheTransitionDayIndex = -1;
			RefreshLocations();
			SequencePlayer.PlaySequence("UI_In", blockClick: true);
		}
	}

	private void OnChildViewShowDone(ECommonChildViewName viewName)
	{
		if (viewName == ECommonChildViewName.SolarSchoolMap)
		{
			UiNavigationViewManager.Instance.MarkCalculateCurrentPanelDirty();
		}
	}

	public void NotifyAppear()
	{
		ApplyTimePhase();
	}

	private void ApplyTimePhase()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		ESolarSchoolMapTimePhase displayMapTimePhase = instance.TimeData.DisplayMapTimePhase;
		bool num = MapTimePhase != displayMapTimePhase && instance.HasSlotTransitionUnplayed && !instance.HasDaySmallTransitionUnplayed;
		SolarSchoolViewModel.RefreshDate?.Invoke();
		if (num)
		{
			PlayMapTimePhaseTransition(displayMapTimePhase);
		}
		else
		{
			SnapMapTimePhase(displayMapTimePhase);
		}
	}

	private void ApplyOpenParam()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (OpenParam is SolarSchoolMapPanelParam solarSchoolMapPanelParam)
		{
			OpenParam = null;
			if (solarSchoolMapPanelParam is SolarSchoolMapUnlockPanelParam openParam)
			{
				UniTaskExtensions.Forget(PlayUnlockAnimationAsync(openParam));
			}
			else
			{
				FocusOnLocation(solarSchoolMapPanelParam.FocusLocationId);
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		CancelAnimTimer();
		UnlockIconEventPromise?.SetResult(false);
		UnlockIconEventPromise = null;
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		Arrows.Clear();
		MapMoveComponent?.Destroy();
		MapMoveComponent = null;
	}

	public void RefreshLocations()
	{
		TilePanel?.RefreshLocations();
		RefreshHomeButton();
		RefreshArrows();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length >= 2 && configParams[0] == "QuestInfoEntry")
		{
			if (!int.TryParse(configParams[1], out var result) || result <= 0)
			{
				return null;
			}
			UUIItem val = QuestInfoItem?.GetGuideEntryItem(result);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (configParams.Length < 2 || configParams[0] != "MapLocation" || !int.TryParse(configParams[1], out var result2) || result2 <= 0)
		{
			return null;
		}
		UUIItem val2 = TilePanel?.GetMapItem(result2)?.GetGuideLocationItem();
		if (val2 == null)
		{
			return null;
		}
		FocusOnLocation(result2, null, playTips: false);
		return new UUIItem[2] { val2, val2 };
	}

	public void FocusOnLocation(int locationId, double? tweenTime = null, bool playTips = true)
	{
		CancelAnimTimer();
		double tweenTime2 = tweenTime ?? 0.5;
		if (TryFocusOnLocation(locationId, tweenTime2) && playTips)
		{
			PlayLocationTipsAfterMove(locationId, tweenTime2);
		}
	}

	private bool TryFocusOnLocation(int locationId, double tweenTime)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (MapMoveComponent == null)
		{
			return false;
		}
		SolarSchoolMapTilePanel? tilePanel = TilePanel;
		Nullable val;
		if (tilePanel == null)
		{
			val = null;
		}
		else
		{
			UUIItem? slotItem = tilePanel.GetSlotItem(locationId);
			val = ((slotItem != null) ? new Nullable(slotItem.GetAnchorOffset()) : ((Nullable)null));
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return false;
		}
		MapMoveComponent.MoveToTarget(new double[2]
		{
			val2.Value.X,
			val2.Value.Y
		}, (LTweenEase)12, tweenTime);
		return true;
	}

	private void PlayLocationTipsAfterMove(int locationId, double tweenTime)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		if (tweenTime <= 0.0)
		{
			TilePanel?.PlayLocationAnimation(locationId, "Tips");
			return;
		}
		AnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			AnimTimer = null;
			TilePanel?.PlayLocationAnimation(locationId, "Tips");
		}), (float)(tweenTime * (double)TimeUtil.Instance.InverseMillisecond), (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003CPlayUnlockAnimationAsync_003Ed__46))]
	private UniTask PlayUnlockAnimationAsync(SolarSchoolMapUnlockPanelParam openParam)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUnlockAnimationAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.openParam = openParam;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUnlockAnimationAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool PrepareUnlockLocations(IReadOnlyList<int> locationIds)
	{
		if (TilePanel == null)
		{
			return false;
		}
		foreach (int locationId in locationIds)
		{
			SolarSchoolMapItem? mapItem = TilePanel.GetMapItem(locationId);
			if (mapItem == null || !mapItem.PrepareUnlockAnimation(locationId, "Unlock"))
			{
				return false;
			}
		}
		return true;
	}

	private bool TryFocusOnUnlockLocations(IReadOnlyList<int> locationIds)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (MapMoveComponent == null || TilePanel == null || locationIds.Count == 0)
		{
			return false;
		}
		double num = 0.0;
		double num2 = 0.0;
		foreach (int locationId in locationIds)
		{
			UUIItem? slotItem = TilePanel.GetSlotItem(locationId);
			Nullable val = ((slotItem != null) ? new Nullable(slotItem.GetAnchorOffset()) : ((Nullable)null));
			if (!val.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("locationId", locationId);
				buffer[1] = ("locationIds", string.Join(",", locationIds));
				instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 待解锁建筑地图节点不存在", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			num += (double)val.Value.X;
			num2 += (double)val.Value.Y;
		}
		MapMoveComponent.MoveToTarget(new double[2]
		{
			num / (double)locationIds.Count,
			num2 / (double)locationIds.Count
		}, (LTweenEase)12, 0.4000000059604645);
		return true;
	}

	private void OnEventSequence(string _, string eventName)
	{
		if (!(eventName != "Sequence_Map_Icon") && UnlockIconEventPromise != null)
		{
			UnlockIconEventPromise.SetResult(true);
			UnlockIconEventPromise = null;
		}
	}

	private void CancelAnimTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(AnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(AnimTimer);
		}
		AnimTimer = null;
	}

	private void RefreshArrows()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RunAsyncTask(new UiAsyncTask("SolarSchoolMapPanel.RefreshArrows", RefreshArrowsAsync)));
	}

	[AsyncStateMachine(typeof(_003CRefreshArrowsAsync_003Ed__52))]
	private UniTask RefreshArrowsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshArrowsAsync_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshArrowsAsync_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateArrowTransforms()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(5);
		if (Arrows.Count == 0 || TilePanel == null || item == null)
		{
			return;
		}
		FVector2D val = new FVector2D(0f, 0f);
		FVector lGUISpaceAbsolutePositionByPivot = item.GetLGUISpaceAbsolutePositionByPivot(ref val);
		val = new FVector2D(1f, 1f);
		FVector lGUISpaceAbsolutePositionByPivot2 = item.GetLGUISpaceAbsolutePositionByPivot(ref val);
		double num = (double)(lGUISpaceAbsolutePositionByPivot.X + lGUISpaceAbsolutePositionByPivot2.X) * 0.5;
		double num2 = (double)(lGUISpaceAbsolutePositionByPivot.Y + lGUISpaceAbsolutePositionByPivot2.Y) * 0.5;
		double num3 = (double)(lGUISpaceAbsolutePositionByPivot2.X - lGUISpaceAbsolutePositionByPivot.X) * 0.5;
		double num4 = (double)(lGUISpaceAbsolutePositionByPivot2.Y - lGUISpaceAbsolutePositionByPivot.Y) * 0.5;
		FVector val2 = ((USceneComponent)item).K2_GetComponentScale();
		foreach (SolarSchoolMapArrowItem arrow in Arrows)
		{
			if (arrow.LocationId == 0)
			{
				continue;
			}
			UUIItem redDotItem = TilePanel.GetRedDotItem(arrow.LocationId);
			if (redDotItem == null)
			{
				arrow.SetUiActive(visibility: false);
				continue;
			}
			FVector lGUISpaceCenterAbsolutePosition = redDotItem.GetLGUISpaceCenterAbsolutePosition();
			double num5 = (double)lGUISpaceCenterAbsolutePosition.X - num;
			double num6 = (double)lGUISpaceCenterAbsolutePosition.Y - num2;
			if (Math.Abs(num5) <= num3 && Math.Abs(num6) <= num4)
			{
				arrow.SetUiActive(visibility: false);
				continue;
			}
			double num7 = Math.Min((Math.Abs(num5) > double.Epsilon) ? (num3 / Math.Abs(num5)) : double.MaxValue, (Math.Abs(num6) > double.Epsilon) ? (num4 / Math.Abs(num6)) : double.MaxValue);
			arrow.Refresh(new FVector2D((float)(num5 * num7 / (double)val2.X), (float)(num6 * num7 / (double)val2.Y)), Math.Atan2(num6, num5) * (180.0 / Math.PI));
			arrow.SetUiActive(visibility: true);
		}
	}

	public void PlayMapTimePhaseTransition(ESolarSchoolMapTimePhase phase)
	{
		if (MapTimePhase != phase)
		{
			MapTimePhase = phase;
			SequencePlayer.StopSequenceByKey(GetPhaseAnim(Opposite(phase)));
			SequencePlayer.PlaySequence(GetPhaseAnim(phase), blockClick: true);
		}
	}

	public void StopMapTimePhaseTransition()
	{
		if (MapTimePhase.HasValue)
		{
			SequencePlayer.StopSequenceByKey(GetPhaseAnim(MapTimePhase.Value), needEvent: false, toLastFrame: true);
		}
	}

	public void SnapMapTimePhase(ESolarSchoolMapTimePhase phase)
	{
		if (MapTimePhase != phase)
		{
			MapTimePhase = phase;
			string phaseAnim = GetPhaseAnim(phase);
			SequencePlayer.StopSequenceByKey(GetPhaseAnim(Opposite(phase)));
			SequencePlayer.PlaySequence(phaseAnim);
			SequencePlayer.StopSequenceByKey(phaseAnim, needEvent: false, toLastFrame: true);
		}
	}

	private string GetPhaseAnim(ESolarSchoolMapTimePhase phase)
	{
		if (phase != ESolarSchoolMapTimePhase.Dusk)
		{
			return "ToDay";
		}
		return "ToDusk";
	}

	public void PlayDayTransitionSequence(string sequenceName)
	{
		DayTransitionSeqName = sequenceName;
		CacheTransitionDayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		SequencePlayer.PlaySequence(sequenceName, blockClick: true);
	}

	public void StopDayTransitionSequence()
	{
		if (DayTransitionSeqName != null)
		{
			string dayTransitionSeqName = DayTransitionSeqName;
			DayTransitionSeqName = null;
			SequencePlayer.StopSequenceByKey(dayTransitionSeqName, needEvent: false, toLastFrame: true);
		}
	}

	private ESolarSchoolMapTimePhase Opposite(ESolarSchoolMapTimePhase phase)
	{
		if (phase != ESolarSchoolMapTimePhase.Dusk)
		{
			return ESolarSchoolMapTimePhase.Dusk;
		}
		return ESolarSchoolMapTimePhase.Day;
	}

	[AsyncStateMachine(typeof(_003CAcquireArrowAsync_003Ed__61))]
	private UniTask<SolarSchoolMapArrowItem> AcquireArrowAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAcquireArrowAsync_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<SolarSchoolMapArrowItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAcquireArrowAsync_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshHomeButton()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		HomeLocationId = 0;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		foreach (SolarSchoolLocation location in SolarSchoolConfig.Instance.GetLocationList(instance.ActivityId, instance.InstanceId))
		{
			SolarSchoolLocation current = location;
			if (current.IsHome && instance.MapData.IsLocationAvailable(current.Id))
			{
				HomeLocationId = current.Id;
				break;
			}
		}
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(HomeLocationId != 0);
			}
		}
	}

	private void OnBtnGoHomeClick()
	{
		if (HomeLocationId != 0)
		{
			OnMapItemClicked(HomeLocationId);
		}
	}

	private void OnMapItemClicked(int locationId)
	{
		SolarSchoolGamePlayModel.Instance.OnClickMapLocation(locationId);
	}

	private void OnMapItemPointerDown()
	{
		MapMoveComponent?.EmitPointerDown();
	}

	private void OnSolarSchoolLocationUnlocked(int locationId)
	{
		TilePanel?.RefreshLocations();
		RefreshHomeButton();
	}
}
