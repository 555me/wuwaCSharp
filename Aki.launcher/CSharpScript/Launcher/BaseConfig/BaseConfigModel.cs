using System.Collections.Generic;

namespace CSharpScript.Launcher.BaseConfig;

public class BaseConfigModel : Singleton
{
	public Dictionary<string, string> BaseConfig = new Dictionary<string, string>();

	public bool PublicConfigLoaded;

	public Dictionary<string, string> BuildInfoMap = new Dictionary<string, string>();

	public Dictionary<string, string> ConfigVersionMap = new Dictionary<string, string>();

	public bool ParamsConfigInited;

	public EntryJson? EntryJson;

	public readonly Dictionary<string, IGrayBoxItem> GrayBoxConfigMap = new Dictionary<string, IGrayBoxItem>();

	public readonly Dictionary<string, EHitResult> BoxResultMap = new Dictionary<string, EHitResult>();

	private static BaseConfigModel? _instance;

	public static BaseConfigModel Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new BaseConfigModel();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void parseGrayBox(IGrayBoxConfig? grayBoxConfig)
	{
	}

	public void parseClientEntryJson(string parallelName, Dictionary<string, EntryJson> jsonFileData)
	{
		EntryJson defaultObject = null;
		EntryJson overrideObj = null;
		foreach (KeyValuePair<string, EntryJson> jsonFileDatum in jsonFileData)
		{
			string key = jsonFileDatum.Key;
			EntryJson value = jsonFileDatum.Value;
			if (key == "default")
			{
				defaultObject = value;
			}
			else if (key == parallelName)
			{
				overrideObj = value;
			}
		}
		parseGrayBox((EntryJson = new EntryJson(defaultObject, overrideObj)).GrayBox);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		BaseConfigModel? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static BaseConfigModel()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
