using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public interface ICommonFlowTextLogicData<T>
{
	Func<ITalkItem, UUIText> GetTextComp { get; set; }

	Action<ITalkItem, T> TextAnimStartDelegate { get; set; }

	Action<ITalkItem, T> TextAnimFinishDelegate { get; set; }

	Action ClearDelegate { get; set; }
}
