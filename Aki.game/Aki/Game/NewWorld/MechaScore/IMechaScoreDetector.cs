namespace Aki.Game.NewWorld.MechaScore;

internal interface IMechaScoreDetector
{
	bool IsDeclared { get; }

	void Bind(MechaScoreContext ctx);

	void Tick(long nowMs);

	void Unbind();
}
