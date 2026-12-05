using System;

namespace CSharpScript.Game.Module.TowerDefence;

internal class TowerDefenseRankItemUtil : Singleton
{
	public const string FIRSTPLAYER_ICON = "FormationOnline1PIcon";

	public const string SECONDPLAYER_ICON = "FormationOnline2PIcon";

	public const string THIRDPLAYER_ICON = "FormationOnline3PIcon";

	private static TowerDefenseRankItemUtil? _instance;

	public static TowerDefenseRankItemUtil Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TowerDefenseRankItemUtil();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public string GetPosTexture(int index)
	{
		return index switch
		{
			0 => "FormationOnline1PIcon", 
			1 => "FormationOnline2PIcon", 
			_ => "FormationOnline3PIcon", 
		};
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TowerDefenseRankItemUtil? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TowerDefenseRankItemUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
