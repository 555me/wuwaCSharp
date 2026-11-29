public interface IItemGridVariantOne
{
	bool IsItemGridVariantOne { get; }

	void RefreshStar(int[]? starNum);

	void RefreshRecoverSprite(bool showState);

	void RefreshRightDownLockSprite(bool showState);

	void RefreshUpgradePanel(bool showState, string? showText);
}
