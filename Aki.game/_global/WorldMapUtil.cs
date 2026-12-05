using CSharpScript.Game.Ui;
using UnrealEngine;

public static class WorldMapUtil
{
	public static Vector2D GetViewportSize()
	{
		if (!ObjectUtils.IsValid((UObject)(object)UiLayer.Instance.UiRootItem))
		{
			return Vector2D.Create();
		}
		return Vector2D.Create((double)UiLayer.Instance.UiRootItem.GetWidth(), (double)UiLayer.Instance.UiRootItem.GetHeight());
	}

	public static Vector2D GetViewportSizeByPool()
	{
		if (!ObjectUtils.IsValid((UObject)(object)UiLayer.Instance.UiRootItem))
		{
			return Vector2D.Create();
		}
		return Vector2D.Create((double)UiLayer.Instance.UiRootItem.GetWidth(), (double)UiLayer.Instance.UiRootItem.GetHeight());
	}
}
