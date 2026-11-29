using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryTipsTextItem : GridProxyAbstract<IHonamiStoryTipsBuffInfo>
{
	private enum ETxt
	{
		TitleText,
		DescText,
		TabItem,
		TxtRole,
		PanelTitle,
		RoleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryTipsTextItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryTipsTextItem honamiStoryTipsTextItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0104;
					}
					honamiStoryTipsTextItem.TagItem = new HonamiStoryWeaponTagItem();
					val2 = honamiStoryTipsTextItem.TagItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTipsTextItem.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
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
				honamiStoryTipsTextItem.RoleItem = new HonamiStoryTipsRoleItem();
				val2 = honamiStoryTipsTextItem.RoleItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryTipsTextItem.GetItem(5)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0104;
				IL_0104:
				val.GetResult();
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

	private HonamiStoryWeaponTagItem? TagItem;

	private HonamiStoryTipsRoleItem? RoleItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.HonamiStory
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(IHonamiStoryTipsBuffInfo info, bool isSelected, int gridIndex)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		int buffId = info.BuffId;
		int? roleId = info.RoleId;
		Nullable honamiStoryBuffTemp = HonamiStoryConfig.Instance.GetHonamiStoryBuffTemp(buffId);
		HonamiStoryBuffTemp value3;
		if (roleId.HasValue)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId.Value);
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			string roleName = instance.GetRoleName(value.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "HonamiStory_TipsCharacterEffect", new _003C_003Ez__ReadOnlySingleElementList<object>(roleName));
			UUIText? text = GetText(3);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			Nullable val = RoleModel.Instance?.GetCorrectMainRoleConfig(roleId.Value);
			int num;
			if (!val.HasValue)
			{
				num = roleId.Value;
			}
			else
			{
				MainRoleConfig value2 = val.Value;
				num = value2.Id;
			}
			int id = num;
			RoleItem.Refresh(id);
		}
		else
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIText? text3 = GetText(0);
			if (text3 != null)
			{
				value3 = honamiStoryBuffTemp.Value;
				text3.ShowTextNew(value3.Name);
			}
			if (info.TagId.HasValue)
			{
				TagItem?.SetUiActive(visibility: true);
				TagItem.Refresh(info.TagId.Value, isSelected: false, -1);
			}
			else
			{
				TagItem?.SetUiActive(visibility: false);
			}
		}
		bool skillDescMode = HonamiStoryModel.Instance.GetSkillDescMode();
		string text4;
		if (skillDescMode)
		{
			value3 = honamiStoryBuffTemp.Value;
			text4 = value3.DescSimple;
		}
		else
		{
			value3 = honamiStoryBuffTemp.Value;
			text4 = value3.Desc;
		}
		string textStringId = text4;
		string[] array;
		if (skillDescMode)
		{
			value3 = honamiStoryBuffTemp.Value;
			array = value3.DescSimpleArgs();
		}
		else
		{
			value3 = honamiStoryBuffTemp.Value;
			array = value3.DescArgs();
		}
		string[] array2 = array;
		if (array2 != null && array2.Length != 0)
		{
			object[] array3 = new object[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array3[i] = array2[i];
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, array3);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		}
	}
}
