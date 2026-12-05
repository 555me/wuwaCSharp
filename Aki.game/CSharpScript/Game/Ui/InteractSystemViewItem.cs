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

public class InteractSystemViewItem : CommonPopViewBase
{
	private class EChildType
	{
		public const int TitleSprite = 0;

		public const int TitleText = 1;

		public const int ContentSprite = 2;

		public const int CaptionItem = 3;

		public const int ContentItem = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetCostItemList_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InteractSystemViewItem _003C_003E4__this;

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
			InteractSystemViewItem interactSystemViewItem = _003C_003E4__this;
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
				if (interactSystemViewItem.PopupCaptionItem != null)
				{
					UniTask val2 = interactSystemViewItem.PopupCaptionItem.SetCurrencyItemList(itemConfigList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSetCostItemList_003Ed__19>(ref val, ref this);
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

	private Nullable InteractBackgroundConfig;

	public override UUIItem GetAttachParent()
	{
		return GetItem(4);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		PopupCaptionItem = new PopupCaptionItem(GetItem(3));
		string commonPopBgKey = ViewInfo.CommonPopBgKey;
		Nullable interactBackgroundByViewName = UiCommonConfig.Instance.GetInteractBackgroundByViewName(commonPopBgKey);
		if (!interactBackgroundByViewName.HasValue)
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)37, "u.Ui表现表中配置了通用背景面板(CommonPopBg)为5，但是t.通用背景-Npc系统界面通用背景中没有配置对应界面", new ReadOnlySpan<(string, object)>(("ViewName", (object)commonPopBgKey)));
			return;
		}
		InteractBackgroundConfig = interactBackgroundByViewName;
		InteractBackGround value = InteractBackgroundConfig.Value;
		string title = value.Title;
		value = InteractBackgroundConfig.Value;
		string titleSpritePath = value.TitleSpritePath;
		value = InteractBackgroundConfig.Value;
		string contentSpritePath = value.ContentSpritePath;
		value = InteractBackgroundConfig.Value;
		int[] costItemListArray = value.GetCostItemListArray();
		bool flag = !StringUtils.IsEmpty(title);
		bool flag2 = !StringUtils.IsEmpty(titleSpritePath);
		bool flag3 = !StringUtils.IsEmpty(contentSpritePath);
		bool flag4 = costItemListArray != null && costItemListArray.Length != 0;
		SetTitleVisible(flag);
		if (flag)
		{
			SetTitleText(title);
		}
		SetTitleSpriteVisible(flag2);
		if (flag2)
		{
			SetTitleSprite(titleSpritePath);
		}
		SetContentSpriteVisible(flag3);
		if (flag3)
		{
			SetContentSprite(contentSpritePath);
		}
		SetCurrencyItemVisible(flag4);
		if (flag4)
		{
			SetCostItemList(costItemListArray);
		}
		value = InteractBackgroundConfig.Value;
		SetHelpButtonVisible(value.IsHelpButtonVisible);
		PopupCaptionItem.SetHelpCallBack(OnClickedHelpButton);
		PopupCaptionItem.SetCloseCallBack(OnClickedCloseButton);
		PopupCaptionItem.SetTitleTextActive(value: false);
		PopupCaptionItem.SetTitleIconVisible(bVisible: false);
	}

	protected override void OnBeforeDestroy()
	{
		InteractBackgroundConfig = null;
		PopupCaptionItem = null;
	}

	private void OnClickedHelpButton()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (InteractBackgroundConfig.HasValue)
		{
			InteractBackGround value = InteractBackgroundConfig.Value;
			int helpGroupId = value.HelpGroupId;
			HelpController.Instance.OpenHelpById(helpGroupId);
		}
	}

	private void OnClickedCloseButton()
	{
		Log.Instance.Info((ELogModule)84, (ELogAuthor)37, "[CloseCookRootView]当点击关闭按钮时", new ReadOnlySpan<(string, object)>(("viewName", (object)ViewInfo.Name)));
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	public override void SetTitleVisible(bool bVisible)
	{
		((UUIItem)GetText(1)).SetUIActive(bVisible);
	}

	public override void SetTitleText(string titleTextId)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, titleTextId);
	}

	public void SetTitleSpriteVisible(bool bVisible)
	{
		((UUIItem)GetSprite(0)).SetUIActive(bVisible);
	}

	public void SetTitleSprite(string spritePath)
	{
		UUISprite titleSprite = GetSprite(0);
		((UUIItem)titleSprite).SetUIActive(false);
		SetSpriteByPath(spritePath, titleSprite, setSize: false, null, (bool arg) =>
		{
			((UUIItem)titleSprite).SetUIActive(true);
		});
	}

	public void SetContentSpriteVisible(bool bVisible)
	{
		((UUIItem)GetSprite(2)).SetUIActive(bVisible);
	}

	public void SetContentSprite(string spritePath)
	{
		UUISprite contentSprite = GetSprite(2);
		((UUIItem)contentSprite).SetUIActive(false);
		SetSpriteByPath(spritePath, contentSprite, setSize: false, null, (bool arg) =>
		{
			((UUIItem)contentSprite).SetUIActive(true);
		});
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

	[AsyncStateMachine(typeof(_003CSetCostItemList_003Ed__19))]
	public UniTask SetCostItemList(int[] itemConfigList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSetCostItemList_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemConfigList = itemConfigList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetCostItemList_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetHelpButtonVisible(bool bVisible)
	{
		PopupCaptionItem?.SetHelpBtnActive(bVisible);
	}
}
