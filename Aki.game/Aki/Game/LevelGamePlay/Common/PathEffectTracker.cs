using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.PathEffect;
using AkiClient.Game.Aki.Data.PathLine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.Common;

public class PathEffectTracker
{
	private IFollowMovementPathEffectConfig? _config;

	private readonly List<Vector> _points = new List<Vector>();

	private readonly List<double> _segmentLengths = new List<double>();

	private double _totalLength;

	private int _maxPointNum;

	private StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>? _stateMachineInternal;

	private Vector? _lastRecordLocation;

	private readonly List<Vector> _pendingPoints = new List<Vector>();

	private readonly List<Vector> _chasedPoints = new List<Vector>();

	private Vector? _chaseHead;

	private float _chaseDuration = 1500f;

	private float _chaseElapsed;

	private readonly Vector _chaseTargetScratch = Vector.Create();

	private readonly List<Vector> _returnChain = new List<Vector>();

	private Vector? _returnHead;

	private float _returnElapsed;

	private readonly Vector _tickPlayerLocation = Vector.Create();

	private readonly Vector _tickSampleLocation = Vector.Create();

	private readonly Vector _visualEnd = Vector.Create();

	private bool _hasRecordedThisTick;

	private AActor? _splineActor;

	private USplineComponent? _splineComp;

	private TArray<FVectorDouble>? _splinePointsCache;

	private int? _effectHandle;

	private int? _resumeEffectHandle;

	private int _resumeAudioHandle;

	private int _effectGeneration;

	private bool _effectReady;

	private bool _isActive;

	private int _debugLevel;

	private bool _isListeningDebugLevelChange;

	public PathEffectCommonDefine.EPathEffectTrackerState State => (_stateMachineInternal?.CurrentState).GetValueOrDefault();

	public Vector? ResumeAnchorWorld { get; private set; }

	public bool IsConnected
	{
		get
		{
			if (_isActive && _effectReady && _points.Count > 0 && State == PathEffectCommonDefine.EPathEffectTrackerState.Following && _effectHandle.HasValue)
			{
				return EffectSystem.Instance.IsValid(_effectHandle.Value);
			}
			return false;
		}
	}

	public void Init(IFollowMovementPathEffectConfig config)
	{
		_config = config;
		float num = Math.Max(config.RecordMinDist, 10f);
		_maxPointNum = (int)Math.Ceiling(config.MaxPathLength / num) + 2;
		_chaseDuration = Math.Max(config.ChaseDuration ?? 1500f, 100f);
		if (_stateMachineInternal == null)
		{
			StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState> val = new StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>(this, (Action<PathEffectCommonDefine.EPathEffectTrackerState, PathEffectCommonDefine.EPathEffectTrackerState>)null);
			val.AddState<PathEffectFollowingState>(PathEffectCommonDefine.EPathEffectTrackerState.Following, (IEntityArgs)null);
			val.AddState<PathEffectSuspendedState>(PathEffectCommonDefine.EPathEffectTrackerState.Suspended, (IEntityArgs)null);
			val.AddState<PathEffectChasingState>(PathEffectCommonDefine.EPathEffectTrackerState.Chasing, (IEntityArgs)null);
			val.AddState<PathEffectReturningState>(PathEffectCommonDefine.EPathEffectTrackerState.Returning, (IEntityArgs)null);
			val.Start(PathEffectCommonDefine.EPathEffectTrackerState.Following);
			_stateMachineInternal = val;
		}
	}

	public bool Tick(Vector playerWorldLocation, Vector sampleWorldLocation, float deltaMilliseconds)
	{
		if (!_isActive || _config == null || _stateMachineInternal == null)
		{
			return false;
		}
		DebugDraw();
		UpdateLocations(playerWorldLocation, sampleWorldLocation);
		_hasRecordedThisTick = false;
		_stateMachineInternal.Update(deltaMilliseconds);
		return _hasRecordedThisTick;
	}

