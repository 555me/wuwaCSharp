using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteView : UiTickViewBase
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int LayoutFishIcon = 1;

		public const int FishIcon = 2;

		public const int PanelRing = 3;

		public const int PanelProgressBar = 4;

		public const int BtnFish = 5;

		public const int PanelGrid = 6;

		public const int TagLeftItem = 7;

		public const int PanelTipsLeft = 8;

		public const int PanelTipsCenter = 9;

		public const int TipsTxt = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFullTipItem_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteView fishingQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fishingQteView.FullTipItem = new FishingFullTipItem();
					UniTask val = fishingQteView.FullTipItem.CreateByResourceIdAsync("UiItem_NavigationFullTip", fishingQteView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFullTipItem_003Ed__34>(ref val2, ref this);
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
	private struct _003CInitGetScrollView_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteView fishingQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fishingQteView.GetScrollItem = new FishingGetScrollItem();
					UUIItem item = fishingQteView.GetItem(8);
					UniTask val = fishingQteView.GetScrollItem.CreateThenShowByResourceIdAsync("UiItem_NavigationTipReward", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitGetScrollView_003Ed__31>(ref val2, ref this);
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
	private struct _003CInitProgressItem_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteView _003C_003E4__this;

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
			FishingQteView fishingQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = fishingQteView.GetItem(4);
					fishingQteView.ProgressItem = new FishingProgressItem();
					fishingQteView.ProgressItem.Init(fishingQteView.GameConfig, fishingQteView.GameInfo);
					UniTask val = fishingQteView.ProgressItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitProgressItem_003Ed__33>(ref val2, ref this);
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
	private struct _003CInitRing_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteView _003C_003E4__this;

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
			FishingQteView fishingQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = fishingQteView.GetItem(3);
					fishingQteView.RingItem = new FishingQteRingItem();
					fishingQteView.RingItem.Init(fishingQteView.GameConfig, fishingQteView.GameInfo);
					UniTask val = fishingQteView.RingItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRing_003Ed__32>(ref val2, ref this);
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
	private struct _003CInitTips_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteView fishingQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = fishingQteView.GetItem(10);
					fishingQteView.TipsTxt = new FishingQteTipsItem();
					UniTask val = fishingQteView.TipsTxt.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTips_003Ed__30>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingQteView fishingQteView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022a;
				}
				fishingQteView.GameConfig = FishingQteModel.Instance.GameConfig;
				fishingQteView.GameInfo = FishingQteModel.Instance.GameInfo;
				if (fishingQteView.GameConfig != null && fishingQteView.GameInfo != null)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = fishingQteView.GetItem(0);
					fishingQteView.CaptionItem = new PopupCaptionItem();
					list.Add(fishingQteView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					fishingQteView.CaptionItem.SetCloseCallBack(fishingQteView.OnClickBack);
					UUIItem item2 = fishingQteView.GetItem(7);
					fishingQteView.TagItem = new FishingTagItem();
					list.Add(fishingQteView.TagItem.CreateByActorAsync(((UActorComponent)item2).GetOwner()));
					UUIItem item3 = fishingQteView.GetItem(6);
					fishingQteView.CabinItem = new FishingCabinItem();
					list.Add(fishingQteView.CabinItem.CreateThenShowByActorAsync(((UActorComponent)item3).GetOwner()));
					fishingQteView.CabinItem.SetFunction(fishingQteView.OnClickCabin);
					UUIItem item4 = fishingQteView.GetItem(5);
					fishingQteView.ButtonItem = new FishingButtonItem();
					list.Add(fishingQteView.ButtonItem.CreateThenShowByActorAsync(((UActorComponent)item4).GetOwner()));
					fishingQteView.ButtonItem.SetFunction(fishingQteView.OnClickFishButton);
					fishingQteView.FishIconLayout = new GenericLayout<FishingRoundItem, int>((UUILayoutBase)(object)fishingQteView.GetHorizontalLayout(1), fishingQteView.CreateFishIcon);
					list.Add(fishingQteView.InitTips());
					list.Add(fishingQteView.InitGetScrollView());
					list.Add(fishingQteView.InitRing());
					list.Add(fishingQteView.InitProgressItem());
					list.Add(fishingQteView.InitFullTipItem());
					fishingQteView.LevelSequencePlayer = new LevelSequencePlayer(fishingQteView.RootItem);
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_022a;
				}
				Log.Instance.Error((ELogModule)101, (ELogAuthor)38, "[FishingQte] 缺少玩法配置", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_022a:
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

	private const string ANIM_FISHING_SUCCESS = "FishSuccess";

	private const string ANIM_QTE_SUCCESS = "QteSuccess";

	private const string ANIM_QTE_PERFECT = "PerfectQte";

	private const string ANIM_QTE_FAIL = "QteFail";

	protected FishingQteGameInfo GameInfo;

	protected IFishingQteConfig GameConfig;

	private PopupCaptionItem? CaptionItem;

	private FishingTagItem? TagItem;

	private FishingCabinItem? CabinItem;

	private FishingButtonItem? ButtonItem;

	private FishingQteTipsItem? TipsTxt;

	private FishingGetScrollItem? GetScrollItem;

	private FishingProgressItem? ProgressItem;

	private FishingQteRingItem? RingItem;

	private FishingFullTipItem? FullTipItem;

	private GenericLayout<FishingRoundItem, int> FishIconLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	private Action? FinishCallback;

	public FishingQteView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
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
		ComponentRegisterInfos = list;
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
		EventSystem.Instance.Add(EEventName.OnFishingQteStageUpdate, (Delegate)new Action<EFishingQteStage>(OnGameStageUpdate));
		EventSystem.Instance.Add(EEventName.OnFishingQteAreaChange, (Delegate)new Action<int>(OnFishingQteAreaChange));
		Init();
	}

	private void Init()
	{
		GameInfo.SetGameStage(EFishingQteStage.Ready);
		TagItem.Refresh(FishingQteModel.Instance.CurrentFishingPointConfigId);
		RefreshFishingPointCount();
		RingItem.InitRing();
		GameInfo.GetRingInfo().EnterNextValidArea();
		ButtonItem.SetPauseWithoutAnim(bPause: false);
		int maxRound = GameInfo.MaxRound;
		List<int> list = new List<int>(maxRound);
		for (int i = 0; i < maxRound; i++)
		{
			list.Add(0);
		}
		FishIconLayout.RefreshByData(list);
		UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
		{
			SetGameStart();
		});
	}

	protected override void OnBeforeShow()
	{
		CabinItem.RefreshCabin();
	}

	protected override void OnAfterShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnFishingQteStageUpdate, (Delegate)new Action<EFishingQteStage>(OnGameStageUpdate));
		EventSystem.Instance.Remove(EEventName.OnFishingQteAreaChange, (Delegate)new Action<int>(OnFishingQteAreaChange));
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	protected override void OnAfterDestroy()
	{
		FinishCallback?.Invoke();
	}

	protected override void OnTick(float delta)
	{
		ProgressItem?.OnTick(delta);
		RingItem?.OnTick(delta);
		ButtonItem?.OnTick(delta);
		GetScrollItem?.OnTick(delta);
		if (!GameInfo.IsGamePause())
		{
			float num = delta / 1000f;
			GameInfo.CurrentScore += FishingQteModel.Instance.ScoreUp * num;
			if (GameInfo.CurrentScore >= (float)GameConfig.MaxScore)
			{
				EventSystem.Instance.Emit(EEventName.OnFishingQteScoreReachedMaximum);
				EnterNextRound();
			}
		}
	}

	private void EnterNextRound()
	{
		FishingQteModel.Instance.EnterNextRound();
		PlayAnim("FishSuccess");
		ProgressItem.EnterNextRound();
		RefreshFishingPointCount();
		long currentFishingPointCreatureDataId = FishingQteModel.Instance.CurrentFishingPointCreatureDataId;
		FishingQteController.Instance.FishingGetRequest(currentFishingPointCreatureDataId, (bool success, int? fishCount) =>
		{
			if (!success)
			{
				GameInfo.SetGameStage(EFishingQteStage.Pause);
				CloseMe();
			}
			else if (GameInfo.CurrentRound == GameInfo.MaxRound)
			{
				SetGameEnd(fishCount.Value);
			}
			else
			{
				TipsTxt.ShowTip(EFishingTipsType.GetFish, fishCount.ToString());
			}
		});
	}

	[AsyncStateMachine(typeof(_003CInitTips_003Ed__30))]
	private UniTask InitTips()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTips_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTips_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitGetScrollView_003Ed__31))]
	private UniTask InitGetScrollView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGetScrollView_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGetScrollView_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitRing_003Ed__32))]
	private UniTask InitRing()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRing_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRing_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitProgressItem_003Ed__33))]
	private UniTask InitProgressItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitProgressItem_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitProgressItem_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitFullTipItem_003Ed__34))]
	private UniTask InitFullTipItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFullTipItem_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFullTipItem_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FishingRoundItem CreateFishIcon()
	{
		return new FishingRoundItem();
	}

	private void OnFishingQteAreaChange(int areaRelativeIndex)
	{
		RingItem.OnArrowStayAreaUpdate(areaRelativeIndex);
	}

	private void OnGameStageUpdate(EFishingQteStage currentGameStage)
	{
		switch (currentGameStage)
		{
		case EFishingQteStage.Pause:
			ButtonItem.SetPause(bPause: true);
			break;
		case EFishingQteStage.AnimEnd:
		{
			List<DockyardItemBlockOriginalData> tempGetDataList = FishingQteModel.Instance.GetTempGetDataList();
			FishingQteController.Instance.OpenFishingSuccessView(tempGetDataList, (bool success) =>
			{
				if (success)
				{
					FishingQteModel.Instance.GameInfo.SetGameStage(EFishingQteStage.Success);
					CloseMe();
				}
			});
			break;
		}
		case EFishingQteStage.Destroy:
			OnExit();
			break;
		case EFishingQteStage.OnGoing:
		case EFishingQteStage.End:
		case EFishingQteStage.Success:
			break;
		}
	}

	protected void OnExit()
	{
		CloseMe();
	}

	private void OnClickCabin()
	{
		if (GameInfo.GetGameStage() == EFishingQteStage.OnGoing)
		{
			GameInfo.SetGameStage(EFishingQteStage.Pause);
		}
		FishingController.Instance.OpenDockyardWareHouseView(inGameplayFlow: true);
	}

	private void OnClickBack()
	{
		if (GameInfo.GetGameStage() == EFishingQteStage.OnGoing)
		{
			GameInfo.SetGameStage(EFishingQteStage.Pause);
		}
		UiManager.Instance.OpenView(EUiViewName.FishingQtePauseView);
	}

	private void OnClickFishButton()
	{
		if (GameInfo.IsGamePause() && !GameInfo.IsGameEnd())
		{
			SetGameGoing();
			return;
		}
		FishingQteRingInfo ringInfo = GameInfo.GetRingInfo();
		int currentArrowStayCellIndex = ringInfo.CurrentArrowStayCellIndex;
		ContinuousRingArea continuousRingArea = ringInfo.CheckInArea(ringInfo.GetPerfectAreas(), currentArrowStayCellIndex);
		if (continuousRingArea != null)
		{
			OnAreaClick(EFishingAreaType.PerfectArea, continuousRingArea);
			return;
		}
		ContinuousRingArea continuousRingArea2 = ringInfo.CheckInArea(ringInfo.GetQteAreas(), currentArrowStayCellIndex);
		if (continuousRingArea2 != null)
		{
			OnAreaClick(EFishingAreaType.QteArea, continuousRingArea2);
		}
		else
		{
			OnAreaClick(EFishingAreaType.BlankArea, null);
		}
	}

	private void SetGameStart()
	{
		FullTipItem.SetTxtInfo("Fishing_QTE_Start");
		FullTipItem.PlayTipSequence(startAnimFlow);
		void startAnimFlow()
		{
			GameInfo.SetGameStage(EFishingQteStage.OnGoing);
		}
	}

	private void SetGameGoing()
	{
		ButtonItem.SetPause(bPause: false);
		FullTipItem.SetTxtInfo("Fishing_QTE_Start");
		FullTipItem.PlayTipSequence(startAnimFlow);
		void startAnimFlow()
		{
			GameInfo.SetGameStage(EFishingQteStage.OnGoing);
		}
	}

	private void SetGameEnd(int fishCount)
	{
		UiLayer.Instance.SetShowMaskLayer("FishingQteAnimEnd.Start", show: true);
		TipsTxt.ShowTip(EFishingTipsType.GetFish, fishCount.ToString(), animFlow);
		void animFlow()
		{
			FullTipItem.SetTxtInfo("Fishing_QTE_Finish");
			FullTipItem.PlayTipSequence(animFlow2);
		}
		void animFlow2()
		{
			GameInfo.SetGameStage(EFishingQteStage.AnimEnd);
			UiLayer.Instance.SetShowMaskLayer("FishingQteAnimEnd.Start", show: false);
		}
	}

	private void OnAreaClick(EFishingAreaType areaType, ContinuousRingArea? area)
	{
		ButtonItem.SetForbiddenStart(GameConfig.HitColdTime);
		RingItem.OnAreaClick(areaType, area);
		switch (areaType)
		{
		case EFishingAreaType.PerfectArea:
		{
			ProgressItem.StartAnimProgress();
			PlayAnim("PerfectQte");
			FishingQteModel.Instance.OnPerfectOn();
			FishingQteRingInfo ringInfo2 = GameInfo.GetRingInfo();
			if (!ringInfo2.IsWholeRing)
			{
				ringInfo2.EnterNextValidArea();
			}
			RingItem.SpawnContinuousArea(area.ContinuousIndex, EFishingAreaType.PerfectArea);
			EventSystem.Instance.Emit(EEventName.FishingQteBtnHitValidArea, p1: true);
			break;
		}
		case EFishingAreaType.QteArea:
		{
			ProgressItem.StartAnimProgress();
			PlayAnim("QteSuccess");
			FishingQteModel.Instance.OnQteOn();
			FishingQteRingInfo ringInfo = GameInfo.GetRingInfo();
			if (!ringInfo.IsWholeRing)
			{
				ringInfo.EnterNextValidArea();
			}
			RingItem.SpawnContinuousArea(area.ContinuousIndex);
			EventSystem.Instance.Emit(EEventName.FishingQteBtnHitValidArea, p1: true);
			break;
		}
		case EFishingAreaType.BlankArea:
			PlayAnim("QteFail");
			FishingQteModel.Instance.OnMissOn();
			EventSystem.Instance.Emit(EEventName.FishingQteBtnHitValidArea, p1: false);
			break;
		}
	}

	private void PlayAnim(string sequenceName)
	{
		if (LevelSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			LevelSequencePlayer.ReplaySequenceByKey(sequenceName);
			return;
		}
		LevelSequencePlayer.StopPlayingSequence();
		LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	private void RefreshFishingPointCount()
	{
		int currentRound = GameInfo.CurrentRound;
		int index = GameInfo.MaxRound - currentRound;
		FishIconLayout.GetLayoutItemByIndex(index)?.ShowIcon((int)FishingQteModel.Instance.CurrentFishingIconType);
	}
}
