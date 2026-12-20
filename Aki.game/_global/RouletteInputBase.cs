using System;

public abstract class RouletteInputBase
{
	protected bool ActivateOn;

	protected int AreaIndex;

	protected int Angle = -1;

	protected bool NeedEmptyChoose = true;

	protected ERouletteType RouletteType;

	public ERouletteViewType RouletteViewType = ERouletteViewType.Main;

	public Vector2D? BeginPos;

	protected readonly Vector ForwardVector = Vector.Create(0.0, -1.0, 0.0);

	private Action? OnEndInputEvent;

	public abstract EInputControllerMainType ControllerType { get; }

	protected RouletteInputBase(ERouletteType rouletteType, Vector2D? pos = null, ERouletteViewType? rouletteViewType = null, int? touchId = null, float? limit = null)
	{
		RouletteType = rouletteType;
		BeginPos = pos;
		RouletteViewType = rouletteViewType ?? ERouletteViewType.Main;
	}

	public (int, int) SetRouletteType(ERouletteType rouletteType)
	{
		RouletteType = rouletteType;
		if (AreaIndex != 0)
		{
			AreaIndex = AngleCalculator.AngleToAreaIndex(rouletteType, Angle);
		}
		return (AreaIndex, Angle);
	}

	public void ActivateInput(bool isOn)
	{
		ActivateOn = isOn;
	}

	public void Destroy()
	{
		ActivateInput(isOn: false);
		UnBindEvent();
		OnDestroy();
	}

	protected void Reset()
	{
		AreaIndex = 0;
		Angle = -1;
	}

	protected void EndInput()
	{
		ActivateOn = false;
		OnEndInputEvent?.Invoke();
	}

	public void SetEndInputEvent(Action eventHandler)
	{
		OnEndInputEvent = eventHandler;
	}

	public void SetIsNeedEmpty(bool canEmpty)
	{
		NeedEmptyChoose = canEmpty;
	}

	public virtual void OnInit()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public virtual void BindEvent()
	{
	}

	protected virtual void UnBindEvent()
	{
	}

	protected virtual void InputTick(float delta)
	{
	}

	public (int?, int?) Tick(float delta)
	{
		if (!ActivateOn)
		{
			return (null, null);
		}
		int areaIndex = AreaIndex;
		int angle = Angle;
		InputTick(delta);
		int? item = ((areaIndex != AreaIndex) ? new int?(AreaIndex) : ((int?)null));
		int? item2 = ((angle != Angle) ? new int?(Angle) : ((int?)null));
		return (item, item2);
	}
}
