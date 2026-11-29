using System;
using System.Collections.Generic;
using CSharpScript.Core.Framework;

[Controller(0)]
[TickController(0)]
public class AiModelController : ControllerBase
{
	private static AiModelController? _Instance;

	public AiModel? Model => AiModel.Instance;

	public static AiModelController Instance => _Instance;

	public void AddAiToTeam(AiController ai, int teamLevelId)
	{
		ai.AiTeam = Model.GetAiTeam(teamLevelId);
		ai.AiTeam.AddMember(ai);
	}

	public void RemoveAiFromTeam(AiController ai)
	{
		AiTeam aiTeam = ai.AiTeam;
		if (aiTeam != null)
		{
			aiTeam.RemoveMember(ai);
			ai.AiTeam = null;
		}
	}

	protected override void OnTick(float delta)
	{
		Model.AiScoreManager.Update();
		foreach (KeyValuePair<int, AiTeam> activeAiTeam in Model.ActiveAiTeams)
		{
			AiTeam value = activeAiTeam.Value;
			if (value.TeamMemberToGroup.Count > 0)
			{
				value.Tick();
			}
		}
		ShareHatredTarget();
		Model.UpdateEntityLookAt();
	}

	private void ShareHatredTarget()
	{
		foreach (KeyValuePair<int, Dictionary<long, HashSet<AiController>>> hatredGroup in Model.HatredGroups)
		{
			foreach (KeyValuePair<long, HashSet<AiController>> item in hatredGroup.Value)
			{
				HashSet<AiController> value = item.Value;
				List<AiController> list = new List<AiController>();
				foreach (AiController item2 in value)
				{
					CharacterAiComponent? charAiDesignComp = item2.CharAiDesignComp;
					if (charAiDesignComp == null || !((EntityComponent)charAiDesignComp).Valid || !((ObjectBase)((EntityComponent)item2.CharAiDesignComp).Entity).Valid)
					{
						list.Add(item2);
					}
				}
				foreach (AiController item3 in list)
				{
					value.Remove(item3);
				}
			}
		}
		foreach (KeyValuePair<int, Dictionary<long, HashSet<AiController>>> hatredGroup2 in Model.HatredGroups)
		{
			foreach (KeyValuePair<long, HashSet<AiController>> item4 in hatredGroup2.Value)
			{
				HashSet<AiController> value2 = item4.Value;
				foreach (AiController item5 in value2)
				{
					if (!item5.AiHateList.IsCurrentTargetInMaxArea)
					{
						continue;
					}
					int id = item5.AiHateList.GetCurrentTarget().Id;
					foreach (AiController item6 in value2)
					{
						if (item5 != item6)
						{
							item6.AiHateList.SharedHatredTarget(id);
						}
					}
				}
			}
		}
	}

	public static AiModelController GetOrCreateInstance()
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
		_Instance = new AiModelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AiModelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
