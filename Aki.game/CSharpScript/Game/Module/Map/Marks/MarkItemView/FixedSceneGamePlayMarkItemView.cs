using Aki.Config;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class FixedSceneGamePlayMarkItemView : ConfigMarkItemView
{
	public FixedSceneGamePlayMarkItemView(FixedSceneGameplayMarkItem holder)
		: base(holder)
	{
	}

	protected override void OnViewRefresh()
	{
		UpdateIcon();
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		FixedSceneGameplayMarkItem fixedSceneGameplayMarkItem = (FixedSceneGameplayMarkItem)Holder;
		string iconPath = fixedSceneGameplayMarkItem.IconPath;
		LevelPlayModel instance = LevelPlayModel.Instance;
		MapMark value = fixedSceneGameplayMarkItem.MarkConfig.Value;
		LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(value.RelativeId);
		if (levelPlayInfo == null || levelPlayInfo.IsClose)
		{
			value = fixedSceneGameplayMarkItem.MarkConfig.Value;
			fixedSceneGameplayMarkItem.IconPath = value.LockMarkPic;
		}
		else
		{
			value = fixedSceneGameplayMarkItem.MarkConfig.Value;
			fixedSceneGameplayMarkItem.IconPath = value.UnlockMarkPic;
		}
		if (iconPath != fixedSceneGameplayMarkItem.IconPath)
		{
			OnIconPathChanged(fixedSceneGameplayMarkItem.IconPath);
		}
	}
}
