using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeSuccessPopParams : UiPopViewData
{
	public bool IsEndless;

	public int Score;

	public bool IsNewRecord;

	public IReadOnlyList<TItem>? Rewards;

	public Action? OnExit;

	public Func<UniTask<bool>>? OnPrepareRetry;

	public Action? OnRetryAfterClose;
}
