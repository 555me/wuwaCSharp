namespace CSharpScript.Game.Module.SceneGuide;

public class SceneGuideInputMultiKeyItem : InputMultiKeyItem
{
	public SceneGuideInputMultiKeyItem()
		: base(bListenPlatformChanged: false, bListenKeyChanged: false)
	{
	}

	public void RefreshKeys(string firstKeyName, string? secondKeyName, bool isCombination)
	{
		InputKeyItemData singleInputKeyItemData = new InputKeyItemData
		{
			KeyName = firstKeyName,
			IsLongPressDisable = true
		};
		InputKeyItemData doubleInputKeyItem = ((secondKeyName == null) ? null : new InputKeyItemData
		{
			KeyName = secondKeyName,
			IsLongPressDisable = true
		});
		RefreshByKeyList(singleInputKeyItemData, doubleInputKeyItem);
		GetText(0).SetText(isCombination ? "+" : "/", true);
	}
}
