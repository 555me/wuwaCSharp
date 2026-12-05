using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Menu;

public class MenuViewData
{
	private readonly int MainInterval = 200;

	private readonly int SubInterval = 100;

	private int CurMainType;

	private int LastSubType;

	public int MenuViewDataCurMainType
	{
		get
		{
			return CurMainType;
		}
		set
		{
			CurMainType = value;
			EventSystem.Instance.Emit(EEventName.OnSelectMenuMainType);
		}
	}

	public int MenuViewDataLastSubType
	{
		get
		{
			return LastSubType;
		}
		set
		{
			LastSubType = value;
		}
	}

	public int MenuViewDataMainInterval => MainInterval;

	public int MenuViewDataSubInterval => SubInterval;

	public MenuViewData()
	{
		MenuViewDataCurMainType = 0;
		MenuViewDataLastSubType = 0;
	}
}
