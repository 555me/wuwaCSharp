using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Common.InputView.Model;

public interface ICommonInputViewData
{
	TableTextArgNew TitleTextArgs { get; set; }

	Func<string, UniTask<ErrorCode>> ConfirmFunc { get; set; }

	string InputText { get; set; }

	string DefaultText { get; set; }

	bool IsCheckNone { get; set; }

	bool NeedFunctionButton { get; set; }

	string BottomTipsText { get; set; }

	string? BottomTipsColor { get; set; }

	bool? NeedCheckBlank { get; set; }
}
