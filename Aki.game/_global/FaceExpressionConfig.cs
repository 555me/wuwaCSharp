using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using Google.FlatBuffers;
using UnrealEngine;

public class FaceExpressionConfig : ConfigBase
{
	private Dictionary<int, IFaceExpressionConfigData>? CacheFaceExpressionMap;

	private bool InitFromJson;

	private string FaceExpressionFbPath = UBlueprintPathsLibrary.ProjectContentDir() + "Aki/Config/UniverseEditorConfig/FaceExpressions/";

	private const int FACE_EXPRESSION_FB_LRU_CAPACITY = 50;

	private CacheLru<int, IFaceExpressionConfigData>? FaceExpressionFbLruInternal;

	private static FaceExpressionConfig? _Instance;

	private CacheLru<int, IFaceExpressionConfigData> FaceExpressionFbLru => FaceExpressionFbLruInternal ?? (FaceExpressionFbLruInternal = new CacheLru<int, IFaceExpressionConfigData>(50, (Func<int, IFaceExpressionConfigData>)LoadFaceExpressionFromFb));

	public static FaceExpressionConfig Instance => _Instance;

	private IFaceExpressionConfigData? LoadFaceExpressionFromFb(int id)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ByteBuffer val = FbFileLoader.LoadBytes($"{FaceExpressionFbPath}{id}.bytes");
		if (val == null)
		{
			return null;
		}
		return IFaceExpressionConfigData.Create(IFaceExpressionConfigData.Create((Nullable)IFaceExpressionConfigData.GetRootAsIFaceExpressionConfigData(val)));
	}

	protected override bool OnInit()
	{
		CacheFaceExpressionMap = new Dictionary<int, IFaceExpressionConfigData>();
		return true;
	}

	protected override bool OnClear()
	{
		CacheFaceExpressionMap = null;
		return true;
	}

	public IFaceExpressionConfigData? GetFaceExpressionConfig(int id)
	{
		IFaceExpressionConfigData val = FaceExpressionFbLru.Get(id);
		if (((val != null) ? val.FaceExpression : null) == null)
		{
			return null;
		}
		return val;
	}

	private void ParseConfigFromJsonFile()
	{
		if (InitFromJson)
		{
			return;
		}
		InitFromJson = true;
		string configPath = PublicUtil.Instance.GetConfigPath("../Config/Raw/Tables/k.可视化编辑/__Temp__/Json/FaceExpressionConfig.json");
		if (!PublicUtil.Instance.IsUseTempData())
		{
			configPath = PublicUtil.Instance.GetConfigPath("Content/Aki/UniverseEditorConfig/Json/FaceExpressionConfig.json");
		}
		if (!UBlueprintPathsLibrary.FileExists(configPath))
		{
			Log.Instance.Error((ELogModule)186, (ELogAuthor)51, "[FaceExpressionConfig] 不存在FaceExpressionConfig.json文件。", new ReadOnlySpan<(string, object)>(("Path", (object)configPath)));
			return;
		}
		string text = "";
		UKuroStaticLibrary.LoadFileToString(ref text, configPath);
		foreach (IFaceExpressionConfigData item in Json.Parse<List<IFaceExpressionConfigData>>(text, (JsonSerializerOptions)null))
		{
			if (item != null && !CacheFaceExpressionMap.ContainsKey(item.Id))
			{
				CacheFaceExpressionMap[item.Id] = item;
			}
		}
	}

	public static FaceExpressionConfig GetOrCreateInstance()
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
		_Instance = new FaceExpressionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FaceExpressionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