	public bool Rollback(Vector playerWorldLocation, Vector sampleWorldLocation)
	{
		if (!_isActive || _config == null || _stateMachineInternal == null)
		{
			return false;
		}
		UpdateLocations(playerWorldLocation, sampleWorldLocation);
		switch (State)
		{
		case PathEffectCommonDefine.EPathEffectTrackerState.Suspended:
		case PathEffectCommonDefine.EPathEffectTrackerState.Returning:
			return false;
		case PathEffectCommonDefine.EPathEffectTrackerState.Chasing:
			PrepareReturnData();
			_stateMachineInternal.Switch(PathEffectCommonDefine.EPathEffectTrackerState.Returning);
			return true;
		default:
		{
			if (_points.Count == 0)
			{
				return false;
			}
			Vector val = Vector.Create((IVector)(object)_tickSampleLocation);
			List<Vector> points = _points;
			if (Vector.Dist(points[points.Count - 1], val) > 0.01)
			{
				AppendPoint(val);
			}
			_returnChain.Clear();
			List<Vector> points2 = _points;
			_returnHead = Vector.Create((IVector)(object)points2[points2.Count - 1]);
			_returnElapsed = 0f;
			double num = Math.Max(_config.RollbackDistance, 0f);
			while (_points.Count > 1 && num > 0.0)
			{
				int index = _points.Count - 2;
				double num2 = _segmentLengths[index];
				List<Vector> returnChain = _returnChain;
				List<Vector> points3 = _points;
				returnChain.Add(Vector.Create((IVector)(object)points3[points3.Count - 1]));
				if (num2 <= num)
				{
					_points.RemoveAt(_points.Count - 1);
					_segmentLengths.RemoveAt(_segmentLengths.Count - 1);
					_totalLength -= num2;
					num -= num2;
					continue;
				}
				List<Vector> points4 = _points;
				Vector val2 = points4[points4.Count - 1];
				List<Vector> points5 = _points;
				Vector val3 = points5[points5.Count - 2];
				double num3 = num / num2;
				val2.X += (val3.X - val2.X) * num3;
				val2.Y += (val3.Y - val2.Y) * num3;
				val2.Z += (val3.Z - val2.Z) * num3;
				_segmentLengths[index] = num2 - num;
				_totalLength -= num;
				num = 0.0;
			}
			List<Vector> points6 = _points;
			ResumeAnchorWorld = Vector.Create((IVector)(object)points6[points6.Count - 1]);
			_returnChain.Reverse();
			if (_returnChain.Count > 0)
			{
				_returnChain.RemoveAt(_returnChain.Count - 1);
			}
			_stateMachineInternal.Switch(PathEffectCommonDefine.EPathEffectTrackerState.Returning);
			RefreshSpline(_returnChain, _returnHead);
			return true;
		}
		}
	}

	private void UpdateLocations(Vector playerWorldLocation, Vector sampleWorldLocation)
	{
		_tickPlayerLocation.DeepCopy(playerWorldLocation);
		_tickSampleLocation.DeepCopy(sampleWorldLocation);
	}

	public bool StartEffect(Vector playerWorldLocation, Vector sampleWorldLocation)
	{
		if (_config == null)
		{
			return false;
		}
		StopEffect();
		EnsureSplineActor();
		if (_splineComp == null)
		{
			return false;
		}
		_isActive = true;
		UpdateLocations(playerWorldLocation, sampleWorldLocation);
		StateTickFollowing();
		StartListenDebugLevelChange();
		if (_config.EffectPath == null || StringUtils.IsEmpty(_config.EffectPath))
		{
			StopEffect();
			return false;
		}
		int num = SpawnPathEffect(_config.EffectPath, resumePoint: false);
		if (!EffectSystem.Instance.IsValid(num))
		{
			Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[PathEffectTracker] 路径特效生成失败", new ReadOnlySpan<(string, object)>(("EffectPath", (object)_config.EffectPath)));
			StopEffect();
			return false;
		}
		_effectHandle = num;
		return true;
	}

