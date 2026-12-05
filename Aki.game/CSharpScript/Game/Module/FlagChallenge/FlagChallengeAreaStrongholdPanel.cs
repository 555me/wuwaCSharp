using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeAreaStrongholdPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeAreaStrongholdPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeAreaStrongholdPanel flagChallengeAreaStrongholdPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					flagChallengeAreaStrongholdPanel.DescriptionComponent = new ActivityDescriptionTypeA();
					val2 = flagChallengeAreaStrongholdPanel.DescriptionComponent.CreateThenShowByActorAsync(((UActorComponent)flagChallengeAreaStrongholdPanel.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0096;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0113:
					val.GetResult();
					flagChallengeAreaStrongholdPanel.LockItem.SetText("Morale_32_RegionSelect_Locked");
					flagChallengeAreaStrongholdPanel.CompleteItem = new FlagChallengeCompleteItem();
					val2 = flagChallengeAreaStrongholdPanel.CompleteItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeAreaStrongholdPanel.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
					IL_0096:
					val.GetResult();
					flagChallengeAreaStrongholdPanel.LockItem = new FlagChallengeLockItem();
					val2 = flagChallengeAreaStrongholdPanel.LockItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeAreaStrongholdPanel.GetItem(7)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				val.GetResult();
				flagChallengeAreaStrongholdPanel.CompleteItem.SetText("Morale_32_Region_Completed");
				flagChallengeAreaStrongholdPanel.FunctionButton = new ButtonItem(flagChallengeAreaStrongholdPanel.GetItem(4));
				flagChallengeAreaStrongholdPanel.FunctionButton.SetFunction(flagChallengeAreaStrongholdPanel.OnClickButton);
				string textId = (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon ? "Morale_32_RegionSelect_TeleportButt" : "Morale_32_RegionSelect_StartButt");
				flagChallengeAreaStrongholdPanel.FunctionButton.SetLocalTextNew(textId);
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

	private FlagChallengeStrongholdData? Data;

	private readonly int ActivityId;

	private ActivityDescriptionTypeA? DescriptionComponent;

	private ButtonItem FunctionButton;

	private FlagChallengeLockItem LockItem;

	private FlagChallengeCompleteItem CompleteItem;

	public FlagChallengeAreaStrongholdPanel(int activityId)
	{
		ActivityId = activityId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshView(int id)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		Data = FlagChallengeModel.Instance.GetStrongholdData(id);
		FlagStronghold strongholdConfig = Data.StrongholdConfig;
		UiResourceConfig instance = UiResourceConfig.Instance;
		SetTextureByPath(strongholdConfig.MonsterIconPath, GetTexture(5));
		GetArtText(1).SetText(strongholdConfig.MonsterLevel.ToString());
		string levelDiffBgRes = GetLevelDiffBgRes(strongholdConfig.MonsterLevel);
		SetTextureByPath(instance.GetResourcePath(levelDiffBgRes), GetTexture(0));
		DescriptionComponent.SetContentByTextId(strongholdConfig.MonsterDesc);
		((UUIItem)GetSprite(2)).SetUIActive(Data.IsPass);
		bool flag = Data.IsUnlocked();
		UUIButtonComponent button = GetButton(4);
		UUIItem item = GetItem(8);
		if (flag)
		{
			FlagChallengeData? flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId);
			int challengeLevelId = Data.StrongholdConfig.ChallengeLevelId;
			bool flag2 = flagChallengeData.GetLevelData(challengeLevelId).IsCompleted();
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag2);
			item.SetUIActive(flag2);
		}
		else
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			item.SetUIActive(false);
		}
		GetItem(7).SetUIActive(!flag);
	}

	private string GetLevelDiffBgRes(int targetLevel)
	{
		return FlagChallengeModel.Instance.GetLevelDiffType(ActivityId, targetLevel) switch
		{
			EFlagChallengeLevelDiffType.Easy => "T_EnemyFlagChallengeLevelGreenBg", 
			EFlagChallengeLevelDiffType.Normal => "T_EnemyFlagChallengeLevelYellowBg", 
			EFlagChallengeLevelDiffType.Hard => "T_EnemyFlagChallengeLevelRedBg", 
			_ => "T_EnemyFlagChallengeLevelGreenBg", 
		};
	}

	private void OnClickButton(int _)
	{
		int challengeLevelId = Data.StrongholdConfig.ChallengeLevelId;
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		if (!instance.IsInFlagChallengeDungeon || instance.LevelId != challengeLevelId)
		{
			FlagChallengeController.Instance.OpenFlagChallengeSelectRoleView(ActivityId, challengeLevelId, Data.Id);
			return;
		}
		WorldMapController.Instance.TryTeleportByEntityId(Data.GetMarkId());
		UiManager.Instance.CloseView(EUiViewName.FlagChallengeAreaDetailView);
		if (UiManager.Instance.IsViewOpen(EUiViewName.FlagChallengePauseView))
		{
			UiManager.Instance.CloseView(EUiViewName.FlagChallengePauseView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.FlagChallengeSettleView))
		{
			UiManager.Instance.CloseView(EUiViewName.FlagChallengeSettleView);
		}
	}
}
