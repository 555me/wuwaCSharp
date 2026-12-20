using System;

internal sealed record DiceGameConfirmData(string Title, string Body, Action Confirm, Action? Cancel = null, EDiceGameConfirmId NotShowAgainId = EDiceGameConfirmId.None, bool DismissInvokesCancel = true);
