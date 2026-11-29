using CSharpScript.Game.Ui;

namespace UnrealEngine.Extension;

public static class LGuiExtension
{
	public static FVector2D GetUiViewportSize()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!ObjectUtils.IsValid((UObject)(object)UiLayer.Instance.UiRootItem))
		{
			return new FVector2D();
		}
		float width = UiLayer.Instance.UiRootItem.GetWidth();
		float height = UiLayer.Instance.UiRootItem.GetHeight();
		return new FVector2D(width, height);
	}

	public static Vector2D GetViewportSize()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		if (ObjectUtils.IsValid((UObject)(object)UiLayer.Instance.UiRootItem))
		{
			float width = UiLayer.Instance.UiRootItem.GetWidth();
			float height = UiLayer.Instance.UiRootItem.GetHeight();
			return new Vector2D((double)width, (double)height);
		}
		return new Vector2D();
	}
}
