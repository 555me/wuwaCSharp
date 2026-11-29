namespace CSharpScript.Game.Module.Manufacture.Compose;

public class IExchangeData : IBaseItemData
{
	public int ExchangeGroupId { get; set; }

	public int LastRoleId { get; set; }

	public bool IsSingleDirection { get; set; }

	public int ExchangeParamId { get; set; }

	public int ExchangeConsume { get; set; }

	public int ExchangeTarget { get; set; }

	public int ExchangeTypeId { get; set; }

	public string ExchangeTypeDesc { get; set; } = "";
}
