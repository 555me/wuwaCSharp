using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoShareBtnItem : GridProxyAbstract<EChannelShare>
{
	private enum EChildType
	{
		Icon,
		Button
	}

	private int ChannelShareId;

	private UUISpriteTransition? Transition;

	private double LastClickTime;

	private Action<EChannelShare, int>? ClickCallback;

	private int ShareGap = 1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickShare)) };
	}

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		ShareGap = CommonConfig.Instance.GetShareGap() ?? 1;
		UActorComponent componentByClass = ((UActorComponent)GetSprite(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
		Transition = (UUISpriteTransition?)(object)((componentByClass is UUISpriteTransition) ? componentByClass : null);
	}

	private void OnClickShare()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime - LastClickTime < (double)ShareGap)
		{
			ScrollingTipsController.Instance.ShowTipsById("CannotShare");
			return;
		}
		LastClickTime = serverTime;
		int channelShareId = ChannelShareId;
		Nullable config = ConfigSharePlatformById.GetConfig(channelShareId, true);
		if (config.HasValue)
		{
			SharePlatform value = config.Value;
			int shareId = value.ShareId;
			ClickCallback?.Invoke((EChannelShare)shareId, channelShareId);
		}
	}

	public void SetClickCallBack(Action<EChannelShare, int> callback)
	{
		ClickCallback = callback;
	}

	public override void Refresh(EChannelShare data, bool isSelected, int gridIndex)
	{
		Update((int)data);
		RefreshPanel();
	}

	public void Update(int channelShareId)
	{
		ChannelShareId = channelShareId;
	}

	public void RefreshPanel()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSharePlatformById.GetConfig(ChannelShareId, true);
		if (!config.HasValue)
		{
			return;
		}
		SharePlatform value = config.Value;
		SetSpriteByPath(value.Icon, GetSprite(0), setSize: false, null, (bool result) =>
		{
			UUISpriteTransition? transition = Transition;
			if (transition != null)
			{
				transition.SetAllTransitionSprite(((UUISpriteBase)GetSprite(0)).GetSprite());
			}
		});
	}

	protected override void OnBeforeDestroy()
	{
		Transition = null;
	}
}
