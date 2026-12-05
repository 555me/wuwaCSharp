using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

public class RangeComponentEventHelper
{
	private abstract class EmitEventParams
	{
		public required bool IsEnter;
	}

	private sealed class EmitActorEventParams : EmitEventParams
	{
		public required AActor OtherActor;
	}

	private sealed class EmitEntityEventParams : EmitEventParams
	{
		public required EntityHandle OtherEntityHandle;
	}

	private sealed class EmitPlayerEventParams : EmitEventParams
	{
	}

	private const string DEBUG_DETAIL_KEY = "RangeComponent";

	private const int PENDING_EMIT_REENTRY_ERROR_THRESHOLD = 10;

	private readonly List<Action<bool>> OnMyPlayerOverlapCallbackList = new List<Action<bool>>();

	private readonly List<Action<bool, EntityHandle>> OnEntityOverlapCallbackList = new List<Action<bool, EntityHandle>>();

	private readonly List<Action<bool, AActor>> OnActorOverlapCallbackList = new List<Action<bool, AActor>>();

	private RangeComponent? Owner;

	private bool IsEnablePendingEmit;

	private bool EmitMyPlayerOverlapEventLock;

	private bool EmitActorOverlapEventLock;

	private bool EmitEntityOverlapEventLock;

	private Queue<EmitEventParams>? EventsPendingEmit;

	private Queue<EmitEventParams>? PendingEmitDrainBuffer;

	private TimerHandle? PendingEmitTimerHandle;

	private int PendingEmitReentryStreak;

	private Entity? OwnerEntity
	{
		get
		{
			RangeComponent? owner = Owner;
			if (owner == null)
			{
				return null;
			}
			return ((EntityComponent)owner).Entity;
		}
	}

	private CreatureDataComponent? CreatureDataComp
	{
		get
		{
			Entity? ownerEntity = OwnerEntity;
			if (ownerEntity == null)
			{
				return null;
			}
			return ownerEntity.GetComponent<CreatureDataComponent>();
		}
	}

	private long CreatureDataId => CreatureDataComp?.GetCreatureDataId() ?? 0;

	private int ConfigId => CreatureDataComp?.GetPbDataId() ?? 0;

	public void Init(RangeComponent owner, bool isEnablePendingEmit)
	{
		Owner = owner;
		IsEnablePendingEmit = isEnablePendingEmit;
	}

	public void Clear()
	{
		if (PendingEmitTimerHandle != null && TimerSystem.Instance.Has(PendingEmitTimerHandle))
		{
			TimerSystem.Instance.Remove(PendingEmitTimerHandle);
		}
		PendingEmitTimerHandle = null;
		EventsPendingEmit?.Clear();
		PendingEmitDrainBuffer?.Clear();
		OnMyPlayerOverlapCallbackList.Clear();
		OnEntityOverlapCallbackList.Clear();
		OnActorOverlapCallbackList.Clear();
		EmitMyPlayerOverlapEventLock = false;
		EmitActorOverlapEventLock = false;
		EmitEntityOverlapEventLock = false;
		PendingEmitReentryStreak = 0;
		IsEnablePendingEmit = false;
		Owner = null;
	}

	public void NotifyActorLocal(AActor actor, bool isEnter)
	{
		CallActorOverlapCallback(isEnter, actor);
		EmitActorOverlapEvent(isEnter, actor);
	}

	public void NotifyEntityLocal(EntityHandle handle, bool isEnter)
	{
		CallEntityOverlapCallback(isEnter, handle);
		EmitEntityOverlapEvent(isEnter, handle);
	}

	public void NotifyPlayerLocal(bool isEnter)
	{
		for (int num = OnMyPlayerOverlapCallbackList.Count - 1; num >= 0; num--)
		{
			Action<bool> action = OnMyPlayerOverlapCallbackList[num];
			try
			{
				action?.Invoke(isEnter);
			}
			catch
			{
				Log.Instance.Error((ELogModule)74, (ELogAuthor)40, "[RangeComp] 范围组件回调异常，请检查之前的报错", default(ReadOnlySpan<(string, object)>));
			}
		}
		EmitMyPlayerOverlapEvent(isEnter);
	}

