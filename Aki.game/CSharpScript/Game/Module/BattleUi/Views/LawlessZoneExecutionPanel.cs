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
using CSharpScript.Game.Module.SkillButtonUi;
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
		SkillButton,
		TexIcon
	}

	private enum EDesktopType
	{
		KeyItem,
		NodeItem,
		TexIcon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__29 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__29>(ref val2, ref this);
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
	private struct _003CNewKeyItem_003Ed__32 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeyItem_003Ed__32>(ref val2, ref this);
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
	private struct _003COnBeforeHideAsync_003Ed__38 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeHideAsync_003Ed__38>(ref val, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__31 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__31>(ref val, ref this);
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

	private UUITexture? TexIcon;

	private InputMultiKeyItem? KeyItem;

	private TimerHandle? CloseTimer;

	private CustomPromise? Promise;

	private BattleUiChildViewData? ChildViewData;

	private bool ChildVisible = true;

	private Nullable ButtonConfig;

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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		ChildViewData = BattleUiModel.Instance.ChildViewData;
		ChildVisible = ChildViewData.GetChildVisible(EBattleUiChild.BattleHud);
		ButtonConfig = SkillButtonConfig.Instance.GetBehaviorCommonButtonConfig(2004);
		InteractionShowDelay = ConfigCommonParamById.GetFloatConfig("WeaknessInteractionShowDelay").Value;
		UniTaskExtensions.Forget(Initialize(parentItem));
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__29))]
	public UniTask Initialize(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		if (Info.Instance.IsInTouch())
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIButtonComponent));
			num2++;
			span[num2] = (1, typeof(UUITexture));
			ComponentRegisterInfos = list;
			num2 = 1;
			List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
			num = 0;
			span2[num] = (0, new Action(OnClickSkillButton));
			BtnBindInfo = list2;
		}
		else
		{
			int num = 3;
			List<(int, Type)> list3 = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list3, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list3);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIItem));
			num2++;
			span[num2] = (2, typeof(UUITexture));
			ComponentRegisterInfos = list3;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__31))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewKeyItem_003Ed__32))]
	private UniTask<bool> NewKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeyItem_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeyItem_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		if (Info.Instance.IsInTouch())
		{
			TexIcon = GetTexture(1);
		}
		else
		{
			TexIcon = GetTexture(2);
		}
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.StopPlayingSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		IsClicked = false;
		RefreshIcon();
	}

	protected override void OnAfterHide()
	{
		TempMonsterEntityHandle = null;
	}

	private void RefreshIcon()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (TexIcon == null)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			Nullable roleConfig = ((Entity)getCurrentEntity.Entity).GetComponent<CreatureDataComponent>().GetRoleConfig();
			int num;
			if (!roleConfig.HasValue)
			{
				num = 1;
			}
			else
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				num = valueOrDefault.WeaponType;
			}
			int num2 = num;
			BehaviorCommonButton value = ButtonConfig.Value;
			string skillIcon = value.SkillIcons(num2 - 1);
			SetSkillIcon(skillIcon);
		}
	}

	private void SetSkillIcon(string skillIconPath)
	{
		if (string.IsNullOrEmpty(skillIconPath) || SkillIconPath == skillIconPath)
		{
			return;
		}
		if (SetTextureHandleId != 0)
		{
			ResourceSystem.Instance.CancelAsyncLoad(SetTextureHandleId);
		}
		IsLoadingSkillIcon = true;
		SkillIconPath = skillIconPath;
		SetTextureHandleId = ResourceSystem.Instance.LoadAsync<UTexture>(skillIconPath, (Action<UTexture, string>)((UTexture? textureData, string _) =>
		{
			IsLoadingSkillIcon = false;
			if (TexIcon != null && !(SkillIconPath != skillIconPath))
			{
				if (textureData == null)
				{
					((UUIItem)TexIcon).SetUIActive(false);
				}
				else
				{
					((UUITextureBase)TexIcon).SetTexture(textureData);
					((UUIItem)TexIcon).SetUIActive(true);
				}
			}
		}), 103, "js_undefined");
		SkillIconPath = skillIconPath;
		if (IsLoadingSkillIcon)
		{
			((UUIItem)TexIcon).SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeHideAsync_003Ed__38))]
	protected override UniTask OnBeforeHideAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeHideAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeHideAsync_003Ed__38>(ref obj);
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
		TexIcon = null;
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
			RefreshIcon();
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
			RefreshIcon();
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
