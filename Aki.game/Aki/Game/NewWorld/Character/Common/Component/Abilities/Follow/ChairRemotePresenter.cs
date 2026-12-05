using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class ChairRemotePresenter(IChairPresentationHost host)
{
	private const float INITIAL_RESTORE_RETRY_INTERVAL_MS = 500f;

	private const double CHAIR_REAPPLY_DIST_SQUARED_THRESHOLD = 625.0;

	private const float CHAIR_REAPPLY_YAW_THRESHOLD_DEG = 5f;

	private static readonly int ChairInteractingTagId = GameplayTagDefine.EGameplayTagId["关卡.Common.状态.场景物件交互中"];

	private TimerHandle? InitialRestoreRetryTimer;

	private Entity? RemoteSitListenChairEntity;

	public void TryStartRemoteVisibilityByChairEntity(Entity chairEntity)
	{
		DecorationFollowerComponent component = chairEntity.GetComponent<DecorationFollowerComponent>();
		if (component != null && component.IsChair)
		{
			long? num = chairEntity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
			bool flag = ((!num.HasValue || num.GetValueOrDefault() <= 0) ? true : false);
			if (!flag && (host.ChairCreatureDataId != num || RemoteSitListenChairEntity != chairEntity || !((ObjectBase)chairEntity).Valid))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ChairCreatureDataId", num);
				buffer[1] = ("OwnerPlayerId", host.OwnerPlayerId);
				instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 椅子到达远端, 启动可见性", (ReadOnlySpan<(string, object)>)buffer);
				EnsureRemoteChairSetup(chairEntity, num.Value);
			}
		}
	}

	private void EnsureRemoteChairSetup(Entity chairEntity, long chairCreatureDataId)
	{
		if (host.ChairCreatureDataId > 0 && host.ChairCreatureDataId != chairCreatureDataId)
		{
			host.CleanupCurrentChair();
		}
		host.IsChairShown = false;
		host.ChairCreatureDataId = chairCreatureDataId;
		host.SetChairPerformanceControlledExternally(chairEntity, arg2: true);
		host.ChangeChairPerformanceState(chairEntity, EChairPerformanceState.Init);
		CreatureController.Instance.SetEntityEnable(chairEntity, enable: false, "PlayerFollowerChairHandler.RemoteInitHide");
		StartRemoteVisibility(chairEntity);
	}

	private Entity? GetSummonerRoleEntity(Entity chairEntity)
	{
		long? num = chairEntity.GetComponent<CreatureDataComponent>()?.GetSummonerId();
		if (!num.HasValue || num.GetValueOrDefault() <= 0)
		{
			return GetPlayerControlledRoleEntity(host.OwnerPlayerId);
		}
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(num.Value)?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return GetPlayerControlledRoleEntity(host.OwnerPlayerId);
		}
		return (Entity?)(object)worldEntity;
	}

	private static Entity? GetPlayerControlledRoleEntity(int playerId)
	{
		if (playerId <= 0)
		{
			return null;
		}
		foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsByPlayer(playerId))
		{
			if (item.IsControl())
			{
				WorldEntity worldEntity = item.EntityHandle?.Entity;
				if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
				{
					return (Entity?)(object)worldEntity;
				}
			}
		}
		return null;
	}

	private void StartRemoteVisibility(Entity chairEntity)
	{
		StopInitialRestoreRetry();
		StartRemoteSitListen(chairEntity);
	}

	public void TryRestoreFromEntityState(Entity chairEntity)
	{
		if (IsChairInteracting(chairEntity) && !TryShowInitialSeatedChair(chairEntity))
		{
			StartInitialRestoreRetry(chairEntity);
		}
	}

	private void StartRemoteSitListen(Entity chairEntity)
	{
		StopRemoteSitListen();
		if (((ObjectBase)chairEntity).Valid)
		{
			EventSystem.Instance.AddWithTarget<IReadOnlyList<int>, IReadOnlyList<int>>(chairEntity, EEventName.OnLevelTagChanged, OnChairInteractTagChanged);
			RemoteSitListenChairEntity = chairEntity;
		}
	}

	private void StopRemoteSitListen()
	{
		if (RemoteSitListenChairEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget<IReadOnlyList<int>, IReadOnlyList<int>>(RemoteSitListenChairEntity, EEventName.OnLevelTagChanged, OnChairInteractTagChanged);
			RemoteSitListenChairEntity = null;
		}
	}

	private void OnChairInteractTagChanged(IReadOnlyList<int> addedTags, IReadOnlyList<int> removedTags)
	{
		Entity remoteSitListenChairEntity = RemoteSitListenChairEntity;
		if (remoteSitListenChairEntity == null || !((ObjectBase)remoteSitListenChairEntity).Valid)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < addedTags.Count; i++)
		{
			if (addedTags[i] == ChairInteractingTagId)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		for (int j = 0; j < removedTags.Count; j++)
		{
			if (removedTags[j] == ChairInteractingTagId)
			{
				flag2 = true;
				break;
			}
		}
		if ((flag || flag2) && host.IsChairShown)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Added", flag);
			buffer[1] = ("Removed", flag2);
			instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 交互 tag 变化, 切换椅子坐下/起身表现态", (ReadOnlySpan<(string, object)>)buffer);
			host.ChangeChairPerformanceState(remoteSitListenChairEntity, flag ? EChairPerformanceState.Seated : EChairPerformanceState.StoodUp);
		}
	}

	private bool TryShowInitialSeatedChair(Entity chairEntity)
	{
		if (!((ObjectBase)chairEntity).Valid || host.ChairCreatureDataId <= 0 || host.IsChairShown)
		{
			return false;
		}
		if (!IsChairInteracting(chairEntity))
		{
			return false;
		}
		Entity summonerRoleEntity = GetSummonerRoleEntity(chairEntity);
		if (summonerRoleEntity == null || !((ObjectBase)summonerRoleEntity).Valid)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 初始带交互 tag 但召唤者角色未就绪, 等广播协议接管", new ReadOnlySpan<(string, object)>(("ChairCreatureDataId", (object)host.ChairCreatureDataId)));
			return false;
		}
		Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 椅子初始即带交互 tag, 反推摆放并显示", new ReadOnlySpan<(string, object)>(("ChairCreatureDataId", (object)host.ChairCreatureDataId)));
		PlaceChairRemoteBySeatedRole(chairEntity, summonerRoleEntity);
		ShowChairRemote(chairEntity);
		return true;
	}

	private static bool IsChairInteracting(Entity chairEntity)
	{
		return chairEntity.GetComponent<LevelTagComponent>()?.HasTag(ChairInteractingTagId) ?? false;
	}

	private static void PlaceChairRemoteBySeatedRole(Entity chairEntity, Entity roleEntity)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = chairEntity.GetComponent<BaseActorComponent>();
		PawnInteractNewComponent component2 = chairEntity.GetComponent<PawnInteractNewComponent>();
		BaseActorComponent component3 = roleEntity.GetComponent<BaseActorComponent>();
		BaseCharacterComponent component4 = roleEntity.GetComponent<BaseCharacterComponent>();
		if (component == null || component2 == null || component3 == null || component4 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("HasChairActor", component != null);
			buffer[1] = ("HasInteractComp", component2 != null);
			buffer[2] = ("HasRoleActor", component3 != null);
			buffer[3] = ("HasRoleCharComp", component4 != null);
			instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] PlaceChairRemoteBySeatedRole: 组件缺失, 跳过摆放", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		float num = component3.ActorRotationProxy.Yaw - 90f;
		Rotator val = Rotator.Create(0f, num, 0f);
		Vector val2 = Vector.Create((IVector)(object)component3.ActorLocationProxy);
		val2.Z -= (double)component4.ScaledHalfHeight;
		component.SetActorLocationAndRotation(val2.ToUeVector(false), val.ToUeRotator(), "PlayerFollowerChairHandler.RemotePlacePre");
		Vector interactPoint = component2.GetInteractPoint();
		Vector val3 = Vector.Create((IVector)(object)val2);
		if (interactPoint != null)
		{
			val3.X += val2.X - interactPoint.X;
			val3.Y += val2.Y - interactPoint.Y;
			val3.Z += val2.Z - interactPoint.Z;
			component.SetActorLocationAndRotation(val3.ToUeVector(false), val.ToUeRotator(), "PlayerFollowerChairHandler.RemotePlace");
		}
	}

	public void OnRemotePresentationNotify(long chairCreatureDataId, bool isShow, Vector? location, Rotator? rotation)
	{
		if (host.IsLocalOwner())
		{
			return;
		}
		if (host.ChairCreatureDataId <= 0 || host.ChairCreatureDataId != chairCreatureDataId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NotifyChairId", chairCreatureDataId);
			buffer[1] = ("CurrentChairId", host.ChairCreatureDataId);
			instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 椅子表现 Notify id 不匹配, 忽略", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		StopInitialRestoreRetry();
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(host.ChairCreatureDataId)?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("ChairCreatureDataId", chairCreatureDataId);
		buffer2[1] = ("IsShow", isShow);
		instance2.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 收到椅子表现 Notify", (ReadOnlySpan<(string, object)>)buffer2);
		if (isShow)
		{
			if (!host.IsChairShown || NeedReapplyChairTransform((Entity)(object)worldEntity, location, rotation))
			{
				PlaceChairRemoteByProtocol((Entity)(object)worldEntity, location, rotation);
				ShowChairRemote((Entity)(object)worldEntity);
			}
			else
			{
				Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 椅子已显示且位置基本一致, 跳过重设", new ReadOnlySpan<(string, object)>(("ChairCreatureDataId", (object)chairCreatureDataId)));
				CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: true, "PlayerFollowerChairHandler.RemoteEnsureShown");
			}
		}
		else
		{
			HideChairRemote("PlayerFollowerChairHandler.RemotePresentationHide");
		}
	}

	private static bool NeedReapplyChairTransform(Entity chairEntity, Vector? location, Rotator? rotation)
	{
		if (location == null || rotation == null)
		{
			return false;
		}
		BaseActorComponent component = chairEntity.GetComponent<BaseActorComponent>();
		if (component == null)
		{
			return false;
		}
		Vector val = Vector.Create((double)location.X, (double)location.Y, (double)location.Z);
		if (Vector.DistSquared(component.ActorLocationProxy, val) > 625.0)
		{
			return true;
		}
		return Math.Abs(Rotator.NormalizeAxis(rotation.Yaw - component.ActorRotationProxy.Yaw)) > 5f;
	}

	private void PlaceChairRemoteByProtocol(Entity chairEntity, Vector? location, Rotator? rotation)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (location != null && rotation != null)
		{
			BaseActorComponent component = chairEntity.GetComponent<BaseActorComponent>();
			if (component != null)
			{
				Vector val = Vector.Create((double)location.X, (double)location.Y, (double)location.Z);
				Rotator val2 = Rotator.Create(rotation.Pitch, rotation.Yaw, rotation.Roll);
				component.SetActorLocationAndRotation(val.ToUeVector(false), val2.ToUeRotator(), "PlayerFollowerChairHandler.RemotePresentationPlace");
			}
		}
	}

	private void ShowChairRemote(Entity chairEntity)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		StopInitialRestoreRetry();
		if (!host.IsChairShown)
		{
			host.ChangeChairPerformanceState(chairEntity, EChairPerformanceState.Init);
			host.IsChairShown = true;
			Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 远端显示椅子", new ReadOnlySpan<(string, object)>(("ChairId", (object)((ObjectBase)chairEntity).Id)));
		}
		CreatureController.Instance.SetEntityEnable(chairEntity, enable: true, "PlayerFollowerChairHandler.ShowChairRemote");
		long chairCreatureDataId = host.ChairCreatureDataId;
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (((ObjectBase)chairEntity).Valid && host.IsChairShown && host.ChairCreatureDataId == chairCreatureDataId && RemoteSitListenChairEntity == chairEntity)
			{
				bool flag = chairEntity.GetComponent<LevelTagComponent>()?.HasTag(ChairInteractingTagId) ?? false;
				host.ChangeChairPerformanceState(chairEntity, flag ? EChairPerformanceState.Seated : EChairPerformanceState.StoodUp);
			}
		}), (Stat)null, (string)null);
	}

	private void HideChairRemote(string reason)
	{
		StopInitialRestoreRetry();
		WorldEntity worldEntity = CreatureModel.Instance.GetEntity(host.ChairCreatureDataId)?.Entity;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Reason", reason);
		buffer[1] = ("ChairCreatureDataId", host.ChairCreatureDataId);
		buffer[2] = ("HasEntity", worldEntity != null);
		instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.Remote] 远端隐藏椅子", (ReadOnlySpan<(string, object)>)buffer);
		if (worldEntity != null)
		{
			host.ChangeChairPerformanceState((Entity)(object)worldEntity, EChairPerformanceState.Init);
			CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: false, reason);
		}
		host.IsChairShown = false;
	}

	private void StartInitialRestoreRetry(Entity chairEntity)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (InitialRestoreRetryTimer != null && InitialRestoreRetryTimer.Valid())
		{
			return;
		}
		InitialRestoreRetryTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (!((ObjectBase)chairEntity).Valid || RemoteSitListenChairEntity != chairEntity || !IsChairInteracting(chairEntity))
			{
				StopInitialRestoreRetry();
			}
			else if (TryShowInitialSeatedChair(chairEntity))
			{
				StopInitialRestoreRetry();
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	private void StopInitialRestoreRetry()
	{
		if (InitialRestoreRetryTimer != null)
		{
			TimerSystem.Instance.Remove(InitialRestoreRetryTimer);
			InitialRestoreRetryTimer = null;
		}
	}

	public void StopRemoteVisibility()
	{
		StopRemoteSitListen();
		StopInitialRestoreRetry();
	}
}
