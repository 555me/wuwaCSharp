using System;

public interface IFloroRanchCommonTipParam
{
	EFloroRanchCommonTipType TipType { get; set; }

	FloroRanchEntityBase EntityData { get; set; }

	Action<FloroRanchEntityBase> RemoveCallback { get; set; }

	FloroRanchCurrencyData CurrencyData { get; set; }

	FloroRanchToyData ToyData { get; set; }

	FloroRanchCardData CardData { get; set; }
}
