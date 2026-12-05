using System;

public class StatSecondsAccumulator : IStaticVariableResetter
{
	private readonly string StatName = "";

	private static StatSecondsAccumulator Empty;

	static StatSecondsAccumulator()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private StatSecondsAccumulator(string name)
	{
		StatName = name;
	}

	public static StatSecondsAccumulator Create(string nameIn, string desc = "", string group = "")
	{
		if (!CycleCounter.Instance.IsEnabled)
		{
			return Empty;
		}
		string text = nameIn;
		if (text.Length > 800)
		{
			Log.Instance.Warn((ELogModule)136, (ELogAuthor)31, "名字过长", ("name", (object)nameIn));
			text = nameIn.Substring(0, 800);
		}
		KuroJsStatsLibrary.CreateSimpleSeconds(text, desc, group, bEnable: true);
		return new StatSecondsAccumulator(text);
	}

	public void Start()
	{
		if (CycleCounter.Instance.IsEnabled)
		{
			KuroJsStatsLibrary.StartSimpleSeconds(StatName);
		}
	}

	public void Stop()
	{
		if (CycleCounter.Instance.IsEnabled)
		{
			KuroJsStatsLibrary.StopSimpleSeconds(StatName);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		Empty = new StatSecondsAccumulator("");
	}

	public static void ResetStaticDefaultValue()
	{
		Empty = null;
	}
}
