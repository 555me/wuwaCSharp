namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public interface IConsciousnessRevealPresentation
{
	void CaptureInitialState();

	void SetVisible(bool visible);

	bool RestoreInitialState();
}
