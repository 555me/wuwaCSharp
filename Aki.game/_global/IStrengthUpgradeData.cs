public interface IStrengthUpgradeData
{
	EFormationAttributeId AttributeId { get; set; }

	int SingleStrengthValue { get; set; }

	int MaxSingleStrengthItemCount { get; set; }

	int MaxStrength { get; set; }
}
