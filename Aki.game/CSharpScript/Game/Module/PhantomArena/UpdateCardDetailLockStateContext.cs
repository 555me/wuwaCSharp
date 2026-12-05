using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena;

public class UpdateCardDetailLockStateContext
{
	public required int CardId;

	public required bool IsUnLocked;

	public required UUIItem LockTipItem;

	public required UUIText LockTipText;

	public required UUIText TipText;

	public required ButtonItem UnlockBtnItem;

	public required bool ShowUnlockRedDotWhenCanUnlock;
}
