public class FrozenEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected string LockName = "";

	protected int PanelQteId;

	protected int PanelQteHandleId;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		LockName = $"{ActiveHandleId}";
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			PanelQteId = int.Parse(extraEffectParameters_[0]);
		}
	}

	public override void OnCreated()
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		object obj;
		if (ownerBuffComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity = ownerBuffComponent.GetEntity();
			obj = ((entity != null) ? entity.CheckGetComponent<BaseFrozenComponent>() : null);
		}
		((BaseFrozenComponent)obj)?.LockFrozen(LockName);
		if (PanelQteId != 0)
		{
			PanelQteHandleId = PanelQteController.Instance.StartBuffQte(PanelQteId, BuffId, ActiveHandleId, OwnerBuffComponent?.GetEntity(), Buff.MessageId);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		object obj;
		if (ownerBuffComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity? entity = ownerBuffComponent.GetEntity();
			obj = ((entity != null) ? entity.CheckGetComponent<BaseFrozenComponent>() : null);
		}
		((BaseFrozenComponent)obj)?.UnlockFrozen(LockName);
		if (PanelQteId != 0 && PanelQteHandleId > 0)
		{
			PanelQteController.Instance.StopQte(PanelQteHandleId);
		}
	}

	public override string GetDebugEffectString()
	{
		return "冻结" + ((PanelQteId > 0) ? $"并播放QTE{PanelQteId}" : "");
	}
}
