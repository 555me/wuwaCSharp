using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.Ui;

public class UiViewInfo
{
	private ELayerType ContainerType = ELayerType.Normal;

	public EUiBehaviourPopType CommonPopBg;

	public ViewInfoDynamicData? ExtraDynamicData { get; set; }

	public EUiViewName Name { get; }

	public ELayerType Type { get; set; }

	public TUiViewCtor Ctor { get; }

	public string ConfigPath { get; set; }

	public string ConfigPcPath { get; set; }

	public string Path { get; set; }

	public string PcPath { get; set; }

	public string[] BeObstructView { get; }

	public string AudioEvent { get; }

	public string OpenAudioEvent { get; }

	public string LoopAudioEvent { get; }

	public string CloseAudioEvent { get; }

	public bool KeepLoopEvent { get; }

	public float TimeDilation { get; }

	public EShowCursorType ShowCursorType { get; }

	public bool CanOpenViewByShortcutKey { get; }

	public bool IsShortKeysExitView { get; }

	public ESourceType SourceType { get; }

	public bool LoadAsync { get; }

	public bool NeedGc { get; }

	public bool IsFullScreen { get; }

	public int SortIndex { get; }

	public EUiBehaviourPopType ConfigCommonPopBg { get; }

	public string CommonPopBgKey { get; set; }

	public string SceneIdInternal { get; }

	public bool IsPermanent { get; }

	public List<string> SkipAnimActions { get; }

	public int FunctionCondition { get; }

	public string ScenePointTag { get; }

	public EViewLockWorldRenderType LockWorldRender { get; }

	public bool LockFrameRate { get; }

	public string UiPath
	{
		get
		{
			if (!Info.Instance.IsInTouch() && !string.IsNullOrEmpty(PcPath))
			{
				return PcPath;
			}
			return Path;
		}
	}

	public string SceneId
	{
		get
		{
			if (Type != ELayerType.Normal)
			{
				return string.Empty;
			}
			if (UiScenePathResolver.UiViewToRootViewForUiScene.TryGetValue(Name, out var value))
			{
				UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(value);
				if (uiViewInfo != null)
				{
					return uiViewInfo.SceneId;
				}
			}
			if (ExtraDynamicData is IViewInfoDynamicSceneData viewInfoDynamicSceneData)
			{
				string sceneId = viewInfoDynamicSceneData.GetSceneId();
				if (!string.IsNullOrEmpty(sceneId))
				{
					return sceneId;
				}
			}
			return SceneIdInternal;
		}
	}

	public void SetContainerLayerType(ELayerType? type)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!type.HasValue)
		{
			Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(Name);
			Type? typeFromHandle = typeof(ELayerType);
			UiShow value = uiShowConfig.Value;
			ELayerType containerType = (ELayerType)Enum.Parse(typeFromHandle, value.Type);
			ContainerType = containerType;
		}
		else
		{
			ContainerType = type.Value;
			if (Type < type.Value)
			{
				Type = type.Value;
			}
		}
	}

	public ELayerType GetContainerLayerType()
	{
		return ContainerType;
	}

	public UiViewInfo(EUiViewName name, ELayerType type, TUiViewCtor ctor, string path, string pcPath, string[] beObstructView, string audioEvent, string openAudioEvent, string loopAudioEvent, string closeAudioEvent, bool keepLoopEvent, float timeDilation, EShowCursorType showCursorType, bool canOpenViewByShortcutKey, bool isShortKeysExitView, ESourceType sourceType, bool loadAsync, bool needGc, bool isFullScreen, int sortIndex, EUiBehaviourPopType configCommonPopBg, string commonPopBgKey, string sceneIdInternal, bool isPermanent, List<string> skipAnimActions, int functionCondition, string scenePointTag = "", EViewLockWorldRenderType lockWorldRender = EViewLockWorldRenderType.Default, bool lockFrameRate = false)
	{
		Name = name;
		Type = type;
		Ctor = ctor;
		ConfigPath = path;
		ConfigPcPath = pcPath;
		Path = ConfigPath;
		PcPath = ConfigPcPath;
		BeObstructView = beObstructView;
		AudioEvent = audioEvent;
		OpenAudioEvent = openAudioEvent;
		LoopAudioEvent = loopAudioEvent;
		CloseAudioEvent = closeAudioEvent;
		KeepLoopEvent = keepLoopEvent;
		TimeDilation = timeDilation;
		ShowCursorType = showCursorType;
		CanOpenViewByShortcutKey = canOpenViewByShortcutKey;
		IsShortKeysExitView = isShortKeysExitView;
		SourceType = sourceType;
		LoadAsync = loadAsync;
		NeedGc = needGc;
		IsFullScreen = isFullScreen;
		SortIndex = sortIndex;
		ConfigCommonPopBg = configCommonPopBg;
		CommonPopBgKey = commonPopBgKey;
		SceneIdInternal = sceneIdInternal;
		IsPermanent = isPermanent;
		SkipAnimActions = skipAnimActions;
		FunctionCondition = functionCondition;
		ScenePointTag = scenePointTag;
		LockWorldRender = lockWorldRender;
		LockFrameRate = lockFrameRate;
		ContainerType = Type;
		CommonPopBg = ConfigCommonPopBg;
	}
}
