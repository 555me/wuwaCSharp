using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public interface IGuaranteeActionComparer
{
	bool IsSameAction(ActionParams? left, ActionParams? right);
}
