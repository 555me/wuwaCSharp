using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class GachaAccumulateTipsItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshView_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GachaAccumulateTipsItem _003C_003E4__this;

		public int accumulateId;

		public bool needAnimate;

		private GachaAccumulateTipsContentBase _003CtempContent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GachaAccumulateTipsItem gachaAccumulateTipsItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				}
				if (gachaAccumulateTipsItem.CurrentAccumulateId != 0 && gachaAccumulateTipsItem.ContentMap.TryGetValue(gachaAccumulateTipsItem.CurrentAccumulateId, out GachaAccumulateTipsContentBase value))
				{
					value.SetActive(visibility: false);
				}
				GachaAccumulateTipsContentBase value2;
				if (GachaAccumulateConfig.Instance.GetGachaAccumulateConfig(accumulateId).HasValue)
				{
					gachaAccumulateTipsItem.CurrentAccumulateId = accumulateId;
					if (!gachaAccumulateTipsItem.ContentMap.TryGetValue(accumulateId, out value2))
					{
						string gachaAccumulateTipsPrefabPath = GachaAccumulateConfig.Instance.GetGachaAccumulateTipsPrefabPath(accumulateId);
						string resourcePath = UiResourceConfig.Instance.GetResourcePath(gachaAccumulateTipsPrefabPath);
						_003CtempContent_003E5__2 = GachaAccumulateContentFactory.CreateTipsContent(accumulateId);
						UniTask val2 = _003CtempContent_003E5__2.CreateThenShowByPathAsync(resourcePath, gachaAccumulateTipsItem.RootItem);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshView_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0115;
					}
					goto IL_0142;
				}
				goto end_IL_000e;
				IL_0142:
				value2.RefreshView(accumulateId, needAnimate);
				value2.SetActive(visibility: true);
				goto end_IL_000e;
				IL_0115:
				val.GetResult();
				gachaAccumulateTipsItem.ContentMap[accumulateId] = _003CtempContent_003E5__2;
				value2 = _003CtempContent_003E5__2;
				_003CtempContent_003E5__2 = null;
				goto IL_0142;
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

	private int CurrentAccumulateId;

	private readonly Dictionary<int, GachaAccumulateTipsContentBase> ContentMap = new Dictionary<int, GachaAccumulateTipsContentBase>();

	[AsyncStateMachine(typeof(_003CRefreshView_003Ed__2))]
	public UniTask RefreshView(int accumulateId, bool needAnimate = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshView_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.accumulateId = accumulateId;
		obj.needAnimate = needAnimate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshView_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
