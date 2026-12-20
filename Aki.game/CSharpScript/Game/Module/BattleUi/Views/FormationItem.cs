using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class FormationItem : BattleChildView
{
	private enum EChildType
	{
		FormationToggle,
		ChangeRoleCoolDownItem,
		ChangeRoleCoolDownBarTexture,
		ChangeRoleCoolDownText,
		CureItem,
		QTENiagara,
		ConcertoChangeItem,
		ConcertoChangeNiagara,
		ConcertoChangeText,
		RoleHeadTexture,
		HpItem,
		ShieldSprite,
		HpBarSprite,
		LowHpBarSprite,
		ConcertoItem,
		ElementTexture,
		ElementBarSprite,
		UltimateTag,
		AnimSelect,
		AnimSwitch,
		LinkItem,
		LinkNiagara,
		LinkExplosionNiagara,
		QTETongZouNiagara,
		ExtraContainer,
		DynamicNiagara,
		ClickTipEffect,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTrialComponent_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationItem formationItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					formationItem.TrialComponent = new FormationTrialItem();
					UniTask val = formationItem.TrialComponent.CreateByResourceIdAsync("UiItem_FigthRoleHeadTest", formationItem.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTrialComponent_003Ed__46>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationItem formationItem = _003C_003E4__this;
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
						goto IL_0115;
					}
					if (Info.Instance.IsInTouch())
					{
						goto IL_00c0;
					}
					formationItem.InitTweenAnim(18);
					formationItem.InitTweenAnim(19);
					UUIItem item = formationItem.GetItem(27);
					formationItem.KeyItem = new CombineKeyItem();
					val2 = formationItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__45>(ref val, ref this);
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
				formationItem.RefreshKeyItem();
				goto IL_00c0;
				IL_0115:
				val.GetResult();
				goto end_IL_000e;
				IL_00c0:
				val2 = formationItem.InitTrialComponent();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__45>(ref val, ref this);
					return;
				}
				goto IL_0115;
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

	private const int REFRESH_COOLDOWN_INTERVAL = 100;

	private const int CURE_DELAY = 1000;

	private const float LOW_HP_PERCENT = 0.2f;

	private const int LEVE_UP_TIME = 5000;

	public static readonly FColor ColorLock = new FColor((byte)130, (byte)130, (byte)130, byte.MaxValue);

	private readonly Dictionary<ERoleQteType, EChildType> QteTypeNiagaraMap = new Dictionary<ERoleQteType, EChildType>
	{
		[ERoleQteType.Normal] = EChildType.QTENiagara,
		[ERoleQteType.TongZou] = EChildType.QTETongZouNiagara
	};

	private Dictionary<int, List<ULGUIPlayTweenComponent>>? TweenAnimMap;

	public int PrefabIndex;

	public int PlayerId;

	public bool IsMyRole;

	public int RoleConfigId;

	public int RoleSkinId;

	public BattleUiRoleData? RoleData;

	public int? EntityId;

	public Nullable RoleConfig;

	public Nullable RoleSkinConfig;

	private readonly List<ITagTask> TagSignificantChangedTaskList = new List<ITagTask>();

	private double CoolDownEndTime;

	private double CoolDownTime;

	private double LastRefreshTextCoolDownTime;

	private TimerHandle? CureDelayTimerId;

	private EElementType? CurrentElementType;

	private Nullable CurrentElementInfo;

	private string CurrentSetUltimateColor = string.Empty;

	private bool IsConcertoResponseOpen;

	private TimerHandle? ConcertoChangeTimerId;

	private int ConcertoChangeEffectDelay;

	private CombineKeyItem? KeyItem;

	private FormationLevelUpItem? LevelUpComponent;

	private FormationTrialItem? TrialComponent;

	private FormationOnlineItem? RoleHeadOnlineComponent;

	private bool IsAssistRole;

	private bool QteNiagaraActive;

	private ERoleQteType CurrentQteNiagaraType;

	private bool SelectedNiagaraActive;

	private bool LinkActive;

	private bool IsInitLinkEffect;

	private bool RefreshCooldownExternalLock;

	private List<string>? InvisibleKeyList;

	private List<string> CacheInvisibleKeyList = new List<string>();

	private bool IsCombineKeyPress;

	private bool IsLock;

	private TimerHandle? RefreshKeyItemTimer;

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUINiagara));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUINiagara));
		num2++;
		span[num2] = (22, typeof(UUINiagara));
		num2++;
		span[num2] = (23, typeof(UUINiagara));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUINiagara));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((27, typeof(UUIItem)));
		}
	}

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		PrefabIndex = (int)param;
		ConcertoChangeEffectDelay = BattleUiModel.Instance.ConcertoChangeEffectDelay;
		((UUIItem)GetTexture(9)).SetUIActive(false);
		AddEvents();
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__45))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitTrialComponent_003Ed__46))]
	private UniTask InitTrialComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTrialComponent_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTrialComponent_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetItem()
	{
		ClearData();
		SetActive(visibility: false);
	}

	public void Refresh(int playerId, int roleConfigId, int roleSkinId, BattleUiRoleData? roleData)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		ClearData();
		PlayerId = playerId;
		IsMyRole = playerId == PlayerInfoModel.Instance.GetId();
		RoleData = roleData;
		if (RoleConfigId != roleConfigId || RoleSkinId != roleSkinId)
		{
			RoleConfigId = roleConfigId;
			RoleSkinId = roleSkinId;
			RoleConfig = CSharpScript.Game.Module.RoleUi.RoleConfig.Instance.GetRoleConfig(RoleConfigId);
			RoleInfo value = RoleConfig.Value;
			if (value.RoleType == 1)
			{
				RoleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(RoleSkinId);
			}
			else
			{
				RoleSkinConfig = null;
			}
			RefreshRoleHead();
			RefreshRoleName();
		}
		RefreshOnlineItem();
		RefreshKeyItem();
		WorldEntity worldEntity = roleData?.EntityHandle?.Entity;
		if (worldEntity == null || !((Entity)worldEntity).IsInit)
		{
			RefreshRoleHealthPercent();
			GetItem(14).SetUIActive(false);
			((UUIItem)GetSprite(17)).SetUIActive(false);
			SetActive(visibility: true);
			return;
		}
		EntityId = ((ObjectBase)worldEntity).Id;
		IsAssistRole = RoleData?.GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.辅战QTE状态"]) ?? false;
		bool uIActive = RoleData?.GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.编队头像.可切换特效"]) ?? false;
		GetItem(26).SetUIActive(uIActive);
		AddEntityEvents((Entity)(object)worldEntity);
		RefreshRoleHealthPercent();
		RefreshFormationConcertoItem();
		RefreshSuperSkillVisible();
		RefreshUltimateColor();
		RefreshChangeCoolDown();
		RefreshQteActive();
		RefreshLinkEffect();
		RefreshIsAssist();
		RefreshTeamDisplayMode();
		SetActive(visibility: true);
	}

	public void ClearData()
	{
		WorldEntity worldEntity = RoleData?.EntityHandle?.Entity;
		if (worldEntity == null && EntityId.HasValue)
		{
			worldEntity = CharacterModel.Instance.GetHandle(EntityId.Value)?.Entity;
		}
		RemoveEntityEvents((Entity?)(object)worldEntity);
		RoleData = null;
		EntityId = null;
		PlayerId = 0;
		IsMyRole = false;
		RoleConfigId = 0;
		RoleConfig = null;
	}

	private void AddEvents()
	{
		GetExtendToggle(0).OnPointDownCallBack.Bind((Action<EToggleState>)OnFormationTogglePointDown);
		EventSystem.Instance.Add<int>(EEventName.BattleUiElementEnergyChanged, OnElementEnergyChanged);
		EventSystem.Instance.Add<int>(EEventName.BattleUiEnergyChanged, OnEnergyChanged);
		EventSystem.Instance.Add<int>(EEventName.BattleUiRoleHeadChanged, OnRoleHeadChanged);
		EventSystem.Instance.Add<int, int, bool>(EEventName.BattleUiElementHideTagChanged, OnElementHideTagChanged);
		EventSystem.Instance.Add<int>(EEventName.BattleUiHealthChanged, OnHealthChanged);
		EventSystem.Instance.Add<int>(EEventName.BattleUiShieldChanged, OnShieldChanged);
		EventSystem.Instance.Add<int, int, bool>(EEventName.BattleUiQteEnableTagChanged, OnQteEnableTagChanged);
		EventSystem.Instance.Add<int, int, bool>(EEventName.BattleUiDeadTagChanged, OnBattleUiDeadTagChanged);
		EventSystem.Instance.Add<int, int, bool>(EEventName.BattleUiQteCdTagChanged, OnBattleUiQteCdTagChanged);
		EventSystem.Instance.Add<int, bool>(EEventName.CharInQteChanged, OnCharInQteChanged);
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Add<ELinkStatus>(EEventName.OnBattleLinkStatusChanged, OnBattleLinkStatusChanged);
		EventSystem.Instance.Add<ETeamDisplayModeInSkillOp>(EEventName.TeamDisplayModeChanged, OnTeamDisplayModeChanged);
	}

	private void RemoveEvents()
	{
		((FScriptDelegate)GetExtendToggle(0).OnPointDownCallBack).Unbind();
		EventSystem.Instance.Remove(EEventName.BattleUiElementEnergyChanged, (Delegate)new Action<int>(OnElementEnergyChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiEnergyChanged, (Delegate)new Action<int>(OnEnergyChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiRoleHeadChanged, (Delegate)new Action<int>(OnRoleHeadChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiElementHideTagChanged, (Delegate)new Action<int, int, bool>(OnElementHideTagChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiHealthChanged, (Delegate)new Action<int>(OnHealthChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiShieldChanged, (Delegate)new Action<int>(OnShieldChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiQteEnableTagChanged, (Delegate)new Action<int, int, bool>(OnQteEnableTagChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiDeadTagChanged, (Delegate)new Action<int, int, bool>(OnBattleUiDeadTagChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiQteCdTagChanged, (Delegate)new Action<int, int, bool>(OnBattleUiQteCdTagChanged));
		EventSystem.Instance.Remove(EEventName.CharInQteChanged, (Delegate)new Action<int, bool>(OnCharInQteChanged));
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		EventSystem.Instance.Remove(EEventName.OnBattleLinkStatusChanged, (Delegate)new Action<ELinkStatus>(OnBattleLinkStatusChanged));
		EventSystem.Instance.Remove(EEventName.TeamDisplayModeChanged, (Delegate)new Action<ETeamDisplayModeInSkillOp>(OnTeamDisplayModeChanged));
	}

	private void AddEntityEvents(Entity entity)
	{
		EventSystem.Instance.AddWithTarget<double>(entity, EEventName.OnChangeRoleCoolDownChanged, OnEnterChangeCoolDownCallback);
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (!IsMyRole)
		{
			ListenForTagSignificantChanged(component, GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.激活QTE"], OnTeammateQteEnableTagChanged);
		}
		else
		{
			ListenForTagSignificantChanged(component, GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.辅战CD"], OnAssistQteCdTagChanged);
			ListenForTagSignificantChanged(component, GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.辅战QTE状态"], OnAssistRoleTagChanged);
		}
		ListenForTagSignificantChanged(component, GameplayTagDefine.EGameplayTagId["功能.功能制作.编队头像.可切换特效"], OnEnableChangeRoleEffectTagChanged);
	}

	private void ListenForTagSignificantChanged(BaseTagComponent gameplayTagComponent, int tagId, BaseTagComponent.TTagSwitchedCallback callback)
	{
		ITagTask tagTask = gameplayTagComponent.ListenForTagAddOrRemove(tagId, callback);
		if (tagTask != null)
		{
			TagSignificantChangedTaskList.Add(tagTask);
		}
	}

	protected void RemoveEntityEvents(Entity? entity)
	{
		if (entity != null)
		{
			EventSystem.Instance.RemoveWithTarget<double>(entity, EEventName.OnChangeRoleCoolDownChanged, OnEnterChangeCoolDownCallback);
		}
		foreach (ITagTask tagSignificantChangedTask in TagSignificantChangedTaskList)
		{
			tagSignificantChangedTask.EndTask();
		}
		TagSignificantChangedTaskList.Clear();
	}

	protected override void OnShowBattleChildView()
	{
		SetCoolDownItemVisible(bVisible: false);
		RefreshKeyItem();
	}

	public override void Reset()
	{
		KeyItem = null;
		RemoveEvents();
		CoolDownTime = 0.0;
		ResetChangeCoolDown();
		DeactivateConcertoChangeEffect();
		if (TimerSystem.Instance.Has(CureDelayTimerId))
		{
			TimerSystem.Instance.Remove(CureDelayTimerId);
		}
		if (TrialComponent != null)
		{
			TrialComponent.Destroy();
			TrialComponent = null;
		}
		if (LevelUpComponent != null)
		{
			LevelUpComponent.Destroy();
			LevelUpComponent = null;
		}
		if (RoleHeadOnlineComponent != null)
		{
			RoleHeadOnlineComponent.Destroy();
			RoleHeadOnlineComponent = null;
		}
		if (TimerSystem.Instance.Has(RefreshKeyItemTimer))
		{
			TimerSystem.Instance.Remove(RefreshKeyItemTimer);
			RefreshKeyItemTimer = null;
		}
		base.Reset();
	}

	public void OnTick(float delta)
	{
		if (!(CoolDownTime > 0.0))
		{
			return;
		}
		double num = CoolDownEndTime - Time.Instance.PlayerWorldTime;
		if (num <= 0.0)
		{
			CoolDownTime = 0.0;
			ResetChangeCoolDown();
			return;
		}
		if (Math.Abs(LastRefreshTextCoolDownTime - num) > 100.0)
		{
			LastRefreshTextCoolDownTime -= 100.0;
			RefreshCoolDownText();
		}
		UpdateChangeRoleCoolDownAnim(num);
	}

	private bool IsCurrentRole()
	{
		SceneTeamPlayer teamPlayerData = SceneTeamModel.Instance.GetTeamPlayerData(PlayerId);
		ETeamGroupType groupType = BattleUiModel.Instance.FormationPanelData?.DataSource ?? ETeamGroupType.Battle;
		return ((teamPlayerData == null) ? OnlineModel.Instance.GetWorldTeamPlayerFightInfo(PlayerId)?.CurRoleId : teamPlayerData.GetGroup(groupType)?.GetCurrentRole()?.RoleId) == RoleConfigId;
	}

	private void OnEnterChangeCoolDownCallback(double coolDownTime)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.OperationType == 2)
		{
			double num = coolDownTime * (double)TimeUtil.Instance.InverseMillisecond;
			PlayChangeRoleCoolDown(num, num);
		}
	}

	private void OnShieldChanged(int entityId)
	{
		if (RoleData != null)
		{
			RefreshRoleHealthPercent();
		}
	}

	private void OnHealthChanged(int entityId)
	{
		if (RoleData != null && EntityId == entityId)
		{
			RefreshRoleHealthPercent();
		}
	}

	private void ResetAllConcertoNiagara()
	{
		SetCanUseQte(bCanUseQte: false, isInit: true);
	}

	private void OnQteEnableTagChanged(int entityId, int tagId, bool bTagExists)
	{
		if (!FormationDataController.Instance.IsBattleMulti())
		{
			RefreshSingleModeQteEnable();
		}
	}

	private void OnTeammateQteEnableTagChanged(int tagId, bool tagExist)
	{
		RefreshMultiModeQteEnable();
	}

	private void OnAssistQteCdTagChanged(int tagId, bool tagExist)
	{
		RefreshAssistCoolDown();
	}

	private void OnAssistRoleTagChanged(int tagId, bool tagExist)
	{
		if (IsAssistRole != tagExist)
		{
			IsAssistRole = tagExist;
			RefreshIsAssist();
		}
	}

	private void OnEnableChangeRoleEffectTagChanged(int tagId, bool tagExist)
	{
		GetItem(26).SetUIActive(tagExist);
	}

	private void OnBattleUiDeadTagChanged(int entityId, int tagId, bool tagExist)
	{
		RefreshQteActive();
	}

	private void OnBattleUiQteCdTagChanged(int entityId, int tagId, bool tagExist)
	{
		RefreshQteActive();
	}

	private void OnCharInQteChanged(int entityId, bool tagExist)
	{
		RefreshQteActive();
	}

	private void OnBattleStateChanged(bool isFight)
	{
		RefreshQteActive();
	}

	public void RefreshQteActive()
	{
		if (FormationDataController.Instance.IsBattleMulti())
		{
			RefreshMultiModeQteEnable();
		}
		else
		{
			RefreshSingleModeQteEnable();
		}
	}

	private void RefreshSingleModeQteEnable()
	{
		if (RoleData == null)
		{
			ResetAllConcertoNiagara();
			return;
		}
		bool flag = false;
		ERoleQteType qteType = ERoleQteType.Normal;
		if (IsConcertoResponseOpen)
		{
			EntityHandle entityHandle = BattleUiModel.Instance.GetCurRoleData()?.EntityHandle;
			if (entityHandle != null && RoleData.EntityHandle != entityHandle)
			{
				RoleQteComponent roleQteComponent = RoleData.RoleQteComponent;
				flag = roleQteComponent?.IsQteReady(entityHandle) ?? false;
				if (flag)
				{
					qteType = roleQteComponent.GetRoleQteType(entityHandle);
				}
			}
		}
		SetCanUseQte(flag, isInit: false, qteType);
	}

	private void RefreshMultiModeQteEnable()
	{
		if (RoleData == null || IsMyRole)
		{
			ResetAllConcertoNiagara();
			return;
		}
		bool flag = false;
		ERoleQteType qteType = ERoleQteType.Normal;
		EntityHandle entityHandle = BattleUiModel.Instance.GetCurRoleData()?.EntityHandle;
		EntityHandle entityHandle2 = RoleData.EntityHandle;
		if (entityHandle != null && entityHandle2 != null && entityHandle2.IsInit)
		{
			RoleQteComponent component = ((Entity)entityHandle.Entity).GetComponent<RoleQteComponent>();
			flag = component.IsQteReady(entityHandle2);
			if (flag)
			{
				qteType = component.GetMultiRoleQteType();
			}
		}
		SetCanUseQte(flag, isInit: false, qteType);
	}

	private void SetCanUseQte(bool bCanUseQte, bool isInit, ERoleQteType qteType = ERoleQteType.Normal)
	{
		if (QteNiagaraActive == bCanUseQte && CurrentQteNiagaraType == qteType)
		{
			RefreshKeyItemGray();
			return;
		}
		QteNiagaraActive = bCanUseQte;
		CurrentQteNiagaraType = qteType;
		foreach (var (eRoleQteType2, name) in QteTypeNiagaraMap)
		{
			UUINiagara uiNiagara = GetUiNiagara((int)name);
			if (uiNiagara != null)
			{
				if (bCanUseQte && eRoleQteType2 == qteType)
				{
					((UUIItem)uiNiagara).SetUIActive(true);
					uiNiagara.ActivateSystem(true);
				}
				else
				{
					((UActorComponent)uiNiagara).Deactivate();
					((UUIItem)uiNiagara).SetUIActive(false);
				}
			}
		}
		if (bCanUseQte && !isInit)
		{
			EBattleUiAudioType type = (IsAssistRole ? EBattleUiAudioType.QteCanUseRogue : EBattleUiAudioType.QteCanUse);
			EBattleUiChild uiChildType = (Info.Instance.IsInGamepad() ? EBattleUiChild.GamepadFormation : EBattleUiChild.Formation);
			BattleUiModel.Instance.AudioData.PlayAudio(type, uiChildType);
		}
		RefreshKeyItemGray();
	}

	private void RefreshChangeCoolDown()
	{
		BattleUiRoleData? roleData = RoleData;
		object obj;
		if (roleData == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entityHandle = roleData.EntityHandle;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<RoleTeamComponent>() : null);
			}
		}
		RoleTeamComponent roleTeamComponent = (RoleTeamComponent)obj;
		if (roleTeamComponent != null)
		{
			double changeRoleCoolDown = roleTeamComponent.GetChangeRoleCoolDown();
			if (!(changeRoleCoolDown <= 0.0))
			{
				PlayChangeRoleCoolDown(changeRoleCoolDown, changeRoleCoolDown);
			}
		}
	}

	private void SetSelectedNiagara(bool bSelected)
	{
		if (SelectedNiagaraActive != bSelected)
		{
			SelectedNiagaraActive = bSelected;
			if (bSelected)
			{
				StopTweenAnim(19);
				PlayTweenAnim(18);
			}
			else
			{
				StopTweenAnim(18);
				PlayTweenAnim(19);
			}
		}
	}

	private void ResetChangeCoolDown()
	{
		Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "重置换人冷却表现", default(ReadOnlySpan<(string, object)>));
		SetCoolDownItemVisible(bVisible: false);
	}

	private void OnFormationTogglePointDown(EToggleState state)
	{
		long? num = RoleData?.CreatureDataId;
		Log.Instance.Info((ELogModule)45, (ELogAuthor)17, "当点击阵容头像按钮时", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)num)));
		if (GlobalData.GameInstance != null && num.HasValue)
		{
			CooperationController.Instance.TryCooperate(num.Value);
		}
	}

	public void LevelUp(int level)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		string levelText = level.ToString();
		if (LevelUpComponent == null)
		{
			LevelUpComponent = new FormationLevelUpItem(RootItem);
		}
		else
		{
			LevelUpComponent.SetActive(visibility: true);
		}
		LevelUpComponent.SetLevelText(levelText);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			LevelUpComponent?.SetActive(visibility: false);
		}), 5000f, (Stat)null, (string)null, true, 1f);
	}

	public void RefreshConcertoResponseModule(bool isOpen)
	{
		IsConcertoResponseOpen = isOpen;
		RefreshElementVisible();
	}

	public void CureRole()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		if (!IsCurrentRole() && !(RoleData?.BaseDeathComponent?.IsDead() ?? true))
		{
			GetItem(4).SetUIActive(true);
			CureDelayTimerId = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				GetItem(4).SetUIActive(false);
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetRoleHead(string roleTexturePath, int roleConfigId)
	{
		UUITexture roleTexture = GetTexture(9);
		UUITexture changeRoleCoolDownBarTexture;
		if (roleTexture != null)
		{
			changeRoleCoolDownBarTexture = GetTexture(2);
			if (changeRoleCoolDownBarTexture != null)
			{
				SetRoleIcon(roleTexturePath, roleTexture, roleConfigId, null, IconCallback);
				((UUIItem)changeRoleCoolDownBarTexture).SetUIActive(false);
				SetRoleIcon(roleTexturePath, changeRoleCoolDownBarTexture, roleConfigId, null, MaskCallback);
			}
		}
		void IconCallback(bool _)
		{
			((UUIItem)roleTexture).SetUIActive(true);
		}
		void MaskCallback(bool _)
		{
			((UUIItem)changeRoleCoolDownBarTexture).SetUIActive(true);
		}
	}

	public void SetRoleHeadByPathOnly(string path)
	{
		UUITexture roleTexture = GetTexture(9);
		UUITexture changeRoleCoolDownBarTexture;
		if (roleTexture != null)
		{
			changeRoleCoolDownBarTexture = GetTexture(2);
			if (changeRoleCoolDownBarTexture != null)
			{
				SetTextureByPath(path, roleTexture, null, IconCallback);
				((UUIItem)changeRoleCoolDownBarTexture).SetUIActive(false);
				SetTextureByPath(path, changeRoleCoolDownBarTexture, null, MaskCallback);
			}
		}
		void IconCallback(bool _)
		{
			((UUIItem)roleTexture).SetUIActive(true);
		}
		void MaskCallback(bool _)
		{
			((UUIItem)changeRoleCoolDownBarTexture).SetUIActive(true);
		}
	}

	private void SetRoleSkinHead(string roleTexturePath, int roleSkinId)
	{
		UUITexture roleTexture = GetTexture(9);
		UUITexture changeRoleCoolDownBarTexture;
		if (roleTexture != null)
		{
			changeRoleCoolDownBarTexture = GetTexture(2);
			if (changeRoleCoolDownBarTexture != null)
			{
				SetRoleSkinIcon(roleTexturePath, roleTexture, roleSkinId, null, IconCallback);
				((UUIItem)changeRoleCoolDownBarTexture).SetUIActive(false);
				SetRoleSkinIcon(roleTexturePath, changeRoleCoolDownBarTexture, roleSkinId, null, MaskCallback);
			}
		}
		void IconCallback(bool _)
		{
			((UUIItem)roleTexture).SetUIActive(true);
		}
		void MaskCallback(bool _)
		{
			((UUIItem)changeRoleCoolDownBarTexture).SetUIActive(true);
		}
	}

	private void SetHealthPercent(float healthPercent)
	{
		UUISprite sprite;
		if (healthPercent <= 0.2f)
		{
			sprite = GetSprite(13);
			((UUIItem)GetSprite(12)).SetUIActive(false);
			((UUIItem)GetSprite(13)).SetUIActive(true);
		}
		else
		{
			sprite = GetSprite(12);
			((UUIItem)GetSprite(12)).SetUIActive(true);
			((UUIItem)GetSprite(13)).SetUIActive(false);
		}
		if (sprite != null)
		{
			sprite.SetFillAmount(healthPercent);
		}
	}

	public void RefreshRoleName()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		int roleConfigId = RoleConfigId;
		if (roleConfigId <= 100000)
		{
			TrialComponent?.DisableMode(EFormationTrialItemMode.Trail);
			TrialComponent?.SetNameText("");
			return;
		}
		Nullable trialRoleConfig = CSharpScript.Game.Module.RoleUi.RoleConfig.Instance.GetTrialRoleConfig(roleConfigId);
		TrialRoleInfo val;
		if (trialRoleConfig.HasValue)
		{
			val = trialRoleConfig.GetValueOrDefault();
			if (val.HideTrialLabel)
			{
				TrialComponent?.DisableMode(EFormationTrialItemMode.Trail);
				TrialComponent?.SetNameText("");
				return;
			}
		}
		string nameText;
		if (IsMyRole)
		{
			nameText = (RoleUtils.IsSpecialTrialRole(roleConfigId) ? string.Empty : RoleModel.Instance.GetRoleName(roleConfigId));
		}
		else
		{
			nameText = OnlineModel.Instance.GetCurrentTeamListById(PlayerId)?.Name ?? string.Empty;
		}
		TrialComponent?.SetNameText(nameText);
		ETrialRoleType trialRoleType = ETrialRoleType.NormalTrial;
		if (trialRoleConfig.HasValue)
		{
			val = trialRoleConfig.Value;
			trialRoleType = (ETrialRoleType)val.Type;
		}
		string trialRoleLabelIconByType = RoleUtils.GetTrialRoleLabelIconByType(trialRoleType);
		TrialComponent?.SetTrialIcon(trialRoleLabelIconByType);
		TrialComponent?.EnableMode(EFormationTrialItemMode.Trail);
	}

	public void SetRoleSelected(bool bSelected)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.OperationType == 2)
		{
			bool selectedNiagara = false;
			if (SceneTeamModel.Instance.GetTeamNormalRoleLength() > 1)
			{
				selectedNiagara = bSelected;
			}
			SetSelectedNiagara(selectedNiagara);
		}
		else
		{
			SetSelectedNiagara(bSelected);
		}
		RefreshSuperSkillVisible();
	}

	public void RefreshCoolDownOnShow()
	{
		if (RoleData != null)
		{
			RefreshChangeCoolDown();
			RefreshAssistCoolDown();
		}
	}

	private void PlayChangeRoleCoolDown(double coolDownTime, double coolDownTimeRemain)
	{
		if (coolDownTime <= 0.0)
		{
			Log.Instance.Warn((ELogModule)45, (ELogAuthor)17, "播放换人冷却CD时，CD时间小于0，不会播放换人冷却CD表现", new ReadOnlySpan<(string, object)>(("coolDownTime", (object)coolDownTime)));
			ResetChangeCoolDown();
			return;
		}
		CoolDownEndTime = Time.Instance.PlayerWorldTime + coolDownTimeRemain;
		CoolDownTime = coolDownTime;
		LastRefreshTextCoolDownTime = coolDownTimeRemain;
		RefreshCoolDownText();
		UpdateChangeRoleCoolDownAnim(coolDownTimeRemain);
		SetCoolDownItemVisible(bVisible: true);
	}

	private void UpdateChangeRoleCoolDownAnim(double coolDownTimeRemain)
	{
		if (!RefreshCooldownExternalLock && !(coolDownTimeRemain <= 0.0))
		{
			double num = coolDownTimeRemain / CoolDownTime;
			GetTexture(2).SetFillAmount((float)num);
		}
	}

	private void RefreshCoolDownText()
	{
		if (!RefreshCooldownExternalLock)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText((LastRefreshTextCoolDownTime * TimeUtil.Instance.Millisecond).ToString("F1"), true);
			}
		}
	}

	private void SetCoolDownItemVisible(bool bVisible)
	{
		if (!RefreshCooldownExternalLock)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(bVisible);
			}
		}
	}

	public void RefreshCoolDownExternal(float? remainCd = 0f, float? totalCd = 0f)
	{
		UUIItem item = GetItem(1);
		if (!remainCd.HasValue || !totalCd.HasValue)
		{
			if (RefreshCooldownExternalLock)
			{
				RefreshCooldownExternalLock = false;
				if (item != null)
				{
					item.SetUIActive(false);
				}
			}
			return;
		}
		RefreshCooldownExternalLock = true;
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(remainCd.Value.ToString("F1"), true);
		}
		float? num = remainCd / totalCd;
		GetTexture(2).SetFillAmount(num.Value);
	}

	private void RefreshRoleHead()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData?.OverrideRoleHeadIcon != null)
		{
			SetRoleHeadByPathOnly(RoleData.OverrideRoleHeadIcon);
			return;
		}
		if (RoleSkinConfig.HasValue)
		{
			RoleSkin value = RoleSkinConfig.Value;
			string roleHeadIconBig = value.RoleHeadIconBig;
			if (!string.IsNullOrEmpty(roleHeadIconBig))
			{
				value = RoleSkinConfig.Value;
				SetRoleSkinHead(roleHeadIconBig, value.Id);
				return;
			}
		}
		if (RoleConfig.HasValue)
		{
			RefreshHeadWithConfig(RoleConfig.Value);
		}
	}

	private void RefreshHeadWithConfig(RoleInfo roleConfig)
	{
		string roleHeadIconBig = roleConfig.RoleHeadIconBig;
		if (!string.IsNullOrEmpty(roleHeadIconBig))
		{
			SetRoleHead(roleHeadIconBig, roleConfig.Id);
		}
	}

	public void RefreshSelectedRole()
	{
		RefreshTeamDisplayMode();
		if (RoleData?.AttributeComponent == null)
		{
			return;
		}
		if (!IsMyRole)
		{
			SetRoleSelected(bSelected: false);
			return;
		}
		RefreshKeyItem();
		if (RoleData.AttributeComponent.GetCurrentValue((EAttributeType)3) <= 0f)
		{
			SetRoleSelected(bSelected: false);
			return;
		}
		bool roleSelected = IsCurrentRole();
		SetRoleSelected(roleSelected);
		RefreshElementVisible();
	}

	public void ActivateConcertoChangeEffect(int elementId1, int elementId2)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		((UUIItem)GetText(8)).SetUIActive(false);
		GetUiNiagara(7).ActivateSystem(true);
		UUIItem item = GetItem(6);
		if (!item.IsUIActiveSelf())
		{
			item.SetUIActive(true);
		}
		ConcertoChangeTimerId = TimerSystem.Instance.Delay((TTimerAction)OnConcertoEffectEnded, (float)ConcertoChangeEffectDelay, (Stat)null, (string)null, true, 1f);
	}

	private void OnConcertoEffectEnded(float delta)
	{
		DeactivateConcertoChangeEffect();
	}

	private void DeactivateConcertoChangeEffect()
	{
		UUIItem item = GetItem(6);
		if (item.IsUIActiveSelf())
		{
			item.SetUIActive(false);
		}
		GetUiNiagara(7).DeactivateSystem();
		if (ConcertoChangeTimerId != null && TimerSystem.Instance.Has(ConcertoChangeTimerId))
		{
			TimerSystem.Instance.Remove(ConcertoChangeTimerId);
			ConcertoChangeTimerId = null;
		}
	}

	private void RefreshIsAssist()
	{
		GetItem(10).SetUIActive(!IsAssistRole);
		RefreshAssistCoolDown();
	}

	private void RefreshAssistCoolDown()
	{
		if (!IsAssistRole)
		{
			return;
		}
		BattleUiRoleData? roleData = RoleData;
		if (roleData == null || !roleData.GameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.QTE.辅战CD"]))
		{
			ResetChangeCoolDown();
			return;
		}
		ActiveBuffInternal? activeBuffInternal = RoleData?.BuffComponent.GetBuffById(900000000012L);
		float num = activeBuffInternal?.GetRemainDuration() ?? 0f;
		float num2 = activeBuffInternal?.Duration ?? 0f;
		if (num <= 0f || num2 <= 0f)
		{
			ResetChangeCoolDown();
		}
		else
		{
			PlayChangeRoleCoolDown((int)(num2 * (float)TimeUtil.Instance.InverseMillisecond), (int)(num * (float)TimeUtil.Instance.InverseMillisecond));
		}
	}

	public UUIItem GetExtraContainer()
	{
		return GetItem(24);
	}

	public void RefreshRoleHealthPercent()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return;
		}
		float num = RoleData?.AttributeComponent?.GetCurrentValue((EAttributeType)3) ?? 1f;
		float num2 = RoleData?.AttributeComponent?.GetCurrentValue((EAttributeType)2) ?? 1f;
		float num3 = RoleData?.ShieldComponent.ShieldTotal ?? 0f;
		if (num <= 0f || num2 <= 0f)
		{
			extendToggle.SetToggleState((EToggleState)2, false, false, false);
			((UUIBatchGeometryRenderable)GetTexture(9)).SetIsGray(true);
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetIsGray(true);
			}
			((UUIItem)GetSprite(11)).SetUIActive(false);
			SetHealthPercent(0f);
			return;
		}
		if (num3 > 0f)
		{
			UUISprite? sprite = GetSprite(11);
			((UUIItem)sprite).SetUIActive(true);
			sprite.SetFillAmount(num3 / num2);
		}
		else
		{
			((UUIItem)GetSprite(11)).SetUIActive(false);
		}
		extendToggle.SetToggleState((EToggleState)0, false, false, false);
		((UUIBatchGeometryRenderable)GetTexture(9)).SetIsGray(false);
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIBatchGeometryRenderable)texture2).SetIsGray(false);
		}
		SetHealthPercent(num / num2);
		RefreshSelectedRole();
	}

	private void RefreshSuperSkillVisible()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.OperationType == 2)
		{
			if (IsMyRole && IsCurrentRole())
			{
				((UUIItem)GetSprite(17)).SetUIActive(false);
				return;
			}
			bool uIActive = CanUseSuperSkill();
			((UUIItem)GetSprite(17)).SetUIActive(uIActive);
		}
		else
		{
			bool uIActive2 = CanUseSuperSkill();
			((UUIItem)GetSprite(17)).SetUIActive(uIActive2);
		}
	}

	private void RefreshUltimateColor()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RoleData?.ElementConfig;
		if (val.HasValue)
		{
			string currentSetUltimateColor = CurrentSetUltimateColor;
			ElementInfo value = val.Value;
			if (currentSetUltimateColor != value.UltimateSkillColor)
			{
				value = val.Value;
				CurrentSetUltimateColor = value.UltimateSkillColor;
				((UUIItem)GetSprite(17)).SetColor(RoleData.UltimateSkillColor.Value);
			}
		}
	}

	public void RefreshKeyItem()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		if (KeyItem == null || KeyItem.InAsyncLoading())
		{
			return;
		}
		BattleUiFormationPanelData? formationPanelData = BattleUiModel.Instance.FormationPanelData;
		if (formationPanelData != null && !formationPanelData.KeyHintsVisible)
		{
			KeyItem.SetActive(visibility: false);
		}
		else
		{
			if ((int)Info.Instance.OperationType != 2)
			{
				return;
			}
			if (IsMyRole && IsCurrentRole())
			{
				KeyItem.SetActive(visibility: false);
				return;
			}
			int num = BattleUiModel.Instance.FormationPanelData?.GetRolePosition(PlayerId, RoleConfigId) ?? 0;
			if (num <= 0)
			{
				KeyItem.SetActive(visibility: false);
				return;
			}
			KeyItem.RefreshAction($"切换角色{num}");
			string keyName = KeyItem.GetKeyName();
			if (!string.IsNullOrEmpty(keyName))
			{
				List<string>? invisibleKeyList = InvisibleKeyList;
				if (invisibleKeyList != null && invisibleKeyList.Contains(keyName))
				{
					KeyItem.SetActive(visibility: false);
					return;
				}
			}
			if (IsCombineKeyPress && !KeyItem.GetIsIdleAction())
			{
				KeyItem.SetActive(visibility: false);
			}
			else
			{
				KeyItem.SetActive(visibility: true);
			}
		}
	}

	private void RefreshKeyItemGray()
	{
		if (KeyItem != null)
		{
			bool gray = false;
			if (!IsMyRole)
			{
				gray = !QteNiagaraActive;
			}
			KeyItem.SetGray(gray);
		}
	}

	private bool CanUseSuperSkill()
	{
		return RoleData?.CanUseUltraSkill() ?? false;
	}

	private void RefreshFormationConcertoItem()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData == null)
		{
			GetItem(14).SetUIActive(false);
			return;
		}
		if (CurrentElementType != RoleData.ElementType)
		{
			CurrentElementType = RoleData.ElementType;
			CurrentElementInfo = RoleData.ElementConfig;
			SetElementStyle(CurrentElementInfo.Value, CurrentElementType.Value);
		}
		UpdateElementBar();
		RefreshElementVisible();
	}

	private void OnElementEnergyChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			UpdateElementBar();
		}
	}

	private void OnEnergyChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			RefreshSuperSkillVisible();
		}
	}

	private void OnRoleHeadChanged(int entityId)
	{
		if (entityId == EntityId)
		{
			RefreshRoleHead();
		}
	}

	private void OnElementHideTagChanged(int entityId, int tagId, bool tagExist)
	{
		if (entityId == EntityId)
		{
			RefreshElementVisible();
		}
	}

	public void RefreshElementVisible()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		if (RoleData == null)
		{
			return;
		}
		UUIItem item = GetItem(14);
		if (!IsConcertoResponseOpen)
		{
			item.SetUIActive(false);
			return;
		}
		ref Nullable roleConfig = ref RoleConfig;
		if (roleConfig.HasValue)
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			if (valueOrDefault.RoleType == 2)
			{
				item.SetUIActive(false);
				ResetAllConcertoNiagara();
				return;
			}
		}
		if ((int)Info.Instance.OperationType == 2 && IsMyRole && IsCurrentRole())
		{
			item.SetUIActive(false);
			return;
		}
		int[] hideElementTagList = BattleUiRoleData.HideElementTagList;
		foreach (int tagId in hideElementTagList)
		{
			BaseTagComponent? gameplayTagComponent = RoleData.GameplayTagComponent;
			if (gameplayTagComponent != null && gameplayTagComponent.HasTag(tagId))
			{
				item.SetUIActive(false);
				return;
			}
		}
		item.SetUIActive(true);
	}

	private void SetElementStyle(in ElementInfo elementConfig, EElementType elementType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ElementInfo val = elementConfig;
		string icon = val.Icon5;
		UUISprite? sprite = GetSprite(16);
		UUITexture texture = GetTexture(15);
		SetElementIcon(icon, texture, (int)elementType);
		((UUIItem)texture).SetColor(RoleData.ElementColor.Value);
		((UUIItem)sprite).SetColor(RoleData.ElementColor.Value);
	}

	private void UpdateElementBar()
	{
		UUISprite? sprite = GetSprite(16);
		float fillAmount = RoleData?.GetElementAttributePercent() ?? 0f;
		sprite.SetFillAmount(fillAmount);
	}

	public void RefreshOnlineItem()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.IsMulti)
		{
			RoleHeadOnlineComponent?.Destroy();
			RoleHeadOnlineComponent = null;
			return;
		}
		if (RoleHeadOnlineComponent == null)
		{
			RoleHeadOnlineComponent = new FormationOnlineItem(RootItem);
		}
		OnlineTeamData currentTeamListById = OnlineModel.Instance.GetCurrentTeamListById(PlayerId);
		if (currentTeamListById != null)
		{
			RefreshPlayerPingState(currentTeamListById.PingState);
		}
		if (IsMyRole)
		{
			RoleHeadOnlineComponent.SetOnlineNumber(-1);
			RoleHeadOnlineComponent.SetNameText(string.Empty);
			RoleHeadOnlineComponent.RefreshThirdPartyItem(PlayerInfoModel.Instance.GetThirdPartyUserId() ?? string.Empty);
		}
		else
		{
			RoleHeadOnlineComponent.SetOnlineNumber(currentTeamListById?.PlayerNumber ?? (-1));
			RoleHeadOnlineComponent.SetNameText(currentTeamListById?.GetFormationName() ?? string.Empty);
			string thirdPartyAccountId = ((!Info.Instance.IsPs5Platform()) ? (((currentTeamListById != null) ? currentTeamListById.PlayerDetails.XboxAccountId : null) ?? string.Empty) : (((currentTeamListById != null) ? currentTeamListById.PlayerDetails.PsnAccountId : null) ?? string.Empty));
			RoleHeadOnlineComponent.RefreshThirdPartyItem(thirdPartyAccountId);
			RoleHeadOnlineComponent.SetIsGrayByOtherControl(!IsCurrentRole());
		}
	}

	public void RefreshPlayerPingState(ENetPingState pingState)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (RoleHeadOnlineComponent != null)
		{
			if ((int)pingState == 3)
			{
				RoleHeadOnlineComponent.SetNetWeak(isWeak: true);
				RoleHeadOnlineComponent.SetNetDisconnect(isDisconnect: false);
			}
			else if ((int)pingState == 0)
			{
				RoleHeadOnlineComponent.SetNetDisconnect(isDisconnect: true);
				RoleHeadOnlineComponent.SetNetWeak(isWeak: false);
			}
			else
			{
				RoleHeadOnlineComponent.SetNetWeak(isWeak: false);
				RoleHeadOnlineComponent.SetNetDisconnect(isDisconnect: false);
			}
		}
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>();
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			list.Add((ULGUIPlayTweenComponent)val.Get(i));
		}
		if (TweenAnimMap == null)
		{
			TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();
		}
		TweenAnimMap[componentType] = list;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (TweenAnimMap == null || !TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(int componentType)
	{
		if (TweenAnimMap == null || !TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}

	public void RefreshLinkEffect()
	{
		if (BattleLinkModel.Instance.CheckInDreamLink())
		{
			ELinkStatus linkStatus = BattleLinkModel.Instance.GetLinkStatus();
			OnBattleLinkStatusChanged(linkStatus);
		}
		else
		{
			OnBattleLinkStatusChanged(ELinkStatus.None);
		}
	}

	public void RefreshLinkActive(bool isActive, bool isExplosion = false)
	{
		if (LinkActive == isActive && IsInitLinkEffect)
		{
			return;
		}
		LinkActive = isActive;
		IsInitLinkEffect = true;
		UUIItem? item = GetItem(20);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
		UUINiagara uiNiagara = GetUiNiagara(21);
		UUINiagara uiNiagara2 = GetUiNiagara(22);
		bool flag = isExplosion & isActive;
		bool flag2 = isActive && !flag;
		if (uiNiagara != null)
		{
			if (flag2)
			{
				uiNiagara.ActivateSystem(true);
			}
			else
			{
				((UActorComponent)uiNiagara).Deactivate();
			}
			((UUIItem)uiNiagara).SetUIActive(flag2);
		}
		if (uiNiagara2 != null)
		{
			if (flag)
			{
				uiNiagara2.ActivateSystem(true);
			}
			else
			{
				((UActorComponent)uiNiagara2).Deactivate();
			}
			((UUIItem)uiNiagara2).SetUIActive(flag);
		}
	}

	private void OnBattleLinkStatusChanged(ELinkStatus state)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
		object obj;
		if (!linkConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			LinkData valueOrDefault = linkConfig.GetValueOrDefault();
			obj = valueOrDefault.GetHighLightButtonsArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		bool flag = false;
		int[] array = (int[])obj;
		foreach (int num in array)
		{
			if (5 == num || num == 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			RefreshLinkActive(isActive: false);
			return;
		}
		if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			RefreshLinkActive(isActive: false);
			return;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null && ((ObjectBase)worldEntity).Id == EntityId && state != ELinkStatus.Explosion)
		{
			RefreshLinkActive(isActive: false);
			return;
		}
		switch (state)
		{
		case ELinkStatus.Ready:
			RefreshLinkActive(isActive: true);
			break;
		case ELinkStatus.Link:
			if (EntityId.HasValue)
			{
				bool isActive = !BattleLinkModel.Instance.HasLinkEntityId(EntityId.Value);
				RefreshLinkActive(isActive);
			}
			else
			{
				RefreshLinkActive(isActive: false);
			}
			break;
		case ELinkStatus.Explosion:
			RefreshLinkActive(isActive: true, isExplosion: true);
			break;
		case ELinkStatus.None:
			RefreshLinkActive(isActive: false);
			break;
		default:
			RefreshLinkActive(isActive: false);
			break;
		}
	}

	public bool IsInvisibleByKeyListChange(List<string>? keyList)
	{
		if (CacheInvisibleKeyList.Count != (keyList?.Count ?? 0))
		{
			return true;
		}
		if (keyList == null)
		{
			return false;
		}
		foreach (string key in keyList)
		{
			if (!CacheInvisibleKeyList.Contains(key))
			{
				return true;
			}
		}
		return false;
	}

	public void SetInvisibleByKeyList(List<string>? keyList)
	{
		if (IsInvisibleByKeyListChange(keyList))
		{
			CacheInvisibleKeyList.Clear();
			if (keyList != null)
			{
				CacheInvisibleKeyList.AddRange(keyList);
			}
			InvisibleKeyList = keyList;
			RefreshKeyItemNextTick();
		}
	}

	public void SetIsCombineKeyPress(bool isPress)
	{
		if (IsCombineKeyPress != isPress)
		{
			IsCombineKeyPress = isPress;
			RefreshKeyItemNextTick();
		}
	}

	private void RefreshKeyItemNextTick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (RefreshKeyItemTimer == null)
		{
			RefreshKeyItemTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				RefreshKeyItem();
				RefreshKeyItemTimer = null;
			}), (Stat)null, (string)null);
		}
	}

	private void OnTeamDisplayModeChanged(ETeamDisplayModeInSkillOp teamDisplayMode)
	{
		RefreshTeamDisplayMode();
	}

	private void RefreshTeamDisplayMode()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		ETeamDisplayModeInSkillOp teamDisplayMode = BattleUiModel.Instance.FormationData.TeamDisplayMode;
		bool flag = false;
		if (IsMyRole && !IsCurrentRole() && (int)teamDisplayMode == 1)
		{
			flag = true;
			TrialComponent?.SetTrialIcon("SP_FightComLockC", EFormationTrialItemMode.Lock);
		}
		if (IsLock != flag)
		{
			IsLock = flag;
			RefreshRoleHeadColor();
			TrialComponent?.SetMode(EFormationTrialItemMode.Lock, IsLock);
		}
	}

	private void RefreshRoleHeadColor()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		FColor color = (IsLock ? ColorLock : ColorUtils.ColorWhile);
		UUITexture? texture = GetTexture(9);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
	}

	static FormationItem()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
