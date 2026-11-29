using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class SheriffQuestMarkItemView(SheriffQuestMarkItem holder) : ConfigMarkItemView(holder)
{
	private static readonly int FONT_SIZE = 36;

	private readonly Vector2D NameAnchorOffset = new Vector2D(0.0, -60.0);

	protected override void OnViewRefresh()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		base.OnViewRefresh();
		SheriffQuestMarkItem sheriffQuestMarkItem = (SheriffQuestMarkItem)Holder;
		MarkItemNameHandle.SetName(new MarkItemParam
		{
			Txt = PublicUtil.Instance.GetConfigTextByKey(QuestNewModel.Instance.GetQuestConfig(sheriffQuestMarkItem.QuestId).TidName),
			FontSize = FONT_SIZE,
			AnchorOffset = NameAnchorOffset.ToUeVector2D(false),
			OutlineSize = 2f,
			OutlineColor = FColor.FromHex("#292929")
		});
		if (Holder.NeedPlayStartSequence)
		{
			Holder.NeedPlayStartSequence = false;
			Holder.NeedPlayShowOrHideSeq = null;
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	protected override void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		float num = WorldMapModel.Instance.MapScale * 100f;
		SheriffQuestMarkItem sheriffQuestMarkItem = (SheriffQuestMarkItem)Holder;
		bool visible = num > (float)sheriffQuestMarkItem.TextVisibleScale;
		MarkItemNameHandle.SetVisible(visible);
	}
}
