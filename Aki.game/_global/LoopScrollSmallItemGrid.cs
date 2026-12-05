using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class LoopScrollSmallItemGrid<TData> : SmallItemGrid, IGridProxy<TData>
{
	private Action<int, UUIItem>? OnShowGridAnimationCallback;

	public IScrollViewDelegate<IGridProxy<TData>, TData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public virtual void Refresh(TData data, bool isSelected, int gridIndex)
	{
		OnRefresh(data, isSelected, gridIndex);
	}

	protected abstract void OnRefresh(TData data, bool isSelected, int gridIndex);

	public void Clear()
	{
	}

	public virtual void OnSelected(bool fireEvent)
	{
	}

	public virtual void OnDeselected(bool fireEvent)
	{
	}

	public void CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor, null);
	}

	public UniTask CreateThenShowByActorAsync(AActor actor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateThenShowByActorAsync(actor, null, false);
	}

	public UniTask CreateByActorAsync(AActor actor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateByActorAsync(actor, null, false);
	}

	protected override void OnAddEvents()
	{
		OnShowGridAnimationCallback = OnShowGridAnimation;
		EventSystem.Instance.Add(EEventName.OnShowGridAnimation, OnShowGridAnimationCallback);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnShowGridAnimation, OnShowGridAnimationCallback);
		OnShowGridAnimationCallback = null;
	}

	protected void OnShowGridAnimation(int gridIndex, UUIItem gridItem)
	{
		if (gridIndex == GridIndex && IsSelected)
		{
			SetSelected(bSelected: false);
			SetSelected(bSelected: true);
		}
	}

	public virtual object? GetKey(TData data, int gridIndex)
	{
		return GridIndex;
	}
}
