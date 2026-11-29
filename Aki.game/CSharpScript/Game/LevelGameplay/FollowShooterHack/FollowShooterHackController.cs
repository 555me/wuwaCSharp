using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.FollowShooterHack;

[Controller(0)]
public class FollowShooterHackController : ControllerBase
{
	private const int GAMEPLAY_CUE_ID = 640015002;

	private readonly Dictionary<long, HashSet<long>> HackRelationshipMap = new Dictionary<long, HashSet<long>>();

	private readonly Dictionary<long, long> HackedTargetGameplayCueMap = new Dictionary<long, long>();

	private static FollowShooterHackController? _Instance;

	public static FollowShooterHackController Instance => _Instance;

	public void AddRelationship(long followerId, long hackTargetId)
	{
		if (!HackRelationshipMap.ContainsKey(followerId))
		{
			HackRelationshipMap[followerId] = new HashSet<long>();
		}
		if (HackRelationshipMap[followerId].Contains(hackTargetId))
		{
			return;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(hackTargetId);
		if (entity == null)
		{
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		if (entity2 != null && ((ObjectBase)entity2).Valid)
		{
			BaseGameplayCueComponent component = ((Entity)entity.Entity).GetComponent<BaseGameplayCueComponent>();
			if (component != null)
			{
				int num = component.AddCue(640015002L);
				HackedTargetGameplayCueMap[hackTargetId] = num;
				HackRelationshipMap[followerId].Add(hackTargetId);
			}
		}
	}

	public void RemoveRelationship(long followerId, long hackTargetId)
	{
		if (!HackRelationshipMap.ContainsKey(followerId) || !HackRelationshipMap[followerId].Contains(hackTargetId))
		{
			return;
		}
		if (HackedTargetGameplayCueMap.ContainsKey(hackTargetId))
		{
			long cueHandleId = HackedTargetGameplayCueMap[hackTargetId];
			HackedTargetGameplayCueMap.Remove(hackTargetId);
			EntityHandle entity = CreatureModel.Instance.GetEntity(hackTargetId);
			if (entity == null)
			{
				return;
			}
			WorldEntity? entity2 = entity.Entity;
			if (entity2 == null || !((ObjectBase)entity2).Valid)
			{
				return;
			}
			BaseGameplayCueComponent component = ((Entity)entity.Entity).GetComponent<BaseGameplayCueComponent>();
			if (component == null)
			{
				return;
			}
			component.RemoveCueByHandle(cueHandleId);
		}
		HackRelationshipMap[followerId].Remove(hackTargetId);
	}

	public static FollowShooterHackController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FollowShooterHackController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FollowShooterHackController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
