using System;

namespace CSharpScript.Game.Ui;

public class SceneUiInfo
{
	public Func<SceneUiView>? CreateView;

	public string ResourceId = string.Empty;
}
