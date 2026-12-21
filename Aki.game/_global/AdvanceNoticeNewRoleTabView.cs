using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.AdvanceNotice;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class AdvanceNoticeNewRoleTabView : AdvanceNoticeTabViewBase
{
	private enum EComponentDefine
	{
		BgTexture,
		TitleDescText,
		NameText,
		ContentText,
		DetailItem,
		GetWayTitleText,
		GetWayDescText,
		ContentTexture,
		ShadowTexture,
		PurpleEffectNiagara,
		GoldEffectNiagara,
		PnlContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeNewRoleTabView _003C_003E4__this;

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
			AdvanceNoticeNewRoleTabView advanceNoticeNewRoleTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					advanceNoticeNewRoleTabView.DetailItem = new AdvanceNoticeNewRoleDetailItem();
					UniTask val = advanceNoticeNewRoleTabView.DetailItem.CreateThenShowByActorAsync(((UActorComponent)advanceNoticeNewRoleTabView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AdvanceNoticeNewRoleTabView _003C_003E4__this;

		public int id;

		public string path;

		public int type;

		private AdvanceNoticeItemView _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AdvanceNoticeNewRoleTabView advanceNoticeNewRoleTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014e;
				}
				advanceNoticeNewRoleTabView.CurrentItemId = id;
				advanceNoticeNewRoleTabView.CurrentItem?.Hide();
				advanceNoticeNewRoleTabView.CurrentItem = null;
				if (!StringUtils.IsBlank(path))
				{
					if (!advanceNoticeNewRoleTabView.AdvanceNoticeItemViewMap.TryGetValue(id, out _003Citem_003E5__2))
					{
						UniTask val2;
						switch ((EAdvanceNoticeNewRoleSubTabType)type)
						{
						default:
							goto end_IL_000e;
						case EAdvanceNoticeNewRoleSubTabType.Role:
							_003Citem_003E5__2 = new AdvanceNoticeRoleItemView();
							goto IL_00cb;
						case EAdvanceNoticeNewRoleSubTabType.Weapon:
							{
								_003Citem_003E5__2 = new AdvanceNoticeItemView();
								goto IL_00cb;
							}
							IL_00cb:
							advanceNoticeNewRoleTabView.AdvanceNoticeItemViewMap[id] = _003Citem_003E5__2;
							val2 = _003Citem_003E5__2.CreateByPathAsync(path, advanceNoticeNewRoleTabView.GetItem(11));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowItem_003Ed__9>(ref val, ref this);
								return;
							}
							break;
						}
						goto IL_014e;
					}
					if (!_003Citem_003E5__2.IsCreateOrCreating && !_003Citem_003E5__2.IsStarting)
					{
						_003Citem_003E5__2.Show();
						advanceNoticeNewRoleTabView.CurrentItem = _003Citem_003E5__2;
					}
				}
				goto end_IL_000e;
				IL_014e:
				val.GetResult();
				if (advanceNoticeNewRoleTabView.CurrentItemId == id)
				{
					_003Citem_003E5__2.Show();
					advanceNoticeNewRoleTabView.CurrentItem = _003Citem_003E5__2;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private AdvanceNoticeNewRoleDetailItem? DetailItem;

	private readonly Dictionary<int, AdvanceNoticeItemView> AdvanceNoticeItemViewMap = new Dictionary<int, AdvanceNoticeItemView>();

	private AdvanceNoticeItemView? CurrentItem;

	private int CurrentItemId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUINiagara)),
			(10, typeof(UUINiagara)),
			(11, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshView()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		int currentSubTabId = ViewModel.CurrentSubTabId;
		AdvertisingTabCharacter advertisingTabCharacterById = AdvanceNoticeConfig.Instance.GetAdvertisingTabCharacterById(currentSubTabId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), advertisingTabCharacterById.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(5), advertisingTabCharacterById.GetWayTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), advertisingTabCharacterById.GetWayDescription);
		UUITexture texture = GetTexture(0);
		UUITexture texture2 = GetTexture(7);
		UUITexture texture3 = GetTexture(8);
		UUINiagara uiNiagara = GetUiNiagara(9);
		UUINiagara uiNiagara2 = GetUiNiagara(10);
		string empty = string.Empty;
		if (advertisingTabCharacterById.Type == 1)
		{
			((UUIItem)texture2).SetUIActive(false);
			((UUIItem)texture3).SetUIActive(false);
			((UUIItem)texture).SetUIActive(true);
			((UUIItem)uiNiagara).SetUIActive(false);
			((UUIItem)uiNiagara2).SetUIActive(false);
			CheckToSetTextureByPath(advertisingTabCharacterById.MainBgPic, texture);
			empty = advertisingTabCharacterById.SpinePrefabResource;
		}
		else
		{
			((UUIItem)texture2).SetUIActive(true);
			((UUIItem)texture3).SetUIActive(true);
			((UUIItem)texture).SetUIActive(true);
			CheckToSetTextureByPath(advertisingTabCharacterById.MainPic, texture2);
			CheckToSetTextureByPath(advertisingTabCharacterById.MainBgPic, texture);
			CheckToSetTextureByPath(advertisingTabCharacterById.MainPic, texture3);
			int qualityId = advertisingTabCharacterById.QualityId;
			((UUIItem)uiNiagara).SetUIActive(qualityId == 4);
			((UUIItem)uiNiagara2).SetUIActive(qualityId == 5);
			empty = advertisingTabCharacterById.WeaponPrefabPath;
		}
		DetailItem.Refresh(currentSubTabId);
		UniTaskExtensions.Forget(ShowItem(currentSubTabId, advertisingTabCharacterById.Type, empty));
	}

	private void CheckToSetTextureByPath(string texturePath, UUITexture textureComp)
	{
		if (!StringUtils.IsBlank(texturePath))
		{
			SetTextureByPath(texturePath, textureComp);
		}
	}

	[AsyncStateMachine(typeof(_003CShowItem_003Ed__9))]
	private UniTask ShowItem(int id, int type, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.type = type;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		CurrentItemId = 0;
		CurrentItem = null;
		foreach (AdvanceNoticeItemView value in AdvanceNoticeItemViewMap.Values)
		{
			value.Destroy();
		}
		AdvanceNoticeItemViewMap.Clear();
	}
}
