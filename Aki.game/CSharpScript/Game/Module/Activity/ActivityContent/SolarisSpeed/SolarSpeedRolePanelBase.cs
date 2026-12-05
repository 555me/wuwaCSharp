using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public abstract class SolarSpeedRolePanelBase : GridProxyAbstract<ISolarSpeedRolePanelData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSpeedRolePanelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSpeedRolePanelBase solarSpeedRolePanelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSpeedRolePanelBase.RoleItem = new SolarSpeedRoleIconPanel();
					UniTask val = solarSpeedRolePanelBase.RoleItem.CreateThenShowByActorAsync(((UActorComponent)solarSpeedRolePanelBase.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	protected ISolarSpeedRolePanelData? DataCache;

	protected SolarSpeedRoleIconPanel RoleItem;

	protected void HandleOnClickFunction()
	{
		ISolarSpeedRolePanelData? dataCache = DataCache;
		if (dataCache != null)
		{
			_ = dataCache.PlayerId;
			if (true)
			{
				ActivitySolarSpeedController.Instance.HandleClickPlayerInResultView(DataCache.PlayerId);
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(5, typeof(UUIText)),
			(4, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUITexture)),
			(9, typeof(UUINiagara)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(HandleOnClickFunction)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetMedalTexture(string? path)
	{
		UUITexture texture = GetTexture(8);
		if (path != null && !StringUtils.IsBlank(path))
		{
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(path, texture);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
		}
	}

	public override void Refresh(ISolarSpeedRolePanelData data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		DataCache = data;
		RoleItem.Refresh(data.IconData);
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(data.IsAddButtonAvailable);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FColor color = FColor.FromHex(data.MedalColorHex);
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(color);
		}
		FColor color2 = FColor.FromHex(data.FxColorHex);
		UUINiagara? uiNiagara = GetUiNiagara(9);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetColor(color2);
		}
		SetTextureByPath(data.BgPath, GetTexture(1));
		SetMedalTexture(data.MedalTexturePath);
		TrySetSpriteByPath(data.PlayerIndexIconPath, GetSprite(3), setSize: false);
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(data.NameText, true);
		}
		OnRefresh(data);
	}

	public void RefreshAddFriendByPlayerIdExternal(int playerId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ISolarSpeedRolePanelData dataCache = DataCache;
		if (dataCache != null && playerId == dataCache.PlayerId && dataCache.IsAddButtonAvailable)
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIButtonComponent? button = GetButton(7);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
		}
	}

	protected void SetFriendItemState(bool isShow)
	{
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	protected virtual void OnRefresh(ISolarSpeedRolePanelData data)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(5), data.DescTextId);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(4), data.TitleTextId);
	}
}
