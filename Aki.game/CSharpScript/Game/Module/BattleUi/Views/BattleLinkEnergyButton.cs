using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleLinkEnergyButton : FormationExtraButton
{
	private enum EChildType
	{
		LinkButton,
		ScoreNiagara,
		PointItem,
		ForbidItem,
		LockItem,
		Icon,
		IconBg,
		ReadyNiagara
	}

	private enum EDesktopChildType
	{
		KeyItemPc = 8,
		KeyItemGp
	}

	public enum ELinkButtonState
	{
		Normal,
		Full,
		Burst,
		Forbid,
		Lock
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNiagara_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public BattleLinkEnergyButton _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					string path = this.path;
					BattleLinkEnergyButton battleLinkEnergyButton = _003C_003E4__this;
					CustomPromise promise = new CustomPromise();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagara, string _) =>
					{
						if (path == "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_WhiteCat_Button_Panner.NS_Fx_LGUI_WhiteCat_Button_Panner")
						{
							battleLinkEnergyButton.ScoreNiagara = niagara;
						}
						else
						{
							battleLinkEnergyButton.ReadyNiagara = niagara;
						}
						promise.SetResult();
					}), 103, "js_undefined");
					UniTask promise2 = promise.Promise;
					val = promise2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNiagara_003Ed__41>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkEnergyButton _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkEnergyButton battleLinkEnergyButton = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012e;
				}
				UniTask val2;
				if (!Info.Instance.IsInTouch())
				{
					UUIItem item = battleLinkEnergyButton.GetItem(8);
					battleLinkEnergyButton.KeyItemPc = new CombineKeyItem();
					val2 = battleLinkEnergyButton.KeyItemPc.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00a2;
				}
				goto end_IL_000e;
				IL_012e:
				val.GetResult();
				battleLinkEnergyButton.KeyItemGp.SetUiActive(visibility: false);
				goto end_IL_000e;
				IL_00a2:
				val.GetResult();
				battleLinkEnergyButton.KeyItemPc.SetUiActive(visibility: false);
				UUIItem item2 = battleLinkEnergyButton.GetItem(9);
				battleLinkEnergyButton.KeyItemGp = new CombineKeyItem();
				val2 = battleLinkEnergyButton.KeyItemGp.CreateByActorAsync(((UActorComponent)item2).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__38>(ref val, ref this);
					return;
				}
				goto IL_012e;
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
	private struct _003COnCreateAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleLinkEnergyButton _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleLinkEnergyButton battleLinkEnergyButton = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d4;
					}
					val2 = battleLinkEnergyButton.LoadNiagara("/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_WhiteCat_Button_Panner.NS_Fx_LGUI_WhiteCat_Button_Panner");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__37>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				val2 = battleLinkEnergyButton.LoadNiagara("/Game/Aki/Effect/UI/Niagaras/Common/NS_Fx_LGUI_Fight_Link.NS_Fx_LGUI_Fight_Link");
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__37>(ref val, ref this);
					return;
				}
				goto IL_00d4;
				IL_00d4:
				val.GetResult();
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

	private const string SCORE_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_WhiteCat_Button_Panner.NS_Fx_LGUI_WhiteCat_Button_Panner";

	private const string READY_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/Common/NS_Fx_LGUI_Fight_Link.NS_Fx_LGUI_Fight_Link";

	private const int MAX_SMOOTH_TIME = 200;

	private const int LINK_BURST_TRIGGER_INTERVAL = 1000;

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]BattleLinkEnergyButtonTick", "", "");

	private LevelSequencePlayer? LevelSequencePlayer;

	private UUIButtonComponent? LinkButton;

	private UNiagaraSystem? ScoreNiagara;

	private UUINiagara? ScoreUiNiagara;

	private UNiagaraSystem? ReadyNiagara;

	private UUINiagara? ReadyUiNiagara;

	private UUIItem? PointItem;

	private UUIItem? ForbidItem;

	private UUIItem? LockItem;

	private UUITexture? Icon;

	private UUITexture? IconBg;

	private CombineKeyItem? KeyItemPc;

	private CombineKeyItem? KeyItemGp;

	private bool HasValidConfig;

	private bool IsShowFull;

	private float TickStartScore;

	private float TickEndScore;

	private float TickScore;

	private float MaxScore;

	private float SmoothTime;

	private IReadOnlyList<BattleScoreLevelConf>? CurScoreLevelConfigList;

	private Nullable CurScoreLevelConfig;

	private Nullable MinScoreLevelConfig;

	private Nullable MaxScoreLevelConfig;

	private int NewLinkId;

	private int ScoreId;

	private int Score;

	private long BurstTriggerCd;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUINiagara));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((8, typeof(UUIItem)));
			ComponentRegisterInfos.Add((9, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__37))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__38))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		LinkButton = GetButton(0);
		PointItem = GetItem(2);
		ScoreUiNiagara = GetUiNiagara(1);
		if (ScoreNiagara != null)
		{
			UUINiagara? scoreUiNiagara = ScoreUiNiagara;
			if (scoreUiNiagara != null)
			{
				((UUIItem)scoreUiNiagara).SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara2 = ScoreUiNiagara;
			if (scoreUiNiagara2 != null)
			{
				scoreUiNiagara2.SetNiagaraSystem(ScoreNiagara);
			}
		}
		ForbidItem = GetItem(3);
		LockItem = GetItem(4);
		Icon = GetTexture(5);
		IconBg = GetTexture(6);
		ReadyUiNiagara = GetUiNiagara(7);
		if (ReadyNiagara != null)
		{
			UUINiagara? readyUiNiagara = ReadyUiNiagara;
			if (readyUiNiagara != null)
			{
				((UUIItem)readyUiNiagara).SetUIActive(false);
			}
			UUINiagara? readyUiNiagara2 = ReadyUiNiagara;
			if (readyUiNiagara2 != null)
			{
				readyUiNiagara2.SetNiagaraSystem(ReadyNiagara);
			}
		}
		if (!Info.Instance.IsInTouch())
		{
			KeyItemPc?.RefreshAction("Link大招");
			KeyItemGp?.RefreshAction("Link大招");
			if (Info.Instance.IsInKeyBoard())
			{
				KeyItemPc?.SetUiActive(visibility: true);
			}
			else if (Info.Instance.IsInGamepad())
			{
				KeyItemGp?.SetUiActive(visibility: true);
			}
		}
		UUIButtonComponent? linkButton = LinkButton;
		if (linkButton != null)
		{
			((UActorComponent)linkButton).SetActive(true, false);
		}
		UUIButtonComponent? linkButton2 = LinkButton;
		if (linkButton2 != null)
		{
			linkButton2.OnPointDownCallBack.Bind((Action)OnPressLinkButton);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UpdateLinkConfig();
		RefreshLinkButton(BattleLinkModel.Instance.GetNewLinkStatus());
		EventSystem.Instance.Add<int, int>(EEventName.BattleScoreChanged, OnBattleScoreChanged);
		EventSystem.Instance.Add<ENewLinkStatus>(EEventName.OnNewLinkStatusChanged, OnNewLinkStatusChanged);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		InputDistributeController.Instance.BindAction("Link大招", OnInputLinkAction);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		EventSystem.Instance.Remove(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(OnBattleScoreChanged));
		EventSystem.Instance.Remove(EEventName.OnNewLinkStatusChanged, (Delegate)new Action<ENewLinkStatus>(OnNewLinkStatusChanged));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		InputDistributeController.Instance.UnBindAction("Link大招", OnInputLinkAction);
		if (Info.Instance.IsInTouch())
		{
			UUIButtonComponent? linkButton = LinkButton;
			if (linkButton != null)
			{
				((FScriptDelegate)linkButton.OnPointDownCallBack).Unbind();
			}
		}
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CLoadNiagara_003Ed__41))]
	private UniTask LoadNiagara(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNiagara_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNiagara_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnInputLinkAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (IsUiActiveInHierarchy() && actionType == InputDistributeDefine.EActionType.Press)
		{
			LinkAction();
		}
	}

	private void OnPressLinkButton()
	{
		LinkAction();
	}

	private void LinkAction()
	{
		if (!CameraController.Instance.IsSequenceCameraInCinematic())
		{
			if (!CheckAliveRoles())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Link_CannotCast_Tips");
			}
			else if (BattleLinkModel.Instance.GetNewLinkStatus() == ENewLinkStatus.Ready && DateTimeOffset.Now.ToUnixTimeMilliseconds() - BurstTriggerCd >= 1000)
			{
				BurstTriggerCd = DateTimeOffset.Now.ToUnixTimeMilliseconds();
				BattleLinkController.Instance.RequestNewLinkBurst();
			}
		}
	}

	private void OnBattleScoreChanged(int scoreId, int score)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValidScore(scoreId))
		{
			return;
		}
		BattleScoreLevelConf value = MinScoreLevelConfig.Value;
		if (score < value.LowerUpperLimits(0))
		{
			CurScoreLevelConfig = null;
		}
		else
		{
			value = MaxScoreLevelConfig.Value;
			if (score >= value.LowerUpperLimits(1))
			{
				CurScoreLevelConfig = MaxScoreLevelConfig;
			}
			else
			{
				CurScoreLevelConfig = MinScoreLevelConfig;
			}
		}
		UpdateScore(score, CurScoreLevelConfig);
	}

	private void OnNewLinkStatusChanged(ENewLinkStatus state)
	{
		UpdateLinkConfig();
		RefreshLinkButton(state);
		if (BattleLinkModel.Instance.IsNewLinkGmTest())
		{
			SetVisible(visibility: true);
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			KeyItemPc?.SetUiActive(visibility: true);
			KeyItemGp?.SetUiActive(visibility: false);
		}
		else if (Info.Instance.IsInGamepad())
		{
			KeyItemPc?.SetUiActive(visibility: false);
			KeyItemGp?.SetUiActive(visibility: true);
		}
		else
		{
			KeyItemPc?.SetUiActive(visibility: false);
			KeyItemGp?.SetUiActive(visibility: false);
		}
	}

	private void UpdateLinkConfig()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
		if (linkConfig.HasValue)
		{
			LinkData valueOrDefault = linkConfig.GetValueOrDefault();
			if (valueOrDefault.Id == NewLinkId)
			{
				return;
			}
			NewLinkId = valueOrDefault.Id;
			ScoreId = valueOrDefault.BattleScoreId;
			Nullable battleScoreConfig = BattleScoreConfig.Instance.GetBattleScoreConfig(valueOrDefault.BattleScoreId);
			if (!battleScoreConfig.HasValue)
			{
				return;
			}
			BattleScoreConf valueOrDefault2 = battleScoreConfig.GetValueOrDefault();
			CurScoreLevelConfigList = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(valueOrDefault2.LevelGroupId);
			UpdateMaxAndMinScore();
			{
				foreach (var (num3, score) in BattleScoreModel.Instance.GetScoreMap())
				{
					if (num3 == valueOrDefault.BattleScoreId)
					{
						OnBattleScoreChanged(num3, score);
						break;
					}
				}
				return;
			}
		}
		NewLinkId = 0;
		ScoreId = 0;
	}

	private void UpdateScore(int score, Nullable scoreLevelConfig)
	{
		Score = score;
		HasValidConfig = scoreLevelConfig.HasValue;
		SetTickEndScore(score);
		if ((float)score >= MaxScore && !IsShowFull)
		{
			IsShowFull = true;
			LevelSequencePlayer?.StopSequenceByKey("Restart");
			LevelSequencePlayer?.PlaySequencePurely("Full");
			SetLinkButtonState(ELinkButtonState.Full);
		}
		else if ((float)score != MaxScore && IsShowFull)
		{
			IsShowFull = false;
			LevelSequencePlayer?.StopSequenceByKey("Full");
			LevelSequencePlayer?.PlaySequencePurely("Restart");
			SetLinkButtonState(ELinkButtonState.Normal);
		}
	}

	public override void Tick(float delta)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (!HasValidConfig || TickScore == TickEndScore || !GetActive())
		{
			return;
		}
		SmoothTime = Math.Min(200f, SmoothTime + delta * 1000f);
		float num = SmoothTime / 200f;
		TickScore = TickStartScore * (1f - num) + TickEndScore * num;
		if (MaxScore > 0f)
		{
			float num2 = TickScore / MaxScore;
			UUINiagara? scoreUiNiagara = ScoreUiNiagara;
			if (scoreUiNiagara != null)
			{
				scoreUiNiagara.SetNiagaraVarFloat("Dissolve", num2);
			}
			UUIItem? pointItem = PointItem;
			if (pointItem != null)
			{
				FRotator val = new FRotator
				{
					Yaw = num2 * -360f
				};
				pointItem.SetUIRelativeRotation(ref val);
			}
			UUIItem? pointItem2 = PointItem;
			if (pointItem2 != null)
			{
				pointItem2.SetUIActive(num2 > 0f && num2 < 1f);
			}
		}
	}

	private void SetTickEndScore(int score)
	{
		if (score > 0)
		{
			TickStartScore = TickScore;
			TickEndScore = score;
			SmoothTime = 0f;
		}
		else
		{
			TickStartScore = TickScore;
			TickEndScore = 0f;
			SmoothTime = 200f;
		}
	}

	private void UpdateMaxAndMinScore()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		MinScoreLevelConfig = null;
		MaxScoreLevelConfig = null;
		if (CurScoreLevelConfigList == null)
		{
			return;
		}
		int num = int.MaxValue;
		int num2 = 0;
		foreach (BattleScoreLevelConf curScoreLevelConfig in CurScoreLevelConfigList)
		{
			BattleScoreLevelConf current = curScoreLevelConfig;
			int level = current.Level;
			if (num > level)
			{
				num = level;
				MinScoreLevelConfig = current;
			}
			if (num2 < level)
			{
				num2 = level;
				MaxScoreLevelConfig = current;
			}
		}
		BattleScoreLevelConf value = MaxScoreLevelConfig.Value;
		MaxScore = value.LowerUpperLimits(0);
		_ = MaxScore;
		_ = 0f;
	}

	public bool IsValidScore(int scoreId)
	{
		if (scoreId != ScoreId)
		{
			return false;
		}
		if (!BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true).HasValue)
		{
			return false;
		}
		return true;
	}

	public bool CheckAliveRoles()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
		if (linkConfig.HasValue)
		{
			LinkData value = linkConfig.Value;
			if (value.IsEnableOneRoleBurst != 0)
			{
				return true;
			}
		}
		int num = 0;
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (!teamItem.IsDead())
			{
				num++;
			}
		}
		return num > 1;
	}

	public void RefreshLinkButton(ENewLinkStatus state)
	{
		if (state == ENewLinkStatus.None)
		{
			SetVisible(visibility: false);
			return;
		}
		SetVisible(visibility: true);
		if (!CheckAliveRoles())
		{
			SetLinkButtonState(ELinkButtonState.Forbid);
			return;
		}
		switch (state)
		{
		case ENewLinkStatus.Lock:
			SetLinkButtonState(ELinkButtonState.Lock);
			break;
		case ENewLinkStatus.Active:
			if ((float)Score != MaxScore)
			{
				SetLinkButtonState(ELinkButtonState.Normal);
			}
			else
			{
				SetLinkButtonState(ELinkButtonState.Full);
			}
			break;
		case ENewLinkStatus.Ready:
			SetLinkButtonState(ELinkButtonState.Full);
			break;
		case ENewLinkStatus.Burst:
			SetLinkButtonState(ELinkButtonState.Burst);
			break;
		}
	}

	public void SetLinkButtonState(ELinkButtonState state)
	{
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		switch (state)
		{
		case ELinkButtonState.Normal:
		{
			UUIItem? pointItem6 = PointItem;
			if (pointItem6 != null)
			{
				pointItem6.SetUIActive(true);
			}
			UUINiagara? scoreUiNiagara8 = ScoreUiNiagara;
			if (scoreUiNiagara8 != null)
			{
				((UUIItem)scoreUiNiagara8).SetUIActive(true);
			}
			UUINiagara? readyUiNiagara5 = ReadyUiNiagara;
			if (readyUiNiagara5 != null)
			{
				((UUIItem)readyUiNiagara5).SetUIActive(false);
			}
			UUIItem? forbidItem5 = ForbidItem;
			if (forbidItem5 != null)
			{
				forbidItem5.SetUIActive(false);
			}
			UUIItem? lockItem5 = LockItem;
			if (lockItem5 != null)
			{
				lockItem5.SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara9 = ScoreUiNiagara;
			if (scoreUiNiagara9 != null)
			{
				((UUIItem)scoreUiNiagara9).SetAlpha(1f);
			}
			UUIItem? pointItem7 = PointItem;
			if (pointItem7 != null)
			{
				pointItem7.SetAlpha(1f);
			}
			UUITexture? icon5 = Icon;
			if (icon5 != null)
			{
				((UUIItem)icon5).SetAlpha(1f);
			}
			UUITexture? iconBg5 = IconBg;
			if (iconBg5 != null)
			{
				((UUIItem)iconBg5).SetColor(FColor.White);
			}
			break;
		}
		case ELinkButtonState.Full:
		{
			UUIItem? pointItem4 = PointItem;
			if (pointItem4 != null)
			{
				pointItem4.SetUIActive(true);
			}
			UUINiagara? scoreUiNiagara4 = ScoreUiNiagara;
			if (scoreUiNiagara4 != null)
			{
				((UUIItem)scoreUiNiagara4).SetUIActive(true);
			}
			UUINiagara? readyUiNiagara3 = ReadyUiNiagara;
			if (readyUiNiagara3 != null)
			{
				((UUIItem)readyUiNiagara3).SetUIActive(true);
			}
			UUIItem? forbidItem3 = ForbidItem;
			if (forbidItem3 != null)
			{
				forbidItem3.SetUIActive(false);
			}
			UUIItem? lockItem3 = LockItem;
			if (lockItem3 != null)
			{
				lockItem3.SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara5 = ScoreUiNiagara;
			if (scoreUiNiagara5 != null)
			{
				((UUIItem)scoreUiNiagara5).SetAlpha(1f);
			}
			UUITexture? icon3 = Icon;
			if (icon3 != null)
			{
				((UUIItem)icon3).SetAlpha(1f);
			}
			UUITexture? iconBg3 = IconBg;
			if (iconBg3 != null)
			{
				((UUIItem)iconBg3).SetColor(FColor.White);
			}
			break;
		}
		case ELinkButtonState.Burst:
		{
			UUIItem? pointItem5 = PointItem;
			if (pointItem5 != null)
			{
				pointItem5.SetUIActive(true);
			}
			UUINiagara? scoreUiNiagara6 = ScoreUiNiagara;
			if (scoreUiNiagara6 != null)
			{
				((UUIItem)scoreUiNiagara6).SetUIActive(true);
			}
			UUINiagara? readyUiNiagara4 = ReadyUiNiagara;
			if (readyUiNiagara4 != null)
			{
				((UUIItem)readyUiNiagara4).SetUIActive(false);
			}
			UUIItem? forbidItem4 = ForbidItem;
			if (forbidItem4 != null)
			{
				forbidItem4.SetUIActive(false);
			}
			UUIItem? lockItem4 = LockItem;
			if (lockItem4 != null)
			{
				lockItem4.SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara7 = ScoreUiNiagara;
			if (scoreUiNiagara7 != null)
			{
				((UUIItem)scoreUiNiagara7).SetAlpha(1f);
			}
			UUITexture? icon4 = Icon;
			if (icon4 != null)
			{
				((UUIItem)icon4).SetAlpha(1f);
			}
			UUITexture? iconBg4 = IconBg;
			if (iconBg4 != null)
			{
				((UUIItem)iconBg4).SetColor(FColor.White);
			}
			break;
		}
		case ELinkButtonState.Forbid:
		{
			UUIItem? pointItem2 = PointItem;
			if (pointItem2 != null)
			{
				pointItem2.SetUIActive(true);
			}
			UUINiagara? scoreUiNiagara2 = ScoreUiNiagara;
			if (scoreUiNiagara2 != null)
			{
				((UUIItem)scoreUiNiagara2).SetUIActive(true);
			}
			UUINiagara? readyUiNiagara2 = ReadyUiNiagara;
			if (readyUiNiagara2 != null)
			{
				((UUIItem)readyUiNiagara2).SetUIActive(false);
			}
			UUIItem? forbidItem2 = ForbidItem;
			if (forbidItem2 != null)
			{
				forbidItem2.SetUIActive(true);
			}
			UUIItem? lockItem2 = LockItem;
			if (lockItem2 != null)
			{
				lockItem2.SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara3 = ScoreUiNiagara;
			if (scoreUiNiagara3 != null)
			{
				((UUIItem)scoreUiNiagara3).SetAlpha(0.5f);
			}
			UUIItem? pointItem3 = PointItem;
			if (pointItem3 != null)
			{
				pointItem3.SetAlpha(0.5f);
			}
			UUITexture? icon2 = Icon;
			if (icon2 != null)
			{
				((UUIItem)icon2).SetAlpha(0.3f);
			}
			UUITexture? iconBg2 = IconBg;
			if (iconBg2 != null)
			{
				((UUIItem)iconBg2).SetColor(FColor.Transparent);
			}
			break;
		}
		case ELinkButtonState.Lock:
		{
			UUIItem? pointItem = PointItem;
			if (pointItem != null)
			{
				pointItem.SetUIActive(false);
			}
			UUINiagara? scoreUiNiagara = ScoreUiNiagara;
			if (scoreUiNiagara != null)
			{
				((UUIItem)scoreUiNiagara).SetUIActive(false);
			}
			UUINiagara? readyUiNiagara = ReadyUiNiagara;
			if (readyUiNiagara != null)
			{
				((UUIItem)readyUiNiagara).SetUIActive(false);
			}
			UUIItem? forbidItem = ForbidItem;
			if (forbidItem != null)
			{
				forbidItem.SetUIActive(false);
			}
			UUIItem? lockItem = LockItem;
			if (lockItem != null)
			{
				lockItem.SetUIActive(true);
			}
			UUITexture? icon = Icon;
			if (icon != null)
			{
				((UUIItem)icon).SetAlpha(0.3f);
			}
			UUITexture? iconBg = IconBg;
			if (iconBg != null)
			{
				((UUIItem)iconBg).SetColor(FColor.Transparent);
			}
			break;
		}
		}
	}

	protected override void OnShowBattleChildView()
	{
	}

	public string? GetResourceId()
	{
		BattleLinkModel instance = BattleLinkModel.Instance;
		if (instance.CheckInNewBattleLink())
		{
			return "UiItem_RogueScoreE";
		}
		if (instance.CheckInSpecialBattleLink())
		{
			string specialLinkEnergyButton = instance.GetSpecialLinkEnergyButton();
			if (!string.IsNullOrEmpty(specialLinkEnergyButton))
			{
				return specialLinkEnergyButton;
			}
			return "UiItem_FightLinkBurst";
		}
		return null;
	}
}
