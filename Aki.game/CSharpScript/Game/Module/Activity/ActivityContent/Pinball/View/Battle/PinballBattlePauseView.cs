using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattlePauseView : UiViewBase
{
	private enum EComponent
	{
		Caption,
		ToggleRoleInfo,
		ToggleLevelInfo,
		BtnExit,
		BtnContinue,
		BtnRestart,
		ToggleFormation,
		PnlRoleInfo,
		PnlLevelInfo,
		FormationItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattlePauseView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballBattlePauseView CS_0024_003C_003E8__locals26 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals26.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals26.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals26.CloseMe();
					});
					list.Add(CS_0024_003C_003E8__locals26.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(0)).GetOwner()));
					CS_0024_003C_003E8__locals26.RoleInfoView = new PinballBattleRoleInfoView();
					list.Add(CS_0024_003C_003E8__locals26.RoleInfoView.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(7)).GetOwner()));
					CS_0024_003C_003E8__locals26.LevelInfoView = new PinballBattleLevelInfoView();
					list.Add(CS_0024_003C_003E8__locals26.LevelInfoView.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(8)).GetOwner()));
					CS_0024_003C_003E8__locals26.ExitButton = new ButtonItem();
					CS_0024_003C_003E8__locals26.ExitButton?.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals26.OnClickExitButton();
					});
					list.Add(CS_0024_003C_003E8__locals26.ExitButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(3)).GetOwner()));
					CS_0024_003C_003E8__locals26.ContinueButton = new ButtonItem();
					CS_0024_003C_003E8__locals26.ContinueButton?.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals26.OnClickContinueButton();
					});
					list.Add(CS_0024_003C_003E8__locals26.ContinueButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(4)).GetOwner()));
					CS_0024_003C_003E8__locals26.RestartButton = new ButtonItem();
					CS_0024_003C_003E8__locals26.RestartButton?.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals26.OnClickRestartButton();
					});
					list.Add(CS_0024_003C_003E8__locals26.RestartButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals26.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll(list.ToArray());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private PinballBattleRoleInfoView? RoleInfoView;

	private PinballBattleLevelInfoView? LevelInfoView;

	private ButtonItem? ExitButton;

	private ButtonItem? ContinueButton;

	private ButtonItem? RestartButton;

	public new IPinballBattlePauseViewParam? OpenParam => base.OpenParam as IPinballBattlePauseViewParam;

	public PinballBattlePauseView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickToggleRoleInfo));
		num++;
		span2[num] = (2, new Action<EToggleState>(OnClickToggleLevelInfo));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, true, false, false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(2);
		if (extendToggle2 != null)
		{
			extendToggle2.SetToggleState((EToggleState)0, false, false, false);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(6);
		if (extendToggle3 != null)
		{
			extendToggle3.SetToggleState((EToggleState)0, true, false, false);
		}
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(OpenParam.LevelId);
		int num;
		if (pinballLevelConfigById.HasValue)
		{
			PinballLevelConfig value = pinballLevelConfigById.Value;
			num = ((value.TrailRoleLength > 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
	}

	private void OnClickToggleRoleInfo(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		LevelInfoView?.Hide();
		PinballBattleSubModel pinballBattleSubModel = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		List<int> list = new List<int>();
		if (pinballBattleSubModel?.FormationData != null)
		{
			foreach (PinballFormationRolePb formationDatum in pinballBattleSubModel.FormationData)
			{
				list.Add(formationDatum.RoleId);
			}
		}
		RoleInfoView.OpenParam = new PinballBattleRoleInfoViewParam
		{
			RoleList = list
		};
		RoleInfoView?.Show();
		PlayOrReplaySequence("Switch");
		CaptionItem?.SetTitleLocalText("Pinaball_inside_CharacterInformation");
	}

	private void OnClickToggleLevelInfo(EToggleState state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		RoleInfoView?.Hide();
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(OpenParam.LevelId);
		if (!pinballLevelConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)88, "找不到关卡配置", new ReadOnlySpan<(string, object)>(("LevelId", (object)OpenParam.LevelId)));
			return;
		}
		PinballBattleSubModel pinballBattleSubModel = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		PinballBattleLevelInfoView? levelInfoView = LevelInfoView;
		PinballBattleLevelInfoViewParam pinballBattleLevelInfoViewParam = new PinballBattleLevelInfoViewParam
		{
			LevelId = OpenParam.LevelId
		};
		PinballLevelConfig value = pinballLevelConfigById.Value;
		pinballBattleLevelInfoViewParam.LevelType = (EPinballLevelShowType)value.Type;
		pinballBattleLevelInfoViewParam.Score = (int)pinballBattleSubModel.Score;
		pinballBattleLevelInfoViewParam.StarInfo = pinballBattleSubModel.StarInfo;
		levelInfoView.OpenParam = pinballBattleLevelInfoViewParam;
		LevelInfoView?.Show();
		PlayOrReplaySequence("Switch");
		CaptionItem?.SetTitleLocalText("Pinaball_inside_LevelInformation");
	}

	private void OnClickExitButton()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(OpenParam.LevelId);
		int? num;
		if (!pinballLevelConfigById.HasValue)
		{
			num = null;
		}
		else
		{
			PinballLevelConfig valueOrDefault = pinballLevelConfigById.GetValueOrDefault();
			num = valueOrDefault.Type;
		}
		EConfirmBoxConfigId configId = ((num != 2) ? EConfirmBoxConfigId.PinballBattleRestartConfirm : EConfirmBoxConfigId.PinballBattleRestartCowConfirm);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(configId);
		confirmBoxDataNew.FunctionMap[2] = LeaveBattle;
		PinballController.Instance.OpenPinballSmallConfirmBoxView(confirmBoxDataNew);
	}

	private void LeaveBattle()
	{
		(KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController).RequestQuit();
		CloseMe();
	}

	private void OnClickContinueButton()
	{
		CloseMe();
	}

	private void OnClickRestartButton()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		PinballBattleSubController pinballBattleSubController = KuroSimpleCombatController.Instance.CurSubController as PinballBattleSubController;
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null && (int)extendToggle.GetToggleState() == 1)
		{
			PinballFormationViewData param = new PinballFormationViewData
			{
				LevelId = OpenParam.LevelId,
				IsRestart = true,
				IfReturnToPinballMainView = true
			};
			UiManager.Instance.OpenView(EUiViewName.PinballFormationView, param);
			pinballBattleSubController.ClearGame(exitCamera: true);
		}
		else
		{
			UniTaskExtensions.Forget(pinballBattleSubController.Restart());
		}
		CloseMe();
	}
}
