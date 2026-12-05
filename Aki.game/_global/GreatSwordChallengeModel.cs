using System;
using System.Collections.Generic;

[Model(0)]
public class GreatSwordChallengeModel : ModelBase
{
	private ITrialChallenge? Challenge;

	private int SelectedIndex;

	private int ActionIncId;

	private bool IsStartChallenge;

	private static GreatSwordChallengeModel? _Instance;

	public static GreatSwordChallengeModel Instance => _Instance;

	public void InitChallenge(ITrialChallenge challenge)
	{
		Challenge = challenge;
	}

	public List<TrialSubChallenge> GetSubChallenges()
	{
		return (Challenge?.SubChallenges as List<TrialSubChallenge>) ?? new List<TrialSubChallenge>();
	}

	public void SetSubChallengeState(int index, bool unlocked, bool completed)
	{
		if (Challenge != null && Challenge.SubChallenges[index] != null)
		{
			Challenge.SubChallenges[index].Unlocked = unlocked;
			Challenge.SubChallenges[index].Completed = completed;
		}
	}

	public void SetActionIncId(int incId)
	{
		ActionIncId = incId;
	}

	public void SetIsStartChallenge(bool isStart)
	{
		IsStartChallenge = isStart;
	}

	public int GetActionIncId()
	{
		return ActionIncId;
	}

	public bool GetIsStartChallenge()
	{
		return IsStartChallenge;
	}

	public ITrialChallenge? GetChallenge()
	{
		return Challenge;
	}

	public int GetSelectedIndex()
	{
		return SelectedIndex;
	}

	public void SetSelectedIndex(int index)
	{
		SelectedIndex = index;
	}

	public void ClearData()
	{
		Challenge = null;
		SelectedIndex = 0;
		ActionIncId = 0;
		IsStartChallenge = false;
	}

	public static GreatSwordChallengeModel GetOrCreateInstance()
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
		_Instance = new GreatSwordChallengeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GreatSwordChallengeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
