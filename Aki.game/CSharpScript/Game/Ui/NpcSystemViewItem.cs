using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class NpcSystemViewItem : CommonPopViewBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int TitleBgTexture = 1;

		public const int TitleTexture = 2;

		public const int TitleSymbolSprite = 3;

		public const int ContentItem = 4;

		public const int CaptionItem = 5;

		public const int BtnMask = 6;

		public const int PnlTop = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetCostItemList_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NpcSystemViewItem _003C_003E4__this;

		public int[] itemConfigList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NpcSystemViewItem npcSystemViewItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0078;
				}
				if (npcSystemViewItem.PopupCaptionItem != null)
				{
					UniTask val2 = npcSystemViewItem.PopupCaptionItem.SetCurrencyItemList(itemConfigList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCostItemList_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0078;
				}
				goto end_IL_000e;
				IL_0078:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private PopupCaptionItem? PopupCaptionItem;

	private Nullable NpcSystemBackgroundConfig;

	public override UUIItem GetAttachParent()
	{
		return GetItem(4);
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickMaskButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		PopupCaptionItem = new PopupCaptionItem(GetItem(5));
		string commonPopBgKey = ViewInfo.CommonPopBgKey;
		Nullable npcSystemBackgroundByViewName = UiCommonConfig.Instance.GetNpcSystemBackgroundByViewName(commonPopBgKey);
		if (!npcSystemBackgroundByViewName.HasValue)
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)37, "u.Ui表现表中配置了通用背景面板(CommonPopBg)为5，但是t.通用背景-Npc系统界面通用背景中没有配置对应界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)commonPopBgKey)));
			return;
		}
		NpcSystemBackgroundConfig = npcSystemBackgroundByViewName;
		NpcSystemBackground value = npcSystemBackgroundByViewName.Value;
		string title = value.Title;
		value = npcSystemBackgroundByViewName.Value;
		string titleTexturePath = value.TitleTexturePath;
		value = npcSystemBackgroundByViewName.Value;
		string titleBgTexturePath = value.TitleBgTexturePath;
		value = npcSystemBackgroundByViewName.Value;
		string titleSymbolColor = value.TitleSymbolColor;
		value = npcSystemBackgroundByViewName.Value;
		string captionTitle = value.CaptionTitle;
		value = npcSystemBackgroundByViewName.Value;
		string captionTitleSpritePath = value.CaptionTitleSpritePath;
		value = npcSystemBackgroundByViewName.Value;
		int[] costItemListArray = value.GetCostItemListArray();
		bool flag = !StringUtils.IsEmpty(title);
		bool flag2 = !StringUtils.IsEmpty(titleTexturePath);
		bool flag3 = !StringUtils.IsEmpty(titleBgTexturePath);
		bool flag4 = !StringUtils.IsEmpty(titleSymbolColor);
		bool flag5 = !StringUtils.IsEmpty(captionTitle);
		bool flag6 = !StringUtils.IsEmpty(captionTitleSpritePath);
		bool flag7 = costItemListArray != null && costItemListArray.Length != 0;
		SetTitleVisible(flag);
		if (flag)
		{
			value = npcSystemBackgroundByViewName.Value;
			SetTitleText(value.Title);
		}
		SetTitleTextureVisible(flag2);
		if (flag2)
		{
			SetTitleTexture(titleTexturePath);
		}
		SetTitleBackgroundTextureVisible(flag3);
		if (flag3)
		{
			SetTitleBackgroundTexture(titleBgTexturePath);
		}
		SetTitleSymbolVisible(flag4);
		if (flag4)
		{
			SetTitleSymbolColor(titleSymbolColor);
		}
		SetCaptionTitleVisible(flag5);
		if (flag5)
		{
			SetCaptionTitleText(captionTitle);
		}
		SetCaptionTitleIconVisible(flag6);
		if (flag6)
		{
			SetCaptionTitleSprite(captionTitleSpritePath);
		}
		SetCurrencyItemVisible(flag7);
		if (flag7 && costItemListArray != null)
		{
			SetCostItemList(costItemListArray);
		}
		value = npcSystemBackgroundByViewName.Value;
		SetHelpButtonVisible(value.IsHelpButtonVisible);
		PopupCaptionItem.SetHelpCallBack(OnClickedHelpButton);
		PopupCaptionItem.SetCloseCallBack(OnClickedCloseButton);
	}

	protected override void OnBeforeDestroy()
	{
		NpcSystemBackgroundConfig = null;
		PopupCaptionItem = null;
	}

	private void OnClickedHelpButton()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (NpcSystemBackgroundConfig.HasValue)
		{
			NpcSystemBackground value = NpcSystemBackgroundConfig.Value;
			int helpGroupId = value.HelpGroupId;
			HelpController.Instance.OpenHelpById(helpGroupId);
		}
	}

	private void OnClickedCloseButton()
	{
		Log instance = Log.Instance;
		(string, object) reference = ("viewName", ViewInfo?.Name);
		instance.Info((ELogModule)84, (ELogAuthor)37, "[CloseCookRootView]当点击关闭按钮时", new ReadOnlySpan<(string, object)>(in reference));
		if (ViewInfo != null)
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		}
	}

	public override void SetTitleVisible(bool bVisible)
	{
		((UUIItem)GetText(0)).SetUIActive(bVisible);
	}

	public override void SetTitleText(string titleTextId)
	{
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, titleTextId);
	}

	public void SetTitleTextureVisible(bool bVisible)
	{
		((UUIItem)GetTexture(2)).SetUIActive(bVisible);
	}

	public void SetTitleTexture(string texturePath)
	{
		UUITexture titleTexture = GetTexture(2);
		((UUIItem)titleTexture).SetUIActive(false);
		SetTextureByPath(texturePath, titleTexture, null, (bool _) =>
		{
			((UUIItem)titleTexture).SetUIActive(true);
		});
	}

	public void SetTitleBackgroundTextureVisible(bool bVisible)
	{
		((UUIItem)GetTexture(1)).SetUIActive(bVisible);
	}

	public void SetTitleBackgroundTexture(string texturePath)
	{
		UUITexture titleBgTexture = GetTexture(1);
		((UUIItem)titleBgTexture).SetUIActive(false);
		SetTextureByPath(texturePath, titleBgTexture, null, (bool _) =>
		{
			((UUIItem)titleBgTexture).SetUIActive(true);
		});
	}

	public void SetTitleSymbolVisible(bool bVisible)
	{
		((UUIItem)GetSprite(3)).SetUIActive(bVisible);
	}

	public void SetTitleSymbolColor(string hexColor)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(3)).SetColor(FColor.FromHex(hexColor));
	}

	public void SetCaptionTitleText(string titleTextId)
	{
		PopupCaptionItem?.SetTitleLocalText(titleTextId);
	}

	public void SetCaptionTitleVisible(bool bVisible)
	{
		PopupCaptionItem?.SetTitleTextActive(bVisible);
	}

	public void SetCurrencyItemVisible(bool bVisible)
	{
		PopupCaptionItem?.SetCurrencyItemVisible(bVisible);
	}

	public void SetCaptionTitleSprite(string spriteTexture)
	{
		PopupCaptionItem?.SetTitleIcon(spriteTexture);
	}

	public void SetCaptionTitleIconVisible(bool bVisible)
	{
		PopupCaptionItem?.SetTitleIconVisible(bVisible);
	}

	[AsyncStateMachine(typeof(_003CSetCostItemList_003Ed__22))]
	public UniTask SetCostItemList(int[] itemConfigList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCostItemList_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemConfigList = itemConfigList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCostItemList_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHelpButtonVisible(bool bVisible)
	{
		PopupCaptionItem?.SetHelpBtnActive(bVisible);
	}

	public override void SetTexBgVisible(bool bVisible)
	{
		GetItem(7).SetUIActive(bVisible);
	}
}
