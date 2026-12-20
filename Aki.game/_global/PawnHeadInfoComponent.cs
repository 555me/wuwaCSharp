using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PawnHeadInfoComponent : EntityComponent, INpcIconFunction
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateIconComponent_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PawnHeadInfoComponent _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PawnHeadInfoComponent pawnHeadInfoComponent = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = pawnHeadInfoComponent.CreateIconComponentImp().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateIconComponent_003Ed__39>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)pawnHeadInfoComponent.DisActiveBattleView);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateIconComponentImp_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public PawnHeadInfoComponent _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PawnHeadInfoComponent pawnHeadInfoComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PawnHeadInfoComponent pawnHeadInfoComponent2 = _003C_003E4__this;
					int pbDataId = ((EntityComponent)pawnHeadInfoComponent).Entity.GetComponent<CreatureDataComponent>().GetPbDataId();
					NpcIconComponent newIconComp = new NpcIconComponent(pawnHeadInfoComponent);
					pawnHeadInfoComponent.CreatingIconComponent = newIconComp;
					newIconComp.SetEntityPbDataId(pbDataId);
					newIconComp.RegisterNpcIconCreateCallback(() =>
					{
						pawnHeadInfoComponent2.CreatingIconComponent = null;
						pawnHeadInfoComponent2.IconComponent = newIconComp;
					});
					val = newIconComp.AddNpcIconAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateIconComponentImp_003Ed__40>(ref val, ref this);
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
				if (pawnHeadInfoComponent.IconCompCreatedPromise == null)
				{
					result = false;
				}
				else
				{
					pawnHeadInfoComponent.InitNpcIcon();
					pawnHeadInfoComponent.IconCompCreatedPromise.SetResult();
					result = true;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CRefreshNpcQuest_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int? markId;

		public PawnHeadInfoComponent _003C_003E4__this;

		private Nullable _003CtaskMaskConfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PawnHeadInfoComponent pawnHeadInfoComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d7;
				}
				if (markId.HasValue)
				{
					_003CtaskMaskConfig_003E5__2 = MapConfig.Instance.GetTaskMarkConfig(markId.Value);
					ref Nullable reference = ref _003CtaskMaskConfig_003E5__2;
					object obj;
					if (!reference.HasValue)
					{
						obj = null;
					}
					else
					{
						TaskMark valueOrDefault = reference.GetValueOrDefault();
						obj = valueOrDefault.NpcTaskIcon;
					}
					if (!StringUtils.IsEmpty((string)obj))
					{
						pawnHeadInfoComponent.IsQuestIconInUse = true;
						if (pawnHeadInfoComponent.IconComponent == null)
						{
							pawnHeadInfoComponent.TryCreateIconComponent();
							UniTask promise = pawnHeadInfoComponent.IconCompCreatedPromise.Promise;
							val = promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshNpcQuest_003Ed__58>(ref val, ref this);
								return;
							}
							goto IL_00d7;
						}
						goto IL_00de;
					}
					_003CtaskMaskConfig_003E5__2 = null;
				}
				pawnHeadInfoComponent.IsQuestIconInUse = false;
				pawnHeadInfoComponent.SetCharacterFunctionIcon();
				goto end_IL_000e;
				IL_00de:
				pawnHeadInfoComponent.SetCharacterQuestIcon(_003CtaskMaskConfig_003E5__2.Value);
				goto end_IL_000e;
				IL_00d7:
				val.GetResult();
				goto IL_00de;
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
	private struct _003CSetDialogueText_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PawnHeadInfoComponent _003C_003E4__this;

		public string text;

		public float removeSeconds;

		public bool redDot;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PawnHeadInfoComponent pawnHeadInfoComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (pawnHeadInfoComponent.IconComponent != null)
					{
						goto IL_0083;
					}
					pawnHeadInfoComponent.TryCreateIconComponent();
					UniTask promise = pawnHeadInfoComponent.IconCompCreatedPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetDialogueText_003Ed__61>(ref val, ref this);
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
				goto IL_0083;
				IL_0083:
				string text = PlotModel.Instance.PlotTextReplacer.Replace(this.text, needClear: true) ?? "";
				pawnHeadInfoComponent.IconComponent?.SetDialogueText(text, removeSeconds, redDot);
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
	private struct _003CUpdatePlayerInfoIcon_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool active;

		public PawnHeadInfoComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PawnHeadInfoComponent pawnHeadInfoComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c2;
				}
				if (active)
				{
					pawnHeadInfoComponent.TryCreateIconComponent();
					UniTask promise = pawnHeadInfoComponent.IconCompCreatedPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdatePlayerInfoIcon_003Ed__84>(ref val, ref this);
						return;
					}
					goto IL_00c2;
				}
				pawnHeadInfoComponent.IconComponent?.SetPlayerInfoIconState(bState: false);
				pawnHeadInfoComponent.IconComponent?.SetNameTextState(bState: true);
				pawnHeadInfoComponent.IconComponent?.SetHeadInfoNameState(pawnHeadInfoComponent.IsShowNameInfo());
				goto end_IL_000e;
				IL_00c2:
				val.GetResult();
				int playerId = pawnHeadInfoComponent.ActorComp.CreatureData.GetPlayerId();
				OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(playerId);
				int playerInfoIconLimitDistance = NpcIconConfig.Instance.GetPlayerInfoIconLimitDistance();
				string characterName = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_PlayerName_Text", (string)null), new string[1] { currentTeamListById.Name });
				string playerInfoIcon = playerInfoIconPaths[currentTeamListById.PlayerNumber - 1];
				if (pawnHeadInfoComponent.IconComponent != null)
				{
					pawnHeadInfoComponent.IconComponent.SetPlayerInfoIcon(playerInfoIcon);
					pawnHeadInfoComponent.IconComponent.SetCharacterName(characterName);
					pawnHeadInfoComponent.IconComponent.SetupCheckRange(playerInfoIconLimitDistance * playerInfoIconLimitDistance);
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

	private const int CHECK_QUEST_ICON_INTERVAL = 1000;

	private const int DESTROY_ICON_COMP_TIME = 6000;

	private const int MAX_ICON_COMP_DISTANCE = 3000;

	private const string PLAYER_INFO_DECORATOR_KEY = "PrefabTextItem_PlayerName_Text";

	[StaticVariableRuleIgnore]
	private static readonly string[] playerInfoIconPaths = new string[3] { "/Game/Aki/UI/UIResources/Common/Atlas/SP_Common1P.SP_Common1P", "/Game/Aki/UI/UIResources/Common/Atlas/SP_Common2P.SP_Common2P", "/Game/Aki/UI/UIResources/Common/Atlas/SP_Common3P.SP_Common3P" };

	private BaseActorComponent? ActorComp;

	private PawnInfoManageComponent? PawnInfoManageComp;

	private PawnPerceptionComponent? PawnPerceptionComp;

	private PawnInteractNewComponent? PawnInteractComp;

	private Vector? SelfLocationVector;

	private NpcIconComponent? IconComponent;

	private NpcIconComponent? CreatingIconComponent;

	private CustomPromise? IconCompCreatedPromise;

	private PlayerPerceptionEvent? PlayerNearbyEvent;

	private bool AutoDestroyCheck = true;

	private float DestroyIconCompCountDown;

	private bool IsFixBornFinish;

	private bool IsPendingCreateBeforeFixBorn;

	private bool IsQuestIconInUse;

	protected bool IsDialogIconInUse;

	protected float DialogWorldScale3D = 0.5f;

	private bool IsHeadNameInUse;

	private bool IsPlayerInfoInUse;

	private readonly bool InternalIsShowQuestInfo;

	private bool IsShowNameOnHead;

	private readonly HashSet<EHeadInfoHiddenReason> HeadInfoHiddenReasons = new HashSet<EHeadInfoHiddenReason>();

	private float TickTime;

	private bool IsNeedTickCheckQuestIcon;

	private bool PendingInteractionSpotVisible;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(BaseActorComponent),
		typeof(CreatureDataComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedEntityWasRecentlyRenderedOnScreenChangeInternal => true;

	protected override bool OnStart()
	{
		PawnInfoManageComp = ((EntityComponent)this).Entity.GetComponent<PawnInfoManageComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		PawnPerceptionComp = ((EntityComponent)this).Entity.GetComponent<PawnPerceptionComponent>();
		PawnInteractComp = ((EntityComponent)this).Entity.GetComponent<PawnInteractNewComponent>();
		SelfLocationVector = Vector.Create();
		InitBaseInfo();
		if (ActorComp is CharacterActorComponent characterActorComponent)
		{
			EventSystem.Instance.AddWithTarget<int>(((EntityComponent)this).Entity, EEventName.CharBornFinished, OnCharBornFinished);
			if (ActorComp.CreatureData.IsRole() && !characterActorComponent.IsRoleAndCtrlByMe)
			{
				EventSystem.Instance.Add(EEventName.RefreshPlayerInfoVisible, (Action)RefreshPlayerInfoState);
				EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged));
			}
		}
		else
		{
			IsFixBornFinish = true;
			InitHeadIcon();
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnAddDynamicOption, UpdateQuestIcon);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnRemoveDynamicOption, UpdateQuestIcon);
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnUpdateQuestIcon);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnInteractionSpotStateChange, (Delegate)new Action<bool>(UpdateInteractionSpotVisible));
		EventSystem.Instance.Add<string, string>(EEventName.TextLanguageChange, OnTextLanguageChange);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnEntityNameChanged, ResetCharacterInfo);
		return true;
	}

	private void InitBaseInfo()
	{
		CreatureDataComponent creatureData = ActorComp.CreatureData;
		if (creatureData != null)
		{
			BaseInfoComponent baseInfo = creatureData.GetBaseInfo();
			IsShowNameOnHead = ((baseInfo != null) ? baseInfo.IsShowNameOnHead : ((bool?)null)) == true;
		}
	}

	private void OnCharBornFinished(int _)
	{
		EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)this).Entity, EEventName.CharBornFinished, OnCharBornFinished);
		IsFixBornFinish = true;
		InitHeadIcon();
	}

	private void InitHeadIcon()
	{
		bool isPendingCreateBeforeFixBorn = IsPendingCreateBeforeFixBorn;
		IsPendingCreateBeforeFixBorn = false;
		RefreshPlayerInfoState();
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		BaseInfoComponent? obj = component?.GetBaseInfo();
		if (obj != null && obj.HeadInfo.HasValue)
		{
			AutoDestroyCheck = false;
			TryCreateIconComponent();
			return;
		}
		string text = component?.GetEntityTidName();
		if (IsShowNameOnHead && !string.IsNullOrEmpty(text) && PublicUtil.Instance.GetConfigTextByKey(text) != "")
		{
			int num = Math.Max(NpcIconConfig.Instance.GetNpcIconHeadInfoLimitMaxDistance(), 3000);
			int num2 = num + 500;
			uint gameBudgetManagedToken = ((EntityComponent)this).Entity.GameBudgetManagedToken;
			PlayerNearbyEvent = EnvironmentalPerceptionController.Instance.CreatePlayerPerceptionEvent();
			PlayerNearbyEvent.Init(num, gameBudgetManagedToken, () =>
			{
				IsHeadNameInUse = true;
				TryCreateIconComponent();
			}, () =>
			{
				IsHeadNameInUse = false;
			}, DestroyPlayerNearbyEvent, null, num2);
			if (gameBudgetManagedToken != 0)
			{
				UKuroPerceptionInterface.MarkElementDisable(gameBudgetManagedToken, !((EntityComponent)this).Entity.Active);
			}
		}
		else if (isPendingCreateBeforeFixBorn)
		{
			TryCreateIconComponent();
		}
	}

	protected void DestroyPlayerNearbyEvent()
	{
		if (PlayerNearbyEvent != null)
		{
			EnvironmentalPerceptionController.Instance.DestroyPlayerPerceptionEvent(PlayerNearbyEvent);
			PlayerNearbyEvent = null;
		}
	}

	private void TryCreateIconComponent()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (IconCompCreatedPromise == null)
		{
			IconCompCreatedPromise = new CustomPromise();
			if (!IsFixBornFinish)
			{
				IsPendingCreateBeforeFixBorn = true;
			}
			else
			{
				CreateIconComponent();
			}
		}
	}

	protected void TryDestroyIconComponent(float delta)
	{
		if (!AutoDestroyCheck)
		{
			return;
		}
		if (IconComponent == null)
		{
			DestroyIconCompCountDown = 0f;
			return;
		}
		if (IsHeadNameInUse)
		{
			DestroyIconCompCountDown = 0f;
			return;
		}
		if (IsQuestIconInUse || IconComponent.IsHeadIconActive())
		{
			DestroyIconCompCountDown = 0f;
			return;
		}
		if (IsPlayerInfoInUse)
		{
			DestroyIconCompCountDown = 0f;
			return;
		}
		if (IconComponent.IsDialogueTextActive())
		{
			DestroyIconCompCountDown = 0f;
			return;
		}
		DestroyIconCompCountDown += delta;
		if (DestroyIconCompCountDown >= 6000f)
		{
			DestroyIconComponent();
		}
	}

	protected void DestroyIconComponent()
	{
		if (IconCompCreatedPromise != null)
		{
			if (IconCompCreatedPromise.IsPending)
			{
				IconCompCreatedPromise.SetResult();
			}
			if (CreatingIconComponent != null)
			{
				CreatingIconComponent.Destroy();
				CreatingIconComponent = null;
			}
			IconCompCreatedPromise = null;
			IconComponent?.Destroy();
			IconComponent = null;
			((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId();
			EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)DisActiveBattleView);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateIconComponent_003Ed__39))]
	private UniTask CreateIconComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateIconComponent_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateIconComponent_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateIconComponentImp_003Ed__40))]
	private UniTask<bool> CreateIconComponentImp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateIconComponentImp_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateIconComponentImp_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnEnd()
	{
		DestroyIconComponent();
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBornFinished, (Delegate)new Action<int>(OnCharBornFinished)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBornFinished, (Delegate)new Action<int>(OnCharBornFinished));
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnAddDynamicOption, UpdateQuestIcon))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnAddDynamicOption, UpdateQuestIcon);
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnRemoveDynamicOption, UpdateQuestIcon))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnRemoveDynamicOption, UpdateQuestIcon);
		}
		if (EventSystem.Instance.Has(EEventName.RefreshPlayerInfoVisible, RefreshPlayerInfoState))
		{
			EventSystem.Instance.Remove(EEventName.RefreshPlayerInfoVisible, (Action)RefreshPlayerInfoState);
		}
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnCharacterMorphTypeChanged, (Delegate)new Action<Entity, EMorphType, EMorphType>(OnCharacterMorphTypeChanged));
		}
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnUpdateQuestIcon));
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)this).Entity, EEventName.OnInteractionSpotStateChange, (Delegate)new Action<bool>(UpdateInteractionSpotVisible)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnInteractionSpotStateChange, (Delegate)new Action<bool>(UpdateInteractionSpotVisible));
		}
		if (EventSystem.Instance.Has(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnTextLanguageChange)))
		{
			EventSystem.Instance.Remove(EEventName.TextLanguageChange, (Delegate)new Action<string, string>(OnTextLanguageChange));
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.OnEntityNameChanged, ResetCharacterInfo))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnEntityNameChanged, ResetCharacterInfo);
		}
		return true;
	}

	public override void OnEntityWasRecentlyRenderedOnScreenChange(bool wasRecentlyRenderedOnScreen)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GetEntityType() == 5 && (!(ActorComp is SceneItemActorComponent { PrefabRadius: not 0f } sceneItemActorComponent) || sceneItemActorComponent.CurLevelPrefabShowActor is AEffectSystemActor))
		{
			IconComponent?.OnNpcWasRecentlyRenderedOnScreenChange(wasRecentlyRenderedOnScreen: true);
		}
		else
		{
			IconComponent?.OnNpcWasRecentlyRenderedOnScreenChange(wasRecentlyRenderedOnScreen);
		}
	}

	private void InitNpcIcon()
	{
		SetCharacterIconLocation();
		UpdateQuestIcon();
		ResetCharacterInfo();
		IconComponent?.SetInteractionSpotVisible(PendingInteractionSpotVisible);
	}

	protected void SetCharacterIconLocation()
	{
		IconComponent?.SetCharacterIconLocation();
	}

	private void ResetCharacterInfo()
	{
		TryCreateIconComponent();
		PawnInfoManageComp?.UpdateNameAndHeadInfo();
		SetCharacterName();
		SetCharacterSecondName();
		SetCharacterFunctionIcon();
	}

	private void SetCharacterName()
	{
		IconComponent?.SetCharacterName(PawnInfoManageComp?.PawnName);
	}

	protected void SetCharacterSecondName()
	{
		IconComponent?.SetCharacterSecondName(PawnInfoManageComp?.SecondName);
	}

	protected void SetCharacterFunctionIcon()
	{
		if (!IsQuestIconInUse)
		{
			IconComponent?.SetCharacterFunctionIcon(PawnInfoManageComp?.FunctionIcon);
		}
	}

	protected void SetCharacterQuestIcon(TaskMark mark)
	{
		if (IsQuestIconInUse && IconComponent != null)
		{
			IconComponent.SetNpcQuest(mark.NpcTaskIcon);
			IconComponent.MaxShowQuestDisSquared = mark.IconDistant;
		}
	}

	protected override void OnEnable()
	{
		IconComponent?.SetHeadItemState(bState: true);
	}

	protected override void OnDisable(string reason)
	{
		IconComponent?.SetHeadItemState(bState: false);
	}

	private EEntityType GetEntityType()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetEntityType();
	}

	private void OnTextLanguageChange(string oldLang, string newLang)
	{
		SetCharacterName();
		SetCharacterSecondName();
	}

	private void DisActiveBattleView()
	{
		IconComponent?.SetRootItemState(bState: false);
	}

	protected override void OnTick(float deltaTime)
	{
		((EntityComponent)this).OnTick(deltaTime);
		if (IsNeedTickCheckQuestIcon)
		{
			TickTime += deltaTime;
			if (TickTime > 1000f)
			{
				TickTime -= 1000f;
				UpdateQuestIcon();
			}
		}
		TryDestroyIconComponent(deltaTime);
	}

	private void OnUpdateQuestIcon(int id, QuestState status, EQuestStatusUpdateReason _)
	{
		UpdateQuestIcon();
	}

	private void UpdateQuestIcon()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		PawnInteractController pawnInteractController = PawnInteractComp?.GetInteractController();
		if (pawnInteractController == null || pawnInteractController.QuestOptionList.Count == 0)
		{
			RefreshNpcQuest();
			return;
		}
		bool flag = false;
		foreach (CommonInteractOption questOption in pawnInteractController.QuestOptionList)
		{
			if (questOption.Context == null)
			{
				continue;
			}
			int? questMarkIdByContext = GetQuestMarkIdByContext(questOption.Context);
			if (questMarkIdByContext.HasValue)
			{
				if (LevelGeneralController.Instance.CheckConditionNew(((IInteractOption)questOption).Condition, ActorComp.Owner))
				{
					RefreshNpcQuest(questMarkIdByContext.Value);
					IsNeedTickCheckQuestIcon = false;
					return;
				}
				flag = true;
			}
		}
		if (flag)
		{
			IsNeedTickCheckQuestIcon = true;
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshNpcQuest_003Ed__58))]
	private UniTask RefreshNpcQuest(int? markId = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshNpcQuest_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.markId = markId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshNpcQuest_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int? GetQuestMarkIdByContext(GeneralContext context)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Invalid comparison between Unknown and I4
		int? result = null;
		switch (context.Type)
		{
		case EGeneralContextType.Quest:
		{
			QuestContext questContext = context as QuestContext;
			Quest quest2 = QuestNewModel.Instance.GetQuest(questContext.QuestId);
			if (quest2 != null && quest2.HideAcceptQuestMark != true)
			{
				result = quest2.QuestMarkId;
			}
			break;
		}
		case EGeneralContextType.GeneralLogicTree:
		{
			GeneralLogicTreeContext generalLogicTreeContext = context as GeneralLogicTreeContext;
			BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId);
			if (behaviorTree == null || (int)behaviorTree.BtType != 1)
			{
				break;
			}
			Quest quest = QuestNewModel.Instance.GetQuest(generalLogicTreeContext.TreeConfigId);
			if (quest != null && (int)quest.Type == 4)
			{
				BehaviorNodeBase node = behaviorTree.GetNode(generalLogicTreeContext.NodeId);
				if (node != null && node.ContainTag(EBehaviorTreeTag.CanShow))
				{
					result = behaviorTree.GetTrackIconId();
				}
			}
			break;
		}
		}
		return result;
	}

	private void UpdateInteractionSpotVisible(bool isVisible)
	{
		if (IconComponent != null)
		{
			IconComponent.SetInteractionSpotVisible(isVisible);
		}
		else
		{
			PendingInteractionSpotVisible = isVisible;
		}
	}

	[AsyncStateMachine(typeof(_003CSetDialogueText_003Ed__61))]
	public UniTask SetDialogueText(string text, float removeSeconds = -1f, bool redDot = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSetDialogueText_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.text = text;
		obj.removeSeconds = removeSeconds;
		obj.redDot = redDot;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetDialogueText_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateDialogUseState(bool value)
	{
		IsDialogIconInUse = value;
	}

	public void UpdateDialogScale(float newScale)
	{
		if (!(newScale <= 0f) && DialogWorldScale3D != newScale)
		{
			DialogWorldScale3D = newScale;
			IconComponent?.UpdateDialogWorldScale();
		}
	}

	public float GetDialogWorldScale3D()
	{
		return DialogWorldScale3D;
	}

	public void HideDialogueText()
	{
		IconComponent?.HideDialogueText();
	}

	public Vector GetSelfLocation()
	{
		return ActorComp.ActorLocationProxy;
	}

	public UPrimitiveComponent? GetAttachToMeshComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GetEntityType() == 5)
		{
			RoadNetworkNavigationComponent component = ((EntityComponent)this).Entity.GetComponent<RoadNetworkNavigationComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				return (UPrimitiveComponent?)(object)component.GetSkeletalMeshComponent();
			}
			return (UPrimitiveComponent?)(object)(ActorComp as SceneItemActorComponent).GetStaticMeshComponent();
		}
		return (UPrimitiveComponent?)(object)ActorComp.SkeletalMesh;
	}

	public string GetAttachToSocketName()
	{
		return PawnInfoManageComp?.GetHeadStateSocketName() ?? NpcIconConfig.Instance.GetNpcIconSocketName();
	}

	public void GetAttachToLocation(Vector outVec)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp is BaseCharacterComponent baseCharacterComponent)
		{
			FVectorDouble val = ((USceneComponent)baseCharacterComponent.SkeletalMesh).D_K2_GetComponentLocation();
			outVec.Set(val.X, val.Y, val.Z + (double)(2f * baseCharacterComponent.HalfHeight));
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("RootLocation", outVec);
			buffer[2] = ("ActorLocation", baseCharacterComponent.ActorLocationProxy);
			buffer[3] = ("MeshLocation", val);
			instance.Info((ELogModule)173, (ELogAuthor)51, "获取根头顶组件位置", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			USkeletalMeshComponent val2 = ActorComp.SkeletalMesh;
			if (ActorComp is SceneItemActorComponent sceneItemActorComponent && val2 == null)
			{
				ASkeletalMeshActor? interactionSkeletalMeshActor = sceneItemActorComponent.GetInteractionSkeletalMeshActor();
				val2 = ((interactionSkeletalMeshActor != null) ? interactionSkeletalMeshActor.SkeletalMeshComponent : null);
			}
			if (val2 != null)
			{
				FVectorDouble val3 = ((USceneComponent)val2).D_K2_GetComponentLocation();
				outVec.FromUeVector(ref val3);
			}
		}
	}

	public double GetAddOffsetZ()
	{
		return PawnInfoManageComp?.GetHeadStateOffset() ?? 0f;
	}

	public bool IsShowNameInfo()
	{
		return IsShowNameOnHead;
	}

	public bool IsShowPlayerInfo()
	{
		return IsPlayerInfoInUse;
	}

	public bool IsShowQuestInfo()
	{
		return InternalIsShowQuestInfo;
	}

	public bool IsDialogTextActive()
	{
		return IconComponent?.IsDialogueTextActive() ?? false;
	}

	public bool CanTick(float deltaTime)
	{
		if (IconComponent == null)
		{
			return false;
		}
		BaseActorComponent? actorComp = ActorComp;
		if ((actorComp == null || !actorComp.CreatureData.IsRole()) && PawnPerceptionComp == null)
		{
			return false;
		}
		if (!CanShowHeadItem())
		{
			IconComponent.SetRootItemState(bState: false);
			return false;
		}
		IconComponent.SetRootItemState(bState: true);
		return true;
	}

	public bool CanShowHeadItem()
	{
		if (HeadInfoHiddenReasons.Count > 0)
		{
			return false;
		}
		if (PlotModel.Instance.IsInHighLevelPlot())
		{
			return false;
		}
		if (!UiModel.Instance.IsInMainView)
		{
			return false;
		}
		if (!((EntityComponent)this).Entity.Active)
		{
			return false;
		}
		return true;
	}

	public bool IsInHeadItemShowRange(double disSquared, double maxShowRangeDisSquared, double minShowRangeDisSquared)
	{
		int? num = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId();
		ITrackData trackData = TrackModel.Instance.IsTargetTracking(num.GetValueOrDefault());
		if (trackData != null && trackData.TrackSource != ETrackSource.MapMark)
		{
			Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
			if (playerLocation != null)
			{
				SelfLocationVector.DeepCopy(GetSelfLocation());
				return Vector.DistSquared(playerLocation, SelfLocationVector) < (double?)(trackData.TrackHideDis * trackData.TrackHideDis * 100f * 100f);
			}
		}
		if (disSquared < maxShowRangeDisSquared)
		{
			return disSquared > minShowRangeDisSquared;
		}
		return false;
	}

	public bool TryGetHeadStateFollowData(HeadStateFollowData outData)
	{
		return ((UiManager.Instance.GetViewByName(EUiViewName.BattleView) as BattleView)?.Proxy.HeadStatePanel)?.TryGetFollowData(((ObjectBase)((EntityComponent)this).Entity).Id, outData) ?? false;
	}

	public bool GetRootItemState()
	{
		return IconComponent?.GetRootItemState() ?? false;
	}

	public void EnableHeadInfo(bool enable, EHeadInfoHiddenReason reason)
	{
		if (enable)
		{
			HeadInfoHiddenReasons.Remove(reason);
		}
		else
		{
			HeadInfoHiddenReasons.Add(reason);
		}
	}

	public bool CanShowPlayerInfo()
	{
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.CreatureData.IsRole())
		{
			return false;
		}
		if (!GameModeModel.Instance.IsMulti)
		{
			return false;
		}
		int playerId = ActorComp.CreatureData.GetPlayerId();
		if (PlayerInfoModel.Instance.GetId() == playerId)
		{
			return false;
		}
		if (OnlineModel.Instance.GetCurrentTeamListById(playerId) == null)
		{
			return false;
		}
		return true;
	}

	public void RefreshPlayerInfoState()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.ShowOtherName);
		bool flag = currentValue.HasValue && currentValue.GetValueOrDefault() > 0 && CanShowPlayerInfo();
		if (IsPlayerInfoInUse != flag)
		{
			IsPlayerInfoInUse = flag;
			UpdatePlayerInfoIcon(flag);
		}
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType newMorphType, EMorphType oldMorphType)
	{
		SetCharacterIconLocation();
	}

	[AsyncStateMachine(typeof(_003CUpdatePlayerInfoIcon_003Ed__84))]
	protected UniTask UpdatePlayerInfoIcon(bool active)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdatePlayerInfoIcon_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.active = active;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdatePlayerInfoIcon_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PawnHeadInfoComponent pawnHeadInfoComponent = (PawnHeadInfoComponent)(object)componentTemplate;
		if (pawnHeadInfoComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.PawnInfoManageComp == null)
		{
			PawnInfoManageComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnInfoManageComp), "PawnInfoManageComp"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.PawnPerceptionComp == null)
		{
			PawnPerceptionComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnPerceptionComp), "PawnPerceptionComp"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.PawnInteractComp == null)
		{
			PawnInteractComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnInteractComp), "PawnInteractComp"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.SelfLocationVector == null)
		{
			SelfLocationVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfLocationVector), "SelfLocationVector"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.IconComponent == null)
		{
			IconComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)IconComponent), "IconComponent"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.CreatingIconComponent == null)
		{
			CreatingIconComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatingIconComponent), "CreatingIconComponent"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.IconCompCreatedPromise == null)
		{
			IconCompCreatedPromise = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)IconCompCreatedPromise), "IconCompCreatedPromise"))
		{
			return false;
		}
		if (pawnHeadInfoComponent.PlayerNearbyEvent == null)
		{
			PlayerNearbyEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerNearbyEvent), "PlayerNearbyEvent"))
		{
			return false;
		}
		AutoDestroyCheck = pawnHeadInfoComponent.AutoDestroyCheck;
		DestroyIconCompCountDown = pawnHeadInfoComponent.DestroyIconCompCountDown;
		IsFixBornFinish = pawnHeadInfoComponent.IsFixBornFinish;
		IsPendingCreateBeforeFixBorn = pawnHeadInfoComponent.IsPendingCreateBeforeFixBorn;
		IsQuestIconInUse = pawnHeadInfoComponent.IsQuestIconInUse;
		IsDialogIconInUse = pawnHeadInfoComponent.IsDialogIconInUse;
		DialogWorldScale3D = pawnHeadInfoComponent.DialogWorldScale3D;
		IsHeadNameInUse = pawnHeadInfoComponent.IsHeadNameInUse;
		IsPlayerInfoInUse = pawnHeadInfoComponent.IsPlayerInfoInUse;
		IsShowNameOnHead = pawnHeadInfoComponent.IsShowNameOnHead;
		if (pawnHeadInfoComponent.HeadInfoHiddenReasons != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EHeadInfoHiddenReason>(HeadInfoHiddenReasons), "HeadInfoHiddenReasons"))
		{
			return false;
		}
		TickTime = pawnHeadInfoComponent.TickTime;
		IsNeedTickCheckQuestIcon = pawnHeadInfoComponent.IsNeedTickCheckQuestIcon;
		PendingInteractionSpotVisible = pawnHeadInfoComponent.PendingInteractionSpotVisible;
		return true;
	}
}
