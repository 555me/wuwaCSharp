using System.Collections.Generic;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class QteProgressSpineSegmentProxy
{
	public List<SpineDataProxy> Spines = new List<SpineDataProxy>();

	public float QteStartProgress;

	public float QteEndProgress = 1f;

	public float SpineStartProgress;

	public float SpineEndProgress = 1f;

	public float BlendInTime = 0.5f;

	public float BlendOutTime;

	public static QteProgressSpineSegmentProxy CreateLegacyProgressSegment(List<SpineDataProxy> spines)
	{
		return new QteProgressSpineSegmentProxy
		{
			Spines = spines
		};
	}

	public bool IsActive(float qteProgress)
	{
		if (MathUtils.Instance.IsNearlyEqual((double)QteStartProgress, (double)QteEndProgress, (double?)null))
		{
			return MathUtils.Instance.IsNearlyEqual((double)qteProgress, (double)QteEndProgress, (double?)null);
		}
		float rangePct = MathUtils.Instance.GetRangePct(QteStartProgress, QteEndProgress, qteProgress);
		if (rangePct > 0f)
		{
			return rangePct <= 1f;
		}
		return false;
	}

	public float GetSpineProgress(float qteProgress)
	{
		if (MathUtils.Instance.IsNearlyEqual((double)QteStartProgress, (double)QteEndProgress, (double?)null))
		{
			return SpineEndProgress;
		}
		return MathUtils.Instance.RangeClamp(qteProgress, QteStartProgress, QteEndProgress, SpineStartProgress, SpineEndProgress);
	}
}
