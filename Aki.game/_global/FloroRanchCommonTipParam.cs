using System;

public class FloroRanchCommonTipParam : IFloroRanchCommonTipParam
{
	public EFloroRanchCommonTipType TipType { get; set; }

	public FloroRanchEntityBase EntityData { get; set; }

	public Action<FloroRanchEntityBase> RemoveCallback { get; set; }

	public FloroRanchCurrencyData CurrencyData { get; set; }

	public FloroRanchToyData ToyData { get; set; }

	public FloroRanchCardData CardData { get; set; }
}
