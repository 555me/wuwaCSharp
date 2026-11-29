using Aki.Protocol;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolRecordBase
{
	protected SolarSchoolRecordBase()
	{
		SolarSchoolGamePlayModel.Instance.RegisterRecordData(this);
	}

	public void Init(int activityId)
	{
		OnInit(activityId);
	}

	protected virtual void OnInit(int activityId)
	{
	}

	public abstract void Serialize(SolarSchoolSaveGamePb gameData);

	public abstract void Deserialize(SolarSchoolSaveGamePb gameData);
}
