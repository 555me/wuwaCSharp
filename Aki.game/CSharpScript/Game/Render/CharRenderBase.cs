using UnrealEngine;

namespace CSharpScript.Game.Render;

public abstract class CharRenderBase
{
	protected CharRenderingComponent? RenderComponent;

	protected Stat? RenderStat;

	private bool IsInitSuc;

	public bool GetIsInitSuc()
	{
		return IsInitSuc;
	}

	public CharRenderingComponent? GetRenderingComponent()
	{
		return RenderComponent;
	}

	public void OnInitSuccess()
	{
		IsInitSuc = true;
	}

	public abstract string GetStatName();

	public virtual void Awake(CharRenderingComponent renderComponent)
	{
		RenderComponent = renderComponent;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void LateUpdate()
	{
	}

	public virtual void Destroy()
	{
	}

	public virtual void OnResetRenderState()
	{
	}

	public virtual void PreBodyInfoRuntimeInit(FName bodyName)
	{
	}

	public virtual void PostBodyInfoRuntimeInit(FName bodyName)
	{
	}

	protected float GetDeltaTime()
	{
		return RenderComponent?.GetDeltaTime() ?? 0f;
	}

	public abstract int GetComponentId();

	public Stat GetRenderStat()
	{
		if (RenderStat == null)
		{
			RenderStat = Stat.Create(GetStatName(), "", "");
		}
		return RenderStat;
	}
}
