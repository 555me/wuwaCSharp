using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSettleChallengeInfoPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleSettleChallengeInfoPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleSettleChallengeInfoPanel rogueBattleSettleChallengeInfoPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					string textStringId = string.Empty;
					string textStringId2 = string.Empty;
					if (rogueBattleSettleChallengeInfoPanel.ResultView.IsSucc)
					{
						Nullable config = ConfigRogueResEndById.GetConfig(rogueBattleSettleChallengeInfoPanel.ResultView.EndingId, true);
						if (config.HasValue)
						{
							RogueResEnd value = config.Value;
							textStringId = value.WinDesc;
							value = config.Value;
							textStringId2 = value.Title;
						}
					}
					else
					{
						Nullable insGridConfigByInstId = MapRogueConfig.Instance.GetInsGridConfigByInstId(rogueBattleSettleChallengeInfoPanel.ResultView.InstId);
						if (insGridConfigByInstId.HasValue)
						{
							RogueResInstGrid value2 = insGridConfigByInstId.Value;
							textStringId = value2.LoseDesc;
							value2 = insGridConfigByInstId.Value;
							textStringId2 = value2.LoseTitle;
						}
					}
					string accountName = PlayerInfoModel.Instance.GetAccountName();
					LguiUtil.Instance.SetLocalTextNew(rogueBattleSettleChallengeInfoPanel.GetText(0), textStringId2);
					string text = TimeUtil.Instance.DateFormat4String(Time.Instance.ServerTimeStamp / 1000.0);
					LguiUtil.Instance.SetLocalTextNew(rogueBattleSettleChallengeInfoPanel.GetText(2), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
					{
						accountName.ToString(),
						text
					}));
					string timeString = TimeUtil.Instance.GetTimeString(rogueBattleSettleChallengeInfoPanel.ResultView.UseTime);
					rogueBattleSettleChallengeInfoPanel.GetText(1).SetText(timeString, true);
					rogueBattleSettleChallengeInfoPanel.RoleLayoutComponent = new RogueBattleSettleInfoPanelWithList<RogueBattleSettleInfoRoleGrid, RogueResGainData>();
					rogueBattleSettleChallengeInfoPanel.RoleLayoutComponent.CreateItem = () => new RogueBattleSettleInfoRoleGrid();
					rogueBattleSettleChallengeInfoPanel.RoleLayoutComponent.Data = new List<RogueResGainData>((IEnumerable<RogueResGainData>)rogueBattleSettleChallengeInfoPanel.ResultView.Roles);
					rogueBattleSettleChallengeInfoPanel.FetterLayoutComponent = new RogueBattleSettleInfoPanelWithList<RogueBattleSettleFetterInfoGrid, RoleBondInfo>();
					rogueBattleSettleChallengeInfoPanel.FetterLayoutComponent.CreateItem = () => new RogueBattleSettleFetterInfoGrid();
					List<RoleBondInfo> list = new List<RoleBondInfo>();
					IEnumerator<RoleBondInfo> enumerator = rogueBattleSettleChallengeInfoPanel.ResultView.RoleBondInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoleBondInfo current = enumerator.Current;
							if (current.Level != 0)
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					rogueBattleSettleChallengeInfoPanel.FetterLayoutComponent.Data = list;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						rogueBattleSettleChallengeInfoPanel.RoleLayoutComponent.CreateThenShowByActorAsync(((UActorComponent)rogueBattleSettleChallengeInfoPanel.GetItem(3)).GetOwner()),
						rogueBattleSettleChallengeInfoPanel.FetterLayoutComponent.CreateThenShowByActorAsync(((UActorComponent)rogueBattleSettleChallengeInfoPanel.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	private RogueBattleSettleInfoPanelWithList<RogueBattleSettleInfoRoleGrid, RogueResGainData>? RoleLayoutComponent;

	private RogueBattleSettleInfoPanelWithList<RogueBattleSettleFetterInfoGrid, RoleBondInfo>? FetterLayoutComponent;

	public int IncId;

	public InstResultView? ResultView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
