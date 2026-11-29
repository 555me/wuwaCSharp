using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameBadgeCollectItem : SyncGridProxyAbstract<DiceGameBadgeCollectData>
{
	private enum EComponents
	{
		Toggle,
		IconTexture,
		NameText,
		LevelFrameTexture
	}

	private DiceGameBadgeCollectData Data;

	private LevelSequencePlayer? UnlockPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleChanged));
		BtnBindInfo = list2;
	}

	private void OnToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			Data.OnSelect?.Invoke(Data.Id);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnlockPlayer?.Clear();
		UnlockPlayer = null;
	}

	private void PlayUnlockAnim(DiceGameBadgeCollectData data)
	{
		if (!data.Unlocked || data.ActivityId <= 0 || !DiceGameModel.Instance.TryTakeCollectUnlockAnim(data.ActivityId, data.Id))
		{
			return;
		}
		UUIItem rootItem = GetRootItem();
		if (rootItem != null)
		{
			if (UnlockPlayer == null)
			{
				UnlockPlayer = new LevelSequencePlayer(rootItem);
			}
			UnlockPlayer.PlayLevelSequenceByName("Unlock", blockClick: true);
		}
	}

	public override void Refresh(DiceGameBadgeCollectData data)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		string nameKey = data.NameKey;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), nameKey);
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		string itemIcon = DiceGamePresentationConfig.GetItemIcon(data.Id, data.Level);
		bool flag = !string.IsNullOrEmpty(itemIcon);
		UUITexture texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		if (texture2 != null)
		{
			bool num = flag && !data.Unlocked;
			Nullable val = ((UUIItem)texture2).changeColor;
			((UUIItem)texture2).SetChangeColor(num, ref val);
		}
		EToggleState val2 = (EToggleState)0;
		if (data.IsSelected)
		{
			val2 = (EToggleState)1;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val2, false, false, false);
		}
		if (flag)
		{
			SetTextureShowUntilLoaded(itemIcon, texture2);
		}
		PlayUnlockAnim(data);
	}

	public override void Clear()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Data = default;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(false, ref val);
		}
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(false);
		}
		UUITexture? texture2 = GetTexture(3);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
	}
}