	public void EmitEntityInOutRangeOnlineEvent(EntityHandle handle, bool isEnter)
	{
		EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnEntityInOutRangeOnline, isEnter, handle);
	}

	public void EmitPlayerInOutRangeOnlineEvent(int playerId, bool isEnter)
	{
		EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnPlayerInOutRangeOnline, isEnter, playerId);
	}

	public void AddOnPlayerOverlapCallback(Action<bool> callback)
	{
		OnMyPlayerOverlapCallbackList.Add(callback);
	}

	public void RemoveOnPlayerOverlapCallback(Action<bool> callback)
	{
		OnMyPlayerOverlapCallbackList.Remove(callback);
	}

	public void AddOnEntityOverlapCallback(Action<bool, EntityHandle> callback)
	{
		OnEntityOverlapCallbackList.Add(callback);
	}

	public void RemoveOnEntityOverlapCallback(Action<bool, EntityHandle> callback)
	{
		OnEntityOverlapCallbackList.Remove(callback);
	}

	public void AddOnActorOverlapCallback(Action<bool, AActor> callback)
	{
		OnActorOverlapCallbackList.Add(callback);
	}

	public void RemoveOnActorOverlapCallback(Action<bool, AActor> callback)
	{
		OnActorOverlapCallbackList.Remove(callback);
	}

	private void CallEntityOverlapCallback(bool isEnter, EntityHandle handle)
	{
		for (int num = OnEntityOverlapCallbackList.Count - 1; num >= 0; num--)
		{
			Action<bool, EntityHandle> action = OnEntityOverlapCallbackList[num];
			try
			{
				action?.Invoke(isEnter, handle);
			}
			catch
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ConfigId);
				buffer[1] = ("IsEnter", isEnter);
				instance.Error((ELogModule)74, (ELogAuthor)40, "[RangeComp] 范围组件回调异常，请检查之前的报错", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void CallActorOverlapCallback(bool isEnter, AActor actor)
	{
		for (int num = OnActorOverlapCallbackList.Count - 1; num >= 0; num--)
		{
			Action<bool, AActor> action = OnActorOverlapCallbackList[num];
			try
			{
				action?.Invoke(isEnter, actor);
			}
			catch
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ConfigId);
				buffer[1] = ("IsEnter", isEnter);
				instance.Error((ELogModule)74, (ELogAuthor)40, "[RangeComp] 范围组件回调异常，请检查之前的报错", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private void EmitMyPlayerOverlapEvent(bool isEnter, bool neverPendingEmit = false)
	{
		if (SundryModel.Instance.GetModuleDebugLevel("RangeComponent") >= 2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataId);
			buffer[1] = ("ConfigId", ConfigId);
			buffer[2] = ("EmitMyPlayerOverlapEventLock", EmitMyPlayerOverlapEventLock);
			buffer[3] = ("IsEnablePendingEmit", IsEnablePendingEmit);
			buffer[4] = ("NeverPendingEmit", neverPendingEmit);
			buffer[5] = ("IsEnter", isEnter);
			instance.Info((ELogModule)74, (ELogAuthor)40, "[RangeComponent] EmitOverlapEvent: OnMyPlayerInOutRangeLocal", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool flag = EventsPendingEmit == null || EventsPendingEmit.Empty;
		if (!EmitMyPlayerOverlapEventLock && (neverPendingEmit || (!IsEnablePendingEmit & flag)))
		{
			EmitMyPlayerOverlapEventLock = true;
			try
			{
				EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnMyPlayerInOutRangeLocal, isEnter);
				return;
			}
			finally
			{
				EmitMyPlayerOverlapEventLock = false;
			}
		}
		if (EventsPendingEmit == null)
		{
			EventsPendingEmit = new Queue<EmitEventParams>(4);
		}
		EventsPendingEmit.Push((EmitEventParams)new EmitPlayerEventParams
		{
			IsEnter = isEnter
		});
		EnsurePendingEmitTimer();
	}

	private void EmitActorOverlapEvent(bool isEnter, AActor otherActor, bool neverPendingEmit = false)
	{
		if (SundryModel.Instance.GetModuleDebugLevel("RangeComponent") >= 2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataId);
			buffer[1] = ("ConfigId", ConfigId);
			buffer[2] = ("EmitActorOverlapEventLock", EmitActorOverlapEventLock);
			buffer[3] = ("IsEnablePendingEmit", IsEnablePendingEmit);
			buffer[4] = ("NeverPendingEmit", neverPendingEmit);
			buffer[5] = ("IsEnter", isEnter);
			buffer[6] = ("OtherActorPathName", UKismetSystemLibrary.GetPathName((UObject)(object)otherActor));
			buffer[7] = ("OtherActorDisplayName", UKismetSystemLibrary.GetDisplayName((UObject)(object)otherActor));
			instance.Info((ELogModule)74, (ELogAuthor)40, "[RangeComponent] EmitOverlapEvent: OnActorInOutRangeLocal", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool flag = EventsPendingEmit == null || EventsPendingEmit.Empty;
		if (!EmitActorOverlapEventLock && (neverPendingEmit || (!IsEnablePendingEmit & flag)))
		{
			EmitActorOverlapEventLock = true;
			try
			{
				EventSystem.Instance.EmitWithTarget<bool, AActor>(OwnerEntity, EEventName.OnActorInOutRangeLocal, isEnter, otherActor);
				return;
			}
			finally
			{
				EmitActorOverlapEventLock = false;
			}
		}
		if (EventsPendingEmit == null)
		{
			EventsPendingEmit = new Queue<EmitEventParams>(4);
		}
		EventsPendingEmit.Push((EmitEventParams)new EmitActorEventParams
		{
			IsEnter = isEnter,
			OtherActor = otherActor
		});
		EnsurePendingEmitTimer();
	}

	private void EmitEntityOverlapEvent(bool isEnter, EntityHandle otherEntityHandle, bool neverPendingEmit = false)
	{
		if (SundryModel.Instance.GetModuleDebugLevel("RangeComponent") >= 2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray9<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataId);
			buffer[1] = ("ConfigId", ConfigId);
			buffer[2] = ("EmitEntityOverlapEventLock", EmitEntityOverlapEventLock);
			buffer[3] = ("IsEnablePendingEmit", IsEnablePendingEmit);
			buffer[4] = ("NeverPendingEmit", neverPendingEmit);
			buffer[5] = ("IsEnter", isEnter);
			buffer[6] = ("OtherEntityId", otherEntityHandle.Id);
			buffer[7] = ("OtherEntityConfigId", otherEntityHandle.PbDataId);
			buffer[8] = ("OtherEntityServerId", otherEntityHandle.CreatureDataId);
			instance.Info((ELogModule)74, (ELogAuthor)40, "[RangeComponent] EmitOverlapEvent: OnEntityInOutRangeLocal", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool flag = EventsPendingEmit == null || EventsPendingEmit.Empty;
		if (!EmitEntityOverlapEventLock && (neverPendingEmit || (!IsEnablePendingEmit & flag)))
		{
			EmitEntityOverlapEventLock = true;
			try
			{
				EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnEntityInOutRangeLocal, isEnter, otherEntityHandle);
				return;
			}
			finally
			{
				EmitEntityOverlapEventLock = false;
			}
		}
		if (EventsPendingEmit == null)
		{
			EventsPendingEmit = new Queue<EmitEventParams>(4);
		}
		EventsPendingEmit.Push((EmitEventParams)new EmitEntityEventParams
		{
			IsEnter = isEnter,
			OtherEntityHandle = otherEntityHandle
		});
		EnsurePendingEmitTimer();
	}

	private void EnsurePendingEmitTimer()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (PendingEmitTimerHandle == null || !TimerSystem.Instance.Has(PendingEmitTimerHandle))
		{
			PendingEmitTimerHandle = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				EmitPendingEvents();
			}), (Stat)null, (string)null);
		}
	}

	private void EmitPendingEvents()
	{
		if (PendingEmitTimerHandle != null && TimerSystem.Instance.Has(PendingEmitTimerHandle))
		{
			TimerSystem.Instance.Remove(PendingEmitTimerHandle);
		}
		PendingEmitTimerHandle = null;
		PendingEmitDrainBuffer?.Clear();
		Queue<EmitEventParams> eventsPendingEmit = EventsPendingEmit;
		Queue<EmitEventParams> pendingEmitDrainBuffer = PendingEmitDrainBuffer;
		PendingEmitDrainBuffer = eventsPendingEmit;
		EventsPendingEmit = pendingEmitDrainBuffer;
		while (PendingEmitDrainBuffer != null && !PendingEmitDrainBuffer.Empty)
		{
			EmitEventParams emitEventParams = PendingEmitDrainBuffer.Pop();
			if (!(emitEventParams is EmitActorEventParams emitActorEventParams))
			{
				if (!(emitEventParams is EmitEntityEventParams emitEntityEventParams))
				{
					if (emitEventParams is EmitPlayerEventParams emitPlayerEventParams)
					{
						EmitMyPlayerOverlapEvent(emitPlayerEventParams.IsEnter, neverPendingEmit: true);
					}
				}
				else
				{
					EmitEntityOverlapEvent(emitEntityEventParams.IsEnter, emitEntityEventParams.OtherEntityHandle, neverPendingEmit: true);
				}
			}
			else
			{
				EmitActorOverlapEvent(emitActorEventParams.IsEnter, emitActorEventParams.OtherActor, neverPendingEmit: true);
			}
		}
		if (EventsPendingEmit != null && !EventsPendingEmit.Empty)
		{
			PendingEmitReentryStreak++;
			if (PendingEmitReentryStreak % 10 == 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("ConfigId", ConfigId);
				buffer[1] = ("CreatureDataId", CreatureDataId);
				buffer[2] = ("连续自喂帧数", PendingEmitReentryStreak);
				buffer[3] = ("残留事件数", EventsPendingEmit.Size);
				buffer[4] = ("残留事件类型", EventsPendingEmit.Front?.GetType().Name);
				instance.Error((ELogModule)74, (ELogAuthor)40, "[RangeComponent] 检测到进出范围反复自触发(单帧死循环已被双缓冲拦截)，请策划检查配置(比如触发器，进出范围都触发移动，且正好骑在触发器边界)", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		else
		{
			PendingEmitReentryStreak = 0;
		}
	}
}
