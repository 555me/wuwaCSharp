using System;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.NewWorld.SceneItem.CurveControl;

public class CurveControlBase
{
	private ECurveControlStage Stage;

	protected Entity? Entity;

	protected float StartTime;

	protected float LoopTime;

	protected float EndTime;

	protected float CurTime;

	public ECurveControlStage CurStage => Stage;

	public void SetAllTime(float startTime, float loopTime, float endTime)
	{
		StartTime = startTime;
		LoopTime = loopTime;
		EndTime = endTime;
	}

	public void Init(Entity entity, CurveControlComponent config)
	{
		Stage = ECurveControlStage.Start;
		CurTime = 0f;
		Entity = entity;
		OnInit(config);
	}

	public void Start()
	{
		Stage = ECurveControlStage.Start;
		CurTime = 0f;
		OnStart();
	}

	public void Stop(bool immediately = false)
	{
		if (immediately)
		{
			Stage = ECurveControlStage.Stopped;
			CurTime = StartTime + LoopTime + EndTime;
		}
		else
		{
			Stage = ECurveControlStage.End;
			CurTime = StartTime + LoopTime;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Stage", Stage);
		buffer[1] = ("Time", CurTime);
		instance.Info((ELogModule)274, (ELogAuthor)32, "[CurveControlBase.Stop]", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool Tick(float delta)
	{
		if (!TickStage(delta))
		{
			return false;
		}
		switch (Stage)
		{
		case ECurveControlStage.Start:
			TickStartStage();
			break;
		case ECurveControlStage.Loop:
			TickLoopStage();
			break;
		case ECurveControlStage.End:
			TickEndStage();
			break;
		}
		return true;
	}

	protected bool TickStage(float delta)
	{
		CurTime += delta;
		if (CurTime < StartTime)
		{
			Stage = ECurveControlStage.Start;
		}
		else if (CurTime > StartTime && CurTime < StartTime + LoopTime)
		{
			Stage = ECurveControlStage.Loop;
		}
		else
		{
			if (!(CurTime > StartTime + LoopTime) || !(CurTime < StartTime + LoopTime + EndTime))
			{
				Stage = ECurveControlStage.Stopped;
				return false;
			}
			Stage = ECurveControlStage.End;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Stage", Stage);
		buffer[1] = ("Time", CurTime);
		instance.Info((ELogModule)274, (ELogAuthor)32, "[CurveControlBase.TickStage]", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	protected virtual void TickStartStage()
	{
	}

	protected virtual void TickLoopStage()
	{
	}

	protected virtual void TickEndStage()
	{
	}

	protected virtual void OnInit(CurveControlComponent config)
	{
	}

	protected virtual void OnStart()
	{
	}

	public bool IsStop()
	{
		if (Stage != ECurveControlStage.End)
		{
			return Stage == ECurveControlStage.Stopped;
		}
		return true;
	}
}