	public void StopEffect()
	{
		_effectGeneration++;
		_isActive = false;
		_effectReady = false;
		StopListenDebugLevelChange();
		StopResumeEffect();
		if (_effectHandle.HasValue)
		{
			if (EffectSystem.Instance.IsValid(_effectHandle.Value))
			{
				EffectSystem.Instance.StopEffectById(_effectHandle.Value, "PathEffectTracker.StopEffect", immediately: true);
			}
			_effectHandle = null;
		}
		ResetPathData();
	}

	public void Reset()
	{
		ResetPathData();
		RefreshSpline();
	}

	public void Dispose()
	{
		StopEffect();
		_stateMachineInternal?.Destroy();
		_stateMachineInternal = null;
		_splineComp = null;
		_splinePointsCache = null;
		AActor? splineActor = _splineActor;
		if (splineActor != null && ((UnrealObject)splineActor).IsValid())
		{
			ActorSystem.Instance.Put("PathEffectTracker.Dispose", _splineActor, (TClearFunction)null);
		}
		_splineActor = null;
	}

	private int SpawnPathEffect(string path, bool resumePoint)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		int generation = _effectGeneration;
		USplineComponent spline = _splineComp;
		AActor splineActor = _splineActor;
		USplineComponent val = spline;
		EffectSystem effectSystem;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			AActor val2 = splineActor;
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				effectSystem = EffectSystem.Instance;
				Vector val3 = (Vector)(resumePoint ? ((object)(ResumeAnchorWorld ?? _visualEnd)) : ((object)_visualEnd));
				EffectSystem effectSystem2 = effectSystem;
				UWorld? world = GlobalData.World;
				FVectorDouble val4 = val3.ToUeVector(false);
				return effectSystem2.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val4)), path, "PathEffectTracker.Spawn", new EffectContext(null, (UObject?)(object)splineActor), EEffectType.Scene, null, (ELoadEffectResult result, int id) =>
				{
					if (result == ELoadEffectResult.Success)
					{
						bool effectReady = AttachToSplineActor(id);
						if (!resumePoint && IsCurrent())
						{
							_effectReady = effectReady;
						}
					}
				}, (int id) =>
				{
					AttachToSplineActor(id);
				}, prepare: false, forceCreateActor: true);
			}
		}
		return 0;
		bool AttachToSplineActor(int id)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			if (!IsCurrent())
			{
				effectSystem.StopEffectById(id, "PathEffectTracker.Stale", immediately: true);
				return false;
			}
			effectSystem.GetEffectActor(id).K2_AttachToActor(splineActor, new Nullable(FName.NAME_None), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
			UpdateEffectLocation(id, resumePoint);
			return true;
		}
		bool IsCurrent()
		{
			if (_isActive && generation == _effectGeneration && ((UnrealObject)spline).IsValid() && ((UnrealObject)splineActor).IsValid())
			{
				if (resumePoint)
				{
					return State == PathEffectCommonDefine.EPathEffectTrackerState.Suspended;
				}
				return true;
			}
			return false;
		}
	}

	private void UpdateEffectLocation(int id, bool resumePoint)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Vector val = (Vector)(resumePoint ? ((object)(ResumeAnchorWorld ?? _visualEnd)) : ((object)_visualEnd));
		if (EffectSystem.Instance.IsValid(id))
		{
			EffectSystem.Instance.GetEffectActor(id).D_K2_SetActorLocation(val.ToUeVector(false), bSweep: false, ref WorldGlobal.SweepHitResult, bTeleport: false);
		}
	}

	private void StopResumeEffect()
	{
		if (_resumeAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(_resumeAudioHandle, (EAudioActionType)0, (Nullable)null);
			_resumeAudioHandle = 0;
		}
		if (_resumeEffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(_resumeEffectHandle.Value, "PathEffectTracker.ResumePoint.End", immediately: true);
			_resumeEffectHandle = null;
		}
	}

	public void StateTickFollowing()
	{
		if (_config != null)
		{
			if (_lastRecordLocation != null && Vector.Dist(_lastRecordLocation, _tickSampleLocation) < (double)_config.RecordMinDist)
			{
				_chaseTargetScratch.DeepCopy(_tickSampleLocation);
				RefreshSpline(null, _chaseTargetScratch);
				return;
			}
			_lastRecordLocation = Vector.Create((IVector)(object)_tickSampleLocation);
			Vector point = Vector.Create((IVector)(object)_tickSampleLocation);
			AppendPoint(point);
			RefreshSpline();
			_hasRecordedThisTick = true;
		}
	}

	public bool IsPlayerInResumeRadius()
	{
		if (_config == null || ResumeAnchorWorld == null)
		{
			return false;
		}
		return Vector.Dist2D(_tickPlayerLocation, ResumeAnchorWorld) <= (double)_config.ResumeRadius;
	}

	public void OnChaseEnter()
	{
		StopResumeEffect();
		_pendingPoints.Clear();
		_chasedPoints.Clear();
		_chaseElapsed = 0f;
		Vector obj;
		if (_points.Count <= 0)
		{
			obj = ResumeAnchorWorld;
		}
		else
		{
			List<Vector> points = _points;
			obj = points[points.Count - 1];
		}
		Vector val = obj;
		_chaseHead = ((val != null) ? Vector.Create((IVector)(object)val) : Vector.Create((IVector)(object)_tickSampleLocation));
		Vector item = Vector.Create((IVector)(object)_tickSampleLocation);
		_pendingPoints.Add(item);
		_lastRecordLocation = Vector.Create((IVector)(object)_tickSampleLocation);
	}

	public bool StateTickChasing(float deltaMilliseconds)
	{
		if (_config == null || _chaseHead == null)
		{
			return true;
		}
		_chaseElapsed += deltaMilliseconds;
		if (_lastRecordLocation == null || Vector.Dist(_lastRecordLocation, _tickSampleLocation) >= (double)_config.RecordMinDist)
		{
			_lastRecordLocation = Vector.Create((IVector)(object)_tickSampleLocation);
			Vector item = Vector.Create((IVector)(object)_tickSampleLocation);
			_pendingPoints.Add(item);
			_hasRecordedThisTick = true;
		}
		while (_pendingPoints.Count > _maxPointNum)
		{
			Vector val = _pendingPoints[0];
			_pendingPoints.RemoveAt(0);
			_chasedPoints.Add(val);
			_chaseHead.Set(val.X, val.Y, val.Z);
		}
		_chaseTargetScratch.DeepCopy(_tickSampleLocation);
		double num = 0.0;
		Vector val2 = _chaseHead;
		foreach (Vector pendingPoint in _pendingPoints)
		{
			num += Vector.Dist(val2, pendingPoint);
			val2 = pendingPoint;
		}
		num += Vector.Dist(val2, _chaseTargetScratch);
		float num2 = _chaseDuration - _chaseElapsed;
		double num3 = ((num2 <= 0f) ? num : (num * (double)deltaMilliseconds / (double)(num2 + deltaMilliseconds)));
		while (num3 > 0.0 && _pendingPoints.Count > 0)
		{
			Vector val3 = _pendingPoints[0];
			double num4 = Vector.Dist(_chaseHead, val3);
			if (num4 <= num3)
			{
				num3 -= num4;
				_pendingPoints.RemoveAt(0);
				_chaseHead.Set(val3.X, val3.Y, val3.Z);
				_chasedPoints.Add(val3);
				continue;
			}
			double num5 = num3 / num4;
			Vector? chaseHead = _chaseHead;
			chaseHead.X += (val3.X - _chaseHead.X) * num5;
			Vector? chaseHead2 = _chaseHead;
			chaseHead2.Y += (val3.Y - _chaseHead.Y) * num5;
			Vector? chaseHead3 = _chaseHead;
			chaseHead3.Z += (val3.Z - _chaseHead.Z) * num5;
			num3 = 0.0;
		}
		if (_pendingPoints.Count == 0)
		{
			double num6 = Vector.Dist(_chaseHead, _chaseTargetScratch);
			if (num6 <= num3 + 0.01)
			{
				foreach (Vector chasedPoint in _chasedPoints)
				{
					AppendPoint(chasedPoint);
				}
				_chasedPoints.Clear();
				AppendPoint(Vector.Create((IVector)(object)_chaseTargetScratch));
				_lastRecordLocation = Vector.Create((IVector)(object)_tickSampleLocation);
				ResumeAnchorWorld = null;
				RefreshSpline();
				return true;
			}
			double num7 = num3 / num6;
			Vector? chaseHead4 = _chaseHead;
			chaseHead4.X += (_chaseTargetScratch.X - _chaseHead.X) * num7;
			Vector? chaseHead5 = _chaseHead;
			chaseHead5.Y += (_chaseTargetScratch.Y - _chaseHead.Y) * num7;
			Vector? chaseHead6 = _chaseHead;
			chaseHead6.Z += (_chaseTargetScratch.Z - _chaseHead.Z) * num7;
		}
		RefreshSpline(_chasedPoints, _chaseHead);
		return false;
	}

	public void OnChaseExit()
	{
		_pendingPoints.Clear();
		_chasedPoints.Clear();
		_chaseHead = null;
		_chaseElapsed = 0f;
	}

	private void PrepareReturnData()
	{
		_returnChain.Clear();
		foreach (Vector chasedPoint in _chasedPoints)
		{
			_returnChain.Add(chasedPoint);
		}
		_returnHead = ((_chaseHead != null) ? Vector.Create((IVector)(object)_chaseHead) : null);
		_returnElapsed = 0f;
	}

	public bool StateTickReturning(float deltaMilliseconds)
	{
		if (_returnHead == null)
		{
			return true;
		}
		_returnElapsed += deltaMilliseconds;
		Vector obj;
		if (_points.Count <= 0)
		{
			obj = ResumeAnchorWorld;
		}
		else
		{
			List<Vector> points = _points;
			obj = points[points.Count - 1];
		}
		Vector val = obj;
		if (val == null)
		{
			return true;
		}
		double num = 0.0;
		Vector val2 = _returnHead;
		for (int num2 = _returnChain.Count - 1; num2 >= 0; num2--)
		{
			num += Vector.Dist(val2, _returnChain[num2]);
			val2 = _returnChain[num2];
		}
		num += Vector.Dist(val2, val);
		float num3 = 500f - _returnElapsed;
		double num4 = ((num3 <= 0f) ? num : (num * (double)deltaMilliseconds / (double)(num3 + deltaMilliseconds)));
		while (num4 > 0.0 && _returnChain.Count > 0)
		{
			List<Vector> returnChain = _returnChain;
			Vector val3 = returnChain[returnChain.Count - 1];
			double num5 = Vector.Dist(_returnHead, val3);
			if (num5 <= num4)
			{
				num4 -= num5;
				_returnChain.RemoveAt(_returnChain.Count - 1);
				_returnHead.Set(val3.X, val3.Y, val3.Z);
				continue;
			}
			double num6 = num4 / num5;
			Vector? returnHead = _returnHead;
			returnHead.X += (val3.X - _returnHead.X) * num6;
			Vector? returnHead2 = _returnHead;
			returnHead2.Y += (val3.Y - _returnHead.Y) * num6;
			Vector? returnHead3 = _returnHead;
			returnHead3.Z += (val3.Z - _returnHead.Z) * num6;
			num4 = 0.0;
		}
		if (_returnChain.Count == 0)
		{
			double num7 = Vector.Dist(_returnHead, val);
			if (num7 <= num4 + 0.01)
			{
				RefreshSpline();
				return true;
			}
			double num8 = num4 / num7;
			Vector? returnHead4 = _returnHead;
			returnHead4.X += (val.X - _returnHead.X) * num8;
			Vector? returnHead5 = _returnHead;
			returnHead5.Y += (val.Y - _returnHead.Y) * num8;
			Vector? returnHead6 = _returnHead;
			returnHead6.Z += (val.Z - _returnHead.Z) * num8;
		}
		RefreshSpline(_returnChain, _returnHead);
		return false;
	}

	public void OnReturnExit()
	{
		_returnChain.Clear();
		_returnHead = null;
		_returnElapsed = 0f;
	}

	public void OnSuspendedEnter()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (_isActive && ResumeAnchorWorld != null && _config != null)
		{
			StopResumeEffect();
			if (!string.IsNullOrWhiteSpace(_config.ResumeEffectPath))
			{
				_resumeEffectHandle = SpawnPathEffect(_config.ResumeEffectPath, resumePoint: true);
			}
			string text = AudioSystem.Instance.parseAudioEventPath(_config.ResumeLoopAkEvent ?? string.Empty);
			if (!string.IsNullOrEmpty(text) && text != "none")
			{
				AudioSystem instance = AudioSystem.Instance;
				FVectorDouble val = ResumeAnchorWorld.ToUeVector(false);
				_resumeAudioHandle = instance.PostEvent(text, (Nullable)new FTransformDouble(ref val), (Nullable)null);
			}
		}
	}

	private void ResetPathData()
	{
		StopResumeEffect();
		_points.Clear();
		_segmentLengths.Clear();
		_totalLength = 0.0;
		ResumeAnchorWorld = null;
		_lastRecordLocation = null;
		if (_stateMachineInternal != null && _stateMachineInternal.CurrentState != PathEffectCommonDefine.EPathEffectTrackerState.Following)
		{
			_stateMachineInternal.Switch(PathEffectCommonDefine.EPathEffectTrackerState.Following);
		}
		_pendingPoints.Clear();
		_chasedPoints.Clear();
		_chaseHead = null;
		_chaseElapsed = 0f;
		_returnChain.Clear();
		_returnHead = null;
		_returnElapsed = 0f;
	}

	private void EnsureSplineActor()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		AActor? splineActor = _splineActor;
		if (splineActor == null || !((UnrealObject)splineActor).IsValid())
		{
			AActor val = ActorSystem.Instance.Get(BP_BasePathLine_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			if (val == null || !((UnrealObject)val).IsValid())
			{
				Log.Instance.Error((ELogModule)109, (ELogAuthor)73, "[PathEffectTracker] 样条Actor创建失败", default(ReadOnlySpan<(string, object)>));
				return;
			}
			_splineActor = val;
			UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
			USplineComponent val2 = (USplineComponent)(object)((componentByClass is USplineComponent) ? componentByClass : null);
			val2.ClearSplinePoints(true);
			_splineComp = val2;
			_splinePointsCache = new TArray<FVectorDouble>();
		}
	}

	private void AppendPoint(Vector point)
	{
		if (_points.Count > 0)
		{
			List<Vector> points = _points;
			double num = Vector.Dist(points[points.Count - 1], point);
			_segmentLengths.Add(num);
			_totalLength += num;
		}
		_points.Add(point);
		TrimHead();
	}

	private void TrimHead()
	{
		if (_config == null)
		{
			return;
		}
		float maxPathLength = _config.MaxPathLength;
		while (_totalLength > (double)maxPathLength && _points.Count > 1)
		{
			double num = _totalLength - (double)maxPathLength;
			double num2 = _segmentLengths[0];
			if (num2 <= num)
			{
				_points.RemoveAt(0);
				_segmentLengths.RemoveAt(0);
				_totalLength -= num2;
				continue;
			}
			Vector val = _points[0];
			Vector val2 = _points[1];
			double num3 = num / num2;
			val.X += (val2.X - val.X) * num3;
			val.Y += (val2.Y - val.Y) * num3;
			val.Z += (val2.Z - val.Z) * num3;
			_segmentLengths[0] = num2 - num;
			_totalLength = maxPathLength;
		}
		while (_points.Count > _maxPointNum)
		{
			_points.RemoveAt(0);
			if (_segmentLengths.Count > 0)
			{
				double num4 = _segmentLengths[0];
				_segmentLengths.RemoveAt(0);
				_totalLength -= num4;
			}
		}
	}

	private void RefreshSpline(IReadOnlyList<Vector>? chasedPoints = null, Vector? chaseHead = null)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (_splineComp == null || !((UnrealObject)_splineComp).IsValid() || _splinePointsCache == null)
		{
			return;
		}
		if (_points.Count + (chasedPoints?.Count ?? 0) + ((chaseHead != null) ? 1 : 0) == 0)
		{
			_splineComp.ClearSplinePoints(true);
			return;
		}
		_splinePointsCache.Empty(true);
		foreach (Vector point in _points)
		{
			_splinePointsCache.Add(point.ToUeVector(false));
		}
		if (chasedPoints != null)
		{
			foreach (Vector chasedPoint in chasedPoints)
			{
				_splinePointsCache.Add(chasedPoint.ToUeVector(false));
			}
		}
		if (chaseHead != null)
		{
			_splinePointsCache.Add(chaseHead.ToUeVector(false));
		}
		Vector visualEnd = _visualEnd;
		TArray<FVectorDouble>? splinePointsCache = _splinePointsCache;
		FVectorDouble val = splinePointsCache[splinePointsCache.Count - 1];
		visualEnd.FromUeVector(ref val);
		_splineComp.D_SetSplinePoints(ref _splinePointsCache, (ESplineCoordinateSpace)1, false);
		for (int i = 0; i < _splinePointsCache.Count; i++)
		{
			_splineComp.SetSplinePointType(i, (ESplinePointType)0, false);
		}
		_splineComp.UpdateSpline();
		if (_effectHandle.HasValue)
		{
			UpdateEffectLocation(_effectHandle.Value, resumePoint: false);
		}
	}

	private void StartListenDebugLevelChange()
	{
		_debugLevel = SundryModel.Instance.GetModuleDebugLevel("PathEffect");
		if (!_isListeningDebugLevelChange)
		{
			EventSystem.Instance.Add<string, int>(EEventName.OnChangeModuleDebugLevel, OnChangeModuleDebugLevel);
			_isListeningDebugLevelChange = true;
		}
	}

	private void StopListenDebugLevelChange()
	{
		if (_isListeningDebugLevelChange)
		{
			EventSystem.Instance.Remove<string, int>(EEventName.OnChangeModuleDebugLevel, OnChangeModuleDebugLevel);
			_isListeningDebugLevelChange = false;
		}
	}

	private void OnChangeModuleDebugLevel(string key, int level)
	{
		if (!(key != "PathEffect"))
		{
			_debugLevel = level;
		}
	}

	private string GetStateDebugName()
	{
		return State switch
		{
			PathEffectCommonDefine.EPathEffectTrackerState.Suspended => "Suspended", 
			PathEffectCommonDefine.EPathEffectTrackerState.Chasing => "Chasing", 
			PathEffectCommonDefine.EPathEffectTrackerState.Returning => "Returning", 
			_ => "Following", 
		};
	}

	private FLinearColor GetStateDebugColor()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		switch (State)
		{
		case PathEffectCommonDefine.EPathEffectTrackerState.Suspended:
			return PathEffectCommonDefine.DebugColorSuspended;
		case PathEffectCommonDefine.EPathEffectTrackerState.Chasing:
		case PathEffectCommonDefine.EPathEffectTrackerState.Returning:
			return PathEffectCommonDefine.DebugColorChasing;
		default:
			return PathEffectCommonDefine.DebugColorFollowing;
		}
	}

	private void DebugDraw()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		if (_debugLevel < 4 || _config == null)
		{
			return;
		}
		UWorld world = GlobalData.World;
		if (world == null)
		{
			return;
		}
		FLinearColor stateDebugColor = GetStateDebugColor();
		for (int i = 0; i < _points.Count; i++)
		{
			FVectorDouble val = _points[i].ToUeVector(false);
			if (i > 0)
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, _points[i - 1].ToUeVector(false), val, stateDebugColor, 0f, 3f);
			}
			UKismetSystemLibrary.D_DrawDebugPoint((UObject)(object)world, val, 10f, (i == 0) ? PathEffectCommonDefine.DebugColorHead : stateDebugColor, 0f);
		}
		if (ResumeAnchorWorld != null)
		{
			FVectorDouble val2 = ResumeAnchorWorld.ToUeVector(false);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, val2, 10f, 32, (Nullable)PathEffectCommonDefine.DebugColorResumeAnchor, 0f, 3f);
			UKismetSystemLibrary.D_DrawDebugCircle((UObject)(object)world, val2, _config.ResumeRadius, 32, (Nullable)PathEffectCommonDefine.DebugColorResumeAnchor, 0f, 3f, (Nullable)null, (Nullable)null, false);
		}
		if (_chaseHead != null)
		{
			if (_points.Count > 0)
			{
				List<Vector> points = _points;
				FVectorDouble val3 = points[points.Count - 1].ToUeVector(false);
				foreach (FVectorDouble item in NoLinq.Select<Vector, FVectorDouble>((IEnumerable<Vector>)_chasedPoints, (Func<Vector, FVectorDouble>)((Vector chasedPoint) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					return chasedPoint.ToUeVector(false);
				})))
				{
					UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, val3, item, PathEffectCommonDefine.DebugColorChasing, 0f, 3f);
					val3 = item;
				}
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, val3, _chaseHead.ToUeVector(false), PathEffectCommonDefine.DebugColorChasing, 0f, 3f);
			}
			FVectorDouble val4 = _chaseHead.ToUeVector(false);
			foreach (FVectorDouble item2 in NoLinq.Select<Vector, FVectorDouble>((IEnumerable<Vector>)_pendingPoints, (Func<Vector, FVectorDouble>)((Vector pendingPoint) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				return pendingPoint.ToUeVector(false);
			})))
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, val4, item2, PathEffectCommonDefine.DebugColorPending, 0f, 3f);
				UKismetSystemLibrary.D_DrawDebugPoint((UObject)(object)world, item2, 10f, PathEffectCommonDefine.DebugColorPending, 0f);
				val4 = item2;
			}
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, _chaseHead.ToUeVector(false), 10f, 32, (Nullable)PathEffectCommonDefine.DebugColorChaseHead, 0f, 3f);
		}
		if (_returnHead != null && _points.Count > 0)
		{
			List<Vector> points2 = _points;
			FVectorDouble val5 = points2[points2.Count - 1].ToUeVector(false);
			foreach (FVectorDouble item3 in NoLinq.Select<Vector, FVectorDouble>((IEnumerable<Vector>)_returnChain, (Func<Vector, FVectorDouble>)((Vector returnPoint) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				return returnPoint.ToUeVector(false);
			})))
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, val5, item3, PathEffectCommonDefine.DebugColorChasing, 0f, 3f);
				val5 = item3;
			}
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)world, val5, _returnHead.ToUeVector(false), PathEffectCommonDefine.DebugColorChasing, 0f, 3f);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, _returnHead.ToUeVector(false), 10f, 32, (Nullable)PathEffectCommonDefine.DebugColorChaseHead, 0f, 3f);
		}
		if (_points.Count > 0)
		{
			List<Vector> points3 = _points;
			Vector val6 = points3[points3.Count - 1];
			FVectorDouble val7 = new FVectorDouble(val6.X, val6.Y, val6.Z + 50.0);
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)world, val7, $"[PathEffect] {GetStateDebugName()} Points:{_points.Count} Pending:{_pendingPoints.Count} Length:{Math.Round(_totalLength)}", (AActor)null, (Nullable)stateDebugColor, 0f);
		}
	}
}
