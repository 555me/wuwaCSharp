using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LifePoint;

public class AnimTask : IStaticVariableResetter
{
	public float Time;

	public EPieceColorType Color;

	public float DirectionParam;

	public float PlayRate = 1f;

	public int Order;

	public static Pool<AnimTask> Pool;

	static AnimTask()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static AnimTask Get(float time, EPieceColorType color, float directionParam, float playRate, int order)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AnimTask animTask = Pool.Get();
		if (animTask == null)
		{
			animTask = Pool.Create();
		}
		animTask.Time = time;
		animTask.Color = color;
		animTask.DirectionParam = directionParam;
		animTask.PlayRate = playRate;
		animTask.Order = order;
		return animTask;
	}

	public void Recycle()
	{
		Pool.Put(this);
	}

	public static void CreateStaticDefaultValue()
	{
		Pool = new Pool<AnimTask>(80, (Func<AnimTask>)(() => new AnimTask()), (Action<AnimTask>)null);
	}

	public static void ResetStaticDefaultValue()
	{
		Pool = null;
	}
}
