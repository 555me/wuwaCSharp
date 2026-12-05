using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class LockPredictedHandle : HudUnitHandleBase
{
	private static readonly FName _hitCaseSocket = new FName("HitCase");

	private readonly Vector2D ScreenPos = new Vector2D();

	private LockPredictedUnit? LockPredictedUnit;

	private bool IsLoading;

	private bool HasTag;

	private ITagTask? TagTask;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		ListenEntityTag();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRoleNextTick);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.BattleUiCurRoleDataChangedNextTick, OnChangeRoleNextTick);
	}

	private void OnChangeRoleNextTick(int newEntityId, int oldEntityId)
	{
		ListenEntityTag();
	}

	private void ListenEntityTag()
	{
		EndTagTask();
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData == null)
		{
			return;
		}
		EntityHandle? entityHandle = curRoleData.EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			return;
		}
		BaseTagComponent gameplayTagComponent = curRoleData.GameplayTagComponent;
		if (gameplayTagComponent != null)
		{
			HasTag = gameplayTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.预测锁定"]);
			TagTask = gameplayTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.预测锁定"], OnTagChange);
			if (!HasTag)
			{
				Deactivate();
			}
		}
	}

	private void OnTagChange(int tagId, bool bTagExists)
	{
		HasTag = bTagExists;
		if (!HasTag)
		{
			Deactivate();
		}
	}

	protected override void OnDestroyed()
	{
		LockPredictedUnit = null;
		EndTagTask();
	}

	private void EndTagTask()
	{
		HasTag = false;
		if (TagTask != null)
		{
			TagTask.EndTask();
			TagTask = null;
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (IsLoading || !HasTag)
		{
			return;
		}
		LockOnInfo targetInfo = GetTargetInfo();
		if (targetInfo != null)
		{
			EntityHandle? entityHandle = targetInfo.EntityHandle;
			if (entityHandle != null && entityHandle.Valid)
			{
				Nullable worldLocation = GetWorldLocation(targetInfo);
				if (!worldLocation.HasValue)
				{
					Deactivate();
					return;
				}
				if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(worldLocation.Value, ScreenPos))
				{
					Deactivate();
					return;
				}
				Activate();
				if (LockPredictedUnit != null)
				{
					UUIItem? rootItem = LockPredictedUnit.GetRootItem();
					if (rootItem != null)
					{
						rootItem.SetAnchorOffset(ScreenPos.ToUeVector2D(false));
					}
				}
				return;
			}
		}
		Deactivate();
	}

	public void Activate()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (LockPredictedUnit != null)
		{
			LockPredictedUnit.Activate();
		}
		else
		{
			if (IsLoading)
			{
				return;
			}
			IsLoading = true;
			UniTaskExtensions.ContinueWith<LockPredictedUnit>(NewHudUnit<LockPredictedUnit>(typeof(LockPredictedUnit), "UiItem_SuoDingArrow"), (Action<LockPredictedUnit>)((LockPredictedUnit lockPredictedUnit) =>
			{
				if (lockPredictedUnit != null)
				{
					IsLoading = false;
					LockPredictedUnit = lockPredictedUnit;
				}
			}));
		}
	}

	public void Deactivate()
	{
		if (LockPredictedUnit != null)
		{
			LockPredictedUnit.Deactivate();
		}
	}

	public LockOnInfo? GetTargetInfo()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return null;
		}
		return ((Entity)getCurrentEntity.Entity).CheckGetComponent<CharacterLockOnComponent>().GetPredictedLockOnTarget();
	}

	protected Nullable GetWorldLocation(LockOnInfo targetInfo)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = targetInfo.EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			return null;
		}
		AActor owner = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().Owner;
		if (!(owner is TsBaseCharacter))
		{
			return null;
		}
		USkeletalMeshComponent mesh = ((ACharacter)(owner as TsBaseCharacter)).Mesh;
		Nullable val = FNameUtil.GetDynamicFName(targetInfo.SocketName);
		if (!val.HasValue || !((USceneComponent)mesh).DoesSocketExist(val.Value))
		{
			val = _hitCaseSocket;
		}
		return ((USceneComponent)mesh).D_GetSocketLocation(val.Value);
	}

	public LockPredictedHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}

	static LockPredictedHandle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
