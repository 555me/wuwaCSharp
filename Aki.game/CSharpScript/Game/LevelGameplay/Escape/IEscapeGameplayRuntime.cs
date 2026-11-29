using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.Escape;

internal interface IEscapeGameplayRuntime
{
	event Action<EEscapeGameplayResult>? ResultReported;

	event Action? EndRequested;

	UniTask<bool> InitializeAsync();

	void Tick(float delta);

	void OnClear();
}
