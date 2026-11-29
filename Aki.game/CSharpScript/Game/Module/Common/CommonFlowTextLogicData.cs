using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public class CommonFlowTextLogicData<T> : ICommonFlowTextLogicData<T>
{
	public Func<ITalkItem, UUIText> GetTextComp { get; set; }

	public Action<ITalkItem, T> TextAnimStartDelegate { get; set; }

	public Action<ITalkItem, T> TextAnimFinishDelegate { get; set; }

	public Action ClearDelegate { get; set; }
}
