using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoExtension : ISlotExtension
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAttach_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISlotMountPoint mount;

		public DangoExtension _003C_003E4__this;

		public int position;

		private AActor _003ClikeItemOwner_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoExtension dangoExtension = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b5;
				}
				UniTask val2;
				if (mount.GetProvider().IsCurrentDungeonDangoAbyss())
				{
					dangoExtension.Mount = mount;
					dangoExtension.Position = position;
					AActor roleItemOwner = mount.GetRoleItemOwner();
					_003ClikeItemOwner_003E5__2 = mount.GetLikeItemOwner();
					if (_003ClikeItemOwner_003E5__2 != null)
					{
						dangoExtension.DangoComponent = new DangoExtensionPanel();
						val2 = dangoExtension.DangoComponent.CreateThenShowByActorAsync(roleItemOwner);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAttach_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_012f;
					}
					Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, $"[DangoExtension.OnAttach] LikeItemOwner missing position={position}, skip", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_012f:
				val.GetResult();
				dangoExtension.DangoComponent.SetRelativeUiActive(active: true);
				dangoExtension.LikeItem = new DangoLikeItem();
				val2 = dangoExtension.LikeItem.CreateThenShowByActorAsync(_003ClikeItemOwner_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAttach_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_01b5;
				IL_01b5:
				val.GetResult();
				dangoExtension.LikeItem.SetActive(visibility: false);
				EventSystem.Instance.Add<IReadOnlyDictionary<int, int[]>>(EEventName.RefreshFormationDango, dangoExtension.OnSelectDango);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ClikeItemOwner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ClikeItemOwner_003E5__2 = null;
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

	private int Position;

	private DangoExtensionPanel? DangoComponent;

	private DangoLikeItem? LikeItem;

	private int CurrentConfigId;

	private int? CurrentSlotPlayerId;

	[AsyncStateMachine(typeof(_003COnAttach_003Ed__6))]
	public UniTask OnAttach(ISlotMountPoint mount, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COnAttach_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mount = mount;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAttach_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnDetach()
	{
		if (DangoComponent != null)
		{
			EventSystem.Instance.Remove(EEventName.RefreshFormationDango, (Delegate)new Action<IReadOnlyDictionary<int, int[]>>(OnSelectDango));
			DangoComponent = null;
			LikeItem = null;
			Mount = null;
		}
	}

	public void OnRefresh(IRoleSlotDisplayData data)
	{
		if (DangoComponent != null && Mount != null)
		{
			CurrentConfigId = data.ConfigId;
			CurrentSlotPlayerId = ((data.PlayerId > 0) ? new int?(data.PlayerId) : ((int?)null));
			int playerId = Mount.GetProvider().ResolveSafePlayerId(CurrentSlotPlayerId);
			DangoComponent.Refresh(Position, data.ConfigId, playerId);
			if (Mount.GetProvider().IsDangoInMatch())
			{
				LikeItem?.SetActive(visibility: true);
				LikeItem?.Refresh(playerId);
			}
		}
	}

	public UUIItem[]? QueryGuideItem(string[] configParams)
	{
		if (DangoComponent == null)
		{
			return null;
		}
		if (configParams.Length == 0 || !configParams[0].Contains("FirstDangoSlot"))
		{
			return null;
		}
		return DangoComponent.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private void OnSelectDango(IReadOnlyDictionary<int, int[]> data)
	{
		if (Mount == null || DangoComponent == null)
		{
			return;
		}
		int num = Mount.GetProvider().ResolveSafePlayerId(CurrentSlotPlayerId);
		if (data.TryGetValue(num, out int[] value) && Array.IndexOf(value, CurrentConfigId) != -1)
		{
			DangoComponent.Refresh(Position, CurrentConfigId, num);
			if (Mount.GetProvider().IsDangoInMatch())
			{
				LikeItem?.SetActive(visibility: true);
				LikeItem?.Refresh(num);
			}
		}
	}
}
