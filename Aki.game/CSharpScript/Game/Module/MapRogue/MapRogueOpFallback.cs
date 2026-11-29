using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueOpFallback : MapRogueOp
{
	public bool AutoFinish = true;

	public override int StepSize { get; set; } = 1;

	public MapRogueOpFallback()
	{
		ExecuteInMapView = false;
	}

	public override string ToString()
	{
		return $"[Fallback] IncId:{IncId} Step:{CurrentStep}";
	}

	protected override void OnUpdate(MapRogueGameInfo gameInfo)
	{
	}

	protected override void OnStartExecute(MapRogueGameInfo gameInfo)
	{
		UiManager.Instance.OpenView(EUiViewName.RogueBattleFallbackView, IncId);
	}

	protected override void OnExecute(MapRogueGameInfo gameInfo)
	{
		if (AutoFinish)
		{
			Execute(gameInfo);
		}
	}

	protected override void OnFinish(MapRogueGameInfo gameInfo)
	{
	}

	protected override void OnDelete(MapRogueGameInfo gameInfo)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.RogueBattleFallbackView))
		{
			UiManager.Instance.CloseView(EUiViewName.RogueBattleFallbackView);
		}
	}
}
