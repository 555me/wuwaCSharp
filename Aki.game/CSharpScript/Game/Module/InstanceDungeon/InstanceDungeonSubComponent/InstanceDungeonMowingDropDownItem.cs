using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonMowingDropDownItem : UiPanelBase
{
	private enum EChildType
	{
		DropdownItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDropDownCom_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonMowingDropDownItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonMowingDropDownItem instanceDungeonMowingDropDownItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					instanceDungeonMowingDropDownItem.DifficultyDropDown = new CommonDropDown<TakeWeedsDifficulty, TakeWeedsDifficulty>(instanceDungeonMowingDropDownItem.GetItem(0), instanceDungeonMowingDropDownItem.OnCreateDropDownItem, instanceDungeonMowingDropDownItem.OnCreateDropDownTitle);
					instanceDungeonMowingDropDownItem.DifficultyDropDown.SetOnSelectCall(instanceDungeonMowingDropDownItem.OnSelectDifficulty);
					UniTask val = instanceDungeonMowingDropDownItem.DifficultyDropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDropDownCom_003Ed__8>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonMowingDropDownItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonMowingDropDownItem instanceDungeonMowingDropDownItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonMowingDropDownItem.CreateDropDownCom();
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

	private InstanceDungeonMowingDropDownItemData? ItemDataHandle;

	private int? InstanceId;

	private readonly TakeWeedsDifficulty[] EmptyArray = Array.Empty<TakeWeedsDifficulty>();

	private CommonDropDown<TakeWeedsDifficulty, TakeWeedsDifficulty>? DifficultyDropDown;

	private Nullable LevelData;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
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

	[AsyncStateMachine(typeof(_003CCreateDropDownCom_003Ed__8))]
	private UniTask CreateDropDownCom()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDropDownCom_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDropDownCom_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		AddChild(DifficultyDropDown);
		if (ItemDataHandle != null)
		{
			RefreshItem(ItemDataHandle.InstanceId);
		}
	}

	private DropDownItem OnCreateDropDownItem(UUIItem item, TakeWeedsDifficulty data)
	{
		return new DropDownItem(item);
	}

	private DropDownTitle OnCreateDropDownTitle(UUIItem item)
	{
		return new DropDownTitle(item);
	}

	private TakeWeedsDifficulty[] GetDifficultyDataList()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigKillMonstersScoresByInstanceID.GetConfig(InstanceId.Value, true);
		if (config.HasValue)
		{
			KillMonstersScores value = config.Value;
			if (value.DifficultyOptionsLength != 0)
			{
				List<TakeWeedsDifficulty> list = new List<TakeWeedsDifficulty>();
				value = config.Value;
				int[] array = value.DifficultyOptions();
				for (int i = 0; i < array.Length; i++)
				{
					Nullable config2 = ConfigTakeWeedsDifficultyById.GetConfig(array[i], true);
					if (config2.HasValue)
					{
						list.Add(config2.Value);
					}
				}
				return list.ToArray();
			}
		}
		return EmptyArray;
	}

	private TakeWeedsDifficulty GetDropDownItemData(TakeWeedsDifficulty data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return data;
	}

	public void RefreshItem(int instanceId)
	{
		if (InAsyncLoading())
		{
			ItemDataHandle = new InstanceDungeonMowingDropDownItemData
			{
				InstanceId = instanceId
			};
			return;
		}
		InstanceId = instanceId;
		LevelData = ConfigKillMonstersScoresByInstanceID.GetConfig(InstanceId.Value, true);
		ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
		if (mowingActivityData == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "当前没有割草活动数据", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DifficultyDropDown?.InitScroll(GetDifficultyDataList(), GetDropDownItemData, mowingActivityData.GetLevelDiffIndex(InstanceId.Value));
		}
	}

	private void OnSelectDifficulty(int index, TakeWeedsDifficulty data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
		TakeWeedsDifficulty val = data;
		if (mowingActivityData == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "当前没有割草活动数据", default(ReadOnlySpan<(string, object)>));
		}
		else if (!LevelData.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "当前没有割草活动副本数据", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ActivityMowingController.Instance.RequestSetDifficultyAll(mowingActivityData.Id, val.Id);
		}
	}
}
