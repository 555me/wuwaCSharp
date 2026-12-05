using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressMainSubViewBase : UiPanelBase
{
	protected TRegressOnPassRecallBaseCallback? PassRecallBaseCallBack;

	protected UiSequencePlayer? SequencePlayer;

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem rootItem = GetRootItem();
		SequencePlayer = new UiSequencePlayer(rootItem);
	}

	public void BindPassRecallBaseCallBack(TRegressOnPassRecallBaseCallback callBack)
	{
		PassRecallBaseCallBack = callBack;
	}

	public void UnBindPassRecallBaseCallBack()
	{
		PassRecallBaseCallBack = null;
	}

	protected void InvokePassRecallBaseCallBack(RegressBase config, EActivityMainSubViewNewType subViewType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PassRecallBaseCallBack?.Invoke(config, subViewType);
	}

	public void Update(int subTabIndex = 0)
	{
		OnUpdate(subTabIndex);
	}

	protected virtual void OnUpdate(int subTabIndex)
	{
	}

	protected override void OnBeforeShow()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		SequencePlayer.StopSequenceByKey("Start");
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		SequencePlayer.PlaySequenceAsync("Start", stopPromise);
	}

	public virtual void OnParentShow()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		SequencePlayer.StopSequenceByKey("Start");
		CustomPromise<bool> stopPromise = new CustomPromise<bool>();
		SequencePlayer.PlaySequenceAsync("Start", stopPromise);
	}
}
