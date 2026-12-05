using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrRoadNetworkMapPanel : UiPanelBase
{
	private class EChildType
	{
		public const int MarkItem1 = 0;

		public const int MarkItem2 = 1;

		public const int MarkItem3 = 2;

		public const int MarkItem4 = 3;

		public const int MarkItem5 = 4;

		public const int MarkItem6 = 5;

		public const int MarkItem7 = 6;

		public const int MarkItem8 = 7;

		public const int MarkItem9 = 8;

		public const int ObservatoryMarkItem = 9;

		public const int TextureLine1 = 10;

		public const int TextureLine2 = 11;

		public const int TextureLine3 = 12;

		public const int TextureLine4 = 13;

		public const int TextureLine5 = 14;

		public const int TextureLine6 = 15;

		public const int TextureLine7 = 16;

		public const int TextureLine8 = 17;

		public const int MarkItem10 = 18;

		public const int MarkItem11 = 19;

		public const int TextureLine9 = 20;

		public const int TextureLine10 = 21;

		public const int TextureLine11 = 22;

		public const int TextureLineDashedSweep1 = 23;

		public const int TextureLineDashedSweep2 = 24;

		public const int TextureLineDashedSweep3 = 25;

		public const int TextureLineDashedSweep4 = 26;

		public const int TextureLineDashedSweep5 = 27;

		public const int TextureLineDashedSweep6 = 28;

		public const int TextureLineDashedSweep7 = 29;

		public const int TextureLineDashedSweep8 = 30;

		public const int TextureLineDashedSweep9 = 31;

		public const int TextureLineDashedSweep10 = 32;

		public const int TextureLineSweep1 = 33;

		public const int TextureLineSweep2 = 34;

		public const int TextureLineSweep3 = 35;

		public const int TextureLineSweep4 = 36;

		public const int TextureLineSweep5 = 37;

		public const int TextureLineSweep6 = 38;

		public const int TextureLineSweep7 = 39;

		public const int TextureLineSweep8 = 40;

		public const int TextureLineSweep9 = 41;

		public const int TextureLineSweep10 = 42;

		public const int TextureLineDotted10 = 52;

		public const int TextureStaticLine1 = 53;

		public const int TextureStaticLine2 = 54;

		public const int TextureStaticLine3 = 55;

		public const int TextureStaticLine4 = 56;

		public const int TextureStaticLine5 = 57;

		public const int TextureStaticLine6 = 58;

		public const int TextureStaticLine7 = 59;

		public const int TextureStaticLine8 = 60;

		public const int TextureStaticLine9 = 61;

		public const int TextureStaticLine10 = 62;
	}

	private enum ESelectedType
	{
		None,
		Road,
		Observatory
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMarkPanels_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMapPanel infrRoadNetworkMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<int> roadIdList = infrRoadNetworkMapPanel.GetRoadIdList();
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < roadIdList.Count; i++)
					{
						int key = roadIdList[i];
						if (i >= infrRoadNetworkMapPanel.MarkItemList.Count)
						{
							break;
						}
						InfrRoadNetworkMarkItem infrRoadNetworkMarkItem = new InfrRoadNetworkMarkItem();
						infrRoadNetworkMapPanel.MarkItemMap[key] = infrRoadNetworkMarkItem;
						infrRoadNetworkMarkItem.SetOnClickToggleCb(infrRoadNetworkMapPanel.OnClickMark);
						UUIItem? item = infrRoadNetworkMapPanel.GetItem(infrRoadNetworkMapPanel.MarkItemList[i]);
						list.Add(infrRoadNetworkMarkItem.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMarkPanels_003Ed__19>(ref val2, ref this);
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
	private struct _003CCreateObservatoryMark_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMapPanel infrRoadNetworkMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					InfrRoadNetworkObservatoryMarkItem observatoryMarkItem = infrRoadNetworkMapPanel.ObservatoryMarkItem;
					UUIItem? item = infrRoadNetworkMapPanel.GetItem(9);
					UniTask val = observatoryMarkItem.CreateThenShowByActorAsync((item != null) ? ((UActorComponent)item).GetOwner() : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateObservatoryMark_003Ed__20>(ref val2, ref this);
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
				infrRoadNetworkMapPanel.ObservatoryMarkItem.SetOnClickToggleCb(infrRoadNetworkMapPanel.OnClickObservatoryMark);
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InfrRoadNetworkMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InfrRoadNetworkMapPanel infrRoadNetworkMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						infrRoadNetworkMapPanel.CreateMarkPanels(),
						infrRoadNetworkMapPanel.CreateObservatoryMark()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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

	private readonly Dictionary<int, InfrRoadNetworkMarkItem> MarkItemMap = new Dictionary<int, InfrRoadNetworkMarkItem>();

	private readonly InfrRoadNetworkObservatoryMarkItem ObservatoryMarkItem = new InfrRoadNetworkObservatoryMarkItem();

	private int SelectedRoadId;

	private ESelectedType SelectedType;

	private Action<InfrastructureDefine.IInfrMaterialsDeliveryOpenParam> OnClickMarkCb;

	private readonly Vector TempVector = Vector.Create();

	private bool NeedPlayFinishSeq;

	private int FinishRoadId;

	private ActionInfrastructureItemDeliveryType FinishDeliveryType = (ActionInfrastructureItemDeliveryType)1;

	private readonly List<int> MarkItemList = new List<int>
	{
		0, 1, 2, 3, 4, 5, 6, 7, 8, 18,
		19
	};

	private readonly List<int> TextureLineList = new List<int>
	{
		10, 11, 12, 13, 14, 15, 16, 17, 20, 21,
		22
	};

	public readonly List<int> TextureStaticLineList = new List<int> { 53, 54, 55, 56, 57, 58, 59, 60, 61, 62 };

	private readonly List<int> TextureLineDashedSweepList = new List<int> { 23, 24, 25, 26, 27, 28, 29, 30, 31, 32 };

	public readonly List<int> TextureLineSweepList = new List<int> { 33, 34, 35, 36, 37, 38, 39, 40, 41, 42 };

	protected override void OnRegisterComponent()
	{
		int num = 54;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIItem));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIItem));
		num2++;
		span[num2] = (39, typeof(UUIItem));
		num2++;
		span[num2] = (40, typeof(UUIItem));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIItem));
		num2++;
		span[num2] = (52, typeof(UUIItem));
		num2++;
		span[num2] = (53, typeof(UUIItem));
		num2++;
		span[num2] = (54, typeof(UUIItem));
		num2++;
		span[num2] = (55, typeof(UUIItem));
		num2++;
		span[num2] = (56, typeof(UUIItem));
		num2++;
		span[num2] = (57, typeof(UUIItem));
		num2++;
		span[num2] = (58, typeof(UUIItem));
		num2++;
		span[num2] = (59, typeof(UUIItem));
		num2++;
		span[num2] = (60, typeof(UUIItem));
		num2++;
		span[num2] = (61, typeof(UUIItem));
		num2++;
		span[num2] = (62, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<int> GetRoadIdList()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<InfrRoadBuild> roadConfigList = InfrastructureConfig.Instance.GetRoadConfigList();
		List<int> list = new List<int>(roadConfigList.Count);
		for (int i = 0; i < roadConfigList.Count; i++)
		{
			InfrRoadBuild val = roadConfigList[i];
			list.Add(val.Id);
		}
		list.Sort();
		return list;
	}

	[AsyncStateMachine(typeof(_003CCreateMarkPanels_003Ed__19))]
	private UniTask CreateMarkPanels()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMarkPanels_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMarkPanels_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateObservatoryMark_003Ed__20))]
	private UniTask CreateObservatoryMark()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateObservatoryMark_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateObservatoryMark_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		float value = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkMarkBaseScale").Value;
		TempVector.Set((double)value, (double)value, (double)value);
		if (OpenParam is InfrastructureDefine.IInfrRoadNetworkOpenParam infrRoadNetworkOpenParam)
		{
			SetNeedPlayFinishSeq(infrRoadNetworkOpenParam.NeedPlayFinishSeq == true, infrRoadNetworkOpenParam.RoadId, infrRoadNetworkOpenParam.DeliveryType);
		}
		RefreshAllMarks();
		RefreshAllRoad();
	}

	public void RefreshAllMarks()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, InfrRoadNetworkMarkItem> item in MarkItemMap)
		{
			int key = item.Key;
			InfrRoadNetworkMarkItem value = item.Value;
			value.SetNeedPlayFinishSeq(NeedPlayFinishSeq && (int)FinishDeliveryType == 1, FinishRoadId);
			value.Refresh(key);
		}
		ObservatoryMarkItem.SetNeedPlayFinishSeq(NeedPlayFinishSeq && (int)FinishDeliveryType == 0);
	}

	private void RefreshAllRoad()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		List<int> roadIdList = GetRoadIdList();
		int num = 0;
		for (num = 0; num < roadIdList.Count; num++)
		{
			int num2 = roadIdList[num];
			InfrastructureDefine.IInfrRoadData? roadDataByRoadId = InfrastructureModel.Instance.GetRoadDataByRoadId(num2);
			if (roadDataByRoadId != null && (int)roadDataByRoadId.Status == 2)
			{
				if (FinishRoadId == num2 && (int)FinishDeliveryType == 1)
				{
					UUIItem? item = GetItem(TextureLineList[num]);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = GetItem(TextureStaticLineList[num]);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
				else
				{
					UUIItem? item3 = GetItem(TextureLineList[num]);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					UUIItem? item4 = GetItem(TextureStaticLineList[num]);
					if (item4 != null)
					{
						item4.SetUIActive(true);
					}
				}
				if (TextureLineList[num] == 21)
				{
					UUIItem? item5 = GetItem(52);
					if (item5 != null)
					{
						item5.SetUIActive(false);
					}
				}
			}
			else
			{
				UUIItem? item6 = GetItem(TextureLineList[num]);
				if (item6 != null)
				{
					item6.SetUIActive(false);
				}
				UUIItem? item7 = GetItem(TextureStaticLineList[num]);
				if (item7 != null)
				{
					item7.SetUIActive(false);
				}
			}
		}
		for (; num < TextureLineList.Count && num < MarkItemList.Count; num++)
		{
			UUIItem? item8 = GetItem(TextureLineList[num]);
			if (item8 != null)
			{
				item8.SetUIActive(false);
			}
			UUIItem? item9 = GetItem(MarkItemList[num]);
			if (item9 != null)
			{
				item9.SetUIActive(false);
			}
		}
	}

	private void OnClickMark(int roadId)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		if (SelectedType == ESelectedType.Road)
		{
			if (MarkItemMap.TryGetValue(SelectedRoadId, out InfrRoadNetworkMarkItem value))
			{
				value.SetSelected(selected: false);
				int num = GetRoadIdList().IndexOf(SelectedRoadId);
				if (num >= 0)
				{
					UUIItem? item = GetItem(TextureLineSweepList[num]);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = GetItem(TextureLineDashedSweepList[num]);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
			}
		}
		else if (SelectedType == ESelectedType.Observatory)
		{
			ObservatoryMarkItem.SetSelected(selected: false);
		}
		SelectedType = ESelectedType.Road;
		SelectedRoadId = roadId;
		MarkItemMap.TryGetValue(roadId, out InfrRoadNetworkMarkItem value2);
		List<int> roadIdList = GetRoadIdList();
		InfrastructureDefine.IInfrRoadData roadDataByRoadId = InfrastructureModel.Instance.GetRoadDataByRoadId(roadId);
		int num2 = roadIdList.IndexOf(roadId);
		if (num2 >= 0)
		{
			if (roadDataByRoadId != null && (int)roadDataByRoadId.Status == 2)
			{
				UUIItem? item3 = GetItem(TextureLineSweepList[num2]);
				if (item3 != null)
				{
					item3.SetUIActive(true);
				}
			}
			else
			{
				UUIItem? item4 = GetItem(TextureLineDashedSweepList[num2]);
				if (item4 != null)
				{
					item4.SetUIActive(true);
				}
			}
		}
		value2?.Refresh(roadId);
		OnClickMarkCb?.Invoke(new InfrastructureDefine.InfrMaterialsDeliveryOpenParam
		{
			DeliveryType = (ActionInfrastructureItemDeliveryType)1,
			RoadId = roadId,
			OpenSource = InfrastructureDefine.EMaterialDeliveryOpenSource.RoadNetworkMap
		});
	}

	private void OnClickObservatoryMark()
	{
		if (SelectedType != ESelectedType.Observatory)
		{
			if (SelectedType == ESelectedType.Road && MarkItemMap.TryGetValue(SelectedRoadId, out InfrRoadNetworkMarkItem value))
			{
				value.SetSelected(selected: false);
			}
			SelectedType = ESelectedType.Observatory;
			ObservatoryMarkItem.Refresh();
			OnClickMarkCb?.Invoke(new InfrastructureDefine.InfrMaterialsDeliveryOpenParam
			{
				DeliveryType = (ActionInfrastructureItemDeliveryType)0,
				RoadId = SelectedRoadId,
				OpenSource = InfrastructureDefine.EMaterialDeliveryOpenSource.RoadNetworkMap
			});
		}
	}

	public void SetOnClickMarkCb(Action<InfrastructureDefine.IInfrMaterialsDeliveryOpenParam> cb)
	{
		OnClickMarkCb = cb;
	}

	public void SetNeedPlayFinishSeq(bool needPlayFinishSeq, int roadId, ActionInfrastructureItemDeliveryType deliveryType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		NeedPlayFinishSeq = needPlayFinishSeq;
		FinishRoadId = roadId;
		FinishDeliveryType = deliveryType;
	}

	public void SelectMark(ActionInfrastructureItemDeliveryType deliveryType, int roadId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if ((int)deliveryType == 1)
		{
			if (!MarkItemMap.TryGetValue(roadId, out InfrRoadNetworkMarkItem value))
			{
				return;
			}
			value.SetSelected(selected: true);
			int num = GetRoadIdList().IndexOf(roadId);
			if (num < 0)
			{
				return;
			}
			InfrastructureDefine.IInfrRoadData? roadDataByRoadId = InfrastructureModel.Instance.GetRoadDataByRoadId(roadId);
			if (roadDataByRoadId != null && (int)roadDataByRoadId.Status == 2)
			{
				UUIItem? item = GetItem(TextureLineSweepList[num]);
				if (item != null)
				{
					item.SetUIActive(true);
				}
			}
			else
			{
				UUIItem? item2 = GetItem(TextureLineDashedSweepList[num]);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
			}
		}
		else if ((int)deliveryType == 0)
		{
			ObservatoryMarkItem.SetSelected(selected: true);
		}
	}

	public void DeselectMark()
	{
		if (SelectedType == ESelectedType.Road)
		{
			if (MarkItemMap.TryGetValue(SelectedRoadId, out InfrRoadNetworkMarkItem value))
			{
				value.SetSelected(selected: false);
				int num = GetRoadIdList().IndexOf(SelectedRoadId);
				if (num >= 0)
				{
					UUIItem? item = GetItem(TextureLineSweepList[num]);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = GetItem(TextureLineDashedSweepList[num]);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
			}
		}
		else if (SelectedType == ESelectedType.Observatory)
		{
			ObservatoryMarkItem.SetSelected(selected: false);
		}
		SelectedType = ESelectedType.None;
		SelectedRoadId = -1;
	}

	public Tuple<float, float> GetMarkUiPosition(int roadId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (MarkItemMap.TryGetValue(roadId, out InfrRoadNetworkMarkItem value))
		{
			UUIItem? rootItem = value.GetRootItem();
			Nullable val = ((rootItem != null) ? new Nullable(rootItem.GetAnchorOffset()) : ((Nullable)null));
			return new Tuple<float, float>(val.Value.X, val.Value.Y);
		}
		return new Tuple<float, float>(0f, 0f);
	}

	public Tuple<float, float> GetObservatoryMarkUiPosition()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = ObservatoryMarkItem.GetRootItem();
		Nullable val = ((rootItem != null) ? new Nullable(rootItem.GetAnchorOffset()) : ((Nullable)null));
		return new Tuple<float, float>(val.Value.X, val.Value.Y);
	}

	public void RefreshMarkScale(float mapScale)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		float value = ConfigCommonParamById.GetFloatConfig("InfrRoadNetworkMarkBaseScale").Value;
		Vector val = Vector.Create((double)(value / mapScale), (double)(value / mapScale), (double)(value / mapScale));
		foreach (InfrRoadNetworkMarkItem value2 in MarkItemMap.Values)
		{
			value2.GetRootItem().SetUIItemScale(val.ToUeVectorOld());
		}
		ObservatoryMarkItem.GetRootItem().SetUIItemScale(val.ToUeVectorOld());
	}

	public void ShowMarkFinishSeq(ActionInfrastructureItemDeliveryType deliveryType, int roadId, Action onFinishPlayEnd)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if ((int)deliveryType == 1)
		{
			if (!MarkItemMap.TryGetValue(roadId, out InfrRoadNetworkMarkItem value))
			{
				return;
			}
			value.ShowMarkFinish(() =>
			{
				int num = GetRoadIdList().IndexOf(roadId);
				if (num >= 0 && TextureLineList[num] == 21)
				{
					UUIItem? item = GetItem(52);
					if (item != null)
					{
						item.SetUIActive(false);
					}
				}
				onFinishPlayEnd?.Invoke();
			});
		}
		else if ((int)deliveryType == 0)
		{
			ObservatoryMarkItem.ShowMarkFinish(() =>
			{
				onFinishPlayEnd?.Invoke();
			});
		}
	}

	public void RefreshFinishTextureLine(int roadId)
	{
		int num = GetRoadIdList().IndexOf(roadId);
		if (num >= 0)
		{
			UUIItem? item = GetItem(TextureLineList[num]);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
	}

	public void ShowMarkUnlock(bool needPlayFinishSeq, Action cb)
	{
		List<int> hasUnlockRoadAndNotPlaySeqMark = InfrastructureModel.Instance.GetHasUnlockRoadAndNotPlaySeqMark();
		foreach (int item in hasUnlockRoadAndNotPlaySeqMark)
		{
			if (MarkItemMap.TryGetValue(item, out InfrRoadNetworkMarkItem value))
			{
				value.ShowMarkUnlock(cb);
			}
		}
		if (hasUnlockRoadAndNotPlaySeqMark.Count == 0)
		{
			cb();
		}
		int fireLevel = InfrastructureModel.Instance.FireLevel;
		ServerStorageUtil.OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey.InfrObservatoryLevelUpSeq, (EClientStorageSystemIdType)104);
		ServerStorageNumber obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)104) as ServerStorageNumber;
		int? num = obj.Get();
		if (num.HasValue && fireLevel > num && !needPlayFinishSeq)
		{
			ObservatoryMarkItem.ShowLevelUpSeq();
		}
		obj.Set(InfrastructureModel.Instance.FireLevel);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "RoadMark")
		{
			int key = int.Parse(configParams[1]);
			if (MarkItemMap.TryGetValue(key, out InfrRoadNetworkMarkItem value))
			{
				return value.GetGuideUiItemAndUiItemForShowEx(configParams);
			}
		}
		return null;
	}

	public InfrRoadNetworkMapPanel()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}
}
