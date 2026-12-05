using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;

namespace Aki.Game.Module.UiNavigation.UIComponent;

public class TetrisPickShapeComponent : HotKeyComponent
{
	public TetrisPickShapeComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		switch (config.BindButtonTag)
		{
		case "tagCube1":
			EventSystem.Instance.Emit(EEventName.TetrisPickShape, 0);
			break;
		case "tagCube2":
			EventSystem.Instance.Emit(EEventName.TetrisPickShape, 1);
			break;
		case "tagCube3":
			EventSystem.Instance.Emit(EEventName.TetrisPickShape, 2);
			break;
		case "tagCube4":
			EventSystem.Instance.Emit(EEventName.TetrisPickShape, 3);
			break;
		}
	}
}
