using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefensePhantomPointMarkItem : TrapDefenseMarkItem
{
	private List<Vector> Points = new List<Vector>();

	private int SplineIdInner;

	public Vector PhantomPoint
	{
		get
		{
			if (Points.Count <= 0)
			{
				return Vector.ZeroVectorProxy;
			}
			return Points[0];
		}
	}

	public List<Vector> PhantomRoutePoints => Points;

	public int SplineId => SplineIdInner;

	public override TrapDefenseDefine.ETrapDefenseMarkType MarkType => TrapDefenseDefine.ETrapDefenseMarkType.PhantomPoint;

	public override Vector WorldPosition => PhantomPoint;

	public TrapDefensePhantomPointMarkItem(int markId, object? extraParam = null)
		: base(markId, extraParam)
	{
		if (extraParam is object[] array && array.Length == 2)
		{
			if (array[0] is int splineIdInner)
			{
				SplineIdInner = splineIdInner;
			}
			if (array[1] is List<Vector> points)
			{
				Points = points;
			}
		}
	}

	protected override void OnInitialize()
	{
		EnableCachePosition = true;
	}

	public bool IsActivated()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentBatchData = TrapDefenseModel.Instance.GetCurrentBatchData();
		if (!currentBatchData.HasValue)
		{
			return false;
		}
		TrapDefenseWave value = currentBatchData.Value;
		return Array.IndexOf(value.SplineList(), SplineId) >= 0;
	}
}
