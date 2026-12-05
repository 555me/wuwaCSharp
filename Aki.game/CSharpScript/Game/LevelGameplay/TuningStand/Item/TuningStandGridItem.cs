using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Item;

public class TuningStandGridItem : GridProxyAbstract<TuningGridData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGrid_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TuningStandGridItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TuningStandGridItem tuningStandGridItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					TuningGridData data = tuningStandGridItem.Data;
					string text = "";
					UniTask val;
					switch (data.GridMainType)
					{
					default:
						goto end_IL_000e;
					case EGridMainType.End:
						text = "UiItem_DigitalMazeLatticeEnd";
						tuningStandGridItem.Grid = new TuningStandGridEndItem(data);
						goto IL_0081;
					case EGridMainType.Start:
						text = "UiItem_DigitalMazeLatticeStart";
						tuningStandGridItem.Grid = new TuningStandGridStartItem(data);
						goto IL_0081;
					case EGridMainType.Path:
						{
							text = "UiItem_DigitalMazeLattice";
							tuningStandGridItem.Grid = new TuningStandGridNumItem(data);
							goto IL_0081;
						}
						IL_0081:
						val = tuningStandGridItem.Grid.CreateThenShowByResourceIdAsync(text, tuningStandGridItem.GetRootItem());
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGrid_003Ed__4>(ref val2, ref this);
							return;
						}
						break;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				tuningStandGridItem.Grid.SetUiActive(visibility: false);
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

	protected TuningGridData? Data;

	protected TuningStandGridBase? Grid;

	protected TimerHandle? TimeHandle;

	public override void Refresh(TuningGridData data, bool isSelected, int gridIndex)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if ((int)data.GridType != 0 && Grid != null)
		{
			Grid.SetUiActive(visibility: false);
			ResetGrid();
			PlayShowAnim();
		}
	}

	[AsyncStateMachine(typeof(_003CCreateGrid_003Ed__4))]
	public UniTask CreateGrid()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGrid_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGrid_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshGrid()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Data.GridType != 0)
		{
			Grid.OnRefreshGrid();
		}
	}

	public TuningStandGridBase? GetGrid()
	{
		return Grid;
	}

	private void ResetGrid()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Data.GridType != 0)
		{
			Grid.ResetGrid(Data);
		}
	}

	public void PlayShowAnim()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		if ((int)Data.GridType == 0)
		{
			return;
		}
		if (TimeHandle != null)
		{
			if (TimerSystem.Instance.Has(TimeHandle))
			{
				TimerSystem.Instance.Remove(TimeHandle);
			}
			TimeHandle = null;
		}
		double dist = Data.GetCenterDistance();
		if (dist == 0.0)
		{
			Grid.SetUiActive(visibility: true);
			Grid.PlayInAnim(0f);
			return;
		}
		double num = 0.0;
		for (int i = 1; (double)i <= dist; i++)
		{
			num += (double)(330 / i);
		}
		TimeHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Grid.SetUiActive(visibility: true);
			Grid.PlayInAnim((float)dist);
		}), (float)(long)(num / 2.0), (Stat)null, (string)null, true, 1f);
	}

	public void OnLinkMiss(bool isEnd)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Data.GridType != 0)
		{
			Grid.OnLinkMiss(isEnd);
		}
	}

	public void StartRevolving()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Data.GridType != 0)
		{
			Grid.StartRevolving();
		}
	}
}
