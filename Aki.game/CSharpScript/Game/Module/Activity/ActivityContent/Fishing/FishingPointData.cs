using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingPointData
{
	public int Id;

	public int PbEntityId;

	public int SceneId;

	public int GamePlayId;

	public int CurrentCount;

	public int MaxCount;

	public long LastUpdateTime;

	public long NextUpdateTime;

	public bool Interacted;

	public void Refresh(OneFishPointInfo data)
	{
		Id = data.Id;
		PbEntityId = data.EntityConfigId;
		GamePlayId = data.GamePlayId;
		CurrentCount = data.CurCount;
		if (CurrentCount == 0)
		{
			EventSystem.Instance.Emit(EEventName.FishingPointFinish, Id);
		}
		MaxCount = data.MaxCount;
		LastUpdateTime = data.LastUpdateTime;
		NextUpdateTime = data.NextUpdateTime;
		Interacted = data.Interacted;
	}

	public bool IsValid()
	{
		return (double)NextUpdateTime >= TimeUtil.Instance.GetServerTimeStamp();
	}
}
