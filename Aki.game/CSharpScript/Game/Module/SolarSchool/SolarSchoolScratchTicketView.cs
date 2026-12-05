using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketView : UiViewBase
{
	private enum EComponents
	{
		PnlInfo,
		PnlGridLayout,
		UiItem_SolarSchoolScratchoff
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolScratchTicketView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolScratchTicketView solarSchoolScratchTicketView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					solarSchoolScratchTicketView.Handler = solarSchoolScratchTicketView.OpenParam as ISolarSchoolScratchTicketViewHandler;
					if (solarSchoolScratchTicketView.Handler != null)
					{
						solarSchoolScratchTicketView.CellLayout = new GenericLayout<SolarSchoolScratchTicketCellItem, SolarSchoolScratchTicketCellData>((UUILayoutBase)(object)solarSchoolScratchTicketView.GetGridLayout(1), solarSchoolScratchTicketView.CreateCellItem);
						solarSchoolScratchTicketView.InfoPanel = new SolarSchoolScratchTicketInfoPanel();
						val2 = solarSchoolScratchTicketView.InfoPanel.CreateThenShowByActorAsync(((UActorComponent)solarSchoolScratchTicketView.GetItem(0)).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_00f4;
					}
					Log.Instance.Error((ELogModule)352, (ELogAuthor)113, "[SolarSchool][ScratchTicket] View 缺少 Handler", default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0170;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0170:
					val.GetResult();
					solarSchoolScratchTicketView.CaptionItem.SetNavCallbacks(null, solarSchoolScratchTicketView.OnClickCloseBtn);
					solarSchoolScratchTicketView.CaptionItem.SetHelpActive(active: false);
					solarSchoolScratchTicketView.Data = solarSchoolScratchTicketView.Handler.GetData();
					if (solarSchoolScratchTicketView.Data != null)
					{
						solarSchoolScratchTicketView.RefreshRewardList();
						val2 = solarSchoolScratchTicketView.CellLayout.RefreshByDataAsync(solarSchoolScratchTicketView.Data.GetCellDataList());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_00f4:
					val.GetResult();
					solarSchoolScratchTicketView.CaptionItem = new SolarSchoolScratchTicketCaptionItem();
					val2 = solarSchoolScratchTicketView.CaptionItem.CreateThenShowByResourceIdAsync("UiItem_SolarSchoolCaptionC", solarSchoolScratchTicketView.GetItem(2));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0170;
				}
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

	private GenericLayout<SolarSchoolScratchTicketCellItem, SolarSchoolScratchTicketCellData>? CellLayout;

	private SolarSchoolScratchTicketInfoPanel? InfoPanel;

	private SolarSchoolScratchTicketCaptionItem? CaptionItem;

	private ISolarSchoolScratchTicketViewHandler? Handler;

	private SolarSchoolScratchTicketData? Data;

	private TimerHandle? RevealTimerHandle;

	public SolarSchoolScratchTicketView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (Handler != null)
		{
			Handler.OnViewReady(this);
		}
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CaptionItem?.PlayClose();
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		SetMaskActive(active: false);
		ClearRevealTimer();
		Handler?.OnViewClosed();
		Handler = null;
	}

	private void RefreshRewardList()
	{
		InfoPanel?.RefreshRewardList(Data.GetRemainRewardList());
	}

	public void PlayRevealAnim(SolarSchoolScratchTicketData data, List<ScratchTicketRoundResult> results)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		Data = data;
		if (results.Count <= 0)
		{
			Handler?.OnRevealAnimFinished();
			return;
		}
		SetMaskActive(active: true);
		ClearRevealTimer();
		RefreshRoundReward(results[0]);
		if (results.Count == 1)
		{
			RevealTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				SetMaskActive(active: false);
				ClearRevealTimer();
				RefreshRewardList();
				Handler?.OnRevealAnimFinished();
			}), results[0].DelayInterval, (Stat)null, (string)null, true, 1f);
			return;
		}
		int time = 1;
		float delayInterval = results[0].DelayInterval;
		float deltaTime = 0f;
		RevealTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			deltaTime += delta;
			if (!(deltaTime < delayInterval))
			{
				deltaTime %= delayInterval;
				if (time >= results.Count)
				{
					SetMaskActive(active: false);
					ClearRevealTimer();
					RefreshRewardList();
					Handler?.OnRevealAnimFinished();
				}
				else if (time == results.Count - 1)
				{
					RefreshRoundReward(results[time]);
					delayInterval = 700f;
					time++;
				}
				else
				{
					RefreshRoundReward(results[time]);
					delayInterval = results[time].DelayInterval;
					time++;
				}
			}
		}), 50f, 1f, (Stat)null, (string)null, true);
	}

	public void ShowResult()
	{
		SetMaskActive(active: false);
	}

	private void RefreshRoundReward(ScratchTicketRoundResult roundData)
	{
		if (roundData.RewardList.Count > 0)
		{
			RefreshCellReward(roundData.RewardList);
		}
		if (roundData.SequenceName != "Empty")
		{
			UiViewSequence.PlaySequence(roundData.SequenceName);
		}
	}

	private void RefreshCellReward(List<ScratchTicketRewardResult> resultData)
	{
		foreach (ScratchTicketRewardResult resultDatum in resultData)
		{
			SolarSchoolScratchTicketCellItem layoutItemByKey = CellLayout.GetLayoutItemByKey(resultDatum.Index);
			SolarSchoolScratchTicketCellData cellDataByIndex = Data.GetCellDataByIndex(resultDatum.Index);
			if (layoutItemByKey != null && cellDataByIndex != null)
			{
				layoutItemByKey.RefreshByResultData(cellDataByIndex, resultDatum);
			}
		}
	}

	private SolarSchoolScratchTicketCellItem CreateCellItem()
	{
		SolarSchoolScratchTicketCellItem solarSchoolScratchTicketCellItem = new SolarSchoolScratchTicketCellItem();
		solarSchoolScratchTicketCellItem.SetClickCallback(OnClickCellItem);
		return solarSchoolScratchTicketCellItem;
	}

	private void OnClickCellItem(SolarSchoolScratchTicketCellData data)
	{
		Handler?.OnCellClicked(data.Index);
	}

	private void ClearRevealTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RevealTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(RevealTimerHandle);
			RevealTimerHandle = null;
		}
	}

	private void OnClickCloseBtn()
	{
		Handler?.OnRequestClose();
	}

	private void SetMaskActive(bool active)
	{
		UiLayer.Instance.SetShowMaskLayer(ViewInfo.Name, active);
	}
}
