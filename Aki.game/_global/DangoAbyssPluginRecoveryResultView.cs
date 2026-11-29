using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssPluginRecoveryResultView : UiViewBase
{
	private enum EComponent
	{
		ItemPlugin,
		BtnMask,
		MainRewardLayout,
		ItemTips,
		ExtraRewardLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssPluginRecoveryResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssPluginRecoveryResultView dangoAbyssPluginRecoveryResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0179;
				}
				dangoAbyssPluginRecoveryResultView.GetItem(3).SetUIActive(false);
				((ULGUIBehaviour)dangoAbyssPluginRecoveryResultView.GetGridLayout(4)).RootUIComp.Get().SetUIActive(false);
				dangoAbyssPluginRecoveryResultView.GetGridLayout(2).SetAlign((ELGUILayoutAlignmentType)1);
				if (dangoAbyssPluginRecoveryResultView.OpenParam is AddCountItemInfo[] array && array.Length != 0)
				{
					List<DangoAbyssDefine.IRecoveryRewardData> list = new List<DangoAbyssDefine.IRecoveryRewardData>();
					AddCountItemInfo[] array2 = array;
					foreach (AddCountItemInfo val2 in array2)
					{
						DangoAbyssDefine.IRecoveryRewardData item = new DangoAbyssDefine.IRecoveryRewardData
						{
							ItemId = val2.Id,
							Count = val2.Count,
							IncId = val2.IncrId
						};
						list.Add(item);
					}
					UUIGridLayout? gridLayout = dangoAbyssPluginRecoveryResultView.GetGridLayout(2);
					Func<RecoveryRewardItem> gridProxyCreateFunction = dangoAbyssPluginRecoveryResultView.InitGridItem;
					AActor owner = ((UActorComponent)dangoAbyssPluginRecoveryResultView.GetItem(0)).GetOwner();
					dangoAbyssPluginRecoveryResultView.MainRewardLayout = new GenericLayout<RecoveryRewardItem, DangoAbyssDefine.IRecoveryRewardData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val3 = dangoAbyssPluginRecoveryResultView.MainRewardLayout.RefreshByDataAsync(list);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_0179;
				}
				Log.Instance.Error((ELogModule)161, (ELogAuthor)76, "Proto_AbyssPluginSynthesisResponse.Proto_OutputItems为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0179:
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

	private GenericLayout<RecoveryRewardItem, DangoAbyssDefine.IRecoveryRewardData>? MainRewardLayout;

	public DangoAbyssPluginRecoveryResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIGridLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickMask)) };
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

	private RecoveryRewardItem InitGridItem()
	{
		return new RecoveryRewardItem();
	}

	private void OnClickMask()
	{
		CloseMe();
	}
}
