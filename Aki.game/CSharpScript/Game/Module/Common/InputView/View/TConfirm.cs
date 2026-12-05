using Aki.Protocol;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Common.InputView.View;

public delegate UniTask<ErrorCode> TConfirm(string inputText);
