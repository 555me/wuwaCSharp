using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Perception;
using UnrealEngine;

public class PerceptionRange
{
	private Func<Entity, bool>? EnterCondition;

	private Action<Entity>? OnEnter;

	private Action<Entity>? OnLeave;

	private Func<Vector>? GetLocationProxy;

	private readonly Vector LocationCache = Vector.Create();

	private uint RangeToken;

	private HashSet<int>? InsideEntity;

	private GCHandle PerceptionRangeGCHandle;

	public void InitStatic(Vector center, float range, byte group, bool needRecord = false, Func<Entity, bool>? enterCondition = null, Action<Entity>? onEnter = null, Action<Entity>? onLeave = null)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (RangeToken != 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "重复初始化静态感知范围", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!needRecord && onEnter == null && onLeave == null)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化的静态感知范围没有意义", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (needRecord)
		{
			InsideEntity = new HashSet<int>();
		}
		EnterCondition = enterCondition;
		OnEnter = onEnter;
		OnLeave = onLeave;
		if (!PerceptionRangeGCHandle.IsAllocated)
		{
			PerceptionRangeGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		RangeToken = FKuroPerceptionCSharpInterface.AddStaticPerceptionRange(center.ToUeVector(false), range, group, GCHandle.ToIntPtr(PerceptionRangeGCHandle), EnterCondition != null, OnEnter != null, OnLeave != null);
		if (RangeToken == 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化静态感知范围失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void InitDynamic(uint? entityToken, float range, byte group, Action<Entity>? onEnter = null, Action<Entity>? onLeave = null, Func<Entity, bool>? enterCondition = null, Func<Vector>? getLocationProxy = null, bool needRecord = false)
	{
		if (!entityToken.HasValue)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化动态感知范围绑定的实体Token非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (range <= 0f)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化动态感知范围时，感知范围大小非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (RangeToken != 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "重复初始化动态感知范围", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!needRecord && onEnter == null && onLeave == null)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化的动态感知范围没有意义", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GetLocationProxy = getLocationProxy;
		EnterCondition = enterCondition;
		OnEnter = onEnter;
		OnLeave = onLeave;
		if (!PerceptionRangeGCHandle.IsAllocated)
		{
			PerceptionRangeGCHandle = GCHandle.Alloc(this, GCHandleType.Normal);
		}
		RangeToken = FKuroPerceptionCSharpInterface.AddDynamicPerceptionRange(entityToken.Value, range, group, GCHandle.ToIntPtr(PerceptionRangeGCHandle), bGetLocationProxy: true, EnterCondition != null, OnEnter != null, OnLeave != null);
		if (RangeToken == 0)
		{
			Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "初始化动态感知范围失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Clear()
	{
		EnterCondition = null;
		OnEnter = null;
		OnLeave = null;
		GetLocationProxy = null;
		LocationCache.Reset();
		InsideEntity = null;
		if (RangeToken != 0)
		{
			UKuroPerceptionInterface.RemovePerceptionRange(RangeToken);
			RangeToken = 0u;
		}
		if (PerceptionRangeGCHandle.IsAllocated)
		{
			PerceptionRangeGCHandle.Free();
		}
	}

	public void UpdateRange(float range)
	{
		if (RangeToken != 0)
		{
			if (range <= 0f)
			{
				Log.Instance.Error((ELogModule)235, (ELogAuthor)37, "更新动态感知范围大小时，感知范围大小非法", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				UKuroPerceptionInterface.UpdatePerceptionRange(RangeToken, range);
			}
		}
	}

	private bool EnterConditionInternal(object element)
	{
		if (EnterCondition == null)
		{
			return false;
		}
		Entity arg = (Entity)((element is Entity) ? element : null);
		return EnterCondition(arg);
	}

	private void voidOnEnterInternal(object element)
	{
		Entity val = (Entity)((element is Entity) ? element : null);
		if (InsideEntity != null)
		{
			InsideEntity.Add(((ObjectBase)val).Id);
		}
		if (OnEnter != null)
		{
			OnEnter(val);
		}
	}

	private void OnLeaveInternal(object element)
	{
		Entity val = (Entity)((element is Entity) ? element : null);
		if (InsideEntity != null)
		{
			InsideEntity.Remove(((ObjectBase)val).Id);
		}
		if (OnLeave != null)
		{
			OnLeave(val);
		}
	}

	private FVectorDouble GetLocationProxyInternal()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (GetLocationProxy == null)
		{
			return LocationCache.ToUeVector(false);
		}
		LocationCache.DeepCopy(GetLocationProxy());
		return LocationCache.ToUeVector(false);
	}
}
