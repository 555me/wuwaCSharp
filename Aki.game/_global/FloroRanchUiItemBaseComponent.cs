using Cysharp.Threading.Tasks;

public abstract class FloroRanchUiItemBaseComponent : FloroRanchEntityComponentBase
{
	private bool IsExit;

	public abstract FloroRanchUiItemBase GetUiItem();

	public abstract UniTask<FloroRanchUiItemBase?> PlayShowAnim();

	public abstract UniTask<FloroRanchUiItemBase?> CreateUiItem();

	public abstract UniTask PlayHideAnim();

	public abstract UniTask PlayNormalAnim();

	public virtual UniTask ShowUiItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask HideUiItem()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}

	public virtual void Exit()
	{
	}

	protected virtual void OnExit()
	{
		IsExit = true;
	}

	public bool CheckIsExit()
	{
		return IsExit;
	}

	public virtual UniTask MoveToTarget(FloroRanchUiItemBase uiItemBase)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask MoveToOriginalPosition()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayEatAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayBeEatAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlaySacrificeAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayFusionHideAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayFusionShowAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlayEvolveUpAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UniTask PlaySkillAnim()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void PlayVideo()
	{
	}
}
