using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;

public abstract class PhotographSetupBase : UiPanelBase, IPhotographSetupItem
{
	protected EPhotoSetupValueType SetupValueType;

	protected Nullable SetupConfig;

	protected bool IsInCurrentMode = true;

	public virtual void Initialize(EPhotoSetupValueType setupValueType)
	{
		SetupValueType = setupValueType;
		SetupConfig = PhotographConfig.Instance.GetPhotoSetupConfig(SetupValueType);
		Refresh();
	}

	public virtual void InitializeById(int setupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable photoSetupConfigById = PhotographConfig.Instance.GetPhotoSetupConfigById(setupId);
		if (photoSetupConfigById.HasValue)
		{
			PhotoSetup value = photoSetupConfigById.Value;
			SetupValueType = (EPhotoSetupValueType)value.ValueType;
			SetupConfig = photoSetupConfigById;
			Refresh();
		}
	}

	public abstract void Refresh();

	public void SetInCurrentMode(bool bInCurrentMode)
	{
		IsInCurrentMode = bInCurrentMode;
	}

	public virtual void SetEnable(bool bEnable)
	{
		SetActive(bEnable);
	}

	public virtual void SetLock(bool bLock)
	{
	}

	public virtual void SetSubItem(bool bSubItem)
	{
	}

	public void Destroy()
	{
		Destroy(null);
	}

	protected bool IsPhotoSetupRedDotVisible()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable setupConfig = ref SetupConfig;
		if (setupConfig.HasValue)
		{
			PhotoSetup val = setupConfig.GetValueOrDefault();
			if (val.IsShowRedDot)
			{
				ServerStorageSet obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)45) as ServerStorageSet;
				val = SetupConfig.Value;
				return !obj.Has(val.Id);
			}
		}
		return false;
	}

	protected void MarkPhotoSetupRedDotAsRead(Action onRead)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable setupConfig = ref SetupConfig;
		if (!setupConfig.HasValue)
		{
			return;
		}
		PhotoSetup val = setupConfig.GetValueOrDefault();
		if (val.IsShowRedDot)
		{
			ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)45) as ServerStorageSet;
			val = SetupConfig.Value;
			if (!serverStorageSet.Has(val.Id))
			{
				val = SetupConfig.Value;
				serverStorageSet.Add(val.Id);
				onRead();
				EventSystem.Instance.Emit(EEventName.RedDotPhotoSetup);
			}
		}
	}
}
