using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

public class Piece
{
	public readonly List<IPieceComponent> Components = new List<IPieceComponent>();

	private PieceComponentState[] States = new PieceComponentState[4];

	private PieceComponentState Missing;

	public EPieceType Type;

	public EPieceCaps Caps { get; private set; }

	public bool IsMatchable => Has(EPieceCaps.Matchable);

	public bool Has(EPieceCaps cap)
	{
		return (Caps & cap) != 0;
	}

	public ref PieceComponentState StateOf(IPieceComponent comp)
	{
		for (int i = 0; i < Components.Count; i++)
		{
			if (Components[i] == comp)
			{
				return ref States[i];
			}
		}
		Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "StateOf: 组件不在本棋子上", new ReadOnlySpan<(string, object)>(("Type", (object)(int)Type)));
		Missing = default;
		return ref Missing;
	}

	public void Assign(IReadOnlyList<IPieceComponent> prototypes, EPieceCaps caps)
	{
		Components.Clear();
		EnsureStateCapacity(prototypes.Count);
		for (int i = 0; i < prototypes.Count; i++)
		{
			Components.Add(prototypes[i]);
			States[i] = default;
			prototypes[i].OnAttach(ref States[i]);
		}
		Caps = caps;
	}

	public void Append(IPieceComponent comp)
	{
		Components.Add(comp);
		EnsureStateCapacity(Components.Count);
		States[Components.Count - 1] = default;
		comp.OnAttach(ref States[Components.Count - 1]);
		Caps |= comp.Caps;
	}

	public bool Remove(IPieceComponent comp)
	{
		for (int i = 0; i < Components.Count; i++)
		{
			if (Components[i] == comp)
			{
				Components.RemoveAt(i);
				Array.Copy(States, i + 1, States, i, Components.Count - i);
				RebuildCaps();
				return true;
			}
		}
		return false;
	}

	private void RebuildCaps()
	{
		EPieceCaps ePieceCaps = EPieceCaps.None;
		foreach (IPieceComponent component in Components)
		{
			ePieceCaps |= component.Caps;
		}
		Caps = ePieceCaps;
	}

	public void CopyFrom(Piece src)
	{
		Components.Clear();
		EnsureStateCapacity(src.Components.Count);
		for (int i = 0; i < src.Components.Count; i++)
		{
			Components.Add(src.Components[i]);
			States[i] = src.States[i];
		}
		Caps = src.Caps;
		Type = src.Type;
	}

	public void Reset()
	{
		Components.Clear();
		Caps = EPieceCaps.None;
	}

	private void EnsureStateCapacity(int count)
	{
		if (States.Length < count)
		{
			Array.Resize(ref States, count);
		}
	}
}
