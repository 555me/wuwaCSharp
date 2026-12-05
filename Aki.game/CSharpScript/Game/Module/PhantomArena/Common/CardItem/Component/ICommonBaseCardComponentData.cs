using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public interface ICommonBaseCardComponentData
{
	int CardId { get; set; }

	int Cost { get; set; }

	int Attack { get; set; }

	int Life { get; set; }

	int Element { get; set; }

	bool ShowCardFaceTexture { get; set; }

	bool OutlookUnlocked { get; set; }

	string CardFaceTexturePath { get; set; }

	Nullable ToggleState { get; set; }

	Action OnPointerUp { get; set; }

	Action<EToggleState> OnToggleStateChanged { get; set; }

	Func<bool> CanToggleExecuteChange { get; set; }
}
