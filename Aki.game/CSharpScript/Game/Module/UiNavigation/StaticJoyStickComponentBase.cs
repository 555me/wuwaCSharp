using Aki.Config;

namespace CSharpScript.Game.Module.UiNavigation;

public class StaticJoyStickComponentBase(int hotKeyMapIndex) : HotKeyComponent(hotKeyMapIndex)
{
	protected const float ERROR_THRESHOLD = 0.01f;

	protected Vector2D Pivot = Vector2D.Create(0.5, 0.5);

	protected override void OnPress(HotKeyMap config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SimulationPoint(config, isPress: true, Pivot);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SimulationPoint(config, isPress: false, Pivot);
	}

	protected void SimulationPoint(HotKeyMap config, bool isPress, Vector2D pivot)
	{
		if (isPress)
		{
			UiNavigationNewController.Instance.SimulationPointDown(config.BindButtonTag, config.Id, pivot);
		}
		else
		{
			UiNavigationNewController.Instance.SimulationPointUp(config.BindButtonTag, config.Id, pivot);
		}
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, viewHandle.GetActiveListenerByTag(bindButtonTag)?.IsListenerActive() ?? false);
		}
	}
}
