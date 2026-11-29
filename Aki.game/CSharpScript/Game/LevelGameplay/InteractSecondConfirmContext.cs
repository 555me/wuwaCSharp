using System;

namespace CSharpScript.Game.LevelGamePlay;

public class InteractSecondConfirmContext : GeneralContext
{
	public int Handle;

	public CommonInteractOption? Option;

	public Action<int, bool, CommonInteractOption>? ConfirmCallback;

	public InteractSecondConfirmContext()
	{
		Type = EGeneralContextType.InteractSecondConfirm;
	}

	public static InteractSecondConfirmContext Create(int handle, CommonInteractOption option)
	{
		InteractSecondConfirmContext obj = GeneralContext.GetObj(EGeneralContextType.InteractSecondConfirm, null, () => new InteractSecondConfirmContext()) as InteractSecondConfirmContext;
		obj.Handle = handle;
		obj.Option = option;
		return obj;
	}
}
