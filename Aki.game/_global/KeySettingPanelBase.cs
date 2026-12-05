using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;

public class KeySettingPanelBase : UiPanelBase
{
	private readonly EKeySettingExclusiveType ExclusiveType;

	public KeySettingPanelBase(EKeySettingExclusiveType exclusiveType = EKeySettingExclusiveType.None)
	{
		ExclusiveType = exclusiveType;
	}

	protected override void OnStartImplement()
	{
		KeySettingViewModel.InitData(ExclusiveType);
		KeySettingViewModel.OnViewStart();
		KeySettingViewModel.AddOnWaitKeySettingDelegate(DelegateOnWaitKeySetting);
		KeySettingViewModel.AddOnBeforeBeginEditKeyDelegate(DelegateOnBeforeBeginEditKey);
		KeySettingViewModel.AddOnBeginEditKeyDelegate(DelegateOnBeginEditKey);
		KeySettingViewModel.AddOnFinishEditKeyDelegate(DelegateOnFinishEditKey);
		KeySettingViewModel.AddOnKeySelectedDelegate(DelegateOnKeySelected);
		KeySettingViewModel.AddOnKeyChangeDelegate(DelegateOnKeyChange);
		KeySettingViewModel.AddOnKeyHoverDelegate(DelegateOnKeyHover);
		KeySettingViewModel.AddOnKeyUnHoverDelegate(DelegateOnKeyUnHover);
	}

	protected override void OnBeforeDestroyImplement()
	{
		KeySettingViewModel.RemoveOnWaitKeySettingDelegate(DelegateOnWaitKeySetting);
		KeySettingViewModel.RemoveOnBeforeBeginEditKeyDelegate(DelegateOnBeforeBeginEditKey);
		KeySettingViewModel.RemoveOnBeginEditKeyDelegate(DelegateOnBeginEditKey);
		KeySettingViewModel.RemoveOnFinishEditKeyDelegate(DelegateOnFinishEditKey);
		KeySettingViewModel.RemoveOnKeySelectedDelegate(DelegateOnKeySelected);
		KeySettingViewModel.RemoveOnKeyChangeDelegate(DelegateOnKeyChange);
		KeySettingViewModel.RemoveOnKeyHoverDelegate(DelegateOnKeyHover);
		KeySettingViewModel.RemoveOnKeyUnHoverDelegate(DelegateOnKeyUnHover);
		KeySettingViewModel.OnViewDestroy();
	}

	protected virtual void OnWaitKeySetting()
	{
	}

	protected virtual void OnBeforeBeginEditKey()
	{
	}

	protected virtual void OnBeginEditKey()
	{
	}

	protected virtual void OnFinishEditKey()
	{
	}

	protected virtual void OnKeyChange(KeySettingRowData data, EInputControllerType type)
	{
	}

	protected virtual void OnKeySelected(KeySettingRowData? data)
	{
	}

	protected virtual void OnKeyHover(KeySettingRowData? data)
	{
	}

	protected virtual void OnKeyUnHover(KeySettingRowData? data)
	{
	}

	private void DelegateOnWaitKeySetting(KeySettingRowData data, IKeySettingItem item)
	{
		OnWaitKeySetting();
	}

	private void DelegateOnBeforeBeginEditKey()
	{
		OnBeforeBeginEditKey();
	}

	private void DelegateOnBeginEditKey()
	{
		OnBeginEditKey();
	}

	private void DelegateOnFinishEditKey()
	{
		OnFinishEditKey();
	}

	private void DelegateOnKeyChange(KeySettingRowData data, EInputControllerType type)
	{
		OnKeyChange(data, type);
	}

	private void DelegateOnKeySelected(KeySettingRowData? data)
	{
		OnKeySelected(data);
	}

	private void DelegateOnKeyHover(KeySettingRowData? data)
	{
		OnKeyHover(data);
	}

	private void DelegateOnKeyUnHover(KeySettingRowData? data)
	{
		OnKeyUnHover(data);
	}
}
