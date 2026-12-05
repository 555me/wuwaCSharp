using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using UnrealEngine;

public class FollowShootAimHandle : HudUnitHandleBase
{
	private const int MAX_AIM_DISTANCE = 5000;

	private const string PROFILE_AIM_TRACE = "ProfileAimTrace";

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("[BattleView]FollowShootAimHandleTick", "", "");

	private FollowShootAimUnit? AimUnit;

	private int YellowTagId;

	private EntityHandle? EntityHandle;

	private BaseTagComponent? TagComponent;

	private readonly List<ITagTask> TagTaskList = new List<ITagTask>();

	private bool IsYellow;

	private readonly Vector AimedTraceLineStart = Vector.Create();

	private readonly Vector AimedTraceLineEnd = Vector.Create();

	private UTraceLineElement? AimedLineTraceElement;

	private int LastTraceFrame;

	private int LastTraceIndex;

	private FAsyncTraceDelegate? AimTraceDelegate;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		YellowTagId = GameplayTagDefine.EGameplayTagId["辅助机.黑海岸.黄门"];
		EntityHandle entityHandle = BattleUiModel.Instance.FormationData?.GetFollowerEntityHandle();
		RefreshEntity(entityHandle);
		AimTraceDelegate = DelegateUtils.ToManualReleaseDelegate<FAsyncTraceDelegate>((Delegate)new Action<bool, UTraceBaseElement, double, double>(AimTraceHitResultHandle));
	}

	private void RefreshEntity(EntityHandle? entityHandle)
	{
		if (entityHandle != EntityHandle)
		{
			RemoveEntityEvents();
			if (entityHandle == null || !entityHandle.Valid)
			{
				EntityHandle = null;
				return;
			}
			EntityHandle = entityHandle;
			WorldEntity? entity = EntityHandle.Entity;
			TagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			AddEntityEvents();
			IsYellow = TagComponent?.HasTag(YellowTagId) ?? false;
			RefreshUnit();
		}
	}

	private void RefreshUnit()
	{
		if (AimUnit != null)
		{
			AimUnit.RefreshState(IsYellow);
		}
	}

	protected override void OnDestroyed()
	{
		DestroyCameraAimUnit();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<bool, UTraceBaseElement, double, double>(AimTraceHitResultHandle));
		UTraceLineElement? aimedLineTraceElement = AimedLineTraceElement;
		if (aimedLineTraceElement != null)
		{
			((UTraceBaseElement)aimedLineTraceElement).Dispose();
		}
		AimedLineTraceElement = null;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool>(EEventName.SetFollowShootAimVisible, OnSetAimVisible);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		EventSystem.Instance.Remove<bool>(EEventName.SetFollowShootAimVisible, OnSetAimVisible);
	}

	private void AddEntityEvents()
	{
		ListenForTagAddOrRemove(YellowTagId, OnColorTagChanged);
		EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
	}

	private void RemoveEntityEvents()
	{
		foreach (ITagTask tagTask in TagTaskList)
		{
			tagTask?.EndTask();
		}
		TagTaskList.Clear();
		if (EntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)EntityHandle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	protected override void OnTick(float delta)
	{
		RefreshAimStatus();
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (EntityHandle == handle)
		{
			RemoveEntityEvents();
		}
	}

	private void OnColorTagChanged(int tagId, bool tagExist)
	{
		IsYellow = tagExist;
		RefreshUnit();
	}

	private void ListenForTagAddOrRemove(int tagId, Action<int, bool> callback)
	{
		ITagTask tagTask = TagComponent?.ListenForTagAddOrRemove(tagId, callback.Invoke);
		if (tagTask != null)
		{
			TagTaskList.Add(tagTask);
		}
	}

	private void OnSetAimVisible(bool bVisible)
	{
		if (bVisible)
		{
			EntityHandle entityHandle = BattleUiModel.Instance.FormationData?.GetFollowerEntityHandle();
			RefreshEntity(entityHandle);
			if (AimUnit == null)
			{
				NewCameraAimUnit();
				return;
			}
		}
		if (AimUnit != null)
		{
			AimUnit.SetVisible(bVisible);
		}
	}

	private void NewCameraAimUnit()
	{
		NewHudUnitWithReturn(typeof(FollowShootAimUnit), "UiItem_AimTransmit", out AimUnit, showAfterCreate: true, (FollowShootAimUnit _) =>
		{
			RefreshUnit();
		});
		AimUnit.SetVisible(bVisible: true);
	}

	private void DestroyCameraAimUnit()
	{
		if (AimUnit != null)
		{
			DestroyHudUnit(AimUnit);
			AimUnit = null;
		}
	}

	private void RefreshAimStatus()
	{
		FollowShootAimUnit? aimUnit = AimUnit;
		if (aimUnit != null && aimUnit.GetVisible())
		{
			AimTrace();
		}
	}

	private void AimTrace()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		Vector aimedTraceLineStart = AimedTraceLineStart;
		Vector aimedTraceLineEnd = AimedTraceLineEnd;
		FVectorDouble val = characterCameraManager.D_GetCameraLocation();
		aimedTraceLineStart.FromUeVector(ref val);
		FVector actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
		aimedTraceLineEnd.FromUeVector(ref actorForwardVector);
		aimedTraceLineEnd.MultiplyEqual(5000.0);
		aimedTraceLineEnd.AdditionEqual(aimedTraceLineStart);
		AimedLineTraceElement = AimedLineTraceElement ?? BulletModel.Instance.NewTraceElement<UTraceLineElement>(BulletModel.Instance.ObjectTypeTakeAim, (HashSet<EObjectTypeQuery>?)null, false);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)AimedLineTraceElement, (IVector)(object)aimedTraceLineStart);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)AimedLineTraceElement, (IVector)(object)aimedTraceLineEnd);
		TraceHandle val2 = TraceElementCommon.Instance.AsyncLineTrace(AimedLineTraceElement, "ProfileAimTrace", AimTraceDelegate);
		LastTraceFrame = val2.Frame;
		LastTraceIndex = val2.Index;
	}

	private void AimTraceHitResultHandle(bool result, UTraceBaseElement? element, double frame, double index)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Invalid comparison between Unknown and I4
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		try
		{
			if ((int)frame < LastTraceFrame || ((int)frame == LastTraceFrame && (int)index < LastTraceIndex))
			{
				return;
			}
			FollowShootAimUnit? aimUnit = AimUnit;
			if (aimUnit == null || !aimUnit.GetVisible())
			{
				return;
			}
			if (!result)
			{
				AimUnit.SetIsAimTarget(isAimTarget: false);
				return;
			}
			UKuroHitResult val = ((element != null) ? element.HitResult : null);
			if (val == null)
			{
				AimUnit.SetIsAimTarget(isAimTarget: false);
				return;
			}
			TArray<TWeakObjectPtr<AActor>> actors = val.Actors;
			int num = actors.Num();
			if (num <= 0)
			{
				AimUnit.SetIsAimTarget(isAimTarget: false);
				return;
			}
			for (int i = 0; i < num; i++)
			{
				TWeakObjectPtr<AActor> val2 = actors.Get(i);
				if (!val2.IsValid(false, false))
				{
					AimUnit.SetIsAimTarget(isAimTarget: false);
					return;
				}
				EntityHandle entityByActor = ActorUtils.GetEntityByActor(TWeakObjectPtr<AActor>.op_Implicit(val2), showLog: false);
				if (entityByActor == null)
				{
					entityByActor = SceneInteractionModel.Instance.GetEntityByActor(TWeakObjectPtr<AActor>.op_Implicit(val2));
				}
				if (entityByActor == null)
				{
					AimUnit.SetIsAimTarget(isAimTarget: false);
					return;
				}
				CreatureDataComponent component = ((Entity)entityByActor.Entity).GetComponent<CreatureDataComponent>();
				Nullable val3 = component?.GetEntityType();
				if (val3 == (Nullable)0 || (int)val3.GetValueOrDefault() == 1)
				{
					continue;
				}
				if ((int)val3.GetValueOrDefault() == 5)
				{
					BaseInfoComponent? baseInfo = component.GetBaseInfo();
					if (baseInfo != null && (int)baseInfo.Category.MechanismType.GetValueOrDefault() == 1 && ((Entity)entityByActor.Entity).GetComponent<SceneItemHitComponent>() != null)
					{
						AimUnit.SetIsAimTarget(isAimTarget: true);
						return;
					}
				}
				AimUnit.SetIsAimTarget(isAimTarget: false);
				return;
			}
			AimUnit.SetIsAimTarget(isAimTarget: false);
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)63, (ELogAuthor)21, "AimTraceHitResultHandle异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}
}
