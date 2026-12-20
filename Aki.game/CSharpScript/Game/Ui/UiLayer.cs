using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiLayer : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!uiLayer.IsInitializing)
					{
						uiLayer.IsInitializing = true;
						val2 = UniTask.WhenAll(new UniTask[2]
						{
							uiLayer.LoadUiRoot(),
							uiLayer.LoadWorldSpaceUiRoot()
						});
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_00aa;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0108;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00aa:
					val.GetResult();
					val2 = uiLayer.LoadAllLayer();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__36>(ref val, ref this);
						return;
					}
					goto IL_0108;
					IL_0108:
					val.GetResult();
					val2 = UniTask.WhenAll(new UniTask[5]
					{
						uiLayer.LoadBattleViewUnit(),
						uiLayer.LoadLayerNode(ELayerType.BattleFloat, 3),
						uiLayer.LoadLayerNode(ELayerType.Float, 3),
						uiLayer.LoadLayerNode(ELayerType.Loading, 2),
						uiLayer.LoadPureModeUnit(ELayerType.BattleFloat)
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitialize_003Ed__36>(ref val, ref this);
						return;
					}
					break;
				}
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
	private struct _003CLoadAllLayer_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				IEnumerator enumerator;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					enumerator = uiLayer.LayerTypeArray.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ELayerType layerType = (ELayerType)enumerator.Current;
							list.Add(uiLayer.LoadLayer(layerType));
						}
					}
					finally
					{
						if (num < 0 && enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAllLayer_003Ed__38>(ref val2, ref this);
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
				int num2 = 0;
				enumerator = uiLayer.LayerTypeArray.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						ELayerType eLayerType = (ELayerType)enumerator.Current;
						if (eLayerType != ELayerType.Debug)
						{
							UUIItem? layerRootUiItem = uiLayer.GetLayerRootUiItem(eLayerType);
							if (layerRootUiItem != null)
							{
								layerRootUiItem.SetHierarchyIndex(++num2);
							}
						}
					}
				}
				finally
				{
					if (num < 0 && enumerator is IDisposable disposable2)
					{
						disposable2.Dispose();
					}
				}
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
	private struct _003CLoadBattleViewUnit_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		private UUIItem _003ChudLayer_003E5__2;

		private List<UUIItem> _003CtempList_003E5__3;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0185;
				}
				if (uiLayer.BattleViewUnitList == null)
				{
					_003ChudLayer_003E5__2 = uiLayer.GetLayerRootUiItem(ELayerType.HUD);
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_BattleViewUnitNode_Prefab", _003ChudLayer_003E5__2, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadBattleViewUnit_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_000e;
				IL_0185:
				AActor result = val.GetResult();
				if (result != null)
				{
					LguiUtil.Instance.SetActorIsPermanent(result, isPermanent: true, hasChild: false);
					USceneComponent rootComponent = result.RootComponent;
					UUIItem item = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
					_003CtempList_003E5__3.Add(item);
					uiLayer.BattleViewUnitList = _003CtempList_003E5__3;
				}
				goto end_IL_000e;
				IL_00a4:
				AActor result2 = val.GetResult();
				if (result2 != null)
				{
					AActor val2 = result2;
					_003CtempList_003E5__3 = new List<UUIItem>();
					for (int i = 0; i < 3; i++)
					{
						if (val2 == null)
						{
							val2 = LguiUtil.Instance.DuplicateActor(result2, (USceneComponent?)(object)_003ChudLayer_003E5__2);
						}
						LguiUtil.Instance.SetActorIsPermanent(val2, isPermanent: true, hasChild: false);
						USceneComponent rootComponent2 = val2.RootComponent;
						UUIItem item2 = (UUIItem)(object)((rootComponent2 is UUIItem) ? rootComponent2 : null);
						_003CtempList_003E5__3.Add(item2);
						val2 = null;
					}
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_SafeZoneUnitNode_Prefab", _003ChudLayer_003E5__2, GlobalData.World, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadBattleViewUnit_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_0185;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChudLayer_003E5__2 = null;
				_003CtempList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChudLayer_003E5__2 = null;
			_003CtempList_003E5__3 = null;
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
	private struct _003CLoadLayer_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		public ELayerType layerType;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0118;
				}
				if (uiLayer.LayerMap.ContainsKey(layerType))
				{
					Log.Instance.Warn((ELogModule)207, (ELogAuthor)16, "重复加载UI层级", new ReadOnlySpan<(string, object)>(("层级类型", (object)layerType.ToString())));
				}
				else if (layerType != ELayerType.Debug)
				{
					string resourceId = "UiItem_Layer_Prefab";
					switch (layerType)
					{
					case ELayerType.HUD:
						resourceId = "UiItem_LayerHud_Prefab";
						break;
					case ELayerType.NormalMask:
					case ELayerType.Mask:
						resourceId = "UiItem_LayerMask_Prefab";
						break;
					}
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync(resourceId, uiLayer.UiRootItemInternal, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadLayer_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_0118;
				}
				goto end_IL_000e;
				IL_0118:
				AActor result = val.GetResult();
				if (result != null)
				{
					LguiUtil.Instance.SetActorIsPermanent(result, isPermanent: true, hasChild: false);
					Dictionary<ELayerType, UUIItem> layerMap = uiLayer.LayerMap;
					ELayerType key = layerType;
					USceneComponent rootComponent = result.RootComponent;
					layerMap[key] = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
					if (layerType == ELayerType.Pool)
					{
						USceneComponent rootComponent2 = result.RootComponent;
						((UUIItem)((rootComponent2 is UUIItem) ? rootComponent2 : null)).SetUIActive(false);
					}
				}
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
	private struct _003CLoadLayerNode_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		public ELayerType layer;

		public int unitCount;

		private List<UUIItem> _003CunitList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (!uiLayer.FloatUnitMap.TryGetValue(layer, out List<UUIItem> value) || value.Count <= 0 || !((UnrealObject)value[0]).IsValid())
				{
					_003CunitList_003E5__2 = new List<UUIItem>();
					int index = 0;
					UUIItem layerRootUiItem = uiLayer.GetLayerRootUiItem(layer);
					UniTask val2 = uiLayer.LoadLayerUnit(index, layerRootUiItem, _003CunitList_003E5__2, unitCount);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLayerNode_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_00c7;
				}
				goto end_IL_000e;
				IL_00c7:
				val.GetResult();
				uiLayer.FloatUnitMap[layer] = _003CunitList_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CunitList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CunitList_003E5__2 = null;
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
	private struct _003CLoadLayerUnit_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem parent;

		public List<UUIItem> unitList;

		public int index;

		public int unitCount;

		public UiLayer _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<AActor> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016b;
					}
					val2 = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_BattleViewUnitNode_Prefab", parent, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadLayerUnit_003Ed__24>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val2.GetResult();
				if (result != null)
				{
					LguiUtil.Instance.SetActorIsPermanent(result, isPermanent: true, hasChild: false);
					USceneComponent rootComponent = result.RootComponent;
					UUIItem val3 = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
					if (val3 != null)
					{
						unitList.Add(val3);
						int num2 = index + 1;
						if (num2 != unitCount)
						{
							UniTask val4 = uiLayer.LoadLayerUnit(num2, parent, unitList, unitCount);
							val = val4.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadLayerUnit_003Ed__24>(ref val, ref this);
								return;
							}
							goto IL_016b;
						}
					}
					else
					{
						Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "[UiLayer]->LoadLayerUnit floatUnitActor为空", default(ReadOnlySpan<(string, object)>));
					}
				}
				goto end_IL_000e;
				IL_016b:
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
	private struct _003CLoadPureModeUnit_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		public ELayerType layerType;

		private UUIItem _003ChudLayer_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer uiLayer = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					_003ChudLayer_003E5__2 = uiLayer.GetLayerRootUiItem(layerType);
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_BattleViewUnitNode_Prefab", _003ChudLayer_003E5__2, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadPureModeUnit_003Ed__26>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				AActor result = val.GetResult();
				if (result != null)
				{
					AActor val2 = LguiUtil.Instance.DuplicateActor(result, (USceneComponent?)(object)_003ChudLayer_003E5__2);
					LguiUtil.Instance.SetActorIsPermanent(val2, isPermanent: true, hasChild: false);
					USceneComponent rootComponent = val2.RootComponent;
					UUIItem val3 = (UUIItem)(object)((rootComponent is UUIItem) ? rootComponent : null);
					val3.SetUIActive(false);
					uiLayer.PureModeFloatUnitMap[layerType] = val3;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChudLayer_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChudLayer_003E5__2 = null;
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
	private struct _003CLoadUiRoot_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer CS_0024_003C_003E8__locals16 = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (CS_0024_003C_003E8__locals16.UiRootInternal == null)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_Root_Prefab", null, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadUiRoot_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00a7;
				}
				Log.Instance.Info((ELogModule)17, (ELogAuthor)1, "界面根节点已存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00a7:
				AActor result = val.GetResult();
				CS_0024_003C_003E8__locals16.UiRootInternal = result;
				if (CS_0024_003C_003E8__locals16.UiRootInternal == null)
				{
					Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "界面根节点创建失败", new ReadOnlySpan<(string, object)>(("UI_ROOT_PATH", (object)"UiItem_Root_Prefab")));
				}
				else
				{
					UActorComponent componentByClass = CS_0024_003C_003E8__locals16.UiRootInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					CS_0024_003C_003E8__locals16.UiRootItemInternal = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
					if (CS_0024_003C_003E8__locals16.UiRootItemInternal == null)
					{
						Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "界面根节点创建失败", new ReadOnlySpan<(string, object)>(("UI_ROOT_PATH", (object)"UiItem_Root_Prefab")));
					}
					else
					{
						ULGUICanvasScaler canvasScaler = CS_0024_003C_003E8__locals16.UiRootItemInternal.GetCanvasScaler();
						if (canvasScaler != null)
						{
							canvasScaler.OnViewportSizeChanged.Bind((Action<FIntPoint>)CS_0024_003C_003E8__locals16.OnViewPortSizeChanged);
						}
						else
						{
							Log.Instance.Error((ELogModule)17, (ELogAuthor)17, "界面根节点获取不到canvasScaler, 无法监听ViewportSizeChanged", default(ReadOnlySpan<(string, object)>));
						}
						AActor? uiRootInternal = CS_0024_003C_003E8__locals16.UiRootInternal;
						AActor? obj = ((uiRootInternal is AUIBaseActor) ? uiRootInternal : null);
						if (obj != null)
						{
							((AUIBaseActor)obj).OnPreDestroyed.Add((Action<AActor>)((AActor? actor) =>
							{
								Log.Instance.Info((ELogModule)17, (ELogAuthor)1, "UiRoot被销毁", default(ReadOnlySpan<(string, object)>));
								CS_0024_003C_003E8__locals16.LayerMap.Clear();
								CS_0024_003C_003E8__locals16.LayerBaseActiveMap.Clear();
								CS_0024_003C_003E8__locals16.LayerHideReasonMap.Clear();
								UUIItem? uiRootItemInternal = CS_0024_003C_003E8__locals16.UiRootItemInternal;
								ULGUICanvasScaler val2 = ((uiRootItemInternal != null) ? uiRootItemInternal.GetCanvasScaler() : null);
								if (val2 != null)
								{
									((FScriptDelegate)val2.OnViewportSizeChanged).Unbind();
								}
								CS_0024_003C_003E8__locals16.UiRootInternal = null;
								CS_0024_003C_003E8__locals16.UiRootItemInternal = null;
							}));
						}
						LguiUtil.Instance.SetActorIsPermanent(CS_0024_003C_003E8__locals16.UiRoot, isPermanent: true, hasChild: false);
					}
				}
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
	private struct _003CLoadWorldSpaceUiRoot_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiLayer _003C_003E4__this;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiLayer CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (CS_0024_003C_003E8__locals10.WorldSpaceUiRootInternal == null)
				{
					val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_WorldSpace_Prefab", null, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadWorldSpaceUiRoot_003Ed__41>(ref val, ref this);
						return;
					}
					goto IL_00a7;
				}
				Log.Instance.Info((ELogModule)17, (ELogAuthor)1, "空间界面根节点已存在", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00a7:
				AActor result = val.GetResult();
				CS_0024_003C_003E8__locals10.WorldSpaceUiRootInternal = result;
				if (CS_0024_003C_003E8__locals10.WorldSpaceUiRootInternal == null)
				{
					Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "空间界面根节点创建失败", new ReadOnlySpan<(string, object)>(("WORLD_SPACE_UI_ROOT", (object)"UiItem_WorldSpace_Prefab")));
				}
				else
				{
					UActorComponent componentByClass = CS_0024_003C_003E8__locals10.WorldSpaceUiRootInternal.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					CS_0024_003C_003E8__locals10.WorldSpaceUiRootItemInternal = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
					if (CS_0024_003C_003E8__locals10.WorldSpaceUiRootItemInternal == null)
					{
						Log.Instance.Error((ELogModule)17, (ELogAuthor)1, "空间界面根节点创建失败", new ReadOnlySpan<(string, object)>(("WORLD_SPACE_UI_ROOT", (object)"UiItem_WorldSpace_Prefab")));
					}
					else
					{
						AActor? worldSpaceUiRootInternal = CS_0024_003C_003E8__locals10.WorldSpaceUiRootInternal;
						((AUIBaseActor)((worldSpaceUiRootInternal is AUIBaseActor) ? worldSpaceUiRootInternal : null)).OnPreDestroyed.Add((Action<AActor>)((AActor? actor) =>
						{
							Log.Instance.Info((ELogModule)17, (ELogAuthor)1, "WorldSpaceUiRoot被销毁", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals10.WorldSpaceUiRootInternal = null;
							CS_0024_003C_003E8__locals10.WorldSpaceUiRootItemInternal = null;
						}));
						LguiUtil.Instance.SetActorIsPermanent(CS_0024_003C_003E8__locals10.WorldSpaceUiRoot, isPermanent: true, hasChild: false);
					}
				}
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

	private bool IsInitializing;

	private string NormalMaskLock = "";

	private AActor? UiRootInternal;

	private UUIItem? UiRootItemInternal;

	private AActor? WorldSpaceUiRootInternal;

	private UUIItem? WorldSpaceUiRootItemInternal;

	private List<UUIItem>? BattleViewUnitList;

	private readonly Dictionary<ELayerType, UUIItem> LayerMap = new Dictionary<ELayerType, UUIItem>();

	private readonly Dictionary<ELayerType, bool> LayerBaseActiveMap = new Dictionary<ELayerType, bool>();

	private readonly Dictionary<ELayerType, HashSet<string>> LayerHideReasonMap = new Dictionary<ELayerType, HashSet<string>>();

	private bool IsForceHideUiRoot;

	private readonly HashSet<string> MaskTagSet = new HashSet<string>();

	private readonly Dictionary<ELayerType, List<UUIItem>> FloatUnitMap = new Dictionary<ELayerType, List<UUIItem>>();

	private readonly Dictionary<ELayerType, UUIItem> PureModeFloatUnitMap = new Dictionary<ELayerType, UUIItem>();

	private readonly Array LayerTypeArray = Enum.GetValues(typeof(ELayerType));

	private static UiLayer? _instance;

	public AActor? UiRoot => UiRootInternal;

	public UUIItem? UiRootItem => UiRootItemInternal;

	public AActor? WorldSpaceUiRoot => WorldSpaceUiRootInternal;

	public UUIItem? WorldSpaceUiRootItem => WorldSpaceUiRootItemInternal;

	public static UiLayer Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiLayer();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadLayerNode_003Ed__23))]
	private UniTask LoadLayerNode(ELayerType layer, int unitCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLayerNode_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.layer = layer;
		obj.unitCount = unitCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLayerNode_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadLayerUnit_003Ed__24))]
	private UniTask LoadLayerUnit(int index, UUIItem? parent, List<UUIItem> unitList, int unitCount)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLayerUnit_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj.parent = parent;
		obj.unitList = unitList;
		obj.unitCount = unitCount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLayerUnit_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetFloatUnit(ELayerType layer, int index)
	{
		if (!FloatUnitMap.TryGetValue(layer, out List<UUIItem> value))
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)10, "索引大于生成单元节点列表,返回当前最大值节点", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (index >= value.Count)
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)10, "索引大于生成单元节点列表,返回当前最大值节点", default(ReadOnlySpan<(string, object)>));
			List<UUIItem> list = value;
			return list[list.Count - 1];
		}
		return value[index];
	}

	[AsyncStateMachine(typeof(_003CLoadPureModeUnit_003Ed__26))]
	private UniTask LoadPureModeUnit(ELayerType layerType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPureModeUnit_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.layerType = layerType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPureModeUnit_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem? GetPureModeFloatUnit(ELayerType layer)
	{
		if (!PureModeFloatUnitMap.TryGetValue(layer, out UUIItem value))
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)17, "该层级没有纯净模式的节点", new ReadOnlySpan<(string, object)>(("layer", (object)layer)));
			return null;
		}
		return value;
	}

	public UUIItem? GetLayerRootUiItem(ELayerType layerType)
	{
		if (!LayerMap.TryGetValue(layerType, out UUIItem value))
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)10, "找不到对应的UiLayer, 此时UiLayer可能还未初始化", new ReadOnlySpan<(string, object)>(("层级名称", (object)layerType.ToString())));
			return null;
		}
		return value;
	}

	public UUIItem GetBattleViewUnit(int index)
	{
		return BattleViewUnitList[index];
	}

	public UUIItem? GetLayerUnit(ELayerType layer, int index)
	{
		if (layer == ELayerType.HUD)
		{
			if (BattleViewUnitList == null || index < 0 || index >= BattleViewUnitList.Count)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)10, "[GetLayerUnit] HUD 层单元下标越界或未加载", new ReadOnlySpan<(string, object)>(("index", (object)index)));
				return null;
			}
			return BattleViewUnitList[index];
		}
		return GetFloatUnit(layer, index);
	}

	public void SetLayerActive(ELayerType type, bool show)
	{
		UUIItem layerRootUiItem = GetLayerRootUiItem(type);
		if (layerRootUiItem != null)
		{
			LayerBaseActiveMap[type] = show;
			bool flag = ApplyLayerActive(type, layerRootUiItem);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("层级类型", type);
			buffer[1] = ("显示状态", show);
			buffer[2] = ("实际显示状态", flag);
			instance.Info((ELogModule)207, (ELogAuthor)10, "有操作设置层级的显隐状态", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Error((ELogModule)207, (ELogAuthor)10, "找不到对应的uiLayer：", new ReadOnlySpan<(string, object)>(("type", (object)type)));
		}
	}

	public void AddLayerHideReason(ELayerType type, string reason)
	{
		UUIItem layerRootUiItem = GetLayerRootUiItem(type);
		if (layerRootUiItem == null)
		{
			Log.Instance.Error((ELogModule)207, (ELogAuthor)75, "找不到对应的uiLayer：", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return;
		}
		if (!LayerBaseActiveMap.ContainsKey(type))
		{
			LayerBaseActiveMap[type] = layerRootUiItem.IsUIActiveSelf();
		}
		if (!LayerHideReasonMap.TryGetValue(type, out HashSet<string> value))
		{
			value = new HashSet<string>();
			LayerHideReasonMap[type] = value;
		}
		if (value.Add(reason))
		{
			bool flag = ApplyLayerActive(type, layerRootUiItem);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("层级类型", type);
			buffer[1] = ("reason", reason);
			buffer[2] = ("实际显示状态", flag);
			instance.Info((ELogModule)207, (ELogAuthor)75, "添加层级隐藏原因", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void RemoveLayerHideReason(ELayerType type, string reason)
	{
		if (LayerHideReasonMap.TryGetValue(type, out HashSet<string> value) && value.Remove(reason))
		{
			UUIItem layerRootUiItem = GetLayerRootUiItem(type);
			if (layerRootUiItem != null)
			{
				bool flag = ApplyLayerActive(type, layerRootUiItem);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("层级类型", type);
				buffer[1] = ("reason", reason);
				buffer[2] = ("实际显示状态", flag);
				instance.Info((ELogModule)207, (ELogAuthor)75, "移除层级隐藏原因", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private bool ApplyLayerActive(ELayerType type, UUIItem uiLayer)
	{
		bool num = !LayerBaseActiveMap.TryGetValue(type, out var value) | value;
		bool flag = LayerHideReasonMap.TryGetValue(type, out HashSet<string> value2) && value2.Count > 0;
		bool flag2 = num && !flag;
		uiLayer.SetUIActive(flag2);
		UiBlurLogic.Instance.RefreshUiBlur();
		return flag2;
	}

	public void SetLayerRenderable(ELayerType type, bool show, string reason)
	{
		UUIItem layerRootUiItem = GetLayerRootUiItem(type);
		if (layerRootUiItem != null)
		{
			ULGUIBPLibrary.SetUIRenderable(layerRootUiItem, show);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("层级类型", type);
			buffer[1] = ("可渲染状态", show);
			buffer[2] = ("reason", reason);
			instance.Info((ELogModule)207, (ELogAuthor)10, "有操作设置层级的可渲染状态", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log.Instance.Error((ELogModule)207, (ELogAuthor)10, "找不到对应的uiLayer：", new ReadOnlySpan<(string, object)>(("type", (object)type)));
		}
	}

	[AsyncStateMachine(typeof(_003CInitialize_003Ed__36))]
	public UniTask Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitialize_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitialize_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadUiRoot_003Ed__37))]
	private UniTask LoadUiRoot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadUiRoot_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadUiRoot_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAllLayer_003Ed__38))]
	private UniTask LoadAllLayer()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAllLayer_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAllLayer_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadLayer_003Ed__39))]
	private UniTask LoadLayer(ELayerType layerType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadLayer_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.layerType = layerType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadLayer_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadBattleViewUnit_003Ed__40))]
	private UniTask LoadBattleViewUnit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBattleViewUnit_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBattleViewUnit_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadWorldSpaceUiRoot_003Ed__41))]
	private UniTask LoadWorldSpaceUiRoot()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadWorldSpaceUiRoot_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadWorldSpaceUiRoot_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetUiRootActive(bool show)
	{
		if (!IsForceHideUi())
		{
			UUIItem uiRootItemInternal = UiRootItemInternal;
			if (uiRootItemInternal != null && ((UnrealObject)uiRootItemInternal).IsValid())
			{
				uiRootItemInternal.SetUIActive(show);
				EventSystem.Instance.Emit(EEventName.OnUiScreenRootVisibleChange, show);
			}
		}
	}

	public bool IsUiActive()
	{
		UUIItem uiRootItemInternal = UiRootItemInternal;
		if (uiRootItemInternal == null || !((UnrealObject)uiRootItemInternal).IsValid())
		{
			return false;
		}
		return uiRootItemInternal.IsUIActiveInHierarchy();
	}

	public void ForceHideUi()
	{
		if (SundryModel.Instance.GmBlueprintGmIsOpen)
		{
			SetUiRootActive(show: false);
			SetWorldUiActive(show: false);
			IsForceHideUiRoot = true;
		}
	}

	public void ForceShowUi()
	{
		if (IsForceHideUi())
		{
			IsForceHideUiRoot = false;
			SetUiRootActive(show: true);
			SetWorldUiActive(show: true);
		}
	}

	public bool IsForceHideUi()
	{
		return IsForceHideUiRoot;
	}

	public void SetForceHideUiState(bool show)
	{
		IsForceHideUiRoot = !show;
	}

	public void SetWorldUiActive(bool show)
	{
		if (!IsForceHideUi())
		{
			UUIItem worldSpaceUiRootItemInternal = WorldSpaceUiRootItemInternal;
			if (worldSpaceUiRootItemInternal != null && ((UnrealObject)worldSpaceUiRootItemInternal).IsValid())
			{
				worldSpaceUiRootItemInternal.SetUIActive(show);
			}
		}
	}

	public void SetShowMaskLayer(string tag, bool show)
	{
		UUIItem layerRootUiItem = GetLayerRootUiItem(ELayerType.Mask);
		if (layerRootUiItem == null || !((UnrealObject)layerRootUiItem).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tag", tag);
			buffer[1] = ("show", show);
			instance.Error((ELogModule)17, (ELogAuthor)64, "Mask Layer Item无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (show)
		{
			MaskTagSet.Add(tag);
		}
		else
		{
			MaskTagSet.Remove(tag);
		}
		int count = MaskTagSet.Count;
		if (layerRootUiItem != null)
		{
			layerRootUiItem.SetRaycastTarget(count > 0);
		}
	}

	public void GmClearMask()
	{
		MaskTagSet.Clear();
		UUIItem? layerRootUiItem = GetLayerRootUiItem(ELayerType.Mask);
		if (layerRootUiItem != null)
		{
			layerRootUiItem.SetRaycastTarget(false);
		}
	}

	public bool IsInMask()
	{
		UUIItem layerRootUiItem = GetLayerRootUiItem(ELayerType.Mask);
		if (layerRootUiItem == null)
		{
			return false;
		}
		return layerRootUiItem.IsRaycastTarget();
	}

	public void SetShowNormalMaskLayer(bool show, string lockId = "")
	{
		if (!string.IsNullOrEmpty(NormalMaskLock) && ((NormalMaskLock != lockId) | show))
		{
			return;
		}
		UUIItem layerRootUiItem = GetLayerRootUiItem(ELayerType.NormalMask);
		if (layerRootUiItem != null)
		{
			if (layerRootUiItem != null)
			{
				layerRootUiItem.SetRaycastTarget(show);
			}
			if (show && string.IsNullOrEmpty(NormalMaskLock) && !string.IsNullOrEmpty(lockId))
			{
				NormalMaskLock = lockId;
			}
			else if (!show && lockId == NormalMaskLock)
			{
				NormalMaskLock = "";
			}
		}
	}

	public Vector2D GetViewportSize()
	{
		if (!ObjectUtils.IsValid((UObject)(object)UiRootItem))
		{
			return Vector2D.Create();
		}
		return Vector2D.Create((double)UiRootItem.GetWidth(), (double)UiRootItem.GetHeight());
	}

	private void OnViewPortSizeChanged(FIntPoint newViewportSize)
	{
		Log.Instance.Info((ELogModule)17, (ELogAuthor)17, "UIRootItem OnViewPortSizeChange", default(ReadOnlySpan<(string, object)>));
		EventSystem.Instance.Emit(EEventName.UIViewPortSizeChanged);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiLayer? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiLayer()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
