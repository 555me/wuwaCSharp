using System;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit;

public class SunSpiritData
{
	public readonly int SunSpiritId;

	public int InstId;

	public int ConfigId;

	public int AreaId;

	public int PlayerId;

	public SunSpiritPb? PbData;

	private SunSpiritBaseState State;

	private readonly Queue<SunSpiritBaseState> PendingStateQueue = new Queue<SunSpiritBaseState>(4);

	private SunSpiritBasePerform Perform;

	private Vector? LocationCache;

	private int LocationCachedTime;

	private Quat? QuaternionCache;

	private Rotator? RotatorCache;

	private int RotationCachedTime;

	private Vector? ScaleCache;

	private int ScaleCachedTime;

	private Transform? TransformCache;

	private int TransformCacheTime;

	public ESunSpiritStateType StateType => State.StateType;

	public bool HasPendingState => PendingStateQueue.Size > 0;

	public Vector? Location
	{
		get
		{
			if (LocationCachedTime < Time.Instance.Frame)
			{
				if (LocationCache == null)
				{
					LocationCache = Vector.Create();
				}
				if (!((ISunSpiritScenePerform)Perform).GetTransformData(LocationCache))
				{
					return null;
				}
				LocationCachedTime = Time.Instance.Frame;
			}
			return LocationCache;
		}
	}

	public Rotator? Rotator
	{
		get
		{
			if (RotationCachedTime < Time.Instance.Frame)
			{
				if (RotatorCache == null)
				{
					RotatorCache = Rotator.Create();
				}
				if (QuaternionCache == null)
				{
					QuaternionCache = Quat.Create(0.0, 0.0, 0.0, 1.0);
				}
				if (!((ISunSpiritScenePerform)Perform).GetTransformData(null, RotatorCache))
				{
					return null;
				}
				RotatorCache.Quaternion(QuaternionCache);
				RotationCachedTime = Time.Instance.Frame;
			}
			return RotatorCache;
		}
	}

	public Quat? Quaternion
	{
		get
		{
			Rotator? rotator = Rotator;
			if (rotator == null)
			{
				return null;
			}
			return rotator.Quaternion(QuaternionCache);
		}
	}

	public Vector? Scale3D
	{
		get
		{
			if (ScaleCachedTime < Time.Instance.Frame)
			{
				if (ScaleCache == null)
				{
					ScaleCache = Vector.Create();
				}
				if (!((ISunSpiritScenePerform)Perform).GetTransformData(null, null, ScaleCache))
				{
					return null;
				}
				ScaleCachedTime = Time.Instance.Frame;
			}
			return ScaleCache;
		}
	}

	public Transform? Transform
	{
		get
		{
			if (TransformCacheTime < Time.Instance.Frame)
			{
				if (TransformCache == null)
				{
					TransformCache = Transform.Create();
				}
				if (!((ISunSpiritScenePerform)Perform).GetTransform(TransformCache))
				{
					return null;
				}
				TransformCacheTime = Time.Instance.Frame;
			}
			return TransformCache;
		}
	}

	public SunSpiritData(int sunSpiritId)
	{
		SunSpiritId = sunSpiritId;
		State = new SunSpiritNoneState(this);
		Perform = new SunSpiritNonePerform(this, MathUtils.Instance.DefaultTransformProxy);
	}

	public void StopCurrentSunSpiritState()
	{
		State.IsFinished = true;
	}

	public void StopAllSunSpiritState()
	{
		State.IsFinished = true;
		PendingStateQueue.Clear();
	}

	public void SetNextSunSpiritState(SunSpiritBaseState newState)
	{
		PendingStateQueue.Push(newState);
	}

