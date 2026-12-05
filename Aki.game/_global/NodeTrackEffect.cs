using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;
using UnrealEngine;

public class NodeTrackEffect : IStaticVariableResetter
{
	private const string PROFILE_KEY = "TrackedMark_CreateTrackEffect";

	private const int OFFSET_Z = 1000;

	private static UTraceLineElement? LineTrace;

	private BehaviorTreeExpressionComponent? Owner;

	private readonly int NodeId;

	private int LongLightBeam;

	private int ShortLightBeam;

	private readonly double TrackEffectEnterRange;

	private readonly double TrackEffectLeaveRange;

	private readonly Vector? HitLocation;

	private TimerHandle? Timer;

	private int LoadedCompleteCount;

	private bool IsInEnterRange;

	private bool IsOccupied;

	static NodeTrackEffect()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public NodeTrackEffect(BehaviorTreeExpressionComponent owner, int nodeId, ITrackEffectAutoChange effectOption)
	{
		if (LineTrace == null)
		{
			InitLineTrace();
		}
		NodeId = nodeId;
		Owner = owner;
		TrackEffectEnterRange = effectOption.EnterRange;
		TrackEffectLeaveRange = effectOption.LeaveRange;
		HitLocation = Vector.Create();
	}

	public void Destroy()
	{
		End();
		Owner = null;
	}

