using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Common.MediumItemGrid;

public class PersonalQuickRoleSelectGrid : TeamRoleGrid
{
	protected override void OnRefresh(RoleDataBase data, bool isSelected, int gridIndex)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		RoleLevelData levelData = data.GetLevelData();
		int dataId = data.GetDataId();
		int? num = RoleSelectModel.Instance.GetRoleIndex(dataId);
		RoleSkinData roleOriginalSkinData = RoleSkinModel.Instance.GetRoleOriginalSkinData(dataId);
		bool? highlightIndex = IsHighlightIndex?.Invoke(num.Value);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = roleOriginalSkinData.GetItemId();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { levelData.GetLevel() };
		characterMediumItemGrid.Index = ((num > 0) ? num : ((int?)null));
		characterMediumItemGrid.HighlightIndex = highlightIndex;
		RoleInfo roleConfig = data.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.Data = data;
		characterMediumItemGrid.IsNewVisible = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PersonalDataItem, dataId);
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		Apply(parameters);
		bool bSelected = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		SetSelected(bSelected, bForce: true);
	}
}
