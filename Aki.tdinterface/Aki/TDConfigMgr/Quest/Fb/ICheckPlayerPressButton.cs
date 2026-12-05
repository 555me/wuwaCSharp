using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ICheckPlayerPressButton : ICheckPlayerInputBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ICheckPlayerPressButton Instance;

	public override ECheckPlayerInputType Type => (ECheckPlayerInputType)Instance.Type;

	public virtual EPlayerButtonType ButtonType => (EPlayerButtonType)Instance.ButtonType;

	public static ICheckPlayerPressButton Create(Aki.UniverseEditor.Interface.Fbs.Quest.ICheckPlayerPressButton? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckPlayerPressButton
		{
			Instance = instance.Value
		};
	}
}
