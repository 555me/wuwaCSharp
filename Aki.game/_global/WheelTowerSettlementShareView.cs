using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerSettlementShareView : UiPanelBase
{
	private enum EComp
	{
		BgModeTitle,
		BgRoundPoints,
		BgScore,
		BgBattleBoss,
		RoleLayout,
		RoleItem,
		SeasonTexture,
		CharacterBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerSettlementShareView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerSettlementShareView wheelTowerSettlementShareView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					wheelTowerSettlementShareView.ModeTitleItem = new WheelTowerModeSettlementTitleItem();
					wheelTowerSettlementShareView.RoundPanel = new WheelTowerSettlementRoundPanel();
					wheelTowerSettlementShareView.ScorePanel = new WheelTowerSettlementScorePanel();
					wheelTowerSettlementShareView.BossResultPanel = new WheelTowerSettlementBossResultPanel();
					UUIVerticalLayout? verticalLayout = wheelTowerSettlementShareView.GetVerticalLayout(4);
					Func<WheelTowerSettlementRoleItem> gridProxyCreateFunction = wheelTowerSettlementShareView.CreateRoleItem;
					AActor owner = ((UActorComponent)wheelTowerSettlementShareView.GetItem(5)).GetOwner();
					wheelTowerSettlementShareView.RoleLayout = new GenericLayout<WheelTowerSettlementRoleItem, RoleDataWithBranch>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						wheelTowerSettlementShareView.ModeTitleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSettlementShareView.GetItem(0)).GetOwner()),
						wheelTowerSettlementShareView.RoundPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSettlementShareView.GetItem(1)).GetOwner()),
						wheelTowerSettlementShareView.ScorePanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSettlementShareView.GetItem(2)).GetOwner()),
						wheelTowerSettlementShareView.BossResultPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerSettlementShareView.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private WheelTowerModeSettlementTitleItem ModeTitleItem;

	private WheelTowerSettlementRoundPanel RoundPanel;

	private WheelTowerSettlementScorePanel ScorePanel;

	private WheelTowerSettlementBossResultPanel BossResultPanel;

	private GenericLayout<WheelTowerSettlementRoleItem, RoleDataWithBranch> RoleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private WheelTowerSettlementRoleItem CreateRoleItem()
	{
		return new WheelTowerSettlementRoleItem();
	}

	protected override void OnStart()
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		IWheelTowerSettlementViewData wheelTowerSettlementViewData = OpenParam as IWheelTowerSettlementViewData;
		(int bossRound, int product) bossRoundAndWave = GetBossRoundAndWave(wheelTowerSettlementViewData.BossInfoList);
		int item = bossRoundAndWave.bossRound;
		int num = bossRoundAndWave.product % wheelTowerSettlementViewData.MaxBossWaveNum;
		int curBossWave = ((num != 0) ? num : wheelTowerSettlementViewData.MaxBossWaveNum);
		EScoreLevel totalScoreLevel = WheelTowerModel.Instance.GetTotalScoreLevel(wheelTowerSettlementViewData.TotalScore);
		ModeTitleItem?.Refresh(wheelTowerSettlementViewData.EndlessMode);
		RoundPanel?.RefreshRoundScore(wheelTowerSettlementViewData.CurrentScore);
		ScorePanel?.RefreshTotalScore(wheelTowerSettlementViewData.TotalScore);
		ScorePanel?.RefreshScoreLevel((int)totalScoreLevel);
		ScorePanel?.RefreshRoundWave(wheelTowerSettlementViewData.EndlessMode, item, curBossWave, wheelTowerSettlementViewData.MaxBossWaveNum);
		BossResultPanel?.Refresh(wheelTowerSettlementViewData.BossInfoList);
		RoleLayout?.RefreshByData(wheelTowerSettlementViewData.RoleList);
		int num2 = wheelTowerSettlementViewData.RoleList[0].RoleId;
		if (WheelTowerModel.Instance.IsTemplateRole(num2))
		{
			num2 = WheelTowerModel.Instance.GetRealRoleId(num2);
		}
		Nullable config = ConfigGaChaShareById.GetConfig(num2, true);
		GaChaShare value = config.Value;
		SetTextureByPath(value.SharePic, GetTexture(7));
		BossResultPanel?.SetBossScrollEnable(canScroll: false);
	}

	private (int bossRound, int product) GetBossRoundAndWave(List<IBossItemData> bossInfoList)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		int item = 0;
		foreach (IBossItemData bossInfo in bossInfoList)
		{
			if (bossInfo.BossInfo.Round > num)
			{
				num = bossInfo.BossInfo.Round;
			}
			NewTowerWave value = WheelTowerConfig.Instance.GetWaveConfigById(bossInfo.BossInfo.WaveConfigId).Value;
			item = value.Wave;
		}
		return (bossRound: num, product: item);
	}
}
