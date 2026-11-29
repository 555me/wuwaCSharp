using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionAssembleMainRoleHeadItem : UiPanelBase
{
	private enum EComponent
	{
		TexRoverIcon,
		ElementTexture,
		SprBg
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionAssembleMainRoleHeadItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionAssembleMainRoleHeadItem visionAssembleMainRoleHeadItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = visionAssembleMainRoleHeadItem.CreateByActorAsync(((UActorComponent)visionAssembleMainRoleHeadItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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

	private readonly UUIItem? SourceItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite))
		};
	}

	public VisionAssembleMainRoleHeadItem(UUIItem? uiItem = null)
	{
		SourceItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(int visionId)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int? phantomEquipOnRoleId = PhantomBattleModel.Instance.GetPhantomEquipOnRoleId(visionId);
		if (!phantomEquipOnRoleId.HasValue)
		{
			SetActive(visibility: false);
			return;
		}
		bool bgSprite = PhantomBattleModel.Instance.CheckPhantomIsMain(visionId);
		SetIconTex(phantomEquipOnRoleId.Value);
		SetBgSprite(bgSprite);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(phantomEquipOnRoleId.Value);
		if (roleConfig.HasValue)
		{
			SetRoleElement(roleConfig.Value);
		}
		SetActive(visibility: true);
	}

	private void SetIconTex(int roleId)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		UUITexture roleHeadTexture = GetTexture(0);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById == null)
		{
			UUITexture val = roleHeadTexture;
			if (val != null)
			{
				((UUIItem)val).SetUIActive(false);
			}
			return;
		}
		int roleSkinId = roleDataById.GetRoleSkinId();
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId);
		object obj;
		if (!roleSkinConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			obj = valueOrDefault.Card;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			UUITexture val2 = roleHeadTexture;
			if (val2 != null)
			{
				((UUIItem)val2).SetUIActive(false);
			}
			return;
		}
		UUITexture val3 = roleHeadTexture;
		if (val3 != null)
		{
			((UUIItem)val3).SetUIActive(false);
		}
		SetRoleSkinIcon(text, roleHeadTexture, roleSkinId, null, (bool success) =>
		{
			UUITexture val4 = roleHeadTexture;
			if (val4 != null)
			{
				((UUIItem)val4).SetUIActive(success);
			}
		});
	}

	private void SetRoleElement(RoleInfo roleConfig)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(roleConfig.ElementId);
		if (!elementInfo.HasValue)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		ElementInfo value = elementInfo.Value;
		string itemTexture = value.ItemTexture;
		if (string.IsNullOrEmpty(itemTexture))
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			return;
		}
		SetTextureByPath(itemTexture, texture);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}

	private void SetBgSprite(bool ifMain)
	{
		string path = ((!ifMain) ? UiResourceConfig.Instance.GetResourcePath("SP_ItemRoverElementFrameBNor") : UiResourceConfig.Instance.GetResourcePath("SP_ItemRoverElementFrameBSel"));
		SetSpriteByPath(path, GetSprite(2), setSize: false);
	}
}
