using System;

namespace CSharpScript.Game.Common.Event;

internal interface IEventSystemCacheKeyNode
{
	object Key { get; set; }

	object Target { get; set; }

	Delegate Handle { get; set; }

	EEventName EventName { get; set; }
}
