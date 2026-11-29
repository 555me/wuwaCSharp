using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public abstract class RoverlikeMultiUseGridProxyAbstract<TData> : UiPanelBase, IGridProxy<TData>, ISyncGridProxy<TData>, ISyncGridProxy
{
	public ScrollViewDelegate<IGridProxy<TData>, TData>? ScrollViewDelegate;

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	IScrollViewDelegate<IGridProxy<TData>, TData>? IGridProxy<TData>.ScrollViewDelegate
	{
		get
		{
			return ScrollViewDelegate;
		}
		set
		{
			ScrollViewDelegate = value as ScrollViewDelegate<IGridProxy<TData>, TData>;
		}
	}

	public virtual void Refresh(TData data, bool isSelected, int gridIndex)
	{
	}

	public virtual void Refresh(TData data)
	{
		Refresh(data, isSelected: false, GridIndex);
	}

	void ISyncGridProxy.Refresh(object data)
	{
		if (data is TData data2)
		{
			Refresh(data2);
		}
	}

	public virtual void Clear()
	{
	}

	public virtual void OnSelected(bool fireEvent)
	{
	}

	public virtual void OnDeselected(bool fireEvent)
	{
	}

	public void CreateByActor(AActor actor)
	{
		CreateByActor(actor, null);
	}

	public virtual void CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor, null);
	}

	public virtual object GetKey(TData data, int displayIndex)
	{
		return GridIndex;
	}
}
