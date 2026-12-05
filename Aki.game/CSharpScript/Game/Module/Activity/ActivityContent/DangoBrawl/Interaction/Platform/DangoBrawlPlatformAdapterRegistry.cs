using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Input;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Sticky;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;

public class DangoBrawlPlatformAdapterRegistry
{
	private readonly DangoBrawlPlatformState PlatformState;

	private readonly Dictionary<EInputPlatform, IDangobrawlInputAdapter> Adapters = new Dictionary<EInputPlatform, IDangobrawlInputAdapter>();

	private IDangobrawlInputAdapter? StartedAdapter;

	public IDangobrawlInputAdapter Current
	{
		get
		{
			if (!Adapters.TryGetValue(PlatformState.Current, out IDangobrawlInputAdapter value))
			{
				return Adapters[EInputPlatform.Mobile];
			}
			return value;
		}
	}

	public DangoBrawlPlatformAdapterRegistry(InteractionStateMachine fsm, DangoBrawlPlatformState platformState, DangoBrawlDragCtrl dragCtrl, DangoBrawlStickyCtrl sticky)
	{
		PlatformState = platformState;
		Adapters[EInputPlatform.Mobile] = new DangoBrawlMobileAdapter(dragCtrl);
		Adapters[EInputPlatform.Pc] = new DangoBrawlPcAdapter(dragCtrl, sticky, fsm);
		Adapters[EInputPlatform.Gamepad] = new DangoBrawlGamepadAdapter(dragCtrl, sticky, fsm);
	}

	public void Start()
	{
		SwitchTo(Current);
	}

	public void Stop()
	{
		StartedAdapter?.Stop();
		StartedAdapter = null;
	}

	public void UpdatePlatform()
	{
		SwitchTo(Current);
	}

	private void SwitchTo(IDangobrawlInputAdapter target)
	{
		if (StartedAdapter != target)
		{
			StartedAdapter?.Stop();
			StartedAdapter = target;
			target.Start();
		}
	}
}