	private static void InitLineTrace()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		UTraceLineElement val = new UTraceLineElement
		{
			WorldContextObject = (UObject)(object)GlobalData.World,
			bIsSingle = true
		};
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		LineTrace = val;
	}

	public void OnBattleViewActive()
	{
		double trackDistance = Owner.GetTrackDistance(NodeId);
		IsInEnterRange = trackDistance < TrackEffectEnterRange;
		SetTrackEffectActive(LongLightBeam, !IsInEnterRange);
		SetTrackEffectActive(ShortLightBeam, IsInEnterRange);
		if (Timer != null && Timer.IsPause())
		{
			Timer.Resume();
		}
	}

	public void OnBattleViewHide()
	{
		SetTrackedEffectHidden();
		if (Timer != null && !Timer.IsPause())
		{
			Timer.Pause();
		}
	}

	public void Start()
	{
		IsInEnterRange = false;
		LoadedCompleteCount = 0;
		string trackEffectPath = QuestNewConfig.Instance.GetTrackEffectPath(ETrackEffectExtensions.ToEnumString((ETrackEffect)0));
		if (StringUtils.IsEmpty(trackEffectPath))
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "找不到追踪特效配置路径", new ReadOnlySpan<(string, object)>(("trackEffectType", (object)(ETrackEffect)0)));
			return;
		}
		string trackEffectPath2 = QuestNewConfig.Instance.GetTrackEffectPath(ETrackEffectExtensions.ToEnumString((ETrackEffect)1));
		if (StringUtils.IsEmpty(trackEffectPath2))
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "找不到追踪特效配置路径", new ReadOnlySpan<(string, object)>(("trackEffectType", (object)(ETrackEffect)1)));
			return;
		}
		Vector nodeTrackPosition = Owner.GetNodeTrackPosition(NodeId);
		if (nodeTrackPosition == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("trackEffectType", (object)(ETrackEffect)1);
			buffer[1] = ("nodeId", NodeId);
			instance.Info((ELogModule)154, (ELogAuthor)19, "找不到追踪位置", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			LongLightBeam = CreateTrackEffect((ETrackEffect)0, trackEffectPath, (IVector)(object)nodeTrackPosition);
			ShortLightBeam = CreateTrackEffect((ETrackEffect)1, trackEffectPath2, (IVector)(object)nodeTrackPosition);
		}
	}

	public void End()
	{
		if (Timer != null && TimerSystem.Instance.Has(Timer))
		{
			TimerSystem.Instance.Remove(Timer);
		}
		Timer = null;
		EffectSystem instance = EffectSystem.Instance;
		if (LongLightBeam != 0 && instance.IsValid(LongLightBeam))
		{
			instance.StopEffectById(LongLightBeam, "[TrackEffectExpress.End]", immediately: true);
		}
		LongLightBeam = 0;
		if (ShortLightBeam != 0 && instance.IsValid(ShortLightBeam))
		{
			instance.StopEffectById(ShortLightBeam, "[TrackEffectExpress.End]", immediately: true);
		}
		ShortLightBeam = 0;
	}

	private int CreateTrackEffect(ETrackEffect effectType, string effectPath, IVector trackPosition)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement lineTrace = LineTrace;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, trackPosition);
		((UTraceBaseElement)lineTrace).SetEndLocation(((IVector2D)trackPosition).X, ((IVector2D)trackPosition).Y, trackPosition.Z + 1000.0);
		HitLocation.FromUeVector(trackPosition);
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "TrackedMark_CreateTrackEffect");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			HitLocation.Z = hitResult.LocationZ_Array.Get(0);
		}
		Vector? hitLocation = HitLocation;
		hitLocation.Z -= 5.0;
		EffectSystem instance = EffectSystem.Instance;
		UWorld? world = GlobalData.World;
		FVectorDouble val = HitLocation.ToUeVector(false);
		return instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref Rotator.ZeroRotator, ref val, ref Vector.OneVector)), effectPath, "[TrackEffectExpress.CreateTrackEffect]", null, EEffectType.Scene, null, (ELoadEffectResult result, int handle) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (result == ELoadEffectResult.Success)
			{
				OnEffectLoadComplete(effectType, handle);
			}
		});
	}

	private void OnEffectLoadComplete(ETrackEffect effectType, int handle)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		EffectSystem.Instance.RegisterCustomCheckOwnerFunc(handle, (int _) => Owner != null);
		double trackDistance = Owner.GetTrackDistance(NodeId);
		IsInEnterRange = trackDistance < TrackEffectEnterRange;
		bool bActive = (((int)effectType == 0) ? (!IsInEnterRange) : IsInEnterRange);
		SetTrackEffectActive(handle, bActive);
		LoadedCompleteCount++;
		if (LoadedCompleteCount == 2)
		{
			Timer = TimerSystem.Instance.Forever((TTimerAction)UpdateTrackEffect, 1000f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void UpdateTrackEffect(float _)
	{
		if (IsOccupied)
		{
			SetTrackedEffectHidden();
			return;
		}
		double trackDistance = Owner.GetTrackDistance(NodeId);
		if (trackDistance <= 0.0)
		{
			SetTrackedEffectHidden();
			return;
		}
		if (!IsInEnterRange && trackDistance < TrackEffectEnterRange)
		{
			IsInEnterRange = true;
			SetTrackEffectActive(LongLightBeam, bActive: false);
			SetTrackEffectActive(ShortLightBeam, bActive: true);
		}
		if (IsInEnterRange && trackDistance >= TrackEffectLeaveRange)
		{
			IsInEnterRange = false;
			SetTrackEffectActive(LongLightBeam, bActive: true);
			SetTrackEffectActive(ShortLightBeam, bActive: false);
		}
	}

	private void SetTrackedEffectHidden()
	{
		SetTrackEffectActive(LongLightBeam, bActive: false);
		SetTrackEffectActive(ShortLightBeam, bActive: false);
	}

	private static void SetTrackEffectActive(int handle, bool bActive)
	{
		EffectSystem.Instance.SetEffectHidden(handle, !bActive);
	}

	public void OnExpressOccupied()
	{
		IsOccupied = true;
	}

	public void OnExpressOccupationRelease()
	{
		IsOccupied = false;
	}

	public static void CreateStaticDefaultValue()
	{
		LineTrace = null;
	}

	public static void ResetStaticDefaultValue()
	{
		LineTrace = null;
	}
}
