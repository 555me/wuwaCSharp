using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class TempFishingPointData
{
	public int Id;

	public long CreatureDataId;

	public int GamePlayId;

	public int SceneId;

	public int CurrentCount;

	public int MaxCount;

	public void Refresh(TempFishPointInfo data)
	{
		Id = data.ConfigId;
		CreatureDataId = data.EntityId;
		GamePlayId = data.GamePlayId;
		CurrentCount = data.CurCount;
		MaxCount = data.MaxCount;
	}
}