	public void StopAllAndSetNextSunSpiritState(SunSpiritBaseState newState, bool bDoIfSameState = false)
	{
		if (!bDoIfSameState && PendingStateQueue.Size == 0 && State.IsSameState(newState))
		{
			Log.Instance.Info((ELogModule)320, (ELogAuthor)40, "日灵: 当前状态和目标状态相同，不执行切换", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StopAllSunSpiritState();
		SetNextSunSpiritState(newState);
	}

	public SunSpiritBaseState GetSunSpiritState()
	{
		return State;
	}

	public void TickState(float deltaSeconds)
	{
		if (State.IsFinished)
		{
			State.Exit();
			if (PendingStateQueue.Size > 0)
			{
				State = PendingStateQueue.Pop();
			}
			else
			{
				State = new SunSpiritNoneState(this);
			}
			if (!State.Enter())
			{
				State.IsFinished = true;
			}
		}
		if (!State.IsFinished)
		{
			State.Tick(deltaSeconds);
		}
	}

	public SunSpiritBasePerform GetSunSpiritPerform()
	{
		return Perform;
	}

	public void ChangeSunSpiritPerform(SunSpiritBasePerform newPerform)
	{
		SunSpiritBasePerform perform = Perform;
		Perform = newPerform;
		Transform val = Transform.Create();
		((ISunSpiritScenePerform)perform).GetTransform(val);
		perform.Destroy();
		if (!Perform.Init())
		{
			Perform = new SunSpiritNonePerform(this, val);
			Perform.Init();
		}
	}

	public void SetOrUpdateSunSpiritBasicDataByProto(SunSpiritPb sunSpiritPb)
	{
		PbData = sunSpiritPb;
		ConfigId = sunSpiritPb.EntityConfigId;
		PlayerId = CreatureModel.Instance.GetPlayerId();
		InstId = sunSpiritPb.InstId;
		AreaId = SunSpiritModel.Instance.GetSunSpiritAreaIdByConfigId(InstId, ConfigId);
	}

	public void RefreshSunSpiritStateByCachedProto(bool bDoIfSameState)
	{
		if (PbData == null)
		{
			return;
		}
		if (SunSpiritModel.Instance.GetIsSunSpiritEnable())
		{
			SunSpiritTakeUpPb takeUpData = PbData.TakeUpData;
			if (takeUpData != null && takeUpData.TrapEntityConfigId != 0)
			{
				SunSpiritTakeUpPb takeUpData2 = PbData.TakeUpData;
				int gearConfigId = ((takeUpData2 != null) ? takeUpData2.TrapEntityConfigId : 0);
				SunSpiritTakeUpPb takeUpData3 = PbData.TakeUpData;
				StopAllAndSetNextSunSpiritState(new SunSpiritOccupiedByGearState(this, gearConfigId, (takeUpData3 != null) ? takeUpData3.Index : 0), bDoIfSameState);
			}
			else
			{
				StopAllAndSetNextSunSpiritState(new SunSpiritOccupiedByPlayerState(this), bDoIfSameState);
			}
		}
		else
		{
			StopAllAndSetNextSunSpiritState(new SunSpiritNoneState(this), bDoIfSameState);
		}
	}

	public void SetLocation(Vector value)
	{
		if (LocationCache == null)
		{
			LocationCache = Vector.Create();
		}
		LocationCache.FromUeVector(value);
		LocationCachedTime = Time.Instance.Frame;
		((ISunSpiritScenePerform)Perform).SetTransformData(LocationCache);
	}

	public void SetRotation(object? value)
	{
		if (RotatorCache == null)
		{
			RotatorCache = Rotator.Create();
		}
		if (QuaternionCache == null)
		{
			QuaternionCache = Quat.Create(0.0, 0.0, 0.0, 1.0);
		}
		IQuat val = (IQuat)((value is IQuat) ? value : null);
		if (val != null)
		{
			QuaternionCache.FromUeQuat(val);
			QuaternionCache.Rotator(RotatorCache);
		}
		else
		{
			IRotator val2 = (IRotator)((value is IRotator) ? value : null);
			if (val2 != null)
			{
				RotatorCache.FromUeRotator(val2);
			}
		}
		RotatorCache.Quaternion(QuaternionCache);
		RotationCachedTime = Time.Instance.Frame;
		((ISunSpiritScenePerform)Perform).SetTransformData(null, RotatorCache);
	}

	public void SetLocationAndRotation(Vector location, object? rotation)
	{
		if (RotatorCache == null)
		{
			RotatorCache = Rotator.Create();
		}
		if (QuaternionCache == null)
		{
			QuaternionCache = Quat.Create(0.0, 0.0, 0.0, 1.0);
		}
		if (LocationCache == null)
		{
			LocationCache = Vector.Create();
		}
		LocationCache.FromUeVector(location);
		IQuat val = (IQuat)((rotation is IQuat) ? rotation : null);
		if (val != null)
		{
			QuaternionCache.FromUeQuat(val);
			QuaternionCache.Rotator(RotatorCache);
		}
		else
		{
			IRotator val2 = (IRotator)((rotation is IRotator) ? rotation : null);
			if (val2 != null)
			{
				RotatorCache.FromUeRotator(val2);
			}
		}
		RotatorCache.Quaternion(QuaternionCache);
		RotationCachedTime = Time.Instance.Frame;
		((ISunSpiritScenePerform)Perform).SetTransformData(LocationCache, RotatorCache);
	}

	public void SetScale3D(Vector value)
	{
		if (ScaleCache == null)
		{
			ScaleCache = Vector.Create();
		}
		ScaleCache.FromUeVector(value);
		ScaleCachedTime = Time.Instance.Frame;
		((ISunSpiritScenePerform)Perform).SetTransformData(null, null, ScaleCache);
	}

	public void SetTransform(Transform transform)
	{
		if (TransformCache == null)
		{
			TransformCache = Transform.Create();
		}
		TransformCache.Set((IVector)(object)transform.GetLocation(), (IQuat)(object)transform.GetRotation(), (IVector)(object)transform.GetScale3D());
		TransformCacheTime = Time.Instance.Frame;
		((ISunSpiritScenePerform)Perform).SetTransform(TransformCache);
	}

	public void SetTransform(FTransform transform)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (TransformCache == null)
		{
			TransformCache = Transform.Create();
		}
		TransformCache.Set((IVector)(object)transform.GetLocation(), (IQuat)(object)transform.GetRotation(), (IVector)(object)transform.GetScale3D());
		TransformCacheTime = Time.Instance.Frame;
		((ISunSpiritScenePerform)Perform).SetTransform(TransformCache);
	}
}
