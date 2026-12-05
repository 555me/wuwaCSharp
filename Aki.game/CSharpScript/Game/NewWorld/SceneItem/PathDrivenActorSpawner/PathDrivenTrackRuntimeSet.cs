using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.Common;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenTrackRuntimeSet
{
	public readonly List<IPathDrivenSplineRuntimeData> TrackList = new List<IPathDrivenSplineRuntimeData>();

	private readonly int OwnerEntityId;

	private bool Released;

	public PathDrivenTrackRuntimeSet(int ownerEntityId)
	{
		OwnerEntityId = ownerEntityId;
	}

	public void AddTrack(IPathDrivenSplineRuntimeData trackRuntimeData)
	{
		if (Released)
		{
			GameSplineModel.Instance?.ReleaseSpline(trackRuntimeData.SplineEntityId, OwnerEntityId, EIdType.EntityId);
		}
		else
		{
			TrackList.Add(trackRuntimeData);
		}
	}

	public void Release()
	{
		if (!Released)
		{
			Released = true;
			for (int i = 0; i < TrackList.Count; i++)
			{
				IPathDrivenSplineRuntimeData pathDrivenSplineRuntimeData = TrackList[i];
				GameSplineModel.Instance?.ReleaseSpline(pathDrivenSplineRuntimeData.SplineEntityId, OwnerEntityId, EIdType.EntityId);
			}
			TrackList.Clear();
		}
	}
}
