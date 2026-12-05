using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestArrowItem : GridProxyAbstract<SolarSchoolQuestArrowItemData>
{
	private class EComponents
	{
		public const int PnlRoot = 0;

		public const int TabLayout = 1;

		public const int PanelLine = 2;

		public const int TopLine = 3;

		public const int MiddleLine = 4;

		public const int BottomLine = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureNodeItemAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestArrowItem _003C_003E4__this;

		public string resourceId;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestArrowItem solarSchoolQuestArrowItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a0;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				}
				if (solarSchoolQuestArrowItem.NodeItem == null || !(solarSchoolQuestArrowItem.LoadedResourceId == resourceId))
				{
					if (solarSchoolQuestArrowItem.NodeItem != null)
					{
						val = solarSchoolQuestArrowItem.NodeItem.CloseMeAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnsureNodeItemAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_00a0;
					}
					goto IL_00af;
				}
				goto end_IL_000e;
				IL_00af:
				UUIVerticalLayout? verticalLayout = solarSchoolQuestArrowItem.GetVerticalLayout(1);
				UUIItem val3 = ((verticalLayout != null) ? ((ULGUIBehaviour)verticalLayout).RootUIComp.Get() : null);
				if (val3 != null)
				{
					SolarSchoolQuestNodeItemBase solarSchoolQuestNodeItemBase = ((resourceId == "UiItem_SolarSchoolMissionSmall") ? ((SolarSchoolQuestNodeItemBase)new SolarSchoolQuestSmallItem()) : ((SolarSchoolQuestNodeItemBase)new SolarSchoolQuestBigItem()));
					solarSchoolQuestNodeItemBase.SetClickCallback(solarSchoolQuestArrowItem.OnNodeClick);
					solarSchoolQuestArrowItem.NodeItem = solarSchoolQuestNodeItemBase;
					solarSchoolQuestArrowItem.AddChild(solarSchoolQuestNodeItemBase);
					solarSchoolQuestArrowItem.LoadedResourceId = resourceId;
					UniTask val4 = solarSchoolQuestNodeItemBase.CreateThenShowByResourceIdAsync(resourceId, val3);
					val2 = val4.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureNodeItemAsync_003Ed__25>(ref val2, ref this);
						return;
					}
					goto IL_017f;
				}
				goto end_IL_000e;
				IL_00a0:
				val.GetResult();
				solarSchoolQuestArrowItem.NodeItem = null;
				goto IL_00af;
				IL_017f:
				val2.GetResult();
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
	private struct _003CRefreshAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolQuestArrowItem _003C_003E4__this;

		public SolarSchoolQuestArrowItemData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolQuestArrowItem solarSchoolQuestArrowItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ba;
				}
				solarSchoolQuestArrowItem.StopAnimation();
				solarSchoolQuestArrowItem.QuestId = data.QuestId;
				Nullable quest = SolarSchoolConfig.Instance.GetQuest(data.QuestId);
				if (quest.HasValue)
				{
					SolarSchoolQuest value = quest.Value;
					UniTask val2 = solarSchoolQuestArrowItem.EnsureNodeItemAsync(solarSchoolQuestArrowItem.GetNodeResourceId(value.ShowType));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00ba;
				}
				goto end_IL_000e;
				IL_00ba:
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

	private const string QuestBigResourceId = "UiItem_SolarSchoolMissionBig";

	private const string QuestSmallResourceId = "UiItem_SolarSchoolMissionSmall";

	private SolarSchoolQuestNodeItemBase? NodeItem;

	private string LoadedResourceId = string.Empty;

	private int QuestId;

	private SolarSchoolQuestLinePlayer? Lines;

	private SolarSchoolQuestLinePlan LinePlan;

	public Action<int>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Lines = new SolarSchoolQuestLinePlayer(RootItem, GetItem(2), GetItem(3), GetItem(4), GetItem(5));
	}

	protected override void OnBeforeDestroy()
	{
		Lines?.Clear();
		Lines = null;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__15))]
	public override UniTask RefreshAsync(SolarSchoolQuestArrowItemData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override object GetKey(SolarSchoolQuestArrowItemData data, int displayIndex)
	{
		return data.QuestId;
	}

	public UUIItem? GetLocateItem()
	{
		return NodeItem?.GetRootItem();
	}

	public bool PreparePresentation(SolarSchoolQuestPresentationState state, SolarSchoolQuestLinePlan linePlan)
	{
		LinePlan = linePlan;
		Lines.Hide();
		if (NodeItem == null)
		{
			return false;
		}
		NodeItem.PreparePresentation(state);
		return true;
	}

	public UniTask PlayExistingLinesAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return Lines.PlayAsync(LinePlan.Existing);
	}

	public UniTask PlayAppearingLinesAsync()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return Lines.PlayAsync(LinePlan.Existing | LinePlan.Appearing);
	}

	public UniTask PlayNodeAppearAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return NodeItem.PlayAppearAsync();
	}

	public UniTask PlayNodeUnlockAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return NodeItem.PlayUnlockAsync();
	}

	public void StopAnimation()
	{
		NodeItem?.StopAnimation();
		Lines?.Stop();
	}

	public void RefreshNode()
	{
		if (QuestId != 0)
		{
			NodeItem?.RefreshByQuest(QuestId);
		}
	}

	[AsyncStateMachine(typeof(_003CEnsureNodeItemAsync_003Ed__25))]
	private UniTask EnsureNodeItemAsync(string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureNodeItemAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureNodeItemAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private string GetNodeResourceId(int showType)
	{
		if (showType != 1)
		{
			return "UiItem_SolarSchoolMissionBig";
		}
		return "UiItem_SolarSchoolMissionSmall";
	}

	private void OnNodeClick(int questId)
	{
		ClickCallback?.Invoke(questId);
	}
}
