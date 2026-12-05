using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class StateExtraItemBase : UiPanelBase
{
	private EExtraItemType Type;

	public EExtraItemType GetExtraItemType()
	{
		return Type;
	}

	public void InitExtraItemType(EExtraItemType type)
	{
		Type = type;
	}

	public void InitExtraParams(ExtraItemParams paramsObj)
	{
		OnInitExtraParams(paramsObj);
	}

	protected virtual void OnInitExtraParams(ExtraItemParams paramsObj)
	{
	}
}
