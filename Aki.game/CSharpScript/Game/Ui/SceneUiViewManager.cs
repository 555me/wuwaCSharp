using System;
using CSharpScript.Game.LevelGamePlay.PianoGameplay;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.Plot.PlotView.PlotSceneView;
using CSharpScript.Game.Module.SceneGuide;

namespace CSharpScript.Game.Ui;

public class SceneUiViewManager : Singleton
{
	private static SceneUiViewManager? _instance;

	public static SceneUiViewManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SceneUiViewManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		SceneUiStorage.Instance.Register(new (string, Func<SceneUiView>, string)[4]
		{
			("PlotSequenceSceneWordArtView", () => new PlotSequenceSceneWordArtView(), "UiView_MainStoryTextB"),
			("PlotSceneArtWordView", () => new PlotSceneArtWordView(), "UiView_PopupTextAMain"),
			("PianoSceneUiView", () => new PianoSceneUiView(), "UiItem_ScreenTxt"),
			("SceneGuideUiView", () => new SceneGuideUiView(), "UiItem_WorldKeyTip")
		});
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SceneUiViewManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SceneUiViewManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
