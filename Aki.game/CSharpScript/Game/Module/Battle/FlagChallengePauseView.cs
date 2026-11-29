using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Battle;

public class FlagChallengePauseView : UiViewBase
{
	private enum EComponentType
	{
		BackBtn,
		SettingBtn,
		LevelBaseInfoLayout,
		BaseInfo,
		NumTxt,
		BuffDetailBtn,
		LevelBtn,
		BuffBtn,
		SaveAndLeaveBtn,
		PanelStar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengePauseView flagChallengePauseView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					flagChallengePauseView.LevelBtn = new FlagChallengePauseButton();
					flagChallengePauseView.LevelBtn.ClickCb = flagChallengePauseView.OnClickLevel;
					list.Add(flagChallengePauseView.LevelBtn.CreateThenShowByActorAsync(((UActorComponent)flagChallengePauseView.GetItem(6)).GetOwner()));
					flagChallengePauseView.BuffBtn = new FlagChallengePauseButton();
					flagChallengePauseView.BuffBtn.ClickCb = flagChallengePauseView.OnClickBuff;
					list.Add(flagChallengePauseView.BuffBtn.CreateThenShowByActorAsync(((UActorComponent)flagChallengePauseView.GetItem(7)).GetOwner()));
					flagChallengePauseView.SaveAndLeaveBtn = new FlagChallengePauseButton();
					flagChallengePauseView.SaveAndLeaveBtn.ClickCb = flagChallengePauseView.OnClickSaveAndLeave;
					list.Add(flagChallengePauseView.SaveAndLeaveBtn.CreateThenShowByActorAsync(((UActorComponent)flagChallengePauseView.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	protected GenericLayout<FlagChallengePauseInfoItem, FlagChallengePauseInfo>? Layout;

	private FlagChallengePauseButton LevelBtn;

	private FlagChallengePauseButton BuffBtn;

	private FlagChallengePauseButton SaveAndLeaveBtn;

	public FlagChallengePauseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(1)).RootUIComp.Get().SetUIActive(false);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		Func<FlagChallengePauseInfoItem> gridProxyCreateFunction = CreateItem;
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		Layout = new GenericLayout<FlagChallengePauseInfoItem, FlagChallengePauseInfo>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		FlagChallengeBattleModel instance = FlagChallengeBattleModel.Instance;
		List<FlagChallengePauseInfo> list = new List<FlagChallengePauseInfo>();
		int levelId = instance.LevelId;
		Nullable levelConfig = FlagChallengeConfig.Instance.GetLevelConfig(levelId);
		FlagChallengePauseInfo flagChallengePauseInfo = new FlagChallengePauseInfo
		{
			IconPath = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity26/TowerDefense/FightResult/SP_ResultDataIcon1.SP_ResultDataIcon1",
			TitleKey = "Morale_32_Pause_CurrentLevel"
		};
		FlagChallengeLevel value = levelConfig.Value;
		flagChallengePauseInfo.Content = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		flagChallengePauseInfo.ShowLine = true;
		list.Add(flagChallengePauseInfo);
		int activityId = instance.ActivityId;
		FlagChallengeData? flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(activityId);
		FlagChallengeLevelData levelData = flagChallengeData.GetLevelData(levelId);
		int num = 0;
		int num2 = 0;
		foreach (FlagChallengeStrongholdData levelStrongholdData in flagChallengeData.GetLevelStrongholdDataList(levelData.Id))
		{
			if (levelStrongholdData.GetStrongholdType() == EFlagChallengeStrongholdType.Boss)
			{
				num++;
				if (levelStrongholdData.IsPass)
				{
					num2++;
				}
			}
		}
		string content = $"{num2}/{num}";
		list.Add(new FlagChallengePauseInfo
		{
			IconPath = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity26/TowerDefense/FightResult/SP_ResultDataIcon2.SP_ResultDataIcon2",
			TitleKey = "Morale_32_Pause_CurrenBossProgress",
			Content = content,
			ShowLine = false
		});
		Layout.RefreshByData(list);
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickLevel()
	{
		int activityId = FlagChallengeBattleModel.Instance.ActivityId;
		int levelId = FlagChallengeBattleModel.Instance.LevelId;
		int areaId = FlagChallengeBattleModel.Instance.AreaId;
		FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(activityId);
		int levelRecommendStrongholdId = FlagChallengeModel.Instance.GetLevelRecommendStrongholdId(activityId, levelId, new int[1] { areaId });
		FlagChallengeStrongholdData strongholdData = flagChallengeData.GetStrongholdData(levelRecommendStrongholdId);
		FlagChallengeController.Instance.OpenFlagChallengeAreaDetailView(activityId, levelId, strongholdData.StrongholdConfig.AreaId, levelRecommendStrongholdId);
	}

	private void OnClickBuff()
	{
		FlagChallengeController.Instance.OpenFlagChallengeBuffView(FlagChallengeBattleModel.Instance.ActivityId);
	}

	private void OnClickSaveAndLeave()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.FlagChallengeBattleExitConfirm);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(FlagChallengeBattleController.Instance.LeaveFlagChallengeInstance());
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private FlagChallengePauseInfoItem CreateItem()
	{
		return new FlagChallengePauseInfoItem();
	}
}
