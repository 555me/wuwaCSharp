using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class TabData
{
	public int TabIndex;

	public string TabNameTextId = string.Empty;

	public UiPanelBase? Panel;

	public IDeckBuilderCardInfoViewPanelSequencePlayer? SequencePlayer;

	public Action? OnShow;
}
