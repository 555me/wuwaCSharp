using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CommonBaseCardComponentData : ICommonBaseCardComponentData
{
	public int CardId { get; set; }

	public int Cost { get; set; }

	public int Attack { get; set; }

	public int Life { get; set; }

	public int Element { get; set; }

	public bool ShowCardFaceTexture { get; set; }

	public bool OutlookUnlocked { get; set; }

	public string CardFaceTexturePath { get; set; }

	public Nullable ToggleState { get; set; }

	public Action OnPointerUp { get; set; }

	public Action<EToggleState> OnToggleStateChanged { get; set; }

	public Func<bool> CanToggleExecuteChange { get; set; }
}
