using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Util;

public class OperationParam<T>(IReadOnlyList<T>? data = null, bool keepContentPosition = false, Action? callBack = null, bool playGridAnim = false)
{
	public IReadOnlyList<T>? Data = data;

	public bool KeepContentPosition = keepContentPosition;

	public Action? CallBack = callBack;

	public bool PlayGridAnim = playGridAnim;
}
