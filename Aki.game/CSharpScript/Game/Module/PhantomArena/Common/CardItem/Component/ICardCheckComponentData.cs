using System;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public interface ICardCheckComponentData
{
	int LeftCount { get; set; }

	int MaxCount { get; set; }

	Action OnCheckBtnClick { get; set; }
}
