using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTeamEditSlot : UiPanelBase, IDraggableSlot
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass46_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateRoleInfo_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass46_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0139: Unknown result type (might be due to invalid IL or missing references)
				//IL_013e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0146: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0100: Unknown result type (might be due to invalid IL or missing references)
				//IL_0104: Unknown result type (might be due to invalid IL or missing references)
				//IL_0109: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_011e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0120: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass46_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(obj.roleConfig.Id);
						if (rogueResBondRole.HasValue)
						{
							List<IRogueBattleRoleBondUpdateInfo> list2 = new List<IRogueBattleRoleBondUpdateInfo>();
							RogueResBondRole value = rogueResBondRole.Value;
							IEnumerator<int> enumerator = value.BondIdsIter().GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(current);
									RogueBattleRoleBondUpdateInfo item = new RogueBattleRoleBondUpdateInfo
									{
										OldRoleBondInfo = roleBondDataById,
										NewRoleBondInfo = roleBondDataById,
										AddStar = 0
									};
									list2.Add(item);
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator?.Dispose();
								}
							}
							list2.Sort(RogueBattleDefine.SortRogueBattleRoleBondUpdateInfo);
							list.Add(obj._003C_003E4__this.FetterLayout.RefreshByDataAsync(list2));
						}
						UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CUpdateRoleInfo_003Eb__1_003Ed>(ref val2, ref this);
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
					int linkId = obj.formationData.LinkId;
					if (linkId != 0)
					{
						obj._003C_003E4__this.FetterLayout.GetLayoutItemByKey(linkId)?.SetLinkEffectOn(bOn: true);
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

		public UUIItem roleItem;

		public USpineSkeletonAnimationComponent roleSpine;

		public float[] param;

		public RoleInfo roleConfig;

		public RogueBattleTeamEditSlot _003C_003E4__this;

		public RogueResFormation formationData;

		internal void _003CUpdateRoleInfo_003Eb__0()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			roleItem.SetAlpha(1f);
			roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
			roleItem.SetAnchorOffsetX(param[0]);
			roleItem.SetAnchorOffsetY(param[1]);
			roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
		}

		[AsyncStateMachine(typeof(_003C_003CUpdateRoleInfo_003Eb__1_003Ed))]
		internal UniTask _003CUpdateRoleInfo_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateRoleInfo_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateRoleInfo_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleTeamEditSlot _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleTeamEditSlot rogueBattleTeamEditSlot = _003C_003E4__this;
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
						goto IL_010d;
					}
					rogueBattleTeamEditSlot.ElementItem = new RogueBattleTokenElement();
					RogueBattleTokenElement? elementItem = rogueBattleTeamEditSlot.ElementItem;
					AActor owner = ((UActorComponent)rogueBattleTeamEditSlot.GetItem(5)).GetOwner();
					val2 = elementItem.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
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
				rogueBattleTeamEditSlot.DragStateItem = new FormationRoleDragStateItem();
				val2 = rogueBattleTeamEditSlot.DragStateItem.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamEditSlot.GetItem(18)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_010d;
				IL_010d:
				val.GetResult();
				rogueBattleTeamEditSlot.FetterLayout = new GenericLayout<RogueBattleTeamEditFetterIconItem, IRogueBattleRoleBondUpdateInfo>((UUILayoutBase)(object)rogueBattleTeamEditSlot.GetVerticalLayout(7), () => new RogueBattleTeamEditFetterIconItem());
				rogueBattleTeamEditSlot.LevelSequencePlayer = new LevelSequencePlayer(rogueBattleTeamEditSlot.RootItem);
				rogueBattleTeamEditSlot.CircleInLevelSequencePlayer = new LevelSequencePlayer(rogueBattleTeamEditSlot.RootItem);
				rogueBattleTeamEditSlot.CircleOutLevelSequencePlayer = new LevelSequencePlayer(rogueBattleTeamEditSlot.RootItem);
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

	public Action<ULGUIPointerEventData?, int, int, int>? OnPointDown;

	public Action? OnDragStart;

	public Action<ULGUIPointerEventData?>? OnDragMove;

	public Action<bool> OnDragEnd;

	public Action<UUIItem, int, int, int>? OnGamePadDown;

	private int? SkinId;

	private FormationRoleDragStateItem? DragStateItem;

	private UUIItem? RoleItem;

	private bool NeedTick;

	private bool StartDrag;

	private float StartDragTime;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? CircleInLevelSequencePlayer;

	private LevelSequencePlayer? CircleOutLevelSequencePlayer;

	public int ConfigId;

	public int Index;

	public RogueBattleTokenElement? ElementItem;

	protected GenericLayout<RogueBattleTeamEditFetterIconItem, IRogueBattleRoleBondUpdateInfo>? FetterLayout;

	public Action<int>? OnClickCallBack;

	private bool HaveCustomShield;

	private bool IsPlayingCircleIn;

	public RogueBattleTeamEditSlot(int index)
	{
		Index = index;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(USpineSkeletonAnimationComponent)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIVerticalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(17, typeof(UUIDraggableComponent)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnSelf)) };
	}

	private void OnBtnSelf()
	{
		OnClickCallBack?.Invoke(Index);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIDraggableComponent? draggable = GetDraggable(17);
		draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
		RoleItem = GetItem(1);
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.RogueResNewRoleFlagChange, (Action)RefreshRedDot);
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RogueResNewRoleFlagChange, (Action)RefreshRedDot);
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	private void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		if (FormationViewDragController.DraggingIndex == Index + 1)
		{
			FormationViewDragController.DraggingIndex = 0;
			NeedTick = false;
			EndShowDragItem();
			StopMove();
		}
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		if (ConfigId != 0)
		{
			if (FormationViewDragController.DraggingIndex != 0)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)5, "RogueBattleTeamEditSlot-CanDragStart-false", default(ReadOnlySpan<(string, object)>));
				return;
			}
			FormationViewDragController.DraggingIndex = Index + 1;
			NeedTick = true;
			StartDragTime = 0f;
			OnPointDown?.Invoke(eventData, ConfigId, SkinId.GetValueOrDefault(), Index + 1);
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		if (eventData != null && StartDrag)
		{
			OnDragMove?.Invoke(eventData);
		}
	}

	public void OnTick(float delta)
	{
		if (NeedTick)
		{
			StartDragTime += delta;
			if (StartDragTime > 750f)
			{
				StartMoveDragItem();
			}
			else if (StartDragTime > 250f)
			{
				StartShowDragItem();
			}
		}
	}

	public int? GetConfigId()
	{
		return ConfigId;
	}

	public void Reset()
	{
		NeedTick = false;
		StartDrag = false;
		StartDragTime = 0f;
	}

	private void StartShowDragItem()
	{
		if (IsPlayingCircleIn)
		{
			CircleInLevelSequencePlayer?.StopCurrentSequence();
			CircleOutLevelSequencePlayer?.PlaySequencePurely("CircleOut");
			IsPlayingCircleIn = false;
		}
		if (!HaveCustomShield)
		{
			FormationViewDragController.SetCustomShield(active: false);
			HaveCustomShield = true;
		}
		GetItem(20).SetUIActive(false);
		DragStateItem?.SetBarFill((StartDragTime - 250f) / 500f);
	}

	public void EndShowDragItem()
	{
		if (IsPlayingCircleIn)
		{
			CircleInLevelSequencePlayer?.StopCurrentSequence();
			CircleOutLevelSequencePlayer?.PlaySequencePurely("CircleOut");
			IsPlayingCircleIn = false;
		}
		if (HaveCustomShield)
		{
			FormationViewDragController.SetCustomShield(active: true);
			HaveCustomShield = false;
		}
		GetItem(20).SetUIActive(false);
		DragStateItem?.SetBarFill(0f);
	}

	public void GamePadUp(bool isCancel = false)
	{
		if (ConfigId != 0 && FormationViewDragController.DraggingIndex == Index + 1)
		{
			FormationViewDragController.DraggingIndex = 0;
			NeedTick = false;
			EndShowDragItem();
			StopMove(isCancel);
		}
	}

	public void GamePadPress()
	{
		if (ConfigId != 0)
		{
			if (FormationViewDragController.DraggingIndex != 0)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)5, "FormationRoleView-CanDragStart-false", default(ReadOnlySpan<(string, object)>));
				return;
			}
			FormationViewDragController.DraggingIndex = Index + 1;
			NeedTick = true;
			StartDragTime = 0f;
			OnGamePadDown?.Invoke(RootItem, ConfigId, SkinId.GetValueOrDefault(), Index + 1);
		}
	}

	public void GamePadRelease()
	{
		if (!StartDrag)
		{
			if (OnClickCallBack != null)
			{
				OnClickCallBack(Index + 1);
			}
			GamePadUp();
		}
	}

	public void MouseCancelDrag()
	{
		if (ConfigId != 0 && FormationViewDragController.DraggingIndex == Index + 1)
		{
			FormationViewDragController.DraggingIndex = 0;
			NeedTick = false;
			EndShowDragItem();
			StopMove(true);
		}
	}

	private void StartMoveDragItem()
	{
		if (!StartDrag)
		{
			StartDrag = true;
			EndShowDragItem();
			OnDragStart?.Invoke();
			RoleItem.SetUIActive(false);
		}
	}

	private void StopMove(bool? isCancel = null)
	{
		if (ConfigId != 0 && StartDrag)
		{
			StartDrag = false;
			RoleItem.SetUIActive(true);
			OnDragEnd?.Invoke(isCancel == true);
		}
	}

	public void ShowOtherItemUpState()
	{
		if (!IsPlayingCircleIn && !StartDrag)
		{
			CircleInLevelSequencePlayer?.PlaySequencePurely("CircleIn");
			IsPlayingCircleIn = true;
			GetItem(20).SetUIActive(true);
		}
	}

	public void RefreshLockItemState(bool isDrag)
	{
		if (!isDrag)
		{
			GetItem(19).SetUIActive(false);
			GetItem(21).SetUIActive(true);
		}
		else if (ConfigId <= 0)
		{
			GetItem(19).SetUIActive(true);
			GetItem(21).SetUIActive(false);
		}
	}

	private void OnInputAnyKey(bool bPress, FKey key)
	{
		if ((StartDrag & bPress) && !Info.Instance.IsInGamepad())
		{
			MouseCancelDrag();
		}
	}

	public int GetPlayerId()
	{
		return PlayerInfoModel.Instance.GetId().GetValueOrDefault();
	}

	public void UpdateRoleInfo(int configId, int formationIndex)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass46_0 CS_0024_003C_003E8__locals23 = new _003C_003Ec__DisplayClass46_0();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		CS_0024_003C_003E8__locals23.formationData = RogueBattleModel.Instance.GetFormationDataByIndex(formationIndex);
		RefreshRedDot();
		GetText(6).SetText((Index + 1).ToString(), true);
		if (configId == 0)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			SetAnimState(configId);
			ConfigId = configId;
			return;
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(configId);
		CS_0024_003C_003E8__locals23.roleConfig = roleDataById.GetRoleConfig();
		int incIdByRoleId = RogueBattleModel.Instance.GetIncIdByRoleId(configId);
		RogueResRole roleInfoById = RogueBattleModel.Instance.GetRoleInfoById(incIdByRoleId);
		int roleSkinId = roleDataById.GetRoleSkinId();
		SkinId = roleSkinId;
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
		CS_0024_003C_003E8__locals23.roleSpine = GetSpine(2);
		CS_0024_003C_003E8__locals23.roleItem = (UUIItem)((UActorComponent)CS_0024_003C_003E8__locals23.roleSpine).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		CS_0024_003C_003E8__locals23.roleItem.SetAlpha(0f);
		string formationSpineAtlas;
		RoleSkin value;
		if (!roleSkinConfig.HasValue)
		{
			formationSpineAtlas = CS_0024_003C_003E8__locals23.roleConfig.FormationSpineAtlas;
		}
		else
		{
			value = roleSkinConfig.Value;
			formationSpineAtlas = value.FormationSpineAtlas;
		}
		string atlasPath = formationSpineAtlas;
		string formationSpineSkeletonData;
		if (!roleSkinConfig.HasValue)
		{
			formationSpineSkeletonData = CS_0024_003C_003E8__locals23.roleConfig.FormationSpineSkeletonData;
		}
		else
		{
			value = roleSkinConfig.Value;
			formationSpineSkeletonData = value.FormationSpineSkeletonData;
		}
		string skeletonPath = formationSpineSkeletonData;
		float[] param;
		if (!roleSkinConfig.HasValue)
		{
			param = new float[3] { 0f, 0f, 1f };
		}
		else
		{
			value = roleSkinConfig.Value;
			param = value.SpineParam();
		}
		CS_0024_003C_003E8__locals23.param = param;
		UniTaskExtensions.ContinueWith(SetSpineAssetByPath(atlasPath, skeletonPath, CS_0024_003C_003E8__locals23.roleSpine), (Action)(() =>
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			CS_0024_003C_003E8__locals23.roleItem.SetAlpha(1f);
			CS_0024_003C_003E8__locals23.roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
			CS_0024_003C_003E8__locals23.roleItem.SetAnchorOffsetX(CS_0024_003C_003E8__locals23.param[0]);
			CS_0024_003C_003E8__locals23.roleItem.SetAnchorOffsetY(CS_0024_003C_003E8__locals23.param[1]);
			CS_0024_003C_003E8__locals23.roleItem.SetUIItemScale(new FVector(CS_0024_003C_003E8__locals23.param[2], CS_0024_003C_003E8__locals23.param[2], CS_0024_003C_003E8__locals23.param[2]));
		}));
		ElementItem?.Refresh(CS_0024_003C_003E8__locals23.roleConfig.ElementId, isSelected: false, 0);
		GetText(3).SetText(roleDataById.GetName(), true);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "RogueRes_FightFormation_RoleLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(MapRogueModel.Instance.GetRogueRoleLevel()));
		GetText(9).SetText(roleInfoById.Level.ToString(), true);
		UiAsyncTask task = new UiAsyncTask("RogueBattleTeamEditSlot.UpdateRoleInfo", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass46_0._003C_003CUpdateRoleInfo_003Eb__1_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass46_0._003C_003CUpdateRoleInfo_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals23;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass46_0._003C_003CUpdateRoleInfo_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
		SetAnimState(configId);
		ConfigId = configId;
	}

	private void RefreshRedDot()
	{
		bool flag = Index == 0;
		bool rogueResNewRoleFlag = RogueBattleModel.Instance.GetRogueResNewRoleFlag();
		GetItem(10).SetUIActive(flag & rogueResNewRoleFlag);
	}

	private void SetAnimState(int configId)
	{
		if (ConfigId == configId)
		{
			return;
		}
		if (configId == 0)
		{
			LevelSequencePlayer?.StopSequenceByKey("PlayerIn");
			LevelSequencePlayer? levelSequencePlayer = LevelSequencePlayer;
			if (levelSequencePlayer != null && levelSequencePlayer.IsPlayingSequence("PlayerOut"))
			{
				LevelSequencePlayer.ReplaySequenceByKey("PlayerOut");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("PlayerOut");
			}
		}
		else
		{
			LevelSequencePlayer?.StopSequenceByKey("PlayerOut");
			LevelSequencePlayer? levelSequencePlayer2 = LevelSequencePlayer;
			if (levelSequencePlayer2 != null && levelSequencePlayer2.IsPlayingSequence("PlayerIn"))
			{
				LevelSequencePlayer.ReplaySequenceByKey("PlayerIn");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("PlayerIn");
			}
		}
	}
}
