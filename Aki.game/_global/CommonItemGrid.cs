using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonItemGrid : GridProxyAbstract<TItem>
{
	private enum EChildComponentType
	{
		ToggleClick,
		PanelItem,
		PanelEmpty,
		TextureIcon,
		SpriteQuality,
		PanelLock,
		TextureRole,
		SpriteRoleBg,
		TextLevel,
		PanelLevel,
		TextCount,
		TextureMask,
		PanelCount,
		ReceivedItem
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public UniTaskCompletionSource texturePromise;

		public CommonItemGrid _003C_003E4__this;

		public UniTaskCompletionSource spritePromise;

		internal void _003CUpdateViewAsync_003Eb__0(bool _)
		{
			texturePromise.TrySetResult();
			UUITexture? texture = _003C_003E4__this.GetTexture(3);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
		}

		internal void _003CUpdateViewAsync_003Eb__1(bool _)
		{
			spritePromise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshItemAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonItemGrid _003C_003E4__this;

		public int itemConfigId;

		public int itemCount;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonItemGrid commonItemGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					commonItemGrid.ItemConfigId = itemConfigId;
					UniTask val = commonItemGrid.UpdateViewAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshItemAsync_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				commonItemGrid.SetCount(itemCount);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateViewAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonItemGrid _003C_003E4__this;

		private _003C_003Ec__DisplayClass26_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected Obj, but got Unknown
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonItemGrid commonItemGrid = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask task;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_017f;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass26_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.texturePromise = new UniTaskCompletionSource();
					((UUIItem)commonItemGrid.GetTexture(3)).SetUIActive(false);
					commonItemGrid.SetItemIcon(commonItemGrid.GetTexture(3), commonItemGrid.ItemConfigId, commonItemGrid.BelongViewName, (bool _) =>
					{
						_003C_003E8__1.texturePromise.TrySetResult();
						UUITexture? texture = _003C_003E8__1._003C_003E4__this.GetTexture(3);
						if (texture != null)
						{
							((UUIItem)texture).SetUIActive(true);
						}
					});
					task = _003C_003E8__1.texturePromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewAsync_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				_003C_003E8__1.spritePromise = new UniTaskCompletionSource();
				commonItemGrid.SetItemQualityIcon(commonItemGrid.GetSprite(4), commonItemGrid.ItemConfigId, commonItemGrid.BelongViewName, (EQualityIconType)0, (bool _) =>
				{
					_003C_003E8__1.spritePromise.TrySetResult();
				});
				task = _003C_003E8__1.spritePromise.Task;
				val = task.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateViewAsync_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_017f;
				IL_017f:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private int ItemConfigId;

	private EUiViewName? BelongViewName;

	private Action<int> ClickCallback = (int itemConfigId) =>
	{
		ItemController.Instance.OpenItemTipsByItemId(itemConfigId);
	};

	public CommonItemGrid(AActor? commonItemActor = null)
	{
		if (commonItemActor != null)
		{
			CreateThenShowByActor(commonItemActor);
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(ToggleClick)) };
	}

	protected override void OnStart()
	{
		InitView();
		EventSystem.Instance.Add<int, int>(EEventName.CloseItemTips, OnCloseItemTips);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.CloseItemTips, (Delegate)new Action<int, int>(OnCloseItemTips));
	}

	private void OnCloseItemTips(int itemId, int i)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (itemId == ItemConfigId)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (ClickCallback != null && (int)state == 1)
		{
			ClickCallback(ItemConfigId);
		}
	}

	private void InitView()
	{
		SetEmpty(value: false);
		SetLock(value: false);
		SetRoleHead();
		SetLevel();
	}

	private void UpdateView()
	{
		SetItemIcon(GetTexture(3), ItemConfigId, BelongViewName);
		SetItemQualityIcon(GetSprite(4), ItemConfigId, BelongViewName, (EQualityIconType)0);
	}

	public override void Refresh(TItem data, bool isSelect, int gridIndex)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		RefreshItem(itemData.ItemId, count);
	}

	public void SetQualityActive(bool isShow)
	{
		((UUIItem)GetSprite(4)).SetUIActive(isShow);
	}

	public void SetBelongViewName(EUiViewName viewName)
	{
		BelongViewName = viewName;
	}

	public void RefreshItem(int itemConfigId, int itemCount = 0)
	{
		ItemConfigId = itemConfigId;
		UpdateView();
		SetCount(itemCount);
	}

	public void BindClickCallback(Action<int> clickCallback)
	{
		ClickCallback = clickCallback;
	}

	private void SetCount(int count = 0)
	{
		if (count == 0)
		{
			GetItem(12).SetUIActive(false);
			return;
		}
		LguiUtil.Instance.SetLocalText(GetText(10), "ShowCount", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
		GetItem(12).SetUIActive(true);
	}

	public void SetRoleHead(string? texturePath = null)
	{
		UUITexture texture = GetTexture(6);
		UUISprite sprite = GetSprite(7);
		if (!StringUtils.IsEmpty(texturePath))
		{
			((UUIItem)texture).SetUIActive(true);
			((UUIItem)sprite).SetUIActive(true);
			SetTextureByPath(texturePath, texture);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	private void SetLevel(int level = 0)
	{
		if (level == 0)
		{
			GetItem(9).SetUIActive(false);
			return;
		}
		GetText(8).SetText(level.ToString("F0"), true);
		GetItem(9).SetUIActive(true);
	}

	public void SetMask(bool value)
	{
		((UUIItem)GetTexture(11)).SetUIActive(value);
	}

	public void SetEmpty(bool value)
	{
		GetItem(2).SetUIActive(value);
		GetItem(1).SetUIActive(!value);
	}

	public void SetLock(bool value)
	{
		GetItem(5).SetUIActive(value);
	}

	public void SetReceived(bool value)
	{
		GetItem(13).SetUIActive(value);
	}

	public void SetCountTextVisible(bool value)
	{
		GetItem(12).SetUIActive(value);
	}

	[AsyncStateMachine(typeof(_003CRefreshItemAsync_003Ed__25))]
	public UniTask RefreshItemAsync(int itemConfigId, int itemCount = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshItemAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemConfigId = itemConfigId;
		obj.itemCount = itemCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshItemAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateViewAsync_003Ed__26))]
	private UniTask UpdateViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateViewAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateViewAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
