using System;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.MovieMode;

public interface IExitMovieModeParams
{
	float BlendTime { get; set; }

	float? BlackFadeInTime { get; set; }

	Func<UniTask>? AfterBlackFadeInCallbackAsync { get; set; }
}
