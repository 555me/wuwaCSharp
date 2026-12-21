using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

internal sealed record DiceGameRenameData(string Title, string Name, int MaxLength, Func<string, UniTask<ErrorCode>> Confirm, float ConfirmCdMs = 0f);
