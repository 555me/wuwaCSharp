using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSettleView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleSettleView rogueBattleSettleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleSettleView.ChallengeInfoPanelComponent = new RogueBattleSettleChallengeInfoPanel
					{
						ResultView = (InstResultView)rogueBattleSettleView.OpenParam
					};
					rogueBattleSettleView.DataInfoPanelComponent = new RogueBattleSettleDataInfoPanel
					{
						ResultView = (InstResultView)rogueBattleSettleView.OpenParam
					};
					rogueBattleSettleView.LevelSequencePlayer = new LevelSequencePlayer(rogueBattleSettleView.RootItem);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						rogueBattleSettleView.ChallengeInfoPanelComponent.CreateThenShowByActorAsync(((UActorComponent)rogueBattleSettleView.GetItem(4)).GetOwner()),
						rogueBattleSettleView.DataInfoPanelComponent.CreateThenShowByActorAsync(((UActorComponent)rogueBattleSettleView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				rogueBattleSettleView.DataInfoPanelComponent.GetRootItem().SetUIActive(false);
				rogueBattleSettleView.ChallengeInfoPanelComponent.GetRootItem().SetUIActive(true);
				rogueBattleSettleView.RefreshDetail();
				rogueBattleSettleView.RefreshPanel();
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

	protected RogueBattleSettleChallengeInfoPanel? ChallengeInfoPanelComponent;

	protected RogueBattleSettleDataInfoPanel? DataInfoPanelComponent;

	protected int PageIndex;

	protected LevelSequencePlayer? LevelSequencePlayer;

	public RogueBattleSettleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickBtnLeft)),
			(1, new Action(OnClickBtnRight)),
			(7, new Action(OnClickBtnMask)),
			(3, new Action(OnClickBtnMask))
		};
	}

	private void OnClickBtnLeft()
	{
		PageIndex--;
		RefreshPanel();
		LevelSequencePlayer?.PlayLevelSequenceByName("SwitchL");
	}

	private void OnClickBtnRight()
	{
		PageIndex++;
		RefreshPanel();
		LevelSequencePlayer?.PlayLevelSequenceByName("SwitchR");
	}

	private void OnClickBtnMask()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (PageIndex == 0)
		{
			OnClickBtnRight();
		}
		else if (MapRogueController.Instance.CheckInMapRogueInstance())
		{
			int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
			ActivityPermanentRogueController.Instance.SetReturnToWorld(instanceId);
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		}
		else
		{
			CloseMe();
		}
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

	protected void RefreshDetail()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		InstResultView val = (InstResultView)OpenParam;
		if (val == null)
		{
			return;
		}
		int teamLevel = val.TeamLevel;
		int count = val.Roles.Count;
		int num = 0;
		foreach (RoleBondInfo roleBondInfo in val.RoleBondInfos)
		{
			if (roleBondInfo.Level != 0)
			{
				num++;
			}
		}
		string textStringId = (val.IsSucc ? "RogueRes_Settle_Title_Success" : "RogueRes_Settle_Title_Fail");
		LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
		int num2 = 0;
		foreach (RogueResGainData role in val.Roles)
		{
			num2 += role.RogueResRole.Level;
		}
		GetText(8).SetText(teamLevel.ToString(), true);
		GetText(9).SetText(count.ToString(), true);
		GetText(10).SetText(num2.ToString(), true);
		GetText(11).SetText(num.ToString(), true);
		GetItem(12).SetUIActive(val.IsNewRecord);
		Nullable exploreByInstId = MapRogueConfig.Instance.GetExploreByInstId(val.InstId);
		if (!exploreByInstId.HasValue)
		{
			return;
		}
		int num3 = 0;
		RogueResGridExplore value = exploreByInstId.Value;
		foreach (DicIntInt item in value.RankMapIter())
		{
			DicIntInt current2 = item;
			int key = current2.Key;
			int value2 = current2.Value;
			if (val.Score < value2)
			{
				num3 = key - 1;
				break;
			}
			num3 = key;
		}
		switch ((ERogueBattleRankLevel)num3)
		{
		case ERogueBattleRankLevel.S:
			AudioSystem.Instance.SetState("ui_rogue_settle", "settle_s", true);
			break;
		case ERogueBattleRankLevel.A:
			AudioSystem.Instance.SetState("ui_rogue_settle", "settle_a", true);
			break;
		case ERogueBattleRankLevel.B:
			AudioSystem.Instance.SetState("ui_rogue_settle", "settle_b", true);
			break;
		case ERogueBattleRankLevel.C:
			AudioSystem.Instance.SetState("ui_rogue_settle", "settle_c", true);
			break;
		}
		AudioSystem.Instance.PostEvent("play_ui_fx_spl_rogue_accounts");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"RogueRes_Settle_Rank_{num3}");
		TrySetSpriteByPath(resourcePath, GetSprite(13), setSize: false);
	}

	protected void RefreshPanel()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		RogueBattleSettleChallengeInfoPanel? challengeInfoPanelComponent = ChallengeInfoPanelComponent;
		if (challengeInfoPanelComponent != null)
		{
			challengeInfoPanelComponent.GetRootItem().SetUIActive(PageIndex == 0);
		}
		RogueBattleSettleDataInfoPanel? dataInfoPanelComponent = DataInfoPanelComponent;
		if (dataInfoPanelComponent != null)
		{
			dataInfoPanelComponent.GetRootItem().SetUIActive(PageIndex == 1);
		}
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(PageIndex > 0);
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(PageIndex < 1);
	}
}
