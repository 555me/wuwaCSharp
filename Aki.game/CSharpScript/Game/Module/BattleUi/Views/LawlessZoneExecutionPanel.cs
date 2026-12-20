using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class LawlessZoneExecutionPanel : ExecutionPanelBase
{
	private enum EChildType
	{
		SkillButton
	}

	private enum EDesktopType
	{
		KeyItem,
		NodeItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LawlessZoneExecutionPanel _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LawlessZoneExecutionPanel lawlessZoneExecutionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = lawlessZoneExecutionPanel.CreateByResourceIdAsync("UiItem_FightSkillDeathBossB", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__27>(ref val2, ref this);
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
				lawlessZoneExecutionPanel.RefreshVisible();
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
	private struct _003CNewKeyItem_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LawlessZoneExecutionPanel _003C_003E4__this;

		private InputMultiKeyItem _003CkeyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LawlessZoneExecutionPanel lawlessZoneExecutionPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkeyItem_003E5__2 = new InputMultiKeyItem();
					AActor owner = ((UActorComponent)lawlessZoneExecutionPanel.GetItem(0)).GetOwner();
					UniTask val = _003CkeyItem_003E5__2.CreateByActorAsync(owner);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeyItem_003Ed__30>(ref val2, ref this);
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
				lawlessZoneExecutionPanel.KeyItem = _003CkeyItem_003E5__2;
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = "通用交互"
				};
				lawlessZoneExecutionPanel.KeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem);
				lawlessZoneExecutionPanel.KeyItem.SetActive(visibility: true);
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyItem_003E5__2 = null;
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
	private struct _003COnBeforeHideAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LawlessZoneExecutionPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected Obj, but got Unknown
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LawlessZoneExecutionPanel lawlessZoneExecutionPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					lawlessZoneExecutionPanel.LevelSequencePlayer?.StopPlayingSequence();
					if (lawlessZoneExecutionPanel.Promise != null)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "重复调用隐藏", default(ReadOnlySpan<(string, object)>));
						lawlessZoneExecutionPanel.Promise.SetResult();
					}
					lawlessZoneExecutionPanel.Promise = new CustomPromise();
					lawlessZoneExecutionPanel.CloseTimer = TimerSystem.Instance.Delay((TTimerAction)lawlessZoneExecutionPanel.OnCloseAnimTimerEnd, 300f, (Stat)null, (string)null, true, 1f);
					if (Info.Instance.IsInTouch())
					{
						if (lawlessZoneExecutionPanel.IsClicked)
						{
							lawlessZoneExecutionPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Success");
						}
						else
						{
							lawlessZoneExecutionPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
						}
					}
					else if (lawlessZoneExecutionPanel.IsClicked)
					{
						lawlessZoneExecutionPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Pre");
					}
					else
					{
						lawlessZoneExecutionPanel.LevelSequencePlayer?.PlayLevelSequenceByName("Close");
					}
					UniTask promise = lawlessZoneExecutionPanel.Promise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__34>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LawlessZoneExecutionPanel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LawlessZoneExecutionPanel lawlessZoneExecutionPanel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (Info.Instance.IsInTouch())
					{
						goto IL_0079;
					}
					val = lawlessZoneExecutionPanel.NewKeyItem().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__29>(ref val, ref this);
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
				goto IL_0079;
				IL_0079:
				lawlessZoneExecutionPanel.AddEvents();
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

	private const float CLOSE_ANIM_TIME = 300f;

	private const EBattleUiChild ChildType = EBattleUiChild.BattleHud;

	private readonly FName hitCaseSocket = new FName("HitCase");

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly Vector2D ScreenPos = new Vector2D();

	private EntityHandle? MonsterEntityHandle;

	private int LastMonsterEntityId;

	private InputMultiKeyItem? KeyItem;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private BattleUiChildViewData? ChildViewData;

	private bool ChildVisible = true;

	private bool IsClicked;

	private string? SkillIconPath;

	private int SetTextureHandleId;

	private bool IsLoadingSkillIcon;

	private bool IsInScreen;

	private EntityHandle? TempMonsterEntityHandle;

	private TimerHandle? InteractionShowTimer;

	private bool CurVisible;

	private bool TargetVisible;

	private TimerHandle? NextTick;

	private float InteractionShowDelay;

	private bool LogicVisible;

	public override void Init(UUIItem parentItem)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		InteractionShowDelay = ConfigCommonParamById.GetFloatConfig("WeaknessInteractionShowDelay").Value;
		UniTaskExtensions.Forget(Initialize(parentItem));
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__27))]
	public UniTask Initialize(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		if (Info.Instance.IsInTouch())
		{
			int num = 1;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = (0, typeof(UUIButtonComponent));
			ComponentRegisterInfos = list;
			index = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(index);
			CollectionsMarshal.SetCount(list2, index);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action(OnClickSkillButton));
			BtnBindInfo = list2;
		}
		else
		{
			int num = 2;
			List<(int, Type)> list3 = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list3, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list3);
			int index = 0;
			span[index] = (0, typeof(UUIItem));
			index++;
			span[index] = (1, typeof(UUIItem));
			ComponentRegisterInfos = list3;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewKeyItem_003Ed__30))]
	private UniTask<bool> NewKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeyItem_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeyItem_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.StopPlayingSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		IsClicked = false;
	}

	protected override void OnAfterHide()
	{
		TempMonsterEntityHandle = null;
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__34))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCloseAnimTimerEnd(float _)
	{
		CloseTimer = null;
		Promise.SetResult();
		Promise = null;
	}

	protected override void OnBeforeDestroy()
	{
		if (MonsterEntityHandle != null)
		{
			OnRemove();
		}
		if (CloseTimer != null)
		{
			TimerSystem.Instance.Remove(CloseTimer);
			CloseTimer = null;
			Promise.SetResult();
			Promise = null;
		}
		TempMonsterEntityHandle = null;
		RemoveEvents();
		RemoveNextTick();
		RemoveInteractionShowTimer(resetVisible: true);
	}

	private void AddEvents()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindAction("通用交互", OnInputAction);
		}
		ChildViewData.AddCallback(EBattleUiChild.BattleHud, OnBattleChildVisibleChanged);
	}

	private void RemoveEvents()
	{
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindAction("通用交互", OnInputAction);
		}
		ChildViewData.RemoveCallback(EBattleUiChild.BattleHud, OnBattleChildVisibleChanged);
	}

	private void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			OnInteract();
		}
	}

	private void OnClickSkillButton()
	{
		OnInteract();
	}

	private void OnInteract()
	{
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || !monsterEntityHandle.Valid)
		{
			OnRemove();
			return;
		}
		PawnInteractBaseComponent component = ((Entity)MonsterEntityHandle.Entity).GetComponent<PawnInteractBaseComponent>();
		if (component != null && component.IsPawnInteractive())
		{
			component.InteractPawn();
			IsClicked = true;
		}
	}

	private void OnBattleChildVisibleChanged()
	{
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		RefreshVisible();
	}

	public override void ShowByEntity(int entityId, ECustomOptionType? optionType)
	{
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || monsterEntityHandle.Id != entityId)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
			if (entityById == null)
			{
				OnRemove();
				return;
			}
			RemoveEntityEvents();
			MonsterEntityHandle = entityById;
			OnAdd();
		}
	}

	public override void HideByEntity(int entityId)
	{
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle != null && monsterEntityHandle.Id == entityId)
		{
			OnRemove();
		}
	}

	public void ChangeRole()
	{
		if (MonsterEntityHandle != null)
		{
			RefreshPlayerEntity();
		}
	}

	private void RefreshPlayerEntity()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			RefreshVisible();
		}
		else
		{
			AddEntityEvents();
		}
	}

	private void OnAdd()
	{
		RefreshPlayerEntity();
		RemoveInteractionShowTimer();
		BattleUiModel.Instance.SetExecutionInteractEnable(bEnable: true);
		BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: false);
		RefreshVisible();
	}

	private void OnRemove()
	{
		RemoveEntityEvents();
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle != null && monsterEntityHandle.Valid)
		{
			TempMonsterEntityHandle = MonsterEntityHandle;
		}
		MonsterEntityHandle = null;
		RefreshVisible();
		AddInteractionShowTimer();
		BattleUiModel.Instance.SetExecutionInteractEnable(bEnable: false);
	}

	private void AddEntityEvents()
	{
		if (MonsterEntityHandle != null && !EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(MonsterEntityHandle, EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(MonsterEntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void RemoveEntityEvents()
	{
		if (MonsterEntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTarget((object)MonsterEntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private void OnRemoveEntity(ERemoveEntityType eRemoveEntityType, EntityHandle entityHandle)
	{
		OnRemove();
	}

	public override void Tick(float delta)
	{
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		if (!IsShowOrShowing && !IsHiding)
		{
			if (IsLogicVisible() && ChildVisible)
			{
				RefreshActiveAndPosition();
				if (IsInScreen)
				{
					SetVisible(value: true);
				}
			}
		}
		else
		{
			RefreshActiveAndPosition();
			if (!IsInScreen && TargetVisible)
			{
				SetVisible(value: false);
			}
		}
	}

	private void RefreshActiveAndPosition()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null)
		{
			return;
		}
		EntityHandle? monsterEntityHandle = MonsterEntityHandle;
		if (monsterEntityHandle == null || !monsterEntityHandle.Valid)
		{
			EntityHandle? tempMonsterEntityHandle = TempMonsterEntityHandle;
			if (tempMonsterEntityHandle == null || !tempMonsterEntityHandle.Valid)
			{
				return;
			}
		}
		Nullable worldLocation = GetWorldLocation();
		if (worldLocation.HasValue)
		{
			IsInScreen = HudUnitUtils.PositionUtil.ProjectWorldToScreen(worldLocation.Value, ScreenPos);
			if (IsInScreen)
			{
				RootItem.SetAnchorOffset(ScreenPos.ToUeVector2D(false));
			}
		}
	}

	private Nullable GetWorldLocation()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = MonsterEntityHandle ?? TempMonsterEntityHandle;
		if (entityHandle == null)
		{
			return null;
		}
		if (!(((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().Owner is TsBaseCharacter tsBaseCharacter))
		{
			return null;
		}
		return ((USceneComponent)((ACharacter)tsBaseCharacter).Mesh).D_GetSocketLocation(hitCaseSocket);
	}

	private void RefreshVisible()
	{
		RefreshLogicVisible();
		if (IsLogicVisible() && ChildVisible)
		{
			if (!Info.Instance.IsInTouch())
			{
				RefreshActiveAndPosition();
			}
			else
			{
				IsInScreen = true;
			}
			if (IsInScreen)
			{
				SetVisible(value: true);
			}
			else
			{
				SetVisible(value: false);
			}
		}
		else
		{
			SetVisible(value: false);
		}
	}

	private void SetVisible(bool value)
	{
		TargetVisible = value;
		if (TargetVisible == CurVisible)
		{
			RemoveNextTick();
		}
		else
		{
			AddNextTick();
		}
	}

	private void AddNextTick()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (NextTick == null)
		{
			NextTick = TimerSystem.Instance.Next((TTimerAction)OnNextTick, (Stat)null, (string)null);
		}
	}

	private void RemoveNextTick()
	{
		if (NextTick != null)
		{
			TimerSystem.Instance.Remove(NextTick);
			NextTick = null;
		}
	}

	private void OnNextTick(float _)
	{
		NextTick = null;
		if (CurVisible == TargetVisible)
		{
			return;
		}
		CurVisible = TargetVisible;
		if (CurVisible)
		{
			Show();
			if (CloseTimer != null)
			{
				TimerSystem.Instance.Remove(CloseTimer);
				CloseTimer = null;
				Promise.SetResult();
				Promise = null;
			}
		}
		else
		{
			Hide();
		}
	}

	private bool IsLogicVisible()
	{
		return LogicVisible;
	}

	private void RefreshLogicVisible()
	{
		bool flag = MonsterEntityHandle?.Valid ?? false;
		int num = MonsterEntityHandle?.Id ?? 0;
		if (flag != LogicVisible || LastMonsterEntityId != num)
		{
			LogicVisible = flag;
			LastMonsterEntityId = num;
		}
	}

	private void AddInteractionShowTimer()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		RemoveInteractionShowTimer();
		InteractionShowTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: true);
			InteractionShowTimer = null;
		}), InteractionShowDelay, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveInteractionShowTimer(bool resetVisible = false)
	{
		if (InteractionShowTimer != null)
		{
			TimerSystem.Instance.Remove(InteractionShowTimer);
			InteractionShowTimer = null;
			if (resetVisible)
			{
				BattleUiModel.Instance.ChildViewData.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.InteractionHint, bVisible: true);
			}
		}
	}

	public LawlessZoneExecutionPanel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
	}
}
