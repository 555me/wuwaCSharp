using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class TreasureBoxDetectorMarkItemView(TreasureBoxDetectorMarkItem holder) : ServerMarkItemView(holder)
{
	private readonly Vector TempRangeScale = Vector.Create();

	private TreasureBoxDetectorItemRangeHandle TreasureBoxDetectorItemRangeHandle;

	protected override void OnViewRefresh()
	{
		TreasureBoxDetectorItemRangeHandle.SetVisible(active: true);
	}

	protected override void CreateComponentHandles()
	{
		base.CreateComponentHandles();
		TreasureBoxDetectorItemRangeHandle = CreateDetectorRangeHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.Range] = TreasureBoxDetectorItemRangeHandle;
	}

	private TreasureBoxDetectorItemRangeHandle CreateDetectorRangeHandle(IMarkItemComponentContext markComponentContext)
	{
		return new TreasureBoxDetectorItemRangeHandle(markComponentContext);
	}

	public override void SetScale(float scale)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (IsHolderValid())
		{
			if (Holder.MapType == EMapType.MiniMap)
			{
				base.SetScale(scale);
			}
			else
			{
				TempRangeScale.Set((double)scale, (double)scale, (double)scale);
				((USceneComponent)RootItem).D_SetWorldScale3D(TempRangeScale.ToUeVector(false));
			}
			TreasureBoxDetectorItemRangeHandle?.UpdateRangeScale();
		}
	}
}
