using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Interaction;

public abstract class InteractionProcessor
{
	protected EInteractionType InteractionType { get; private set; }

	protected bool IsPressing { get; set; }

	protected bool IsCompleteInternal { get; set; }

	protected int Index { get; private set; }

	protected Entity? Entity { get; private set; }

	public bool IsLongPressing
	{
		get
		{
			if (IsLongPressType)
			{
				return IsPressing;
			}
			return false;
		}
	}

	public bool IsLongPressType => InteractionType == EInteractionType.LongPress;

	protected InteractionProcessor(Entity? entity, int index, EInteractionType type)
	{
		InteractionType = type;
		Entity = entity;
		Index = index;
	}

	public abstract void OnPress();

	public abstract void OnRelease();

	public abstract void OnReset();

	public bool IsCompleted()
	{
		return IsCompleteInternal;
	}

	public void Reset()
	{
		IsCompleteInternal = false;
		OnReset();
	}

	public virtual UniTask<bool> LoadAsset()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<bool>(true);
	}

	protected void TriggerComplete()
	{
		IsCompleteInternal = true;
	}
}
