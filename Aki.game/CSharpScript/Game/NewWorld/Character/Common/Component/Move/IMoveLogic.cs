using System;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface IMoveLogic
{
	bool IsRunning { get; }

	Action? OnStopped { get; set; }

	void UpdateMove(float deltaSeconds);

	void StopMove();

	void Dispose();
}
