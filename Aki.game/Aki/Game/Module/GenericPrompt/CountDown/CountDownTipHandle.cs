namespace Aki.Game.Module.GenericPrompt.CountDown;

public readonly struct CountDownTipHandle
{
	public static readonly CountDownTipHandle Invalid;

	public int Id { get; init; }

	public bool IsValid => Id > 0;
}
