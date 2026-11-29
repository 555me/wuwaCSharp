using System;
using System.Runtime.InteropServices;
using CSharpScript.Game.Perception;
using UnrealEngine;

public class PlayerPerceptionEvent
{
	private Action? OnEnter;

	private Action? OnLeave;

	private Action? OnDestroy;

	private Func<bool>? EnterCondition;

	public uint EventTokenInternal;

	private float EnterDistance = -1f;

	private float LeaveDistance = -1f;

	private uint EntityToken;

	private Vector? LocationOffset;

	private GCHandle EventGCHandle;

	public uint EventToken => EventTokenInternal;

	public bool IsValid()
	{
		return EventTokenInternal != 0;
	}

	public void Init(float enterDistance, uint entityToken, Action? onEnter = null, Action? onLeave = null, Action? onDestroy = null, Func<bool>? enterCondition = null, float leaveDistance = -1f, Vector? locationOffset = null)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		if (EventTokenInternal != 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "重复初始化主角感知事件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (onEnter == null && onLeave == null)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化的主角感知事件没有意义", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (entityToken == 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化的主角感知事件时传入的时间预算管理Token非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!EventGCHandle.IsAllocated)
		{
			EventGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		EnterDistance = enterDistance;
		LeaveDistance = leaveDistance;
		EntityToken = entityToken;
		this.LocationOffset = locationOffset;
		OnEnter = onEnter;
		OnLeave = onLeave;
		OnDestroy = onDestroy;
		EnterCondition = enterCondition;
		uint entityToken2 = EntityToken;
		FVectorDouble val;
		if (locationOffset == null || locationOffset.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			val = FVectorDouble.ZeroVector;
		}
		else
		{
			FVector val2 = locationOffset.ToUeVectorOld();
			val = FVectorDouble.op_Implicit(ref val2);
		}
		FVectorDouble LocationOffset = val;
		EventTokenInternal = FKuroPerceptionCSharpInterface.RegisterPlayerPerceptionEvent(enterDistance, leaveDistance, entityToken2, in LocationOffset, GCHandle.ToIntPtr(EventGCHandle), OnEnter != null, OnLeave != null, EnterCondition != null, bOnDestroy: true);
		if (EventTokenInternal == 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化感知事件失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Register(uint entityToken)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (EventTokenInternal != 0)
		{
			Log.Instance.Info((ELogModule)235, (ELogAuthor)37, "重新注册时，仍然还存在感知事件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EntityToken = entityToken;
		if (!EventGCHandle.IsAllocated)
		{
			EventGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		float enterDistance = EnterDistance;
		float leaveDistance = LeaveDistance;
		uint entityToken2 = EntityToken;
		FVectorDouble val;
		if (this.LocationOffset == null || this.LocationOffset.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			val = FVectorDouble.ZeroVector;
		}
		else
		{
			FVector val2 = this.LocationOffset.ToUeVectorOld();
			val = FVectorDouble.op_Implicit(ref val2);
		}
		FVectorDouble LocationOffset = val;
		EventTokenInternal = FKuroPerceptionCSharpInterface.RegisterPlayerPerceptionEvent(enterDistance, leaveDistance, entityToken2, in LocationOffset, GCHandle.ToIntPtr(EventGCHandle), OnEnter != null, OnLeave != null, EnterCondition != null, bOnDestroy: true);
		if (EventTokenInternal == 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "重新注册感知事件失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Unregister()
	{
		if (EventTokenInternal == 0)
		{
			Log.Instance.Info((ELogModule)235, (ELogAuthor)37, "临时注销感知事件时，感知事件不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKuroPerceptionInterface.UnregisterPlayerPerceptionEvent(EventTokenInternal);
		EventTokenInternal = 0u;
	}

	public void Clear()
	{
		OnEnter = null;
		OnLeave = null;
		OnDestroy = null;
		EnterCondition = null;
		EnterDistance = -1f;
		LeaveDistance = -1f;
		EntityToken = 0u;
		LocationOffset = null;
		if (EventGCHandle.IsAllocated)
		{
			EventGCHandle.Free();
		}
		if (EventTokenInternal != 0)
		{
			UKuroPerceptionInterface.UnregisterPlayerPerceptionEvent(EventTokenInternal);
			EventTokenInternal = 0u;
		}
	}

	public void UpdateDistance(float enterDistance, float leaveDistance = -1f)
	{
		EnterDistance = enterDistance;
		LeaveDistance = leaveDistance;
		if (EventTokenInternal != 0)
		{
			UKuroPerceptionInterface.UpdatePerceptionEventDistance(EventTokenInternal, enterDistance, leaveDistance);
		}
	}

	public void ExecuteOnEnter()
	{
		if (OnEnter != null)
		{
			OnEnter();
		}
	}

	public void ExecuteOnLeave()
	{
		if (OnLeave != null)
		{
			OnLeave();
		}
	}

	public bool ExecuteEnterCondition()
	{
		if (EnterCondition == null)
		{
			return true;
		}
		return EnterCondition();
	}

	public void ExecuteOnDestroy()
	{
		EventTokenInternal = 0u;
		EntityToken = 0u;
		if (OnDestroy != null)
		{
			OnDestroy();
			OnDestroy = null;
		}
	}
}
