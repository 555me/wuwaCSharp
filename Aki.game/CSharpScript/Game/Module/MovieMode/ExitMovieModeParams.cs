using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.MovieMode;

public class ExitMovieModeParams : IExitMovieModeParams
{
	public required float BlendTime { get; set; }

	public float? BlackFadeInTime { get; set; }

	public Func<UniTask>? AfterBlackFadeInCallbackAsync { get; set; }
}
