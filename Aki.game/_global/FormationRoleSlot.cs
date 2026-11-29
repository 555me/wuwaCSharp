using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FormationRoleSlot : FormationSlotBase
{
	private enum EChildType
	{
		ChooseButton = 0,
		NoRoleItem = 1,
		MatchingItem = 2,
		AddRoleIcon = 3,
		ForbiddenItem = 4,
		RoleItem = 5,
		RoleIconSpine = 6,
		RoleIconItem = 7,
		RoleNameText = 8,
		RoleLevelText = 9,
		ElementItem = 10,
		TrailRoleIcon = 11,
		OnlineItem = 12,
		OnlineIndexIcon = 13,
		OnlineSignalIcon = 14,
		PrepareItem = 15,
		PrepareWaitItem = 16,
		WarnItem = 17,
		CostItem = 18,
		CostNotEnoughItem = 19,
		CostEnoughItem = 20,
		CurrentCostUIItem = 21,
		ChangeToCostUIItem = 22,
		MatchTimeText = 23,
		DeadItem = 24,
		ThirdPartyItem = 28,
		ThirdPartyIcon = 29,
		ThirdPartyText = 30,
		RightTagItem = 31,
		RightTagText = 32,
		LikeItem = 33,
		TrialRoleItem = 34,
		TrialRoleWarnItem = 35,
		Drag = 36,
		DragStateItem = 37,
		LockItem = 38,
		OtherOnItem = 39,
		SkillBranchToggleItem = 40,
		PanelPreviewItem = 41,
		PanelRoleItem = 42
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationRoleSlot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<List<ISlotExtension>> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationRoleSlot formationRoleSlot = _003C_003E4__this;
			try
			{
				Awaiter<List<ISlotExtension>> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010f;
					}
					List<UniTask> list = new List<UniTask> { ((UiPanelBase)formationRoleSlot).OnBeforeStartAsync() };
					formationRoleSlot.DragStateItem = new FormationRoleDragStateItem();
					list.Add(formationRoleSlot.DragStateItem.CreateThenShowByActorAsync(((UActorComponent)formationRoleSlot.GetItem(37)).GetOwner()));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = SlotExtensionRegistry.AttachAll(formationRoleSlot, formationRoleSlot.Position).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<ISlotExtension>>, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
					return;
				}
				goto IL_010f;
				IL_010f:
				List<ISlotExtension> result = val.GetResult();
				formationRoleSlot.Extensions = result;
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

	private ESlotVisualState VisualState;

	private bool IsDead;

	private IRoleSlotDisplayData.PrepareData? LastPrepare;

	private Nullable CurrentPrepareState;

	private MiniElementItem? MiniElementItem;

	private TowerCostItem? CurrentCost;

	private TowerCostItem? ChangeToCost;

	private FormationRoleDragStateItem? DragStateItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? PlayerInLevelSequencePlayer;

	private LevelSequencePlayer? PlayerOutLevelSequencePlayer;

	private LevelSequencePlayer? CircleInLevelSequencePlayer;

	private LevelSequencePlayer? CircleOutLevelSequencePlayer;

	private UUIItem? RoleItem;

	private bool IsPlayingCircleIn;

	protected override string LogTag { get; } = "FormationRoleSlot";

	public FormationRoleSlot(int position, IFormationProvider provider)
		: base(position, provider)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 40;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIArtText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUITexture));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIText));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickChooseButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		PlayerInLevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		PlayerOutLevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		CircleInLevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		CircleOutLevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		GetItem(7).SetAlpha(0f);
		BindDragCallbacks(GetDraggable(36));
		RoleItem = GetItem(5);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		base.OnBeforeDestroy();
	}

	protected override void OnDragShowProgress(float fill)
	{
		StopCircleInIfPlaying();
		GetItem(39).SetUIActive(false);
		DragStateItem?.SetBarFill(fill);
	}

	protected override void OnDragShowEnd()
	{
		StopCircleInIfPlaying();
		GetItem(39).SetUIActive(false);
		DragStateItem?.SetBarFill(0f);
	}

	private void StopCircleInIfPlaying()
	{
		if (IsPlayingCircleIn)
		{
			CircleInLevelSequencePlayer?.StopCurrentSequence();
			CircleOutLevelSequencePlayer?.PlaySequencePurely("CircleOut");
			IsPlayingCircleIn = false;
		}
	}

	protected override void OnEnterMoveState()
	{
		RoleItem.SetUIActive(false);
		GetItem(41).SetUIActive(false);
		GetItem(1).SetUIActive(true);
		GetItem(1).SetAlpha(1f);
		GetItem(3).SetUIActive(false);
	}

	protected override void OnExitMoveState()
	{
		RoleItem.SetUIActive(true);
		GetItem(41).SetUIActive(true);
		GetItem(1).SetAlpha(0f);
		GetItem(3).SetUIActive(true);
	}

	public override void ShowOtherItemUpState()
	{
		if (IsSelfSlot)
		{
			if (!IsPlayingCircleIn && !StartDrag)
			{
				CircleInLevelSequencePlayer?.PlaySequencePurely("CircleIn");
				IsPlayingCircleIn = true;
			}
			GetItem(39).SetUIActive(true);
		}
		else
		{
			GetItem(38).SetUIActive(true);
		}
	}

	public override void RefreshLockItemState(bool isDrag)
	{
		if (!isDrag)
		{
			GetItem(38).SetUIActive(false);
			GetItem(3).SetUIActive(true);
		}
		else if (ConfigId.GetValueOrDefault() <= 0 || !IsSelfSlot)
		{
			GetItem(38).SetUIActive(true);
			GetItem(3).SetUIActive(false);
		}
	}

	public override void Refresh(IRoleSlotDisplayData data)
	{
		bool flag = data.ConfigId > 0;
		bool flag2 = VisualState == ESlotVisualState.Matching;
		if ((!flag2 & flag) && ConfigId != data.ConfigId)
		{
			GetItem(5).SetUIActive(true);
			PlayerOutLevelSequencePlayer?.StopSequenceByKey("PlayerOut");
			LevelSequencePlayer? playerInLevelSequencePlayer = PlayerInLevelSequencePlayer;
			if (playerInLevelSequencePlayer == null || !playerInLevelSequencePlayer.IsPlayingSequence("PlayerIn"))
			{
				PlayerInLevelSequencePlayer?.PlayLevelSequenceByName("PlayerIn");
			}
			else
			{
				PlayerInLevelSequencePlayer?.ReplaySequenceByKey("PlayerIn");
			}
		}
		GetItem(41).SetUIActive(flag && !flag2);
		ConfigId = data.ConfigId;
		SkinId = data.SkinId;
		PlayerInternal = data.PlayerId;
		OnlineIndex = data.OnlineIndex;
		IsSelfSlot = data.IsSelf;
		IsDead = data.IsDead;
		LastPrepare = data.Prepare;
		IsThirdPartyVisibleInternal = data.IsThirdPartyVisible;
		if (!flag)
		{
			ApplySlotVisualState(flag2 ? ESlotVisualState.Matching : ESlotVisualState.Empty);
			return;
		}
		RefreshName(data.Name);
		RefreshElement(data.ConfigId);
		RefreshSpine(data.ConfigId, data.SkinId);
		RefreshLevel(data.Level);
		RefreshDeadState(data.IsDead);
		RefreshTrialIcon(data.IsTrialRole);
		RefreshTags(data);
		RefreshOnlineState(data.OnlineIndex, data.PlayerId, data.IsSelf);
		RefreshThirdPartyItem(data.ThirdPartyOnlineId);
		RefreshDeadStateForSpecialTrialRole(data.ConfigId, data.CanUseSpecialTrialRole);
		ApplySlotVisualState((!flag2) ? ESlotVisualState.Normal : ESlotVisualState.Matching);
		SlotExtensionRegistry.InvokeRefresh(Extensions, data);
	}

	private void RefreshElement(int configId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(configId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo value = roleConfig.Value;
		int elementId = value.ElementId;
		if (MiniElementItem == null)
		{
			UUIItem item = GetItem(10);
			if (item != null)
			{
				MiniElementItem = new MiniElementItem(elementId, item, ((UActorComponent)item).GetOwner());
			}
		}
		MiniElementItem?.RefreshMiniElement(elementId);
	}

	private void RefreshSpine(int configId, int roleSkinId)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(configId);
		if (roleConfig.HasValue)
		{
			Nullable val = ((roleSkinId != 0) ? SkinConfig.Instance.GetRoleSkinConfig(roleSkinId) : ((Nullable)null));
			UUIItem roleItem = GetItem(7);
			USpineSkeletonAnimationComponent roleSpine = GetSpine(6);
			roleItem.SetAlpha(0f);
			RoleInfo value;
			string formationSpineAtlas;
			RoleSkin value2;
			if (!val.HasValue)
			{
				value = roleConfig.Value;
				formationSpineAtlas = value.FormationSpineAtlas;
			}
			else
			{
				value2 = val.Value;
				formationSpineAtlas = value2.FormationSpineAtlas;
			}
			string atlasPath = formationSpineAtlas;
			string formationSpineSkeletonData;
			if (!val.HasValue)
			{
				value = roleConfig.Value;
				formationSpineSkeletonData = value.FormationSpineSkeletonData;
			}
			else
			{
				value2 = val.Value;
				formationSpineSkeletonData = value2.FormationSpineSkeletonData;
			}
			string skeletonPath = formationSpineSkeletonData;
			float[] array;
			if (!val.HasValue)
			{
				array = new float[3] { 0f, 0f, 1f };
			}
			else
			{
				value2 = val.Value;
				array = value2.SpineParam();
			}
			float[] param = array;
			UniTaskExtensions.ContinueWith(SetSpineAssetByPath(atlasPath, skeletonPath, roleSpine), (Action)(() =>
			{
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				roleItem.SetAlpha(1f);
				roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				roleItem.SetAnchorOffsetX(param[0]);
				roleItem.SetAnchorOffsetY(param[1]);
				roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
			}));
		}
	}

	private void RefreshDeadState(bool isDead)
	{
		GetItem(24).SetUIActive(isDead);
	}

	private void RefreshTrialIcon(bool isTrialRole)
	{
	}

	private void RefreshTags(IRoleSlotDisplayData data)
	{
		RefreshWeeklyRogueTag(data.WeeklyRogue);
		RefreshTowerCost(data.TowerCost);
	}

	private void RefreshWeeklyRogueTag(IRoleSlotDisplayData.WeeklyRogueData? weeklyRogue)
	{
		if (weeklyRogue == null)
		{
			GetItem(31).SetUIActive(false);
			return;
		}
		GetItem(31).SetUIActive(weeklyRogue.IsRecommendRole);
		LguiUtil.Instance.SetLocalTextNew(GetText(32), "WeeklyRogueTag");
	}

	private void RefreshTowerCost(IRoleSlotDisplayData.TowerCostData? towerCost)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (towerCost == null)
		{
			GetItem(18).SetUIActive(false);
			return;
		}
		int currentCost = towerCost.CurrentCost;
		int needCost = towerCost.NeedCost;
		bool isHaveChallenge = towerCost.IsHaveChallenge;
		bool isNotEnough = currentCost < needCost;
		bool flag = isNotEnough && !isHaveChallenge;
		GetItem(18).SetUIActive(true);
		if (CurrentCost == null)
		{
			CurrentCost = new TowerCostItem();
			UniTaskExtensions.ContinueWith(CurrentCost.CreateThenShowByActorAsync(((UActorComponent)GetItem(21)).GetOwner()), (Action)(() =>
			{
				CurrentCost.SetUiActive(!isNotEnough && !isHaveChallenge);
			}));
		}
		if (ChangeToCost == null)
		{
			ChangeToCost = new TowerCostItem();
			UniTaskExtensions.ContinueWith(ChangeToCost.CreateThenShowByActorAsync(((UActorComponent)GetItem(22)).GetOwner()), (Action)(() =>
			{
				ChangeToCost.SetUiActive(!isNotEnough | isHaveChallenge);
			}));
		}
		GetItem(19).SetUIActive(flag);
		GetItem(20).SetUIActive(!flag);
		CurrentCost.SetUiActive(!isNotEnough && !isHaveChallenge);
		ChangeToCost.SetUiActive(!isNotEnough | isHaveChallenge);
		if (!isNotEnough && !isHaveChallenge)
		{
			CurrentCost.Update(currentCost);
			ChangeToCost.Update(currentCost - needCost);
		}
		else if (isHaveChallenge)
		{
			ChangeToCost.Update(currentCost);
		}
	}

	private void RefreshOnlineState(int onlineIndex, int playerId, bool isSelf)
	{
		bool flag = onlineIndex > 0;
		GetItem(12).SetUIActive(flag);
		((UUIItem)GetSprite(14)).SetUIActive(false);
		if (!flag)
		{
			OnlineIndex = onlineIndex;
			PlayerInternal = playerId;
			return;
		}
		string text = (isSelf ? "SP_Online{0}PIcon_Self" : "SP_Online{0}PIcon");
		LevelSequencePlayer.StopSequenceByKey("LocationNotice", needEvent: false, toLastFrame: true);
		if (isSelf && PlayerInternal != playerId)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("LocationNotice");
		}
		string resourceId = StringUtils.Format(text, new string[1] { onlineIndex.ToString() });
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetSpriteByPath(resourcePath, GetSprite(13), setSize: false);
		OnlineIndex = onlineIndex;
		PlayerInternal = playerId;
	}

	private void ApplySlotVisualState(ESlotVisualState state)
	{
		VisualState = state;
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(3);
		UUIItem item3 = GetItem(15);
		UUIItem item4 = GetItem(16);
		UUIItem item5 = GetItem(17);
		UUIItem item6 = GetItem(1);
		UUIButtonComponent button = GetButton(0);
		item.SetUIActive(false);
		item3.SetUIActive(false);
		item4.SetUIActive(false);
		item5.SetUIActive(false);
		((UUISelectableComponent)button).SetSelfInteractive(true);
		switch (state)
		{
		case ESlotVisualState.Empty:
			item2.SetUIActive(true);
			item6.SetUIActive(true);
			GetItem(12).SetUIActive(false);
			((UUIItem)GetSprite(14)).SetUIActive(false);
			break;
		case ESlotVisualState.Normal:
			item2.SetUIActive(true);
			break;
		case ESlotVisualState.Matching:
			item.SetUIActive(true);
			item2.SetUIActive(false);
			item5.SetUIActive(LastPrepare != null && LastPrepare.IsRoleConflict && !LastPrepare.ShouldSuppressByGameplay);
			((UUISelectableComponent)button).SetSelfInteractive(false);
			break;
		case ESlotVisualState.Preparing:
			item3.SetUIActive(true);
			item4.SetUIActive(true);
			break;
		case ESlotVisualState.Ready:
			item3.SetUIActive(true);
			break;
		case ESlotVisualState.Conflict:
			item5.SetUIActive(true);
			break;
		}
	}

	public override void Reset()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		base.Reset();
	}

	public override void ResetRole()
	{
		bool flag = VisualState == ESlotVisualState.Matching;
		if (ConfigId.HasValue && ConfigId != 0 && !flag)
		{
			PlayerInLevelSequencePlayer?.StopSequenceByKey("PlayerIn", needEvent: false, toLastFrame: true);
			PlayerOutLevelSequencePlayer?.PlayLevelSequenceByName("PlayerOut");
		}
		else
		{
			GetItem(5).SetUIActive(false);
			if (!flag)
			{
				LevelSequencePlayer? playerOutLevelSequencePlayer = PlayerOutLevelSequencePlayer;
				if (playerOutLevelSequencePlayer == null || !playerOutLevelSequencePlayer.IsPlayingSequence("PlayerOut"))
				{
					GetItem(1).SetAlpha(1f);
				}
			}
		}
		PlayerInternal = null;
		ConfigId = null;
		OnlineIndex = null;
		IsSelfSlot = false;
		IsDead = false;
		LastPrepare = null;
		IsThirdPartyVisibleInternal = false;
		GetItem(41).SetUIActive(false);
		GetItem(24).SetUIActive(false);
		ApplySlotVisualState(flag ? ESlotVisualState.Matching : ESlotVisualState.Empty);
		SlotExtensionRegistry.InvokeRefresh(Extensions, FormationDefine.CreateEmptySlotDisplayData());
	}

	public void SetCanAddRole(bool canAddRole)
	{
		GetItem(3).SetUIActive(canAddRole);
		GetItem(4).SetUIActive(!canAddRole);
	}

	public void RefreshPrepareState(Nullable playerUiState = null)
	{
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (playerUiState.HasValue && LastPrepare != null)
		{
			LastPrepare = new IRoleSlotDisplayData.PrepareData
			{
				IsRoleConflict = LastPrepare.IsRoleConflict,
				ShouldSuppressByGameplay = LastPrepare.ShouldSuppressByGameplay,
				PlayerUiState = playerUiState,
				IsHost = LastPrepare.IsHost
			};
		}
		if (VisualState == ESlotVisualState.Matching)
		{
			return;
		}
		if (LastPrepare == null)
		{
			ApplySlotVisualState((ConfigId.HasValue && ConfigId != 0) ? ESlotVisualState.Normal : ESlotVisualState.Empty);
			return;
		}
		if (LastPrepare.IsRoleConflict && !LastPrepare.ShouldSuppressByGameplay)
		{
			GetItem(24).SetUIActive(false);
			ApplySlotVisualState(ESlotVisualState.Conflict);
			return;
		}
		GetItem(24).SetUIActive(IsDead);
		Nullable playerUiState2 = LastPrepare.PlayerUiState;
		if (!playerUiState2.HasValue)
		{
			ApplySlotVisualState((ConfigId.HasValue && ConfigId != 0) ? ESlotVisualState.Normal : ESlotVisualState.Empty);
			return;
		}
		EMatchPlayerUiState value = playerUiState2.Value;
		if ((int)value != 4)
		{
			if ((int)value == 5)
			{
				ApplySlotVisualState(ESlotVisualState.Preparing);
				if (CurrentPrepareState != playerUiState2)
				{
					LevelSequencePlayer.PlayLevelSequenceByName("Connecting");
				}
				CurrentPrepareState = playerUiState2;
			}
			else
			{
				ApplySlotVisualState((ConfigId.HasValue && ConfigId != 0) ? ESlotVisualState.Normal : ESlotVisualState.Empty);
				CurrentPrepareState = (EMatchPlayerUiState)0;
			}
		}
		else if (LastPrepare.IsHost)
		{
			ApplySlotVisualState(ESlotVisualState.Normal);
		}
		else
		{
			ApplySlotVisualState(ESlotVisualState.Ready);
			if (CurrentPrepareState != playerUiState2)
			{
				LevelSequencePlayer.PlayLevelSequenceByName("Match");
			}
			CurrentPrepareState = playerUiState2;
		}
	}

	public void SetMatchState(bool isMatching)
	{
		if (VisualState == ESlotVisualState.Matching == isMatching)
		{
			return;
		}
		ESlotVisualState state = (isMatching ? ESlotVisualState.Matching : ((ConfigId.HasValue && ConfigId != 0) ? ESlotVisualState.Normal : ESlotVisualState.Empty));
		if (!isMatching)
		{
			GetItem(41).SetUIActive(ConfigId.HasValue && ConfigId != 0);
		}
		if (ConfigId.HasValue && ConfigId != 0)
		{
			if (isMatching)
			{
				PlayerInLevelSequencePlayer?.StopSequenceByKey("PlayerIn", needEvent: false, toLastFrame: true);
				LevelSequencePlayer?.StopSequenceByKey("LocationNotice", needEvent: false, toLastFrame: true);
				PlayerOutLevelSequencePlayer?.PlayLevelSequenceByName("PlayerOut");
				LevelSequencePlayer?.PlayLevelSequenceByName("Matching");
			}
			else
			{
				PlayerOutLevelSequencePlayer?.StopSequenceByKey("PlayerOut");
				LevelSequencePlayer?.StopSequenceByKey("LocationNotice", needEvent: false, toLastFrame: true);
				LevelSequencePlayer?.StopSequenceByKey("Matching", needEvent: false, toLastFrame: true);
				LevelSequencePlayer? playerInLevelSequencePlayer = PlayerInLevelSequencePlayer;
				if (playerInLevelSequencePlayer == null || !playerInLevelSequencePlayer.IsPlayingSequence("PlayerIn"))
				{
					PlayerInLevelSequencePlayer?.PlayLevelSequenceByName("PlayerIn");
				}
				else
				{
					PlayerInLevelSequencePlayer?.ReplaySequenceByKey("PlayerIn");
				}
			}
		}
		ApplySlotVisualState(state);
		if (!isMatching)
		{
			RefreshPrepareState();
		}
	}

	public void SetMatchTime(int time)
	{
		GetText(23).SetText(TimeUtil.Instance.GetTimeString(time), true);
	}

	public void RefreshThirdPartyItem(string? onlineId)
	{
		if (!IsThirdPartyVisibleInternal)
		{
			UUIItem? item = GetItem(28);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIText? text = GetText(30);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUITexture? texture = GetTexture(29);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(28);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		bool num = onlineId != null && onlineId != "";
		UUIText text2 = GetText(30);
		UUITexture texture2 = GetTexture(29);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		if (!num)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "CrossNetworkPlayer_Name");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_PlatformPcPhoneWhite" + ELogoSize.Medium.ToValue());
			SetTextureByPath(resourcePath, texture2);
			return;
		}
		if (text2 != null)
		{
			text2.SetText(onlineId, true);
		}
		string thirdPartyWhiteLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyWhiteLogoTexturePath(ELogoSize.Medium);
		SetTextureByPath(thirdPartyWhiteLogoTexturePath, texture2);
	}

	private void RefreshDeadStateForSpecialTrialRole(int roleId, bool canUseSpecialTrialRole)
	{
		UUIItem item = GetItem(35);
		if (!RoleUtils.IsSpecialTrialRole(roleId))
		{
			item.SetUIActive(false);
			return;
		}
		if (!canUseSpecialTrialRole)
		{
			item.SetUIActive(true);
			return;
		}
		item.SetUIActive(false);
		IsDead = Provider.ResolveSpecialTrialDeadState(roleId);
		GetItem(24).SetUIActive(IsDead);
	}

	protected override UUISprite? GetPingSprite()
	{
		return GetSprite(14);
	}

	protected override UUIText? GetNameText()
	{
		return GetText(8);
	}

	protected override UUIArtText? GetLevelArtText()
	{
		return GetArtText(9);
	}

	public override AActor GetRoleItemOwner()
	{
		return ((UActorComponent)GetItem(5)).GetOwner();
	}

	public override AActor GetPanelRoleItemOwner()
	{
		return ((UActorComponent)GetItem(42)).GetOwner();
	}

	public override AActor? GetLikeItemOwner()
	{
		UUIItem? item = GetItem(33);
		if (item == null)
		{
			return null;
		}
		return ((UActorComponent)item).GetOwner();
	}

	public override AActor? GetTrialRoleItemOwner()
	{
		UUIItem? item = GetItem(34);
		if (item == null)
		{
			return null;
		}
		return ((UActorComponent)item).GetOwner();
	}

	public override UUIItem? GetChooseButtonRoot()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(0);
		Nullable val = ((button != null) ? new Nullable(((ULGUIBehaviour)button).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	public override AActor? GetSkillBranchToggleItemOwner()
	{
		UUIItem? item = GetItem(40);
		if (item == null)
		{
			return null;
		}
		return ((UActorComponent)item).GetOwner();
	}
}
