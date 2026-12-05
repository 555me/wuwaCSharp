using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class SliderItem : UiPanelBase
{
	protected float AddShowTimeInternal;

	private EStatus StatusInternal;

	public float AddShowTime
	{
		get
		{
			return AddShowTimeInternal;
		}
		set
		{
			AddShowTimeInternal = value;
		}
	}

	public EStatus Status
	{
		get
		{
			return StatusInternal;
		}
		set
		{
			StatusInternal = value;
		}
	}

	public virtual UniTask AsyncLoadUiResource()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void InitData()
	{
	}

	public virtual void Play()
	{
		StatusInternal = EStatus.Start;
		AddShowTime = 0f;
		PlayStart();
	}

	protected virtual void PlayStart()
	{
	}

	protected void FinishPlayStart()
	{
		StatusInternal = EStatus.Halfway;
		PlayHalfway();
	}

	protected virtual void PlayHalfway()
	{
	}

	protected void FinishPlayHalfway()
	{
	}

	public virtual void PlayEnd()
	{
	}

	protected void FinishPlayEnd()
	{
		StatusInternal = EStatus.Finish;
	}

	public virtual void Tick(float delta)
	{
		OnTick(delta);
	}

	public virtual void ActiveStatusChange(bool status)
	{
		OnActiveStatusChange(status);
	}

	protected virtual void OnActiveStatusChange(bool status)
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	public virtual bool ShowTimeIsEnough(float time)
	{
		return AddShowTime >= time;
	}
}
