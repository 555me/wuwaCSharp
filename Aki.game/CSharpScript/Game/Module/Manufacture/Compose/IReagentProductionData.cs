namespace CSharpScript.Game.Module.Manufacture.Compose;

public class IReagentProductionData : IBaseItemData
{
	public ESubComposeDataType SubType { get; set; }

	public int UniqueId { get; set; }

	public int ComposeCount { get; set; }

	public int LastRoleId { get; set; }

	public int EffectType { get; set; }
}
