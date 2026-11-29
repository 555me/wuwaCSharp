using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Common.InputView.Model;

public class CommonInputViewData : ICommonInputViewData
{
	public TableTextArgNew TitleTextArgs { get; set; }

	public Func<string, UniTask<ErrorCode>> ConfirmFunc { get; set; }

	public string InputText { get; set; }

	public string DefaultText { get; set; }

	public bool IsCheckNone { get; set; }

	public bool NeedFunctionButton { get; set; }

	public string BottomTipsText { get; set; }

	public string? BottomTipsColor { get; set; }

	public bool? NeedCheckBlank { get; set; }
}
