using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomExtension : ISlotExtension
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAttach_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomExtension _003C_003E4__this;

		public ISlotMountPoint mount;

		public int position;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomExtension phantomExtension = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				if (TowerDefenseController.Instance.CheckInUiFlow())
				{
					phantomExtension.Mount = mount;
					UUIItem rootItem = mount.GetRootItem();
					AActor panelRoleItemOwner = mount.GetPanelRoleItemOwner();
					if (rootItem != null)
					{
						phantomExtension.PhantomComponent = new PhantomPanel(rootItem);
						UniTask val2 = phantomExtension.PhantomComponent.CreateThenShowByActorAsync(panelRoleItemOwner);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAttach_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_010e;
					}
					Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, $"[PhantomExtension.OnAttach] RootItem missing position={position}, skip", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_010e:
				val.GetResult();
				phantomExtension.PhantomComponent.SetRelativeUiActive(active: true);
				EventSystem.Instance.Add(EEventName.TowerDefensePhantomChanged, (Action)phantomExtension.OnPhantomChanged);
				EventSystem.Instance.Emit(EEventName.TowerDefenseOnShowPhantomInFormation);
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

	private ISlotMountPoint? Mount;

	private PhantomPanel? PhantomComponent;

	[AsyncStateMachine(typeof(_003COnAttach_003Ed__2))]
	public UniTask OnAttach(ISlotMountPoint mount, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnAttach_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mount = mount;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAttach_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnDetach()
	{
		if (PhantomComponent != null)
		{
			EventSystem.Instance.Remove(EEventName.TowerDefensePhantomChanged, (Action)OnPhantomChanged);
			PhantomComponent = null;
			Mount = null;
		}
	}

	public void OnRefresh(IRoleSlotDisplayData data)
	{
		if (PhantomComponent != null && Mount != null)
		{
			int? slotPlayerId = ((data.PlayerId > 0) ? new int?(data.PlayerId) : ((int?)null));
			int num = Mount.GetProvider().ResolveSafePlayerId(slotPlayerId);
			int configId = data.ConfigId;
			PhantomComponent.PlayerId = num;
			PhantomComponent.RoleCfgId = configId;
			string text = TowerDefenseController.Instance.BuildTeamPhantomIconData(num, configId);
			PhantomComponent.SetIcon(text, TowerDefenseController.Instance.CheckIsSelf(num));
			int num2 = Mount.GetProvider().ResolveSafePlayerId(null);
			PhantomComponent.SetRedDotActive(num2 == num && text == null);
		}
	}

	public UUIItem[]? QueryGuideItem(string[] configParams)
	{
		if (PhantomComponent == null || Mount == null)
		{
			return null;
		}
		if (configParams.Length == 0 || !configParams[0].Contains("FirstSelf"))
		{
			return null;
		}
		if (configParams.Length < 2)
		{
			return null;
		}
		UUIItem[] guideUiItemAndUiItemForShowEx = PhantomComponent.GetGuideUiItemAndUiItemForShowEx(configParams);
		if (guideUiItemAndUiItemForShowEx == null)
		{
			return null;
		}
		if (configParams[1] == "G")
		{
			UUIItem chooseButtonRoot = Mount.GetChooseButtonRoot();
			if (chooseButtonRoot != null)
			{
				guideUiItemAndUiItemForShowEx[1] = chooseButtonRoot;
			}
		}
		return guideUiItemAndUiItemForShowEx;
	}

	private void OnPhantomChanged()
	{
		if (PhantomComponent != null && Mount != null)
		{
			int playerId = PhantomComponent.PlayerId;
			int roleCfgId = PhantomComponent.RoleCfgId;
			string text = TowerDefenseController.Instance.BuildTeamPhantomIconData(playerId, roleCfgId);
			PhantomComponent.SetIcon(text, TowerDefenseController.Instance.CheckIsSelf(playerId));
			int num = Mount.GetProvider().ResolveSafePlayerId(null);
			PhantomComponent.SetRedDotActive(num == playerId && text == null);
		}
	}
}
