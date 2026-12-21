using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameSettlementView : UiViewBase
{
	private enum EComponents
	{
		WinnerPortraitTexture,
		WinnerNameText,
		CoreBadgeRoot,
		BadgeLayout,
		BadgeTemplate,
		DiceLayout,
		DiceTemplate,
		BattleStatsLayout,
		BattleStatsTemplate,
		HighestDamageText,
		DamageScoreLayout,
		DamageScoreTemplate,
		ConfirmButtonRoot,
		ResultBackgroundTexture,
		TexRoleMask,
		RankRoot,
		FailTipsRoot,
		RetryButtonRoot,
		BackButtonRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAdvanceAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameSettlementView _003C_003E4__this;

		private DiceGameMatchSettleNotify _003Csettlement_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameSettlementView diceGameSettlementView = _003C_003E4__this;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_0041;
				}
				if (!diceGameSettlementView.Advancing && diceGameSettlementView.Settlement != null)
				{
					diceGameSettlementView.Advancing = true;
					diceGameSettlementView.RefreshConfirmButton();
					_003Csettlement_003E5__2 = diceGameSettlementView.Settlement;
					goto IL_0041;
				}
				goto end_IL_000e;
				IL_0041:
				try
				{
					Awaiter<bool> val2;
					Awaiter<int?> val;
					switch (num)
					{
					default:
						val2 = UiManager.Instance.CloseViewAsync(EUiViewName.DiceGameSettlementView).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAdvanceAsync_003Ed__32>(ref val2, ref this);
							return;
						}
						goto IL_00b3;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00b3;
					case 1:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011c;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_011c:
						if (!val2.GetResult() && DiceGameMatchController.Instance.LastSettleNotify == _003Csettlement_003E5__2)
						{
							Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] failed to advance from battle report", default(ReadOnlySpan<(string, object)>));
							val = DiceGameMatchController.Instance.OpenAttachedToNormalAsync(EUiViewName.DiceGameSettlementView, _003Csettlement_003E5__2).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CAdvanceAsync_003Ed__32>(ref val, ref this);
								return;
							}
							break;
						}
						goto end_IL_0041;
						IL_00b3:
						val2.GetResult();
						val2 = DiceGameMatchController.Instance.OpenAfterBattleReportAsync(_003Csettlement_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAdvanceAsync_003Ed__32>(ref val2, ref this);
							return;
						}
						goto IL_011c;
					}
					val.GetResult();
					end_IL_0041:;
				}
				finally
				{
					if (num < 0 && !diceGameSettlementView.IsDestroyOrDestroying)
					{
						diceGameSettlementView.Advancing = false;
						diceGameSettlementView.RefreshConfirmButton();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csettlement_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csettlement_003E5__2 = null;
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
	private struct _003CLeaveAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameSettlementView _003C_003E4__this;

		public DiceGameSettlementDestination destination;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameSettlementView diceGameSettlementView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0034;
				}
				if (!diceGameSettlementView.Advancing && diceGameSettlementView.Settlement != null)
				{
					diceGameSettlementView.Advancing = true;
					diceGameSettlementView.RefreshConfirmButton();
					goto IL_0034;
				}
				goto end_IL_000e;
				IL_0034:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = DiceGameMatchController.Instance.LeaveSettlementAsync(destination).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveAsync_003Ed__35>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (!val.GetResult())
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] failed to leave from battle report Destination={destination}", default(ReadOnlySpan<(string, object)>));
					}
				}
				finally
				{
					if (num < 0 && !diceGameSettlementView.IsDestroyOrDestroying)
					{
						diceGameSettlementView.Advancing = false;
						diceGameSettlementView.RefreshConfirmButton();
					}
				}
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameSettlementView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected Obj, but got Unknown
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Expected Obj, but got Unknown
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Expected Obj, but got Unknown
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			DiceGameSettlementView CS_0024_003C_003E8__locals37 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals37.ConfirmButton = new ButtonItem();
					CS_0024_003C_003E8__locals37.CoreBadge = new DiceGameSettlementCoreBadgeItem();
					CS_0024_003C_003E8__locals37.RankPanel = new DiceGameEntryRankPanel();
					CS_0024_003C_003E8__locals37.RetryButton = new ButtonItem();
					CS_0024_003C_003E8__locals37.BackButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						CS_0024_003C_003E8__locals37.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(12)).GetOwner()),
						CS_0024_003C_003E8__locals37.CoreBadge.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals37.RankPanel.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(15)).GetOwner()),
						CS_0024_003C_003E8__locals37.RetryButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(17)).GetOwner()),
						CS_0024_003C_003E8__locals37.BackButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(18)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				if (!CS_0024_003C_003E8__locals37.IsDestroyOrDestroying)
				{
					CS_0024_003C_003E8__locals37.ConfirmButton.SetRedDotVisible(bVisible: false);
					CS_0024_003C_003E8__locals37.ConfirmButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals37.OnSettleConfirmClicked();
					});
					CS_0024_003C_003E8__locals37.RetryButton.SetRedDotVisible(bVisible: false);
					CS_0024_003C_003E8__locals37.RetryButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals37.OnClickRetry();
					});
					CS_0024_003C_003E8__locals37.BackButton.SetRedDotVisible(bVisible: false);
					CS_0024_003C_003E8__locals37.BackButton.SetFunction((int _) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						UniTaskExtensions.Forget(CS_0024_003C_003E8__locals37.LeaveAsync(DiceGameSettlementDestination.World));
					});
					CS_0024_003C_003E8__locals37.BattleStatsLayout = new GenericLayout<DiceGameSettlementInfoPanel, DiceGameSettlementInfoData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals37.GetVerticalLayout(7), () => new DiceGameSettlementInfoPanel(), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(8)).GetOwner());
					CS_0024_003C_003E8__locals37.BadgeLayout = new GenericLayout<DiceGameSettlementBadgeItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals37.GetHorizontalLayout(3), () => new DiceGameSettlementBadgeItem(), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(4)).GetOwner());
					CS_0024_003C_003E8__locals37.DiceLayout = new GenericLayout<DiceGameSettlementDiceItem, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals37.GetHorizontalLayout(5), () => new DiceGameSettlementDiceItem(), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(6)).GetOwner());
					CS_0024_003C_003E8__locals37.BestHitLayout = new GenericLayout<DiceGameSettlementScoreEntryPanel, DiceGameScoreDisplayData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals37.GetMultiTemplateLayout(10), () => new DiceGameSettlementScoreEntryPanel(), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals37.GetItem(11)).GetOwner());
				}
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

	private DiceGameMatchSettleNotify? Settlement;

	private DiceGameMatchSettleNotify? AudioPlayedSettlement;

	private ButtonItem? ConfirmButton;

	private ButtonItem? RetryButton;

	private ButtonItem? BackButton;

	private GenericLayout<DiceGameSettlementInfoPanel, DiceGameSettlementInfoData>? BattleStatsLayout;

	private GenericLayout<DiceGameSettlementBadgeItem, int>? BadgeLayout;

	private GenericLayout<DiceGameSettlementDiceItem, int>? DiceLayout;

	private GenericLayout<DiceGameSettlementScoreEntryPanel, DiceGameScoreDisplayData>? BestHitLayout;

	private DiceGameSettlementCoreBadgeItem? CoreBadge;

	private DiceGameEntryRankPanel? RankPanel;

	private bool Advancing;

	public DiceGameSettlementView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUITexture));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		Advancing = false;
		object? openParam = OpenParam;
		Settlement = (DiceGameMatchSettleNotify?)((openParam is DiceGameMatchSettleNotify) ? openParam : null);
		if (Settlement == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame] battle report requires settlement notify", default(ReadOnlySpan<(string, object)>));
			ConfirmButton.SetEnableClick(state: false);
			return;
		}
		Refresh(Settlement);
		if (AudioPlayedSettlement != Settlement)
		{
			AudioPlayedSettlement = Settlement;
			string text = (Settlement.SelfWin ? "play_ui_dice_settlement_success" : "play_ui_dice_settlement_fail");
			AudioSystem.Instance.PostEvent(text);
		}
	}

	private void Refresh(DiceGameMatchSettleNotify notify)
	{
		RefreshResult(notify.SelfWin);
		RefreshWinner(notify);
		RefreshBattleStats(notify);
		RefreshBestHit(notify);
		RefreshButtons(notify);
	}

	private void RefreshResult(bool selfWin)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(selfWin ? "T_DiceSettlementWin" : "T_DiceSettlementfailure");
		SetTextureByPath(resourcePath, GetTexture(13));
	}

	private void RefreshWinner(DiceGameMatchSettleNotify notify)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		DiceGameEntryContext current = DiceGameEntryState.Current;
		string text;
		string path;
		int num;
		DiceGameLoadoutSnapshot diceGameLoadoutSnapshot;
		if (notify.SelfWin)
		{
			text = FunctionModel.Instance.GetPlayerName() ?? string.Empty;
			path = DiceGameUtil.GetPlayerPortrait(current?.ActivityId ?? 0);
			num = current?.RankLevel ?? 0;
			diceGameLoadoutSnapshot = GetSelfLoadout(notify.NewPlayerPreset, current);
		}
		else
		{
			int num2 = current?.NpcId ?? 0;
			Nullable val = ((num2 > 0) ? DiceGameConfig.Instance.GetNpc(num2) : ((Nullable)null));
			text = ((num2 > 0) ? DiceGameEntryController.GetNpcName(num2) : string.Empty);
			object obj;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				DiceGameNpc valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.NpcPose;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			path = (string)obj;
			num = current?.NpcRankLevel ?? 0;
			diceGameLoadoutSnapshot = current?.NpcLoadout;
		}
		GetText(1).SetText(text, true);
		UUITexture texture = GetTexture(0);
		UUITexture texture2 = GetTexture(14);
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(path);
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			SetTextureByPath(path, texture);
			SetTextureByPath(path, texture2);
		}
		RankPanel.SetActive(current != null && num > 0);
		if (current != null && num > 0)
		{
			RankPanel.Refresh(current.ActivityId, num, useSmallIcon: false, showStars: true, showRankEffect: true);
		}
		int coreBadgeId = diceGameLoadoutSnapshot?.CoreBadgeId ?? 0;
		CoreBadge.Refresh(coreBadgeId, GetWinnerCoreBadgeLevel(notify.SelfWin, coreBadgeId, current?.ActivityId ?? 0, num));
		BadgeLayout.RefreshByData(diceGameLoadoutSnapshot?.BadgeIds ?? Array.Empty<int>());
		DiceLayout.RefreshByData(diceGameLoadoutSnapshot?.DiceConfIds ?? Array.Empty<int>());
	}

	private int GetWinnerCoreBadgeLevel(bool selfWin, int coreBadgeId, int activityId, int rankLevel)
	{
		if (coreBadgeId <= 0)
		{
			return 0;
		}
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		DiceGameBadgeDataComponent diceGameBadgeDataComponent = ((!selfWin) ? currentMatch?.NpcPlayer : currentMatch?.SelfPlayer)?.CoreBadge;
		if (diceGameBadgeDataComponent != null && diceGameBadgeDataComponent.ConfId == coreBadgeId && diceGameBadgeDataComponent.GetBadgeLevel() > 0)
		{
			return diceGameBadgeDataComponent.GetBadgeLevel();
		}
		if (rankLevel > 0)
		{
			return DiceGameLoadoutRules.CoreBadgeLevelByRank(coreBadgeId, rankLevel, activityId);
		}
		if (!selfWin)
		{
			return 0;
		}
		return DiceGameModel.Instance.GetCoreBadgeLevel(coreBadgeId, activityId);
	}

	private DiceGameLoadoutSnapshot? GetSelfLoadout(int newPlayerPresetId, DiceGameEntryContext? entry)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (newPlayerPresetId > 0)
		{
			Nullable preset = DiceGameConfig.Instance.GetPreset(newPlayerPresetId);
			if (preset.HasValue)
			{
				DiceGamePreset valueOrDefault = preset.GetValueOrDefault();
				return DiceGameLoadoutRules.PresetSnapshot(valueOrDefault, string.Empty);
			}
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, $"[DiceGame] settlement new player preset config missing PresetId={newPlayerPresetId}", default(ReadOnlySpan<(string, object)>));
		}
		return entry?.SelfLoadout;
	}

	private void RefreshBattleStats(DiceGameMatchSettleNotify notify)
	{
		BattleStatsLayout.RefreshByData(new _003C_003Ez__ReadOnlyArray<DiceGameSettlementInfoData>(new DiceGameSettlementInfoData[3]
		{
			new DiceGameSettlementInfoData("FateDice_Result_Round", notify.RoundCount.ToString()),
			new DiceGameSettlementInfoData("FateDice_Result_HPLeft", notify.SelfHpLeft.ToString()),
			new DiceGameSettlementInfoData("FateDice_Result_HotDiceCount", notify.HotDiceCount.ToString())
		}));
	}

	private void RefreshBestHit(DiceGameMatchSettleNotify notify)
	{
		UUIText? text = GetText(9);
		DiceGameSettleDamageInfo damageInfo = notify.DamageInfo;
		text.SetText(((damageInfo != null) ? damageInfo.MaxHitDamage : 0).ToString(), true);
		BestHitLayout.RefreshByData(BuildBestHitScores(notify));
	}

	private IReadOnlyList<DiceGameScoreDisplayData> BuildBestHitScores(DiceGameMatchSettleNotify notify)
	{
		DiceGameSettleDamageInfo damageInfo = notify.DamageInfo;
		if (damageInfo == null)
		{
			return Array.Empty<DiceGameScoreDisplayData>();
		}
		if (damageInfo.ScoreInfo.Count == 0 && damageInfo.MaxHitDamage > 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] settlement score list empty Damage={damageInfo.MaxHitDamage}", default(ReadOnlySpan<(string, object)>));
		}
		List<DiceGameScoreDisplayData> list = new List<DiceGameScoreDisplayData>(damageInfo.ScoreInfo.Count);
		foreach (DiceGameMatchScoreInfo item in damageInfo.ScoreInfo)
		{
			list.Add(BuildBestHitScore(item));
		}
		return list;
	}

	private static DiceGameScoreDisplayData BuildBestHitScore(DiceGameMatchScoreInfo scoreInfo)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<string> list2 = new List<string>();
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		foreach (DiceGameMatchScoreInfoUnit unit in scoreInfo.UnitList)
		{
			if ((int)unit.Type == 1)
			{
				int point = unit.Point;
				if ((point < 1 || point > 6) ? true : false)
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] settlement dice point invalid Source={unit.IncId} Point={unit.Point} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					list.Add(unit.Point);
				}
				continue;
			}
			if (currentMatch == null || !currentMatch.EntitiesByIncId.TryGetValue(unit.IncId, out DiceGameEntityDataComponent value))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] settlement source entity missing Source={unit.IncId} Type={unit.Type} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			string text = ResolveSettlementSourceIcon(unit.Type, value);
			if (!DiceGamePresentationConfig.IsValidAssetPath(text))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] settlement source icon missing Source={unit.IncId} Type={unit.Type} ConfigId={value.ConfId} Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
			}
			else if (!list2.Contains(text))
			{
				list2.Add(text);
			}
		}
		if (scoreInfo.UnitList.Count == 0 && scoreInfo.Score != 0)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreDetail] settlement source list empty Score={scoreInfo.Score}", default(ReadOnlySpan<(string, object)>));
		}
		return new DiceGameScoreDisplayData(scoreInfo.Score, list, list2);
	}

	private static string ResolveSettlementSourceIcon(DiceGameMatchUnitType unitType, DiceGameEntityDataComponent entityData)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (unitType - 2 <= 1)
		{
			string entryScoreIcon = entityData.GetEntryScoreIcon();
			if (DiceGamePresentationConfig.IsValidAssetPath(entryScoreIcon))
			{
				return entryScoreIcon;
			}
		}
		return entityData.GetIcon();
	}

	private bool IsNormalDefeat(DiceGameMatchSettleNotify notify)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (!notify.SelfWin)
		{
			DiceGameEntryContext? current = DiceGameEntryState.Current;
			if (current == null)
			{
				return true;
			}
			return (int)current.ChallengeType != 2;
		}
		return false;
	}

	private void RefreshButtons(DiceGameMatchSettleNotify notify)
	{
		bool flag = IsNormalDefeat(notify);
		ConfirmButton.SetActive(!flag);
		RetryButton.SetActive(flag);
		BackButton.SetActive(flag);
		GetItem(16).SetUIActive(flag);
		RefreshConfirmButton();
	}

	private void RefreshConfirmButton()
	{
		ConfirmButton.SetEnableClick(!Advancing);
		RetryButton.SetEnableClick(!Advancing);
		BackButton.SetEnableClick(!Advancing);
	}

	protected override void OnBeforeHide()
	{
		Settlement = null;
		if (LastHide)
		{
			OpenParam = null;
			AudioPlayedSettlement = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		Settlement = null;
		OpenParam = null;
		AudioPlayedSettlement = null;
	}

	[AsyncStateMachine(typeof(_003CAdvanceAsync_003Ed__32))]
	private UniTask AdvanceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAdvanceAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAdvanceAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSettleConfirmClicked()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(AdvanceAsync());
	}

	private void OnClickRetry()
	{
		if (!Advancing && Settlement != null)
		{
			DiceGameEntryController.OpenRetryPrepare(DiceGameEntryState.Current);
		}
	}

	[AsyncStateMachine(typeof(_003CLeaveAsync_003Ed__35))]
	private UniTask LeaveAsync(DiceGameSettlementDestination destination)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.destination = destination;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
