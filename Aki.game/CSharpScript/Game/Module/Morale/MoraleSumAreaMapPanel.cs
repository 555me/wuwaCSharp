using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleSumAreaMapPanel : UiPanelBase
{
	private class EChildType
	{
		public const int BtnSelf = 0;

		public const int ItemAreaTitle = 1;

		public const int TexMapBg = 2;

		public const int ItemPlotPanel = 3;

		public const int ItemAreaLight = 4;

		public const int ItemRecommendLight = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaMapPanel _003C_003E4__this;

		public MoraleAreaData areaData;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					moraleSumAreaMapPanel.AreaData = areaData;
					UniTask val = moraleSumAreaMapPanel.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaMapPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIItem item;
				UUIItem item2;
				switch (num)
				{
				default:
					val2 = ((UiPanelBase)moraleSumAreaMapPanel).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_007b;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007b;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fc;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fc:
					val.GetResult();
					item = moraleSumAreaMapPanel.GetItem(3);
					moraleSumAreaMapPanel.AreaPlotPanel = new MoraleAreaPlotPanel();
					val2 = moraleSumAreaMapPanel.AreaPlotPanel.Init(item, moraleSumAreaMapPanel.AreaData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					break;
					IL_007b:
					val.GetResult();
					item2 = moraleSumAreaMapPanel.GetItem(1);
					moraleSumAreaMapPanel.AreaTitle = new MoraleSumAreaTitleItem();
					val2 = moraleSumAreaMapPanel.AreaTitle.Init(item2, moraleSumAreaMapPanel.AreaData);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00fc;
				}
				val.GetResult();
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
	private struct _003CPlayEnterEffect_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaMapPanel _003C_003E4__this;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		private List<int> _003CidList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				List<MoraleAreaPlotItem> belongCurAreaPlotItemList = moraleSumAreaMapPanel.GetBelongCurAreaPlotItemList(plotList);
				if (belongCurAreaPlotItemList.Count > 0)
				{
					_003CidList_003E5__2 = new List<int>(belongCurAreaPlotItemList.Count);
					for (int i = 0; i < belongCurAreaPlotItemList.Count; i++)
					{
						_003CidList_003E5__2.Add(belongCurAreaPlotItemList[i].PlotData.Id);
					}
					moraleSumAreaMapPanel.LogIdList(_003CidList_003E5__2, "播放入场效果 => Start");
					List<UniTask> list = new List<UniTask>();
					for (int j = 0; j < belongCurAreaPlotItemList.Count; j++)
					{
						list.Add(belongCurAreaPlotItemList[j].PlayEnterEffect());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayEnterEffect_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				val.GetResult();
				moraleSumAreaMapPanel.LogIdList(_003CidList_003E5__2, "播放入场效果 => End");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CidList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CidList_003E5__2 = null;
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
	private struct _003CPlayLoopEffect_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaMapPanel _003C_003E4__this;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				}
				List<MoraleAreaPlotItem> belongCurAreaPlotItemList = moraleSumAreaMapPanel.GetBelongCurAreaPlotItemList(plotList);
				if (belongCurAreaPlotItemList.Count > 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < belongCurAreaPlotItemList.Count; i++)
					{
						list.Add(belongCurAreaPlotItemList[i].PlayLoopEffect());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLoopEffect_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00b5;
				}
				goto end_IL_000e;
				IL_00b5:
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
	private struct _003CPlayNewUnlockEffect_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleSumAreaMapPanel _003C_003E4__this;

		public IReadOnlyList<MoraleAreaPlotData> plotList;

		private List<int> _003CidList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleSumAreaMapPanel moraleSumAreaMapPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0109;
				}
				List<MoraleAreaPlotItem> belongCurAreaPlotItemList = moraleSumAreaMapPanel.GetBelongCurAreaPlotItemList(plotList);
				if (belongCurAreaPlotItemList.Count > 0)
				{
					_003CidList_003E5__2 = new List<int>(belongCurAreaPlotItemList.Count);
					for (int i = 0; i < belongCurAreaPlotItemList.Count; i++)
					{
						_003CidList_003E5__2.Add(belongCurAreaPlotItemList[i].PlotData.Id);
					}
					moraleSumAreaMapPanel.LogIdList(_003CidList_003E5__2, "播放新解锁效果 => Start");
					List<UniTask> list = new List<UniTask>();
					for (int j = 0; j < belongCurAreaPlotItemList.Count; j++)
					{
						list.Add(belongCurAreaPlotItemList[j].PlayNewUnlockEffect());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayNewUnlockEffect_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				val.GetResult();
				moraleSumAreaMapPanel.LogIdList(_003CidList_003E5__2, "播放新解锁效果 => End");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CidList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CidList_003E5__2 = null;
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

	public MoraleAreaData AreaData;

	public MoraleSumAreaTitleItem AreaTitle;

	public MoraleAreaPlotPanel AreaPlotPanel;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem item, MoraleAreaData areaData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.areaData = areaData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnSelf)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateData()
	{
		AreaTitle.UpdateData();
		AreaPlotPanel?.UpdateData();
		CheckAreaLight();
	}

	public void InitData()
	{
		AreaTitle.UpdateData();
		AreaPlotPanel.HideAllPlot();
		CheckAreaLight();
	}

	public void CheckAreaLight()
	{
		bool uIActive = AreaData.IsAllUiFlagActive();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public void SetRecommendLightActive(bool active)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(active);
		}
	}

	private void OnBtnSelf()
	{
		UiManager.Instance.OpenView(EUiViewName.MoraleAreaInfoView, new MoraleAreaInfoView.Params
		{
			AreaId = AreaData.Id
		});
	}

	[AsyncStateMachine(typeof(_003CPlayEnterEffect_003Ed__12))]
	public UniTask PlayEnterEffect(IReadOnlyList<MoraleAreaPlotData> plotList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayEnterEffect_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotList = plotList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayEnterEffect_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayLoopEffect_003Ed__13))]
	public UniTask PlayLoopEffect(IReadOnlyList<MoraleAreaPlotData> plotList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLoopEffect_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotList = plotList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLoopEffect_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayNewUnlockEffect_003Ed__14))]
	public UniTask PlayNewUnlockEffect(IReadOnlyList<MoraleAreaPlotData> plotList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayNewUnlockEffect_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.plotList = plotList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayNewUnlockEffect_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LogIdList(List<int> idList, string title)
	{
	}

	public List<MoraleAreaPlotItem> GetBelongCurAreaPlotItemList(IReadOnlyList<MoraleAreaPlotData> plotList)
	{
		Dictionary<int, MoraleAreaPlotItem> plotMap = AreaPlotPanel.PlotMap;
		List<MoraleAreaPlotItem> list = new List<MoraleAreaPlotItem>();
		for (int i = 0; i < plotList.Count; i++)
		{
			MoraleAreaPlotData moraleAreaPlotData = plotList[i];
			if (moraleAreaPlotData.AreaId == AreaData.Id && plotMap.TryGetValue(moraleAreaPlotData.Id, out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public void OnTick(float delta)
	{
		for (int i = 0; i < AreaPlotPanel.PlotList.Count; i++)
		{
			AreaPlotPanel.PlotList[i].OnTick(delta);
		}
	}
}
