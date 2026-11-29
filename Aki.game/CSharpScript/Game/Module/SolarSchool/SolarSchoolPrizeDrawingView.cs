using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingView : UiViewBase
{
	private enum EComp
	{
		Caption,
		PrizeS1,
		PrizeS2,
		PrizeS3,
		PrizeS4,
		PrizeA,
		PrizeB,
		PrizeC,
		PrizeD,
		PrizeE,
		PrizeF,
		TxtProgress,
		TxtDelTime,
		TxtQuestName,
		TxtQuestProgress,
		QuestRewardItem,
		SkipQuestBtn,
		TipsFinish,
		FunctionBtn,
		QuestItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateFinalRewardItem_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int count;

		public SolarSchoolPrizeDrawingView _003C_003E4__this;

		public EComp itemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingView solarSchoolPrizeDrawingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					SolarSchoolPrizeDrawingFinalRewardItem solarSchoolPrizeDrawingFinalRewardItem = new SolarSchoolPrizeDrawingFinalRewardItem(itemId, count);
					solarSchoolPrizeDrawingView.FinalRewardItemList.Add(solarSchoolPrizeDrawingFinalRewardItem);
					UniTask val = solarSchoolPrizeDrawingFinalRewardItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolPrizeDrawingView.GetItem((int)itemIndex)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateFinalRewardItem_003Ed__26>(ref val2, ref this);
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
	private struct _003CCreateRewardItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int itemId;

		public int count;

		public int maxAmount;

		public SolarSchoolPrizeDrawingView _003C_003E4__this;

		public EComp itemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingView solarSchoolPrizeDrawingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					SolarSchoolPrizeDrawingRewardItem solarSchoolPrizeDrawingRewardItem = new SolarSchoolPrizeDrawingRewardItem(itemId, count, maxAmount);
					solarSchoolPrizeDrawingView.RewardItemList.Add(solarSchoolPrizeDrawingRewardItem);
					UniTask val = solarSchoolPrizeDrawingRewardItem.CreateThenShowByActorAsync(((UActorComponent)solarSchoolPrizeDrawingView.GetItem((int)itemIndex)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItem_003Ed__27>(ref val2, ref this);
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
	private struct _003CCreateRewardList_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingView solarSchoolPrizeDrawingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<ISolarSchoolPrizeAwardData> allAwardItem = Center.GetAllAwardItem(solarSchoolPrizeDrawingView.ActivityId);
					EComp[] array = new EComp[4]
					{
						EComp.PrizeS1,
						EComp.PrizeS2,
						EComp.PrizeS3,
						EComp.PrizeS4
					};
					EComp[] array2 = new EComp[4]
					{
						EComp.PrizeA,
						EComp.PrizeB,
						EComp.PrizeC,
						EComp.PrizeD
					};
					UUIItem? item = solarSchoolPrizeDrawingView.GetItem(9);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = solarSchoolPrizeDrawingView.GetItem(10);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < array.Length && i < allAwardItem.Count; i++)
					{
						ISolarSchoolPrizeAwardData solarSchoolPrizeAwardData = allAwardItem[i];
						list.Add(solarSchoolPrizeDrawingView.CreateFinalRewardItem(array[i], solarSchoolPrizeAwardData.ItemId, solarSchoolPrizeAwardData.Count));
					}
					for (int j = 0; j < array2.Length && j + array.Length < allAwardItem.Count; j++)
					{
						ISolarSchoolPrizeAwardData solarSchoolPrizeAwardData2 = allAwardItem[j + array.Length];
						list.Add(solarSchoolPrizeDrawingView.CreateRewardItem(array2[j], solarSchoolPrizeAwardData2.ItemId, solarSchoolPrizeAwardData2.Count, solarSchoolPrizeAwardData2.Times));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardList_003Ed__25>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingView solarSchoolPrizeDrawingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					solarSchoolPrizeDrawingView.CaptionItem = new SolarSchoolPrizeDrawCaptionItem();
					list.Add(solarSchoolPrizeDrawingView.CaptionItem.CreateThenShowByResourceIdAsync("UiItem_SolarSchoolCaptionC", solarSchoolPrizeDrawingView.GetItem(0)));
					solarSchoolPrizeDrawingView.ActivityButton = new ActivityButtonItem();
					list.Add(solarSchoolPrizeDrawingView.ActivityButton.CreateThenShowByActorAsync(((UActorComponent)solarSchoolPrizeDrawingView.GetItem(18)).GetOwner()));
					UUIText? text = solarSchoolPrizeDrawingView.GetText(12);
					if (text != null)
					{
						((UUIItem)text).SetUIActive(false);
					}
					list.Add(solarSchoolPrizeDrawingView.CreateRewardList());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolPrizeDrawingView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolPrizeDrawingView solarSchoolPrizeDrawingView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e6;
					}
					if (solarSchoolPrizeDrawingView.CaptionItem == null)
					{
						goto IL_008e;
					}
					SolarSchoolPrizeDrawCaptionItem captionItem = solarSchoolPrizeDrawingView.CaptionItem;
					solarSchoolPrizeDrawingView.CaptionItem = null;
					val2 = captionItem.DestroyAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnDestroyAsyncImplementImplement_003Ed__19>(ref val2, ref this);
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
				goto IL_008e;
				IL_00e6:
				val.GetResult();
				goto end_IL_000e;
				IL_008e:
				UniTask val3 = ((UiViewBase)solarSchoolPrizeDrawingView).OnDestroyAsyncImplementImplement();
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_00e6;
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

	private SolarSchoolPrizeDrawCaptionItem? CaptionItem;

	private ActivityButtonItem? ActivityButton;

	private readonly List<SolarSchoolPrizeDrawingFinalRewardItem> FinalRewardItemList = new List<SolarSchoolPrizeDrawingFinalRewardItem>();

	private readonly List<SolarSchoolPrizeDrawingRewardItem> RewardItemList = new List<SolarSchoolPrizeDrawingRewardItem>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private ISolarSchoolPrizeDrawingViewHandler? Handler;

	private bool IsRewardStatusChanged;

	private static SolarSchoolPrizeDrawingCenter Center => SolarSchoolPrizeDrawingCenter.Instance;

	private int ActivityId => Center.CurrentActivityId;

	public SolarSchoolPrizeDrawingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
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
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Handler = OpenParam as ISolarSchoolPrizeDrawingViewHandler;
		RefreshCaption();
		RefreshRewardList(animBanned: true);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		Handler?.OnViewReady(this);
		RefreshView();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem?.PlayClose();
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		ISolarSchoolPrizeDrawingViewHandler? handler = Handler;
		Handler = null;
		handler?.OnViewClosed();
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__19))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.OnPrizeDrawingRewardStatusChanged, (Action)OnRewardStatusChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove(EEventName.OnPrizeDrawingRewardStatusChanged, (Action)OnRewardStatusChanged);
	}

	private void RefreshView()
	{
		RefreshRewardList();
		RefreshProgress();
		RefreshButton();
	}

	private void OnRewardStatusChanged()
	{
		IsRewardStatusChanged = true;
		RefreshRewardList();
		RefreshButton();
		RefreshProgress();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.SolarSchoolPrizeDrawingTearView)
		{
			if (IsRewardStatusChanged)
			{
				RefreshRewardList();
				IsRewardStatusChanged = false;
			}
			LevelSequencePlayer?.PlaySequencePurely("TransIn", blockClick: true);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateRewardList_003Ed__25))]
	private UniTask CreateRewardList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardList_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardList_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateFinalRewardItem_003Ed__26))]
	private UniTask CreateFinalRewardItem(EComp itemIndex, int itemId, int count)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateFinalRewardItem_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIndex = itemIndex;
		obj.itemId = itemId;
		obj.count = count;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateFinalRewardItem_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItem_003Ed__27))]
	private UniTask CreateRewardItem(EComp itemIndex, int itemId, int count, int maxAmount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemIndex = itemIndex;
		obj.itemId = itemId;
		obj.count = count;
		obj.maxAmount = maxAmount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRewardList(bool animBanned = false)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PrizeAwardsGroup> allAwardGroup = Center.GetAllAwardGroup(ActivityId);
		PrizeAwardsGroup val;
		for (int i = 0; i < FinalRewardItemList.Count && i < allAwardGroup.Count; i++)
		{
			SolarSchoolPrizeDrawingFinalRewardItem solarSchoolPrizeDrawingFinalRewardItem = FinalRewardItemList[i];
			SolarSchoolPrizeDrawingCenter center = Center;
			val = allAwardGroup[i];
			solarSchoolPrizeDrawingFinalRewardItem.Refresh(center.IsGroupDrawnOut(val.Id), animBanned);
		}
		for (int j = 0; j < RewardItemList.Count && j + FinalRewardItemList.Count < allAwardGroup.Count; j++)
		{
			SolarSchoolPrizeDrawingRewardItem solarSchoolPrizeDrawingRewardItem = RewardItemList[j];
			SolarSchoolPrizeDrawingCenter center2 = Center;
			val = allAwardGroup[j + FinalRewardItemList.Count];
			solarSchoolPrizeDrawingRewardItem.Refresh(center2.GetDrawnCount(val.Id), animBanned);
		}
	}

	private void RefreshCaption()
	{
		CaptionItem.SetCloseCallBack(OnCloseCallback);
		CaptionItem.SetHelpGroupId(745);
	}

	private void RefreshProgress()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "Ichiban_Kuji_Progress_Reward", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			Center.GetCurrentProgress(ActivityId),
			Center.GetTotalProgress(ActivityId)
		}));
	}

	private void RefreshButton()
	{
		UUIItem item = GetItem(17);
		if (Center.IsAllFinished(ActivityId))
		{
			ActivityButton?.SetUiActive(visibility: false);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			return;
		}
		ActivityButton?.SetUiActive(visibility: true);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		ActivityButton?.SetShowText("Ichiban_Kuji_Start");
		ActivityButton?.SetFunction(OnClickRoll);
		ActivityButton?.SetRedDotVisible(Center.HaveEnoughCoinToRoll());
	}

	private void OnClickRoll()
	{
		switch (Center.ResolveDrawCost())
		{
		case ESolarSchoolDrawCostCheck.UseA:
			OpenTearView(Center.GetCostA());
			break;
		case ESolarSchoolDrawCostCheck.NeedConfirmB:
		{
			SolarSchoolCostCurrency costB = Center.GetCostB();
			SolarSchoolUtils.ShowCostConfirmPopup(Center.GetCostConfirmId(), costB.Num, () =>
			{
				if (Center.HasEnough(Center.GetCostB()))
				{
					OpenTearView(Center.GetCostB());
				}
			});
			break;
		}
		case ESolarSchoolDrawCostCheck.NotEnough:
			SolarSchoolUtils.ShowNotEnoughPopup(Center.GetNotEnoughConfirmId());
			break;
		}
	}

	private void OpenTearView(SolarSchoolCostCurrency firstCost)
	{
		LevelSequencePlayer?.PlaySequencePurely("TransOut", blockClick: true);
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolPrizeDrawingTearView, new SolarSchoolPrizeDrawingTearParam(firstCost));
	}

	private void OnCloseCallback()
	{
		CloseMe();
	}
}
