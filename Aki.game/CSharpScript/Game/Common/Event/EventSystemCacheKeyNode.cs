using System;

namespace CSharpScript.Game.Common.Event;

internal class EventSystemCacheKeyNode : IEventSystemCacheKeyNode
{
	public object Key { get; set; }

	public object Target { get; set; }

	public Delegate Handle { get; set; }

	public EEventName EventName { get; set; }
}
