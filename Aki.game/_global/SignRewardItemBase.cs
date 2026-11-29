using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SignRewardItemBase : UiPanelBase
{
	protected int Index;

	protected bool CanGetReward;

	public Action<int>? OnClickToGet;

	public virtual void RefreshByData(OneItemConfig data, SignState state, int index)
	{
	}

	protected string GetRewardStateTextId(SignState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)state switch
		{
			0 => "NeedSign", 
			1 => "CanGetReward", 
			2 => "CollectActivity_state_recived", 
			_ => "NeedSign", 
		};
	}

	protected void OnClickToggle(EToggleState toggleState)
	{
		OnClickToGet?.Invoke(Index);
	}

	protected void OnClickButton()
	{
		OnClickToGet?.Invoke(Index);
	}

	protected override void OnBeforeDestroyImplement()
	{
		OnClickToGet = null;
	}
}
