using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Roguelike;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;

public class RoguelikeDungeonViewModel : InstanceDungeonViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRoguelikeBtnPanel_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeDungeonViewModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeDungeonViewModel roguelikeDungeonViewModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (roguelikeDungeonViewModel.RoguelikeBtnPanel == null)
				{
					roguelikeDungeonViewModel.RoguelikeBtnPanel = new RoguelikeInstanceBtnPanel();
					UniTask val2 = roguelikeDungeonViewModel.RoguelikeBtnPanel.CreateByResourceIdAsync("UiItem_InstanceDungeon_RoguelikePanel", roguelikeDungeonViewModel.View.GetRewardPanelItem());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRoguelikeBtnPanel_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				roguelikeDungeonViewModel.RoguelikeBtnPanel.BindRedDot();
				roguelikeDungeonViewModel.View.AddChild(roguelikeDungeonViewModel.RoguelikeBtnPanel);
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
	private struct _003COnBeforeStartAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeDungeonViewModel _003C_003E4__this;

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
			RoguelikeDungeonViewModel roguelikeDungeonViewModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roguelikeDungeonViewModel.CreateRoguelikeBtnPanel();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__1>(ref val2, ref this);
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

	private RoguelikeInstanceBtnPanel? RoguelikeBtnPanel;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__1))]
	public override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRoguelikeBtnPanel_003Ed__2))]
	private UniTask CreateRoguelikeBtnPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoguelikeBtnPanel_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoguelikeBtnPanel_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override (InstanceDetectionDynamicData[], int) GetDiyInstanceDetectionDynamicData(int currentSeriesId, int currentInstanceId)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		List<InstanceDetectionDynamicData> list = new List<InstanceDetectionDynamicData>();
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return (list.ToArray(), num);
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
		if (!rogueSeasonConfigById.HasValue)
		{
			return (list.ToArray(), num);
		}
		bool flag = false;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			RogueSeason value = rogueSeasonConfigById.Value;
			if (num3 >= value.InstanceDungeonListLength)
			{
				break;
			}
			value = rogueSeasonConfigById.Value;
			DicIntIntArray value2 = value.InstanceDungeonList(num2).Value;
			int key = value2.Key;
			Nullable value3 = value2.Value;
			InstanceDetectionDynamicData instanceDetectionDynamicData = new InstanceDetectionDynamicData();
			instanceDetectionDynamicData.InstanceGirdId = key;
			instanceDetectionDynamicData.IsSelect = false;
			instanceDetectionDynamicData.IsShow = true;
			instanceDetectionDynamicData.ExtraType = EInstanceDetectionExtraType.TextOnly;
			instanceDetectionDynamicData.ExtraText = GetInstanceDungeonTypeNameByKey(rogueSeasonConfigById.Value, key) ?? "";
			list.Add(instanceDetectionDynamicData);
			if (!flag)
			{
				num++;
			}
			IntArray value4 = value3.Value;
			int[] arrayIntArray = value4.GetArrayIntArray();
			foreach (int num4 in arrayIntArray)
			{
				InstanceDetectionDynamicData instanceDetectionDynamicData2 = new InstanceDetectionDynamicData();
				instanceDetectionDynamicData2.InstanceGirdId = num4;
				instanceDetectionDynamicData2.IsSelect = num4 == currentInstanceId;
				instanceDetectionDynamicData2.IsShow = true;
				list.Add(instanceDetectionDynamicData2);
				if (instanceDetectionDynamicData2.IsSelect)
				{
					flag = true;
				}
				if (!flag)
				{
					num++;
				}
			}
			num2++;
		}
		return (list.ToArray(), num);
	}

	public override void OnBeforeDestroy()
	{
		RoguelikeBtnPanel?.UnBindRedDot();
	}

	private static string? GetInstanceDungeonTypeNameByKey(RogueSeason season, int typeId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < season.InstanceDungeonTypeNameLength; i++)
		{
			Nullable val = season.InstanceDungeonTypeName(i);
			if (val.HasValue)
			{
				DicIntString val2 = val.GetValueOrDefault();
				if (val2.Key == typeId)
				{
					val2 = val.Value;
					return val2.Value;
				}
			}
		}
		return null;
	}

	protected override InstanceDungeonEntranceViewSelectData? OnGetDefaultSelectData()
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		RogueSeasonData val = ActivityRogueController.Instance.GetCurrentActivityData()?.SeasonData;
		if (val == null)
		{
			return null;
		}
		Nullable rogueSeasonConfigById = RoguelikeConfig.Instance.GetRogueSeasonConfigById(val.SeasonId);
		if (!rogueSeasonConfigById.HasValue)
		{
			return null;
		}
		int num = 0;
		bool flag = true;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			RogueSeason value = rogueSeasonConfigById.Value;
			if (num3 >= value.InstanceDungeonListLength)
			{
				break;
			}
			value = rogueSeasonConfigById.Value;
			DicIntIntArray value2 = value.InstanceDungeonList(num2).Value;
			IntArray value3 = value2.Value.Value;
			int[] array = value3.ArrayInt();
			int[] array2 = array;
			foreach (int instanceId in array2)
			{
				if (!ExchangeRewardModel.Instance.IsFinishInstance(instanceId))
				{
					flag = false;
					break;
				}
			}
			num = array[^1];
			num2++;
		}
		if (!flag)
		{
			return null;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(num);
		InstanceDungeonEntranceViewSelectData instanceDungeonEntranceViewSelectData = new InstanceDungeonEntranceViewSelectData
		{
			InstanceId = num
		};
		InstanceDungeon value4 = config.Value;
		instanceDungeonEntranceViewSelectData.SeriesId = value4.Title;
		return instanceDungeonEntranceViewSelectData;
	}
}
