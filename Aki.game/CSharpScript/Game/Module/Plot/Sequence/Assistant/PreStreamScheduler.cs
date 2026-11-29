using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Sequence.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class PreStreamScheduler
{
	private class PreStreamPoint
	{
		public int Frame;

		public FVector Local = new FVector();

		public bool Issued;

		public FVector IssuedView = new FVector();

		public float IssuedAt;

		public PreStreamPoint()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		}
	}

	private const float LEAD_SECONDS = 3f;

	private const float HOLD_SECONDS = 4f;

	private const float REFRESH_MARGIN_SECONDS = 1f;

	private const float BOOST_FACTOR = 1.2f;

	private const float VIEW_ORIGIN_TOLERANCE = 0.5f;

	private readonly List<PreStreamPoint> Points = new List<PreStreamPoint>();

	private SequenceModel Model => SequenceModel.Instance;

	public void Collect()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		Points.Clear();
		BP_SequenceData_Generated_C bP_SequenceData_Generated_C = Model.SequenceData?.GeneratedData;
		if (bP_SequenceData_Generated_C == null)
		{
			return;
		}
		TArray<int> preStreamSeqIndices = bP_SequenceData_Generated_C.PreStreamSeqIndices;
		TArray<int> preStreamFrames = bP_SequenceData_Generated_C.PreStreamFrames;
		TArray<FVector> preStreamLocations = bP_SequenceData_Generated_C.PreStreamLocations;
		int num = preStreamSeqIndices.Num();
		if (preStreamFrames.Num() != num || preStreamLocations.Num() != num)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("indices", num);
			buffer[1] = ("frames", preStreamFrames.Num());
			buffer[2] = ("locations", preStreamLocations.Num());
			instance.Error((ELogModule)115, (ELogAuthor)75, "[预流送]烘焙数组长度不一致, 需要重刷DA", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (preStreamSeqIndices.Get(i) == Model.SubSeqIndex)
			{
				PreStreamPoint preStreamPoint = new PreStreamPoint();
				preStreamPoint.Frame = preStreamFrames.Get(i);
				preStreamPoint.Local = preStreamLocations.Get(i);
				Points.Add(preStreamPoint);
			}
		}
	}

	public void Tick()
	{
		if (Points.Count == 0)
		{
			return;
		}
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		ULevelSequencePlayer val = ((curLevelSeqActor != null) ? curLevelSeqActor.SequencePlayer : null);
		if (val == null || !Model.CurFrameRate.HasValue || Model.CurFrameRate <= 0f)
		{
			return;
		}
		int value = ((UMovieSceneSequencePlayer)val).GetCurrentTime().Time.FrameNumber.Value;
		int num = (int)Math.Ceiling(3f * Model.CurFrameRate.Value);
		float realTimeSeconds = UGameplayStatics.GetRealTimeSeconds((UObject)(object)GlobalData.World);
		for (int i = 0; i < Points.Count; i++)
		{
			PreStreamPoint preStreamPoint = Points[i];
			if (value < preStreamPoint.Frame && value >= preStreamPoint.Frame - num && (!preStreamPoint.Issued || !(realTimeSeconds - preStreamPoint.IssuedAt < 3f)))
			{
				Dispatch(preStreamPoint, realTimeSeconds);
			}
		}
	}

	public void Release()
	{
		for (int i = 0; i < Points.Count; i++)
		{
			PreStreamPoint preStreamPoint = Points[i];
			if (preStreamPoint.Issued)
			{
				UKuroSequenceRuntimeFunctionLibrary.AddOrRemoveRenderAssetsQueryViewInfo(ref preStreamPoint.IssuedView, 0f, 1.2f);
				preStreamPoint.Issued = false;
			}
		}
		Points.Clear();
	}

	private void Dispatch(PreStreamPoint point, float now)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create();
		val.FromUeVector(ref point.Local);
		if (Model.RelativeTransform != null)
		{
			Vector val2 = Vector.Create();
			val2.FromUeVector(ref point.Local);
			Model.RelativeTransform.TransformPosition(val2, val);
		}
		FIntVector worldOriginLocation = UGameplayStatics.GetWorldOriginLocation((UObject)(object)GlobalData.World);
		FVector val3 = new FVector((float)(val.X - (double)worldOriginLocation.X), (float)(val.Y - (double)worldOriginLocation.Y), (float)(val.Z - (double)worldOriginLocation.Z));
		if (point.Issued && !IsSameViewOrigin(point.IssuedView, val3))
		{
			UKuroSequenceRuntimeFunctionLibrary.AddOrRemoveRenderAssetsQueryViewInfo(ref point.IssuedView, 0f, 1.2f);
		}
		UKuroSequenceRuntimeFunctionLibrary.AddOrRemoveRenderAssetsQueryViewInfo(ref val3, 4f, 1.2f);
		_ = !point.Issued;
		point.Issued = true;
		point.IssuedView = val3;
		point.IssuedAt = now;
	}

	private static bool IsSameViewOrigin(FVector a, FVector b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(a.X - b.X) <= 0.5f && Math.Abs(a.Y - b.Y) <= 0.5f)
		{
			return Math.Abs(a.Z - b.Z) <= 0.5f;
		}
		return false;
	}
}
