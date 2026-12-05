using System;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class WorldLevelModel : ModelBase
{
	private int OriginWorldLevelInner;

	private int CurWorldLevelInner;

	public int LastChangeWorldLevelTimeStamp;

	private int SexInner;

	public int WorldLevelChangeTarget;

	public bool TsFightState;

	private static WorldLevelModel? _Instance;

	public string WorldLevelMultilingualText => TextConfig.Instance.GetTextById("WorldLevel") ?? "";

	public int CurWorldLevel
	{
		get
		{
			return CurWorldLevelInner;
		}
		set
		{
			if (CurWorldLevelInner != value)
			{
				CurWorldLevelInner = value;
				EventSystem.Instance.Emit(EEventName.CurWorldLevelChange);
			}
		}
	}

	public int OriginWorldLevel
	{
		get
		{
			return OriginWorldLevelInner;
		}
		set
		{
			bool flag = value > OriginWorldLevelInner;
			OriginWorldLevelInner = value;
			if (flag)
			{
				EventSystem.Instance.Emit(EEventName.OriginWorldLevelUp);
			}
		}
	}

	public int Sex
	{
		get
		{
			return SexInner;
		}
		set
		{
			SexInner = value;
		}
	}

	public static WorldLevelModel Instance => _Instance;

	protected override bool OnInit()
	{
		LastChangeWorldLevelTimeStamp = 0;
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static WorldLevelModel GetOrCreateInstance()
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
		_Instance = new WorldLevelModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldLevelModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
