using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using CSharpScript.Game.InputSetting;

namespace CSharpScript.Game.Ui;

public class UiConfig : Singleton
{
	private StringBuilder StringBuilder = new StringBuilder();

	private readonly Dictionary<EUiViewName, UiViewInfo> UiViewInfoMap = new Dictionary<EUiViewName, UiViewInfo>();

	public readonly HashSet<EUiViewName> CanOpenWhileClearSceneViewNameSet;

	private static UiConfig? _instance;

	public static UiConfig Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiConfig();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public UiViewInfo? TryGetViewInfo(EUiViewName name)
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		if (!UiViewInfoMap.TryGetValue(name, out UiViewInfo value))
		{
			Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(name);
			if (!uiShowConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)16, "[UiConfig.TryGetViewInfo] 未拿到UiShowConfig", new ReadOnlySpan<(string, object)>(("name", (object)name)));
				return null;
			}
			UiTsInfo uiTsInfo = UiViewStorage.Instance.GetUiTsInfo(name);
			if (uiTsInfo == null)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)16, "[UiConfig.TryGetViewInfo] 未在UiViewManager中注册", new ReadOnlySpan<(string, object)>(("name", (object)name)));
				return null;
			}
			string resourceId = uiTsInfo.ResourceId;
			string text;
			string text2;
			if (CheckIfNotInPackageView(name))
			{
				text = CommonConfig.Instance.GetDebugGmViewPath(name) ?? string.Empty;
				text2 = text;
			}
			else
			{
				Nullable val = (string.IsNullOrEmpty(resourceId) ? ((Nullable)null) : UiResourceConfig.Instance.GetResourceConfig(resourceId));
				if (!val.HasValue)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("name", name);
					buffer[1] = ("resourceId", resourceId);
					instance.Error((ELogModule)17, (ELogAuthor)16, "[UiConfig.TryGetViewInfo] 找不到界面配置", (ReadOnlySpan<(string, object)>)buffer);
					return null;
				}
				UiResource value2 = val.Value;
				text = value2.Path;
				value2 = val.Value;
				text2 = value2.PcPath;
			}
			List<string> list = new List<string>();
			UiShow value3 = uiShowConfig.Value;
			if (value3.SkipAnim)
			{
				value3 = uiShowConfig.Value;
				if (!value3.IsShortKeysExitView)
				{
					Log.Instance.Error((ELogModule)17, (ELogAuthor)38, "[UiConfig.TryGetViewInfo] 配置错误,跳过动画功能前提为IsShortKeysExitView=True", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					foreach (KeyValuePair<string, EUiViewName> item in InputDefine.openViewActionsMap)
					{
						string key = item.Key;
						EUiViewName value4 = item.Value;
						if (name == value4)
						{
							if (!((InputSettingsManager.Instance.GetActionBinding(key)?.GetPcKey())?.GetKeyName() == EKey.Escape))
							{
								list.Add(key);
							}
							break;
						}
					}
					list.Add("UI返回");
				}
			}
			Type? typeFromHandle = typeof(ELayerType);
			value3 = uiShowConfig.Value;
			ELayerType eLayerType = (ELayerType)Enum.Parse(typeFromHandle, value3.Type);
			value3 = uiShowConfig.Value;
			string[] array = new string[value3.ObstructUiLength];
			int num = 0;
			while (true)
			{
				int num2 = num;
				value3 = uiShowConfig.Value;
				if (num2 >= value3.ObstructUiLength)
				{
					break;
				}
				int num3 = num;
				value3 = uiShowConfig.Value;
				array[num3] = value3.ObstructUi(num);
				num++;
			}
			TUiViewCtor? ctor = uiTsInfo.Ctor;
			string path = text;
			string pcPath = text2;
			value3 = uiShowConfig.Value;
			string audioEvent = value3.AudioEvent;
			value3 = uiShowConfig.Value;
			string openAudioEvent = value3.OpenAudioEvent;
			value3 = uiShowConfig.Value;
			string loopAudioEvent = value3.LoopAudioEvent;
			value3 = uiShowConfig.Value;
			string closeAudioEvent = value3.CloseAudioEvent;
			value3 = uiShowConfig.Value;
			bool keepLoopEvent = value3.KeepLoopEvent;
			value3 = uiShowConfig.Value;
			float timeDilation = value3.TimeDilation;
			value3 = uiShowConfig.Value;
			int showCursorType = value3.ShowCursorType;
			value3 = uiShowConfig.Value;
			bool canOpenViewByShortcutKey = value3.CanOpenViewByShortcutKey;
			value3 = uiShowConfig.Value;
			bool isShortKeysExitView = value3.IsShortKeysExitView;
			ESourceType sourceType = uiTsInfo.SourceType;
			value3 = uiShowConfig.Value;
			bool loadAsync = value3.LoadAsync;
			value3 = uiShowConfig.Value;
			bool needGC = value3.NeedGC;
			value3 = uiShowConfig.Value;
			bool isFullScreen = value3.IsFullScreen;
			int sortIndex;
			if (((ELayerType.Normal | ELayerType.CG) & eLayerType) == 0)
			{
				sortIndex = -1;
			}
			else
			{
				UiNormalConfig value5 = UiViewConfig.Instance.GetUiNormalConfig(name).Value;
				sortIndex = value5.SortIndex;
			}
			value3 = uiShowConfig.Value;
			int commonPopBg = value3.CommonPopBg;
			value3 = uiShowConfig.Value;
			string commonPopBgKey = value3.CommonPopBgKey;
			value3 = uiShowConfig.Value;
			string sceneId = value3.SceneId;
			value3 = uiShowConfig.Value;
			bool isPermanent = value3.IsPermanent;
			value3 = uiShowConfig.Value;
			int functionCondition = value3.FunctionCondition;
			value3 = uiShowConfig.Value;
			string scenePointTag = value3.ScenePointTag;
			value3 = uiShowConfig.Value;
			int lockWorldRender = value3.LockWorldRender;
			value3 = uiShowConfig.Value;
			value = new UiViewInfo(name, eLayerType, ctor, path, pcPath, array, audioEvent, openAudioEvent, loopAudioEvent, closeAudioEvent, keepLoopEvent, timeDilation, (EShowCursorType)showCursorType, canOpenViewByShortcutKey, isShortKeysExitView, sourceType, loadAsync, needGC, isFullScreen, sortIndex, (EUiBehaviourPopType)commonPopBg, commonPopBgKey, sceneId, isPermanent, list, functionCondition, scenePointTag, (EViewLockWorldRenderType)lockWorldRender, value3.LockFrameRate);
			if (uiTsInfo.DynamicDataCtor != null)
			{
				value.ExtraDynamicData = uiTsInfo.DynamicDataCtor();
			}
			UiViewInfoMap[name] = value;
		}
		return value;
	}

	private bool CheckIfNotInPackageView(EUiViewName name)
	{
		if (name == EUiViewName.GmView || name == EUiViewName.LoginDebugView)
		{
			return true;
		}
		return false;
	}

	public void RewritePath(UiViewInfo viewInfo, IUiViewResource? resInterface, object? param = null)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		if (resInterface == null || new _003C_003Ef__AnonymousDelegate10<object, string>(resInterface.GetExtraResourceId) == null)
		{
			viewInfo.Path = viewInfo.ConfigPath;
			viewInfo.PcPath = viewInfo.ConfigPcPath;
			return;
		}
		string extraResourceId = resInterface.GetExtraResourceId(param);
		if (string.IsNullOrEmpty(extraResourceId))
		{
			viewInfo.Path = viewInfo.ConfigPath;
			viewInfo.PcPath = viewInfo.ConfigPcPath;
			return;
		}
		Nullable resourceConfig = UiResourceConfig.Instance.GetResourceConfig(extraResourceId);
		if (!resourceConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("name", viewInfo.Name);
			buffer[1] = ("resourceId", extraResourceId);
			instance.Error((ELogModule)17, (ELogAuthor)10, "[UiConfig.RewritePath] 找不到界面配置", (ReadOnlySpan<(string, object)>)buffer);
			viewInfo.Path = viewInfo.ConfigPath;
			viewInfo.PcPath = viewInfo.ConfigPcPath;
		}
		else
		{
			UiResource value = resourceConfig.Value;
			viewInfo.Path = value.Path;
			value = resourceConfig.Value;
			viewInfo.PcPath = value.PcPath;
		}
	}

	public void RewritePopFrameType(UiViewInfo viewInfo, IExtraUiPopFrameType? popTypeInterface, object? param = null)
	{
		EUiBehaviourPopType? eUiBehaviourPopType = popTypeInterface?.GetExtraPopFrameType(param);
		if (!eUiBehaviourPopType.HasValue)
		{
			viewInfo.CommonPopBg = viewInfo.ConfigCommonPopBg;
		}
		else
		{
			viewInfo.CommonPopBg = eUiBehaviourPopType.Value;
		}
	}

	public string GetMemoryTag(EUiViewName name)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UiShow value = UiViewConfig.Instance.GetUiShowConfig(name).Value;
		if (!string.IsNullOrEmpty(value.MemoryModuleTag))
		{
			StringBuilder.Clear();
			StringBuilder.Append(value.MemoryModuleTag);
			StringBuilder.Append('.');
			StringBuilder.Append(name);
			return StringBuilder.ToString();
		}
		return name;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiConfig? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public UiConfig()
	{
		HashSet<EUiViewName> hashSet = new HashSet<EUiViewName>();
		EUiViewName[] loadingViewList = LoadingDefine.loadingViewList;
		foreach (EUiViewName item in loadingViewList)
		{
			hashSet.Add(item);
		}
		CanOpenWhileClearSceneViewNameSet = hashSet;
		((Singleton)this)._002Ector();
	}
}
