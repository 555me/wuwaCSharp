using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Hourglass;

public class QteHourglassView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EComp
	{
		Fill,
		Trail
	}

	private enum EHourglassState
	{
		WaitStart,
		WaitQte1,
		WaitPhaseA,
		WaitQte2,
		WaitPhaseB,
		WaitQte3,
		WaitPhaseC,
		WaitClose,
		Ended
	}

	private class EHourglassSequence
	{
		public const string PhaseA = "PhaseA";

		public const string PhaseB = "PhaseB";

		public const string PhaseC = "PhaseC";
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadTrailCurve_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<FloatCurve> _003C_003Et__builder;

		public string curvePath;

		public QteHourglassView _003C_003E4__this;

		private Awaiter<UCurveFloat> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QteHourglassView qteHourglassView = _003C_003E4__this;
			FloatCurve result;
			try
			{
				Awaiter<UCurveFloat> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if (curvePath.Length <= 0)
				{
					result = null;
				}
				else
				{
					if (!qteHourglassView.TrailCurveCache.TryGetValue(curvePath, out FloatCurve value))
					{
						val = new LoadAsyncPromise<UCurveFloat>(curvePath, (EResourceLoadPriority)100).Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UCurveFloat>, _003CLoadTrailCurve_003Ed__54>(ref val, ref this);
							return;
						}
						goto IL_00a9;
					}
					result = value;
				}
				goto end_IL_000e;
				IL_00a9:
				UCurveFloat result2 = val.GetResult();
				FloatCurve val2 = ((result2 == null) ? ((FloatCurve)null) : new FloatCurve(result2));
				if (val2 == null)
				{
					Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "[QteHourglassView] Trail曲线加载失败", new ReadOnlySpan<(string, object)>(("CurvePath", (object)curvePath)));
				}
				qteHourglassView.TrailCurveCache[curvePath] = val2;
				result = val2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003COnCreateAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QteHourglassView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QteHourglassView qteHourglassView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0156;
				}
				IHourglassOpenParam hourglassOpenParam = qteHourglassView.OpenParam as IHourglassOpenParam;
				object obj;
				if (hourglassOpenParam == null)
				{
					obj = null;
				}
				else
				{
					IQteHourglass config = hourglassOpenParam.Config;
					obj = ((config != null) ? config.QteConfigs : null);
				}
				List<IQteHourglassConfig> list = (List<IQteHourglassConfig>)obj;
				if (hourglassOpenParam != null && list != null && list.Count >= 3)
				{
					qteHourglassView.QteConfigs.Clear();
					for (int i = 0; i < 3; i++)
					{
						qteHourglassView.QteConfigs.Add(list[i]);
					}
					qteHourglassView.AutoStartQte = hourglassOpenParam.AutoStartQte == true;
					qteHourglassView.DefaultTrailCurveXPath = ConfigCommonParamById.GetStringConfig("HourglassCurveX") ?? "";
					qteHourglassView.DefaultTrailCurveYPath = ConfigCommonParamById.GetStringConfig("HourglassCurveY") ?? "";
					UniTask val2 = qteHourglassView.PreloadTrailCurves();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnCreateAsync_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0156;
				}
				Log.Instance.Error((ELogModule)107, (ELogAuthor)30, "[QteHourglassView] 配置不合法", new ReadOnlySpan<(string, object)>(("QteConfigs", (object)list)));
				qteHourglassView.State = EHourglassState.Ended;
				qteHourglassView.LastHide = true;
				qteHourglassView.CloseMe();
				goto end_IL_000e;
				IL_0156:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CPreloadTrailCurves_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QteHourglassView _003C_003E4__this;

		private Awaiter<FloatCurve[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QteHourglassView qteHourglassView = _003C_003E4__this;
			try
			{
				Awaiter<FloatCurve[]> val;
				if (num != 0)
				{
					List<UniTask<FloatCurve>> list = new List<UniTask<FloatCurve>>();
					HashSet<string> hashSet = new HashSet<string>();
					List<IQteHourglassConfig>.Enumerator enumerator = qteHourglassView.QteConfigs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IQteHourglassConfig current = enumerator.Current;
							hashSet.Add(qteHourglassView.GetTrailCurvePath(current.TrailCurveX, qteHourglassView.DefaultTrailCurveXPath));
							hashSet.Add(qteHourglassView.GetTrailCurvePath(current.TrailCurveY, qteHourglassView.DefaultTrailCurveYPath));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					HashSet<string>.Enumerator enumerator2 = hashSet.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current2 = enumerator2.Current;
							if (current2.Length > 0)
							{
								list.Add(qteHourglassView.LoadTrailCurve(current2));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<FloatCurve>((IEnumerable<UniTask<FloatCurve>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FloatCurve[]>, _003CPreloadTrailCurves_003Ed__51>(ref val, ref this);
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

	private const float TIME = 1000f;

	private const int TOTAL_QTE_COUNT = 3;

	private List<IQteHourglassConfig> QteConfigs = new List<IQteHourglassConfig>();

	private int ActiveQteHandleId;

	private EHourglassState State;

	private bool IsFinishing;

	private bool AutoStartQte;

	private readonly IQteHourglassCompletedQteInfo?[] CompletedQteInfos = new IQteHourglassCompletedQteInfo[3];

	private readonly HashSet<int> CompletedQteHandleIds = new HashSet<int>();

	private UUIItem? FillItem;

	private UUIItem? TrailItem;

	private FloatCurve? TrailCurveX;

	private FloatCurve? TrailCurveY;

	private float TrailDuration = 1000f;

	private bool IsTrailMoving;

	private float TrailElapsedMs;

	private Vector? TrailStartPos;

	private readonly Vector TrailEndPos = Vector.Create();

	private readonly Vector TrailPos = Vector.Create();

	private string? PendingPhaseSequence;

	private string DefaultTrailCurveXPath = "";

	private string DefaultTrailCurveYPath = "";

	private readonly Dictionary<string, FloatCurve?> TrailCurveCache = new Dictionary<string, FloatCurve>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		FillItem = GetItem(0);
		TrailItem = GetItem(1);
		ResetTrailMove();
		EventSystem.Instance.Add<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		UiViewSequence?.AddSequenceFinishEvent("Start", OnStartSequenceFinished);
		UiViewSequence?.AddSequenceFinishEvent("PhaseA", OnPhaseAFinished);
		UiViewSequence?.AddSequenceFinishEvent("PhaseB", OnPhaseBFinished);
		UiViewSequence?.AddSequenceFinishEvent("PhaseC", OnPhaseCFinished);
	}

	[AsyncStateMachine(typeof(_003COnCreateAsync_003Ed__29))]
	protected override UniTask OnCreateAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnCreateAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnCreateAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		CleanupRuntimeState();
		if (!LastHide)
		{
			LastHide = true;
			CloseMe();
		}
	}

	protected override void OnBeforeDestroy()
	{
		CleanupRuntimeState();
		EventSystem.Instance.Remove<int?>(EEventName.CommonQteEnd, OnCommonQteEnd);
		QteConfigs.Clear();
		State = EHourglassState.Ended;
		AutoStartQte = false;
		TrailCurveX = null;
		TrailCurveY = null;
		TrailDuration = 1000f;
		DefaultTrailCurveXPath = "";
		DefaultTrailCurveYPath = "";
		TrailCurveCache.Clear();
		FillItem = null;
		TrailItem = null;
	}

	protected override void OnTick(float delta)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		if (IsTrailMoving && !IsFinishing)
		{
			TrailElapsedMs += delta;
			float num = MathUtils.Instance.Clamp(TrailElapsedMs / TrailDuration, 0f, 1f);
			FloatCurve? trailCurveX = TrailCurveX;
			float num2 = ((trailCurveX != null) ? trailCurveX.GetCurrentValueByTime(num) : num);
			FloatCurve? trailCurveY = TrailCurveY;
			float num3 = ((trailCurveY != null) ? trailCurveY.GetCurrentValueByTime(num) : num);
			TrailPos.X = TrailStartPos.X + (TrailEndPos.X - TrailStartPos.X) * (double)num2;
			TrailPos.Y = TrailStartPos.Y + (TrailEndPos.Y - TrailStartPos.Y) * (double)num;
			TrailPos.Z = TrailStartPos.Z + (TrailEndPos.Z - TrailStartPos.Z) * (double)num3;
			UUIItem? trailItem = TrailItem;
			FVector val = TrailPos.ToUeVectorOld();
			trailItem.SetUIWorldLocation(ref val);
			if (num >= 1f)
			{
				ResetTrailMove();
				PlayPendingPhaseSequence();
			}
		}
	}

	private void OnStartSequenceFinished(string sequenceName)
	{
		if (State == EHourglassState.WaitStart)
		{
			State = EHourglassState.WaitQte1;
			if (!TryConsumeCompletedCurrentQte())
			{
				TryAutoStartCurrentQte();
			}
		}
	}

	private void OnPhaseAFinished(string sequenceName)
	{
		if (State == EHourglassState.WaitPhaseA)
		{
			State = EHourglassState.WaitQte2;
			if (!TryConsumeCompletedCurrentQte())
			{
				TryAutoStartCurrentQte();
			}
		}
	}

	private void OnPhaseBFinished(string sequenceName)
	{
		if (State == EHourglassState.WaitPhaseB)
		{
			State = EHourglassState.WaitQte3;
			if (!TryConsumeCompletedCurrentQte())
			{
				TryAutoStartCurrentQte();
			}
		}
	}

	private void TryAutoStartCurrentQte()
	{
		if (AutoStartQte)
		{
			TryStartCurrentQte();
		}
	}

	private void OnCommonQteEnd(int? handleId)
	{
		if (!AutoStartQte && !IsFinishing && handleId.HasValue)
		{
			CommonQteContextBase commonQteContextBase = CommonQteModel.Instance?.GetQteContext(handleId.Value);
			if (commonQteContextBase != null)
			{
				NotifyCommonQteCompleted(CreateCompletedQteInfo(commonQteContextBase));
			}
		}
	}

	public void NotifyCommonQteCompleted(IQteHourglassCompletedQteInfo completedInfo)
	{
		if (!AutoStartQte && !IsFinishing && !CompletedQteHandleIds.Contains(completedInfo.HandleId))
		{
			int receivableQteIndex = GetReceivableQteIndex(completedInfo.QteId);
			if (receivableQteIndex >= 0)
			{
				CompletedQteHandleIds.Add(completedInfo.HandleId);
				CompletedQteInfos[receivableQteIndex] = completedInfo;
				TryConsumeCompletedCurrentQte();
			}
		}
	}

	private void OnPhaseCFinished(string sequenceName)
	{
		if (State == EHourglassState.WaitPhaseC && !IsFinishing)
		{
			State = EHourglassState.WaitClose;
			IsFinishing = true;
			LastHide = true;
			CloseMe();
		}
	}

	private void TryStartCurrentQte()
	{
		if (IsFinishing)
		{
			return;
		}
		int currentQteIndex = GetCurrentQteIndex();
		if (currentQteIndex < 0 || currentQteIndex >= QteConfigs.Count)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "[QteHourglassView] QTE索引越界", new ReadOnlySpan<(string, object)>(("QteIndex", (object)currentQteIndex)));
			HandleQteSuccess(null);
			return;
		}
		int qteId = QteConfigs[currentQteIndex].QteId;
		CommonQteContextBase commonQteContextBase = CommonQteController.Instance.StartQte(qteId);
		if (commonQteContextBase == null)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "[QteHourglassView] 启动QTE失败", new ReadOnlySpan<(string, object)>(("QteId", (object)qteId)));
			HandleQteSuccess(null);
		}
		else
		{
			ActiveQteHandleId = commonQteContextBase.HandleId;
		}
	}

	private int GetCurrentQteIndex()
	{
		return State switch
		{
			EHourglassState.WaitQte1 => 0, 
			EHourglassState.WaitQte2 => 1, 
			EHourglassState.WaitQte3 => 2, 
			_ => -1, 
		};
	}

	private int GetEarliestReceivableQteIndex()
	{
		switch (State)
		{
		case EHourglassState.WaitStart:
		case EHourglassState.WaitQte1:
			return 0;
		case EHourglassState.WaitPhaseA:
		case EHourglassState.WaitQte2:
			return 1;
		case EHourglassState.WaitPhaseB:
		case EHourglassState.WaitQte3:
			return 2;
		default:
			return 3;
		}
	}

	private int GetReceivableQteIndex(int qteId)
	{
		int currentQteIndex = GetCurrentQteIndex();
		if (currentQteIndex >= 0 && currentQteIndex < QteConfigs.Count)
		{
			IQteHourglassConfig val = QteConfigs[currentQteIndex];
			if (val != null && val.QteId == qteId)
			{
				return currentQteIndex;
			}
		}
		for (int i = GetEarliestReceivableQteIndex(); i < QteConfigs.Count; i++)
		{
			if (CompletedQteInfos[i] == null)
			{
				IQteHourglassConfig val2 = QteConfigs[i];
				if (val2 != null && val2.QteId == qteId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private IQteHourglassCompletedQteInfo CreateCompletedQteInfo(CommonQteContextBase context)
	{
		return new QteHourglassCompletedQteInfo
		{
			HandleId = context.HandleId,
			QteId = context.QteId,
			IsSuccess = context.IsSuccess(),
			IsFail = context.IsFail(),
			StartPos = GetQteStartPos(context)
		};
	}

	private bool TryConsumeCompletedCurrentQte()
	{
		if (IsFinishing)
		{
			return false;
		}
		int currentQteIndex = GetCurrentQteIndex();
		if (currentQteIndex < 0)
		{
			return false;
		}
		IQteHourglassCompletedQteInfo qteHourglassCompletedQteInfo = CompletedQteInfos[currentQteIndex];
		if (qteHourglassCompletedQteInfo == null)
		{
			return false;
		}
		CompletedQteInfos[currentQteIndex] = null;
		HandleQteSuccess(qteHourglassCompletedQteInfo);
		return true;
	}

	private void HandleQteSuccess(IQteHourglassCompletedQteInfo? completedInfo)
	{
		if (IsFinishing || completedInfo == null)
		{
			return;
		}
		int currentQteIndex = GetCurrentQteIndex();
		IQteHourglassConfig val = ((currentQteIndex >= 0 && currentQteIndex < QteConfigs.Count) ? QteConfigs[currentQteIndex] : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)27, "[QteHourglassView] QTE配置不存在", new ReadOnlySpan<(string, object)>(("QteIndex", (object)currentQteIndex)));
		}
		else if (!AutoStartQte || completedInfo.HandleId == ActiveQteHandleId)
		{
			ActiveQteHandleId = 0;
			switch (State)
			{
			case EHourglassState.WaitQte1:
				State = EHourglassState.WaitPhaseA;
				StartTrailMove(completedInfo.StartPos, "PhaseA", val);
				break;
			case EHourglassState.WaitQte2:
				State = EHourglassState.WaitPhaseB;
				StartTrailMove(completedInfo.StartPos, "PhaseB", val);
				break;
			case EHourglassState.WaitQte3:
				State = EHourglassState.WaitPhaseC;
				StartTrailMove(completedInfo.StartPos, "PhaseC", val);
				break;
			case EHourglassState.WaitPhaseA:
			case EHourglassState.WaitPhaseB:
				break;
			}
		}
	}

	private void CleanupRuntimeState()
	{
		ResetTrailMove();
		if (ActiveQteHandleId > 0)
		{
			CommonQteController.Instance.StopQte(ActiveQteHandleId);
			ActiveQteHandleId = 0;
		}
		PendingPhaseSequence = null;
		Array.Clear(CompletedQteInfos, 0, CompletedQteInfos.Length);
		CompletedQteHandleIds.Clear();
	}

	private void StartTrailMove(Vector? startPos, string phaseSequence, IQteHourglassConfig qteConfig)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		PendingPhaseSequence = phaseSequence;
		if (startPos == null || FillItem == null || TrailItem == null)
		{
			PlayPendingPhaseSequence();
			return;
		}
		ResetTrailMove();
		TrailStartPos = startPos;
		FVector uIWorldPosition = FillItem.GetUIWorldPosition();
		TrailEndPos.FromUeVector(ref uIWorldPosition);
		TrailElapsedMs = 0f;
		TrailDuration = ((qteConfig.TrailTime > 0f) ? (qteConfig.TrailTime * 1000f) : 1000f);
		TrailCurveX = GetLoadedTrailCurve(GetTrailCurvePath(qteConfig.TrailCurveX, DefaultTrailCurveXPath));
		TrailCurveY = GetLoadedTrailCurve(GetTrailCurvePath(qteConfig.TrailCurveY, DefaultTrailCurveYPath));
		IsTrailMoving = true;
		UUIItem? trailItem = TrailItem;
		FVector val = TrailStartPos.ToUeVectorOld();
		trailItem.SetUIWorldLocation(ref val);
		TrailItem.SetUIActive(true);
	}

	private void PlayPendingPhaseSequence()
	{
		string pendingPhaseSequence = PendingPhaseSequence;
		PendingPhaseSequence = null;
		if (pendingPhaseSequence != null && !IsFinishing)
		{
			PlayOrReplaySequence(pendingPhaseSequence);
		}
	}

	private void ResetTrailMove()
	{
		IsTrailMoving = false;
		TrailElapsedMs = 0f;
		TrailDuration = 1000f;
		TrailStartPos = null;
		TrailCurveX = null;
		TrailCurveY = null;
		UUIItem? trailItem = TrailItem;
		if (trailItem != null)
		{
			trailItem.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadTrailCurves_003Ed__51))]
	private UniTask PreloadTrailCurves()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadTrailCurves_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadTrailCurves_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetTrailCurvePath(string? curvePath, string defaultPath)
	{
		if (!StringUtils.IsEmpty(curvePath))
		{
			return curvePath;
		}
		return defaultPath;
	}

	private FloatCurve? GetLoadedTrailCurve(string curvePath)
	{
		if (curvePath.Length <= 0 || !TrailCurveCache.TryGetValue(curvePath, out FloatCurve value))
		{
			return null;
		}
		return value;
	}

	[AsyncStateMachine(typeof(_003CLoadTrailCurve_003Ed__54))]
	private UniTask<FloatCurve?> LoadTrailCurve(string curvePath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTrailCurve_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<FloatCurve>.Create();
		obj._003C_003E4__this = this;
		obj.curvePath = curvePath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTrailCurve_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private Vector? GetQteStartPos(CommonQteContextBase context)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AActor uiActor = context.UiActor;
		if (uiActor == null)
		{
			return null;
		}
		AActor obj = ((uiActor is AUIBaseActor) ? uiActor : null);
		UUIItem val = ((obj != null) ? ((AUIBaseActor)obj).GetUIItem() : null);
		if (val == null)
		{
			return null;
		}
		return Vector.Create((IVector)(object)val.GetUIWorldPosition());
	}
}
