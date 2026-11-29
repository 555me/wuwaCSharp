using System;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceViewModel : ViewModelBase<EViewData>, IPhantomArenaTabViewModelBase, IStaticVariableResetter
{
	private static EPhantomArenaChildViewName[] tabViewList;

	public PhantomArenaEntranceViewModel()
	{
		DataMap[EViewData.TabViewName] = EPhantomArenaChildViewName.PhantomArenaEntranceGymTabView;
	}

	static PhantomArenaEntranceViewModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		tabViewList = new EPhantomArenaChildViewName[2]
		{
			EPhantomArenaChildViewName.PhantomArenaEntranceGymTabView,
			EPhantomArenaChildViewName.PhantomArenaEntranceRepeatTabView
		};
	}

	public static void ResetStaticDefaultValue()
	{
		tabViewList = null;
	}

	public void SetTabView(EPhantomArenaChildViewName tabView, bool notNotify = false)
	{
		if (Array.Exists(tabViewList, (EPhantomArenaChildViewName x) => x == tabView))
		{
			SetData(EViewData.TabViewName, tabView, notNotify);
		}
	}

	public EPhantomArenaChildViewName GetTabView()
	{
		return (EPhantomArenaChildViewName)GetData(EViewData.TabViewName);
	}

	public int GetRepeatChallenge()
	{
		return (int)(GetData(EViewData.RepeatChallengeId) ?? ((object)0));
	}

	public void SetRepeatChallenge(int challengeId, bool notNotify = false)
	{
		SetData(EViewData.RepeatChallengeId, challengeId, notNotify);
	}
}
