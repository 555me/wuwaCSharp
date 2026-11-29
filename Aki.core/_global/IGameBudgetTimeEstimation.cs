public interface IGameBudgetTimeEstimation
{
	void Initialize();

	void SetMaximumFrameRate(int fps);

	void UpdateBudgetTime(float delta);
}
