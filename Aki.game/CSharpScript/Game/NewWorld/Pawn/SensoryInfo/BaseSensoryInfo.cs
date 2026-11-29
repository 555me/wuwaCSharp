using CSharpScript.Game.NewWorld.Pawn.Controllers;

namespace CSharpScript.Game.NewWorld.Pawn.SensoryInfo;

public abstract class BaseSensoryInfo
{
	public double SensoryRange;

	protected bool InRange;

	public virtual ERangePerceptionType RangePerceptionType => ERangePerceptionType.Dynamic;

	public virtual ESensoryInfoType SensoryInfoType => ESensoryInfoType.EnterAndExit;

	public void Init(params object[] @params)
	{
		OnInit(@params);
	}

	public void Tick(float delta)
	{
		if ((SensoryInfoType & ESensoryInfoType.Tick) != 0)
		{
			OnTick(delta);
		}
	}

	public void Clear()
	{
		InRange = false;
		SensoryRange = 0.0;
		OnClear();
	}

	protected abstract void OnInit(params object[] @params);

	protected abstract void OnTick(float delta);

	protected abstract void OnClear();

	public bool CheckInRange()
	{
		return InRange;
	}

	public virtual void ClearCacheList()
	{
	}

	public abstract bool CheckEntity(Entity entity);

	public abstract void EnterRange(Entity entity);

	public abstract void ExitRange();
}
