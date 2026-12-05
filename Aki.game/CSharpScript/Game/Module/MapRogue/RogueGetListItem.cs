using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class RogueGetListItem : SliderItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncLoadUiResource_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueGetListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueGetListItem rogueGetListItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				rogueGetListItem.Data = MapRogueModel.Instance.ShiftGetItemData();
				if (rogueGetListItem.Data != null)
				{
					UniTask val2 = rogueGetListItem.Refresh(rogueGetListItem.Data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAsyncLoadUiResource_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IRogueGetListItemData data;

		public RogueGetListItem _003C_003E4__this;

		private void MoveNext()
		{
			RogueGetListItem rogueGetListItem = _003C_003E4__this;
			try
			{
				ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data.ItemId);
				if (itemConfigData != null)
				{
					rogueGetListItem.SetTextureShowUntilLoaded(itemConfigData.IconSmall, rogueGetListItem.GetTexture(0));
					string text = ((data.ChangeCount > 0) ? $"+{data.ChangeCount}" : data.ChangeCount.ToString());
					rogueGetListItem.GetText(1).SetText(text, true);
				}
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

	protected LevelSequencePlayer? LevelSequencePlayerInstance;

	protected IRogueGetListItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayerInstance = new LevelSequencePlayer(RootItem);
		LevelSequencePlayerInstance.BindSequenceCloseEvent(FinishSequenceEvent);
	}

	protected override void OnBeforeDestroy()
	{
		if (LevelSequencePlayerInstance != null)
		{
			LevelSequencePlayerInstance.Clear();
			LevelSequencePlayerInstance = null;
		}
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			FinishPlayStart();
		}
		else if (sequenceName == "Close")
		{
			FinishPlayEnd();
		}
	}

	protected override void PlayStart()
	{
		LevelSequencePlayerInstance.PlayLevelSequenceByName("Start");
	}

	public override void PlayEnd()
	{
		LevelSequencePlayerInstance.PlayLevelSequenceByName("Close");
	}

	protected override void OnActiveStatusChange(bool value)
	{
	}

	[AsyncStateMachine(typeof(_003CAsyncLoadUiResource_003Ed__9))]
	public override UniTask AsyncLoadUiResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncLoadUiResource_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncLoadUiResource_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__10))]
	public UniTask Refresh(IRogueGetListItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
