using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class TraceUtils
{
	private const string PROFILE_KEY = "TraceUtil";

	public static (bool, UKuroHitResult) LineTraceWithLocation(Vector location, float startOffset, float endOffset)
	{
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		commonStartLocation.Set(location.X, location.Y, location.Z + (double)startOffset);
		Vector commonEndLocation = TraceElementModel.Instance.CommonEndLocation;
		commonEndLocation.Set(location.X, location.Y, location.Z + (double)endOffset);
		UTraceLineElement lineTrace = TraceElementModel.Instance.GetLineTrace();
		((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)lineTrace).ActorsToIgnore.Empty(true);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)commonStartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)commonEndLocation);
		bool item = TraceElementCommon.Instance.LineTrace(lineTrace, "TraceUtil");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		((UTraceBaseElement)lineTrace).ClearCacheData(false);
		return (item, hitResult);
	}
}
