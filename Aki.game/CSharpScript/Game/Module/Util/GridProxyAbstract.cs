using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class GridProxyAbstract : UiPanelBase, IGridProxy
{
	public IScrollViewDelegate? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public virtual void Clear()
	{
	}

	public virtual void OnSelected(bool fireEvent)
	{
	}

	public virtual void OnDeselected(bool fireEvent)
	{
	}

	public virtual void CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor, null);
	}

	public virtual UniTask CreateThenShowByActorAsync(AActor actor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateThenShowByActorAsync(actor, null, false);
	}

	public virtual UniTask CreateByActorAsync(AActor actor)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return CreateByActorAsync(actor, null, false);
	}
}
public abstract class GridProxyAbstract<TData> : GridProxyAbstract, IGridProxy<TData>, IGridProxy
{
	public virtual void Refresh(TData data, bool isSelected, int gridIndex)
	{
		throw new NotImplementedException("GridProxyAbstract 必须在子类中实现 Refresh");
	}

	public virtual UniTask RefreshAsync(TData data, bool isSelected, int gridIndex)
	{
		throw new NotImplementedException("GridProxyAbstract 必须在子类中实现 RefreshAsync");
	}

	public virtual object GetKey(TData data, int displayIndex)
	{
		return GridIndex;
	}
}
