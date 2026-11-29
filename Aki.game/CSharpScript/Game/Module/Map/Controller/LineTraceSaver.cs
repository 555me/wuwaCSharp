using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Controller;

internal class LineTraceSaver
{
	private UTraceLineElement? LineTrace;

	protected void InitTrackInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)LineTrace).bIsSingle = true;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
	}

	public Vector? GetMarkPosition(double x, double y)
	{
		if (LineTrace == null)
		{
			InitTrackInfo();
		}
		Vector result = null;
		((UTraceBaseElement)LineTrace).SetStartLocation(x * 100.0, y * 100.0, 1000000.0);
		((UTraceBaseElement)LineTrace).SetEndLocation(x * 100.0, y * 100.0, -1000000.0);
		bool flag = TraceElementCommon.Instance.LineTrace(LineTrace, "WorldMapView_CreateNewCustomMarkItem");
		UKuroHitResult hitResult = ((UTraceBaseElement)LineTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			float num = hitResult.LocationZ_Array.Get(0);
			num /= 100f;
			result = Vector.Create(x, y, (double)num);
		}
		return result;
	}

	public void OnClear()
	{
		LineTrace = null;
	}
}
