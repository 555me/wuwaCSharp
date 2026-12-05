using System;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Skin;

public class TipsRoleSkinData : TipsMaterialData
{
	public TipsRoleSkinData(ItemTipsParam data)
		: base(data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ItemType = EItemTipsType.RoleSkin;
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(data.ItemId);
		RoleSkin value = roleSkinConfig.Value;
		Title = value.TitleName;
	}
}
