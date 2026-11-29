using Aki.Config;

namespace CSharpScript.Game.Module.BattleUiSet;

public class BattleUiSetPanelItemData
{
	public readonly int PanelIndex;

	public readonly int PanelItemIndex;

	public readonly int ConfigId;

	public float Size;

	public float EditSize;

	public readonly float SourceSize;

	public float Alpha;

	public float EditAlpha;

	public readonly float SourceAlpha;

	public float OffsetX;

	public float EditOffsetX;

	public readonly float SourceOffsetX;

	public float OffsetY;

	public float EditOffsetY;

	public readonly float SourceOffsetY;

	private readonly string Name;

	public int HierarchyIndex;

	public int EditorHierarchyIndex;

	public int SourceHierarchyIndex;

	public readonly bool CanEdit;

	public readonly bool IsDefaultSelected;

	public readonly bool IsCheckOverlap;

	public BattleUiSetPanelItemData(int index, in MobileBattleUiSet config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		MobileBattleUiSet val = config;
		PanelIndex = val.PanelIndex;
		PanelItemIndex = index;
		val = config;
		ConfigId = val.Id;
		val = config;
		Size = val.SourceSize;
		EditSize = Size;
		SourceSize = Size;
		val = config;
		Alpha = val.SourceAlpha;
		EditAlpha = Alpha;
		SourceAlpha = Alpha;
		val = config;
		OffsetX = val.SourceOffsetX;
		EditOffsetX = OffsetX;
		SourceOffsetX = OffsetX;
		val = config;
		OffsetY = val.SourceOffsetY;
		EditOffsetY = OffsetY;
		SourceOffsetY = OffsetY;
		val = config;
		Name = val.Name;
		val = config;
		CanEdit = val.CanEdit;
		val = config;
		IsDefaultSelected = val.IsDefaultSelected;
		val = config;
		IsCheckOverlap = val.IsCheckOverlap;
		val = config;
		HierarchyIndex = val.SourceHierarchyIndex;
		EditorHierarchyIndex = HierarchyIndex;
		SourceHierarchyIndex = HierarchyIndex;
	}

	public void ReInit()
	{
		EditSize = Size;
		EditAlpha = Alpha;
		EditOffsetX = OffsetX;
		EditOffsetY = OffsetY;
	}

	public bool IsEdited()
	{
		if (EditSize == Size && EditAlpha == Alpha && EditOffsetY == OffsetY)
		{
			return EditOffsetX != OffsetX;
		}
		return true;
	}

	public bool IsInitialized()
	{
		if (Size == 0f && Alpha == 0f && OffsetX == 0f)
		{
			return OffsetY != 0f;
		}
		return true;
	}

	public string GetDebugString()
	{
		return $"按键名称：{Name}，尺寸：{Size}，透明度：{Alpha}，位置：{OffsetX},{OffsetY}";
	}
}
