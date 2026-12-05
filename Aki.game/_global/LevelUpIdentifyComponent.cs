using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LevelUpIdentifyComponent : UiPanelBase
{
	private enum ELevelAttribute
	{
		Layout,
		Item
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelUpIdentifyComponent _003C_003E4__this;

		public string sourceView;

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
			LevelUpIdentifyComponent levelUpIdentifyComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					levelUpIdentifyComponent.SourceViewName = sourceView;
					UniTask val = levelUpIdentifyComponent.CreateByActorAsync(((UActorComponent)levelUpIdentifyComponent.ComponentItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val2, ref this);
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
	private struct _003CPlayUpdateAnimation_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelUpIdentifyComponent _003C_003E4__this;

		public int[] needPlayIndex;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelUpIdentifyComponent levelUpIdentifyComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0144;
					}
					if (levelUpIdentifyComponent.ReloadState == null)
					{
						goto IL_0088;
					}
					val2 = levelUpIdentifyComponent.ReloadState.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUpdateAnimation_003Ed__10>(ref val2, ref this);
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
				goto IL_0088;
				IL_0144:
				val.GetResult();
				goto end_IL_000e;
				IL_0088:
				float num2 = 0f;
				List<UniTask> list = new List<UniTask>();
				float num3 = PhantomBattleConfig.Instance.GetVisionIdentifyAnimationTime();
				int[] array = needPlayIndex;
				foreach (int num4 in array)
				{
					UniTask item = levelUpIdentifyComponent.Layout.GetLayoutItemByKey(num4).PlaySequenceAndUpdate(num2, num3);
					list.Add(item);
					num2 += num3;
				}
				UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayUpdateAnimation_003Ed__10>(ref val, ref this);
					return;
				}
				goto IL_0144;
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

	protected GenericLayout<VisionIdentifyItem, VisionSubPropViewData>? Layout;

	private readonly UUIItem? ComponentItem;

	private string? SourceViewName;

	private CustomPromise<bool>? ReloadState;

	public LevelUpIdentifyComponent(UUIItem uiItem)
	{
		ComponentItem = uiItem;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public UniTask Init(string sourceView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sourceView = sourceView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<VisionIdentifyItem, VisionSubPropViewData>((UUILayoutBase)(object)GetVerticalLayout(0), InitItem);
		GetItem(1).SetUIActive(false);
	}

	private VisionIdentifyItem InitItem()
	{
		return new VisionIdentifyItem();
	}

	[AsyncStateMachine(typeof(_003CPlayUpdateAnimation_003Ed__10))]
	public UniTask PlayUpdateAnimation(int[] needPlayIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUpdateAnimation_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.needPlayIndex = needPlayIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUpdateAnimation_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Update(VisionSubPropData?[] data, bool ifPreCache)
	{
		ReloadState = new CustomPromise<bool>();
		if (data.Length == 0)
		{
			return;
		}
		List<VisionSubPropViewData> list = new List<VisionSubPropViewData>();
		foreach (VisionSubPropData data2 in data)
		{
			VisionSubPropViewData item = new VisionSubPropViewData
			{
				Data = data2,
				SourceView = SourceViewName,
				IfPreCache = ifPreCache
			};
			list.Add(item);
		}
		Layout.RefreshByData(list, () =>
		{
			if (ReloadState != null && !ReloadState.IsFulfilled)
			{
				ReloadState.SetResult(true);
			}
		});
	}
}
