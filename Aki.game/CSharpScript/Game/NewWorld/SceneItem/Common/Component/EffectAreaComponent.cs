using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public class EffectAreaComponent : EntityComponent
{
	private bool IsPlayerInRange;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		return true;
	}

	protected override bool OnStart()
	{
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnPlayerOverlapCallback));
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnMyPlayerInOutRangeLocal, (Delegate)new Action<bool>(OnPlayerOverlapCallback));
		if (IsPlayerInRange)
		{
			OnPlayerOverlapCallback(isEnter: false);
		}
		return true;
	}

	private void OnPlayerOverlapCallback(bool isEnter)
	{
		IsPlayerInRange = isEnter;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		EffectAreaComponent effectAreaComponent = (EffectAreaComponent)(object)componentTemplate;
		IsPlayerInRange = effectAreaComponent.IsPlayerInRange;
		return true;
	}
}
