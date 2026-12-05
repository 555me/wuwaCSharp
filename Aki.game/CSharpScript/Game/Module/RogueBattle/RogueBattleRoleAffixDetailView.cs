using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleAffixDetailView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleRoleAffixDetailView _003C_003E4__this;

		private IRogueBattleRoleAffixDetailOpenParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Expected Obj, but got Unknown
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleRoleAffixDetailView CS_0024_003C_003E8__locals12 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals12.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals12.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals12.CloseMe();
					});
					CS_0024_003C_003E8__locals12.AffixLayout = new GenericLayout<RogueBattleRoleAffixDetailToggle, int>((UUILayoutBase)(object)CS_0024_003C_003E8__locals12.GetHorizontalLayout(4), CS_0024_003C_003E8__locals12.CreateItem);
					_003Cparam_003E5__2 = (IRogueBattleRoleAffixDetailOpenParam)CS_0024_003C_003E8__locals12.OpenParam;
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						CS_0024_003C_003E8__locals12.CaptionItem.CreateThenShowByActorAsync((AActor)(AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals12.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals12.AffixLayout.RefreshByDataAsync(_003Cparam_003E5__2.AffixIds)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals12.AffixLayout.SelectGridProxy(_003Cparam_003E5__2.Index);
				CS_0024_003C_003E8__locals12.RefreshDetail();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<RogueBattleRoleAffixDetailToggle, int>? AffixLayout;

	public RogueBattleRoleAffixDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIHorizontalLayout)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickBtnRolePreview)) };
	}

	private void OnClickBtnRolePreview()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		int roleId = ((IRogueBattleRoleAffixDetailOpenParam)OpenParam).RoleId;
		if (roleId > 100000)
		{
			RoleController instance = RoleController.Instance;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = roleId;
			instance.OpenRoleMainView(ERoleAgentType.Preview, 0, list, EUiTabViewName.RoleSkillTabView);
			return;
		}
		Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(roleId);
		if (rogueResBondRole.HasValue)
		{
			RoleController instance2 = RoleController.Instance;
			int index = 1;
			List<int> list2 = new List<int>(index);
			CollectionsMarshal.SetCount(list2, index);
			Span<int> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			ref int reference = ref span[num];
			RogueResBondRole value = rogueResBondRole.Value;
			reference = value.TrialRoleId;
			instance2.OpenRoleMainView(ERoleAgentType.Preview, 0, list2, EUiTabViewName.RoleSkillTabView);
		}
	}

	private void OnSelectAffix(int index)
	{
		AffixLayout?.SelectGridProxy(index);
		RefreshDetail();
	}

	private RogueBattleRoleAffixDetailToggle CreateItem()
	{
		return new RogueBattleRoleAffixDetailToggle
		{
			OnSelectCallback = OnSelectAffix
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshDetail()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int selectedGridIndex = AffixLayout.GetSelectedGridIndex();
		if (selectedGridIndex >= 0)
		{
			int id = ((IRogueBattleRoleAffixDetailOpenParam)OpenParam).AffixIds[selectedGridIndex];
			Nullable rogueResCharacterBuff = RogueBattleConfig.Instance.GetRogueResCharacterBuff(id);
			if (rogueResCharacterBuff.HasValue)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text = GetText(2);
				RogueResCharacterBuff value = rogueResCharacterBuff.Value;
				instance.SetLocalTextNew(text, value.AffixTitle);
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(3);
				value = rogueResCharacterBuff.Value;
				string affixDesc = value.AffixDesc;
				value = rogueResCharacterBuff.Value;
				instance2.SetLocalTextNew(text2, affixDesc, value.AffixDescParam());
				value = rogueResCharacterBuff.Value;
				SetSpriteByPath(value.AffixIcon, GetSprite(1), setSize: false);
			}
		}
	}
}
