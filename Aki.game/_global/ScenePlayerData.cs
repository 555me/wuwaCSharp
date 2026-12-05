using CSharpScript.Game;
using CSharpScript.Game.Common.Event;

public class ScenePlayerData
{
	private int PlayerId;

	private int AreaId;

	private Vector? Location;

	private bool RemoteSceneLoading;

	private TimerHandle? TimerNumber;

	private const int TIME_INTERVAL = 1000;

	public ScenePlayerData(int playerId, int areaId)
	{
		PlayerId = playerId;
		AreaId = areaId;
		Location = Vector.Create();
	}

	public void Clear()
	{
		PlayerId = 0;
		Location = null;
		if (TimerNumber != null)
		{
			TimerSystem.Instance.Remove(TimerNumber);
		}
	}

	public void SetTimerStart()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (TimerNumber == null)
		{
			TimerNumber = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				SetLocation();
			}), 1000f, 1f, (Stat)null, (string)null, true);
		}
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public void SetRemoteSceneLoading(bool isFinish)
	{
		RemoteSceneLoading = isFinish;
	}

	public bool IsRemoteSceneLoading()
	{
		return RemoteSceneLoading;
	}

	public void SetLocation()
	{
		long? num = SceneTeamModel.Instance.GetTeamPlayerData(PlayerId)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId;
		if (num.HasValue)
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(num.Value);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 == null) ? null : ((Entity)entity2).GetComponent<CharacterActorComponent>()?.ActorLocationProxy);
			}
			Vector val = (Vector)obj;
			if (val == null)
			{
				EventSystem.Instance.Emit(EEventName.ScenePlayerMarkItemStateChange, PlayerId, p2: false);
				return;
			}
			Location.X = val.X;
			Location.Y = val.Y;
			Location.Z = val.Z;
			EventSystem.Instance.Emit<int, Vector>(EEventName.ScenePlayerLocationChanged, PlayerId, Location);
		}
	}

	public Vector? GetLocation()
	{
		if (CreatureModel.Instance.GetPlayerId() == PlayerId)
		{
			if (Global.BaseCharacter == null)
			{
				return null;
			}
			return Global.BaseCharacter.CharacterActorComponent?.ActorLocationProxy;
		}
		return Location;
	}

	public int GetAreaId()
	{
		return AreaId;
	}

	public void SetAreaId(int areaId)
	{
		AreaId = areaId;
		SetLocation();
	}
}
