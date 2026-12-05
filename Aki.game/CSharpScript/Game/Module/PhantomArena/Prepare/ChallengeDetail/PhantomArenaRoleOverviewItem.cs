using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.ChallengeDetail;

public class PhantomArenaRoleOverviewItem : UiPanelBase
{
	private static class EComponents
	{
		public const int ItemButton = 0;

		public const int RoleItem = 1;

		public const int RoleTexture = 2;

		public const int NameText = 3;

		public const int ElementItem = 4;

		public const int EmptyItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaRoleOverviewItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaRoleOverviewItem phantomArenaRoleOverviewItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomArenaRoleOverviewItem.SequencePlayer = new LevelSequencePlayer(phantomArenaRoleOverviewItem.RootItem);
					phantomArenaRoleOverviewItem.ElementItem = new CardElementItem();
					UniTask val = phantomArenaRoleOverviewItem.ElementItem.CreateThenShowByActorAsync(((UActorComponent)phantomArenaRoleOverviewItem.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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

	protected IPhantomArenaRoleOverviewItemData Data;

	public Action OnRoleOverviewItemClick;

	private CardElementItem ElementItem;

	protected LevelSequencePlayer SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnItemButtonClick)) };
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

	public void Refresh(IPhantomArenaRoleOverviewItemData data)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (data.CardRoleId <= 0)
		{
			GetItem(5).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			return;
		}
		GetItem(5).SetUIActive(false);
		GetItem(1).SetUIActive(true);
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(data.CardRoleId);
		int roleConfigId = phantomBattleCardRole.RoleConfigId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId);
		if (roleConfig.HasValue)
		{
			SetTextureByPath(phantomBattleCardRole.RolePreviewTexture, GetTexture(2));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			RoleInfo value = roleConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			CardElementItem elementItem = ElementItem;
			if (elementItem != null)
			{
				value = roleConfig.Value;
				elementItem.RefreshElement((ECardElement)value.ElementId);
			}
		}
	}

	public void PlaySelectAnim()
	{
		SequencePlayer?.PlayLevelSequenceByName("In");
	}

	private void OnItemButtonClick()
	{
		OnRoleOverviewItemClick?.Invoke();
	}
}
