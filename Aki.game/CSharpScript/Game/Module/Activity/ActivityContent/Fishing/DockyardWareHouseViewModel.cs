using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardWareHouseViewModel : DockyardWareHouseViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardWareHouseViewModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardWareHouseViewModel dockyardWareHouseViewModel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f2;
				}
				UniTask val2;
				if (dockyardWareHouseViewModel.InGameplayFlow)
				{
					if (dockyardWareHouseViewModel.View != null)
					{
						val2 = dockyardWareHouseViewModel.View.CreateQteSkipPanel();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_0087;
					}
				}
				else if (dockyardWareHouseViewModel.View != null)
				{
					val2 = dockyardWareHouseViewModel.View.CreateQuestPanel(withExitButton: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				goto end_IL_000e;
				IL_00f2:
				val.GetResult();
				goto end_IL_000e;
				IL_0087:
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

	public bool InGameplayFlow;

	public override DockyardWareHouseBackpackPanelModel BackpackPanelModel { get; } = new DockyardWareHouseBackpackPanelModel();

	public override DockyardWareHouseListPanelModel ListPanelModel { get; } = new DockyardWareHouseListPanelModel();

	protected override CabinType RequestCabinType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public DockyardWareHouseViewModel()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RequestCabinType = (CabinType)1;
		base._002Ector();
	}

	protected override void OnInit()
	{
		ViewTitle = "Fishing_CageText4";
	}

	protected override void OnCloseClick()
	{
		if (InGameplayFlow)
		{
			View?.CloseMe();
			return;
		}
		FishingController.Instance.ShowConfirmBoxAndRequestFishingExit((bool success) =>
		{
			if (success)
			{
				View?.CloseMe();
			}
		});
	}

	[AsyncStateMachine(typeof(_003CBeforeStartAsync_003Ed__13))]
	public override UniTask BeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override DockyardItemBlockOriginalData? GetItemBlockData(int id)
	{
		return DockyardModel.Instance.GetItemBlockData(id);
	}
}
