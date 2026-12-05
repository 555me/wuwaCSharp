using System;
using System.Collections.Generic;
using CSharpScript.Game.Input;

public class InputFilter
{
	public HashSet<EInputAction> Actions;

	public HashSet<EInputAction> BlockActions;

	public HashSet<EInputAxis> Axes;

	public HashSet<EInputAxis> BlockAxes;

	public InputFilter(IEnumerable<EInputAction>? actions, IEnumerable<EInputAction>? blockActions, IEnumerable<EInputAxis>? axes, IEnumerable<EInputAxis>? blockAxes)
	{
		Actions = new HashSet<EInputAction>(actions ?? Array.Empty<EInputAction>());
		BlockActions = new HashSet<EInputAction>(blockActions ?? Array.Empty<EInputAction>());
		Axes = new HashSet<EInputAxis>(axes ?? Array.Empty<EInputAxis>());
		BlockAxes = new HashSet<EInputAxis>(blockAxes ?? Array.Empty<EInputAxis>());
	}

	public bool ListenToAction(EInputAction action)
	{
		return Actions?.Contains(action) ?? false;
	}

	public bool ListenToAxis(EInputAxis axis)
	{
		return Axes?.Contains(axis) ?? false;
	}

	public bool BlockAction(EInputAction action)
	{
		return BlockActions?.Contains(action) ?? false;
	}

	public bool BlockAxis(EInputAxis axis)
	{
		return BlockAxes?.Contains(axis) ?? false;
	}

	public InputFilter Union(InputFilter other)
	{
		InputFilter inputFilter = new InputFilter(Actions, BlockActions, Axes, BlockAxes);
		SetUtility.AddToSet<EInputAction>(inputFilter.Actions, other.Actions);
		SetUtility.AddToSet<EInputAction>(inputFilter.BlockActions, other.BlockActions);
		SetUtility.AddToSet<EInputAxis>(inputFilter.Axes, other.Axes);
		SetUtility.AddToSet<EInputAxis>(inputFilter.BlockAxes, other.BlockAxes);
		return inputFilter;
	}
}
