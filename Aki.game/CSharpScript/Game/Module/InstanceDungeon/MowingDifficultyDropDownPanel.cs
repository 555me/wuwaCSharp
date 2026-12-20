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

namespace CSharpScript.Game.Module.InstanceDungeon;

public class MowingDifficultyDropDownPanel : UiPanelBase
{
	private static class EDropDownPanelComponents
	{
		public const int TxtTitle = 0;

		public const int PanelTitle = 1;

		public const int DropdownItem = 2;

		public const int TxtTips = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateDropDownCom_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingDifficultyDropDownPanel _003C_003E4__this;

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
			MowingDifficultyDropDownPanel mowingDifficultyDropDownPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mowingDifficultyDropDownPanel.DifficultyDropDown = new CommonDropDown<TakeWeedsDifficulty, TakeWeedsDifficulty>(mowingDifficultyDropDownPanel.GetItem(2), mowingDifficultyDropDownPanel.OnCreateDropDownItem, mowingDifficultyDropDownPanel.OnCreateDropDownTitle);
					mowingDifficultyDropDownPanel.DifficultyDropDown.SetOnSelectCall(mowingDifficultyDropDownPanel.OnSelectDifficulty);
					UniTask val = mowingDifficultyDropDownPanel.DifficultyDropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateDropDownCom_003Ed__6>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MowingDifficultyDropDownPanel _003C_003E4__this;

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
			MowingDifficultyDropDownPanel mowingDifficultyDropDownPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mowingDifficultyDropDownPanel.CreateDropDownCom();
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

	private CommonDropDown<TakeWeedsDifficulty, TakeWeedsDifficulty>? DifficultyDropDown;

	private int? InstanceId;

	private Nullable LevelData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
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

	[AsyncStateMachine(typeof(_003CCreateDropDownCom_003Ed__6))]
	private UniTask CreateDropDownCom()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateDropDownCom_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateDropDownCom_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
	}

	private DropDownItem OnCreateDropDownItem(UUIItem item, TakeWeedsDifficulty data)
	{
		return new DropDownItem(item);
	}

	private DropDownTitle OnCreateDropDownTitle(UUIItem item)
	{
		return new DropDownTitle(item);
	}

	private IReadOnlyList<TakeWeedsDifficulty> GetDifficultyDataList()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigKillMonstersScoresByInstanceID.GetConfig(InstanceId.Value, true);
		if (config.HasValue)
		{
			KillMonstersScores value = config.Value;
			if (value.DifficultyOptionsLength != 0)
			{
				List<TakeWeedsDifficulty> list = new List<TakeWeedsDifficulty>();
				value = config.Value;
				Span<int> difficultyOptionsBytes = value.GetDifficultyOptionsBytes();
				for (int i = 0; i < difficultyOptionsBytes.Length; i++)
				{
					Nullable config2 = ConfigTakeWeedsDifficultyById.GetConfig(difficultyOptionsBytes[i], true);
					if (config2.HasValue)
					{
						list.Add(config2.Value);
					}
				}
				return list;
			}
		}
		return Array.Empty<TakeWeedsDifficulty>();
	}

	private TakeWeedsDifficulty GetDropDownItemData(TakeWeedsDifficulty data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return data;
	}

	public void RefreshByInstanceId(int id)
	{
		InstanceId = id;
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
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
		TakeWeedsDifficulty val = data;
		if (mowingActivityData == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "当前没有割草活动数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!LevelData.HasValue)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)38, "当前没有割草活动副本数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TakeWeedsDifficulty value = ConfigTakeWeedsDifficultyById.GetConfig(val.Id, true).Value;
		string item = value.RecommendedLevel.ToString();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "RecommendLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		ActivityMowingController.Instance.RequestSetDifficultyAll(mowingActivityData.Id, val.Id);
	}
}
