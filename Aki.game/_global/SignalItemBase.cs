using UnrealEngine;

public class SignalItemBase : UiComponentAction
{
	public ESignalType Type;

	protected ESignalGameplayType GameplayType = ESignalGameplayType.Send;

	public float Width;

	protected int DecisionShowSize = 36;

	protected float CurrentRelativeX;

	protected int StartDecisionSize;

	protected int EndDecisionSize;

	protected bool IsCatchBtnDown;

	protected float RelativeXWhenCatchDown;

	protected float RelativeXWhenCatchUp;

	protected float RootHalfWidth;

	public SignalItemBase(ESignalType type, float rootHalfWidth, int startDecisionSize, int endDecisionSize)
	{
		Type = type;
		RootHalfWidth = rootHalfWidth;
		StartDecisionSize = startDecisionSize;
		EndDecisionSize = endDecisionSize;
	}

	public void Reset()
	{
		CurrentRelativeX = 0f;
		OnReset();
	}

	public virtual void InitByGameplayType(ESignalGameplayType type)
	{
		GameplayType = type;
	}

	public void Update(float relativeX)
	{
		CurrentRelativeX = relativeX;
		OnUpdate();
	}

	public virtual float GetProgress()
	{
		return 0f;
	}

	public virtual void OnCatchBtnDown()
	{
		IsCatchBtnDown = true;
		RelativeXWhenCatchDown = CurrentRelativeX;
	}

	public virtual void OnCatchBtnUp()
	{
		IsCatchBtnDown = false;
		RelativeXWhenCatchUp = CurrentRelativeX;
	}

	protected virtual void OnReset()
	{
	}

	protected virtual bool OnUpdate()
	{
		if (RootHalfWidth == 0f)
		{
			return false;
		}
		float num = CurrentRelativeX - Width;
		bool flag = CurrentRelativeX >= 0f - RootHalfWidth && num <= RootHalfWidth;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(flag);
		}
		return flag;
	}

	public virtual bool TestCanBtnDown()
	{
		return false;
	}

	public virtual bool TestCanBtnUp()
	{
		return false;
	}
}
