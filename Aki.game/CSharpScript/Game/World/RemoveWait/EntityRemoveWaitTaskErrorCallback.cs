using System;

namespace CSharpScript.Game.World.RemoveWait;

public delegate void EntityRemoveWaitTaskErrorCallback(string taskName, EEntityRemoveWaitTaskErrorPhase phase, Exception error);
