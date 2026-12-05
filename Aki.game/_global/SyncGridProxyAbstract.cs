using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public abstract class SyncGridProxyAbstract<TData> : UiPanelBase, ISyncGridProxy<TData>, ISyncGridProxy
{
	public int GridIndex { get; set; }

	public virtual void Refresh(TData data)
	{
	}

	public virtual void Clear()
	{
	}

	public void CreateByActor(AActor actor)
	{
		CreateByActor(actor, null);
	}

	public void CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor, null);
	}

	protected override UniTask OnCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	void ISyncGridProxy.Refresh(object data)
	{
		Refresh((TData)data);
	}
}
