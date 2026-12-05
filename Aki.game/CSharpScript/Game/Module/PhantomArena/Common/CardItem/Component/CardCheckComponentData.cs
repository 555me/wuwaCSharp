using System;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardCheckComponentData : ICardCheckComponentData
{
	public int LeftCount { get; set; }

	public int MaxCount { get; set; }

	public Action OnCheckBtnClick { get; set; }
}
