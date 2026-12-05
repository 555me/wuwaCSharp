using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.SubPanel;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class HonamiScanMarkItemView(HonamiScanMarkItem markItem) : ConfigMarkItemView(markItem)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiScanMarkItemView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiScanMarkItemView honamiScanMarkItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = honamiScanMarkItemView.EffectPanel.CreateByResourceIdAsync("UiItem_MapMarkActiveScan", honamiScanMarkItemView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private readonly HonamiNiagaraPanel EffectPanel = new HonamiNiagaraPanel();

	public override void RegisterEvents()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiScanMarkInfoUpdate, (Delegate)new Action<int>(OnHonamiScanMarkItemView));
		EventSystem.Instance.Add(EEventName.WorldMapViewOpened, (Action)LoadEffect);
	}

	public override void UnRegisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiScanMarkInfoUpdate, (Delegate)new Action<int>(OnHonamiScanMarkItemView));
		EventSystem.Instance.Remove(EEventName.WorldMapViewOpened, (Action)LoadEffect);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnHonamiScanMarkItemView(int markId)
	{
		if (Holder.MarkId == markId)
		{
			HonamiScanMarkItem honamiScanMarkItem = (HonamiScanMarkItem)Holder;
			honamiScanMarkItem.UpdateIcon();
			OnIconPathChanged(honamiScanMarkItem.IconPath);
		}
	}

	protected override void OnBeforeDestroy()
	{
		EffectPanel.SetUiActive(visibility: false);
	}

	private void LoadEffect()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? holder = Holder;
		if (holder != null && holder.MapType == EMapType.WorldMap)
		{
			if (HonamiStoryModel.Instance.ScanMarkId != Holder.MarkId)
			{
				EffectPanel.SetUiActive(visibility: false);
				return;
			}
			EffectPanel.SetUiActive(visibility: true);
			HonamiStoryModel.Instance.ScanMarkId = null;
			EffectPanel.SetNiagaraAndShow("NS_Fx_LGUI_HonamiStory_Map_Kuosan", "play_ui_honamistory_scan_mark_start");
		}
	}
}
