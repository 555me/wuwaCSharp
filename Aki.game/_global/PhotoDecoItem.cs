using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhotoDecoItem : GridProxyAbstract<PhotoDecoData>
{
	private enum EComponents
	{
		ToggleItem,
		ItemNormalState,
		ItemContent,
		SpriteIcon,
		TextureIcon,
		SpriteRedDot,
		ItemLockPanel,
		LangTextureIcon
	}

	private PhotoDecoData Data;

	private bool IsUnlock = true;

	public Action<int> OnDecoClick = (int gridIndex) =>
	{
	};

	private int LangTextureHandleId = -1;

	private readonly PhotoUnlockAnimPlayer UnlockAnimPlayer = new PhotoUnlockAnimPlayer();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUILangTexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(PhotoDecoData data, bool isSelected, int gridIndex)
	{
		Data = data;
		CancelLangTextureLoad();
		bool isDefault = data.IsDefault;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(isDefault);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!isDefault);
		}
		if (!isDefault)
		{
			RefreshIcon(data);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		IsUnlock = PhotoUnlockAnimPlayer.IsUnlockByItem(data.RelativeItem);
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(!IsUnlock);
		}
		SetToggleState(isSelected, fireEvent: false);
		UnlockAnimPlayer.TryPlay(RootItem, data.RelativeItem);
	}

	private void RefreshIcon(PhotoDecoData data)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(4);
		UUILangTexture langTexture = GetLangTexture(7);
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		if (data.DecoType == EPhotoDecorationSubTabType.Frame)
		{
			UUILangTexture val = langTexture;
			if (val != null)
			{
				val.SetLangTextureData((ULGUILangTextureData)null);
			}
			if (data.FrameConfig.HasValue)
			{
				PhotoFrame value = data.FrameConfig.Value;
				SetTextureByPath(value.Icon, texture);
			}
			return;
		}
		PhotoSticker value2 = data.StickerConfig.Value;
		if (!value2.IsMultilingual)
		{
			UUILangTexture val2 = langTexture;
			if (val2 != null)
			{
				val2.SetLangTextureData((ULGUILangTextureData)null);
			}
			SetTextureByPath(value2.Icon, texture);
			return;
		}
		LangTextureHandleId = ResourceSystem.Instance.LoadAsync<ULGUILangTextureData>(value2.LangIcon, (Action<ULGUILangTextureData, string>)((ULGUILangTextureData? langData, string path) =>
		{
			LangTextureHandleId = -1;
			if (langTexture != null && ((UnrealObject)langTexture).IsValid())
			{
				if (langData == null || !((UnrealObject)langData).IsValid())
				{
					Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "贴纸多语言图标数据加载失败", new ReadOnlySpan<(string, object)>(("路径", (object)path)));
				}
				else
				{
					langTexture.SetLangTextureData(langData);
				}
			}
		}), (EResourceLoadPriority)102, "js_undefined");
	}

	private void CancelLangTextureLoad()
	{
		if (LangTextureHandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LangTextureHandleId);
			LangTextureHandleId = -1;
		}
	}

	protected override void OnBeforeDestroy()
	{
		CancelLangTextureLoad();
		UnlockAnimPlayer.Clear();
	}

	private void SetToggleState(bool isSelect, bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), fireEvent, false, false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelect: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelect: false, fireEvent);
	}

	public override object GetKey(PhotoDecoData data, int displayIndex)
	{
		return data.Id;
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			return;
		}
		if (!IsUnlock)
		{
			SetToggleState(isSelect: false, fireEvent: false);
			if (Data.RelativeItem != 0)
			{
				ItemController.Instance.OpenItemTipsByItemId(Data.RelativeItem);
			}
		}
		else
		{
			OnDecoClick(GridIndex);
		}
	}
}
