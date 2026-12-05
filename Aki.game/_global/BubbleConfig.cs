using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using Google.FlatBuffers;
using UnrealEngine;

[Config(0)]
public class BubbleConfig : ConfigBase
{
	private Dictionary<string, AddPlayBubble>? BubbleDataMap;

	private string BubbleFbPath = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/UniverseEditorConfig/Bubbles/";

	private const int BUBBLE_FB_LRU_CAPACITY = 50;

	private CacheLru<string, ActionInfo>? BubbleFbLruInternal;

	private static BubbleConfig? _Instance;

	private CacheLru<string, ActionInfo> BubbleFbLru => BubbleFbLruInternal ?? (BubbleFbLruInternal = new CacheLru<string, ActionInfo>(50, (Func<string, ActionInfo>)LoadBubbleFromFb));

	public static BubbleConfig Instance => _Instance;

	private ActionInfo? LoadBubbleFromFb(string actionGuid)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes(BubbleFbPath + actionGuid + ".bytes");
		if (val == null)
		{
			return null;
		}
		return ActionInfo.Create(ActionInfo.Create((Nullable)IActionInfo.GetRootAsIActionInfo(val)));
	}

	protected override bool OnInit()
	{
		BubbleDataMap = new Dictionary<string, AddPlayBubble>();
		return true;
	}

	protected override bool OnClear()
	{
		BubbleDataMap = null;
		return true;
	}

	private Nullable GetBubbleConfig(string actionGuid)
	{
		return ConfigBubbleDataByActionGuid.GetConfig(actionGuid, false) ?? ((Nullable)null);
	}

	public AddPlayBubble? GetBubbleData(string actionGuid)
	{
		ActionInfo val = BubbleFbLru.Get(actionGuid);
		ActionParams obj = ((val != null) ? val.Params : null);
		return (AddPlayBubble?)(object)((obj is AddPlayBubble) ? obj : null);
	}

	private void ParseConfigFromJsonFile()
	{
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/BubbleConfig.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/BubbleConfig.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)51, "[CharacterFlowDynamic] 不存在BubbleConfig.json文件。", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		ActionInfo[] array = Json.Parse<ActionInfo[]>(text, (JsonSerializerOptions)null);
		if (array == null)
		{
			return;
		}
		ActionInfo[] array2 = array;
		foreach (ActionInfo val in array2)
		{
			if (!string.IsNullOrEmpty(val.ActionGuid))
			{
				ActionParams val2 = val.Params;
				AddPlayBubble val3 = (AddPlayBubble)(object)((val2 is AddPlayBubble) ? val2 : null);
				if (val3 != null && !BubbleDataMap.ContainsKey(val.ActionGuid))
				{
					BubbleDataMap[val.ActionGuid] = val3;
				}
			}
		}
	}

	public static BubbleConfig GetOrCreateInstance()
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
		_Instance = new BubbleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BubbleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
