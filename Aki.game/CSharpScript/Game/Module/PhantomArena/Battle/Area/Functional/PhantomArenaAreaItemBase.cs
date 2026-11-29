using CSharpScript.Game.Module.PhantomArena.Battle.Card;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Area.Functional;

public abstract class PhantomArenaAreaItemBase : UiPanelBase
{
	private readonly Vector WorldLocation = Vector.Create();

	protected PhantomArenaAreaProxyBase Proxy;

	protected override void OnStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Vector worldLocation = WorldLocation;
		FTransform val = ((USceneComponent)GetRootItem()).K2_GetComponentToWorld();
		FVector location = val.GetLocation();
		worldLocation.FromUeVector(ref location);
		SetHoverStateActive(value: false);
		SetCanUseStateActive(value: false);
		OnStartImplement();
	}

	public Vector GetWorldLocation()
	{
		return WorldLocation;
	}

	protected override void OnStartImplement()
	{
	}

	public abstract void Refresh(PhantomArenaCard card);

	public abstract void SetHoverStateActive(bool value);

	public abstract void SetCanUseStateActive(bool value);

	public void SetProxy(PhantomArenaAreaProxyBase proxy)
	{
		Proxy = proxy;
	}
}
