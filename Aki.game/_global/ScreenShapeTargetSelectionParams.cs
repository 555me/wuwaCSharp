using System.Collections.Generic;

public class ScreenShapeTargetSelectionParams
{
	public EScreenShapeTargetSelectionShape ShapeType;

	public float SearchDistance;

	public EEntityTypeQuery EntityTypeQuery = (EEntityTypeQuery)192;

	public int MaxTargetCount = 1;

	public int TargetCountPerSelection = 1;

	public EScreenShapeTargetSelectionTargetListUpdateMode TargetListUpdateMode;

	public bool ContinueDetectWhenTargetFull = true;

	public bool ClearInvalidTargetsWhenTargetFull = true;

	public float RefreshIntervalMs;

	public string TargetSocketName = "";

	public string SceneItemSocketName = "";

	public bool FilterFriend = true;

	public bool CheckBlock;

	public bool RequireRenderedOnScreen;

	public bool LockSceneItem;

	public double ShapeCenterX;

	public double ShapeCenterY;

	public double RectExtentX;

	public double RectExtentY;

	public double CircleRadius;

	public readonly List<string> SceneItemTags = new List<string>();

	public readonly List<string> SceneItemInvalidTags = new List<string>();

	public ScreenShapeTargetSelectionParams()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
