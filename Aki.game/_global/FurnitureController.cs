using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class FurnitureController : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyFurniturePresetAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureAreaData areaData;

		public FurnitureController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureController furnitureController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019b;
				}
				int areaId = areaData.GetAreaId();
				areaData.ClearSlotPlacedData();
				Nullable furniturePresetConfig = FurnitureConfig.Instance.GetFurniturePresetConfig(areaId);
				if (furniturePresetConfig.HasValue)
				{
					List<UniTask> list = new List<UniTask>();
					FurniturePresetConfig value = furniturePresetConfig.Value;
					Dictionary<int, IntArray>.Enumerator enumerator = value.FurniturePlaceInfo().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, IntArray> current = enumerator.Current;
							int key = current.Key;
							IntArray value2 = current.Value;
							int[] array = value2.ArrayInt();
							for (int i = 0; i < array.Length; i++)
							{
								int furnitureId = array[i];
								if (FurnitureModel.Instance.GetIsFurnitureUnlockById(furnitureId))
								{
									FurnitureSlotContext slotContext = new FurnitureSlotContext
									{
										SlotEntityId = key,
										SubSlotIndex = ((i == 0) ? (-1) : (i - 1))
									};
									FurnitureAreaSlotContext areaSlotContext = new FurnitureAreaSlotContext
									{
										AreaData = areaData,
										SlotContext = slotContext
									};
									FurnitureSceneItemPlaceContext placeContext = new FurnitureSceneItemPlaceContext
									{
										AreaSlotContext = areaSlotContext,
										FurnitureId = furnitureId,
										KeepSubFurniture = true
									};
									list.Add(furnitureController.PlaceFurnitureAsync(placeContext));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CApplyFurniturePresetAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_019b;
				}
				goto end_IL_000e;
				IL_019b:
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
	private struct _003CChangeAreaFurnitureSceneItemsAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureAreaData oldAreaData;

		public FurnitureController _003C_003E4__this;

		public FurnitureAreaData newAreaData;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureController furnitureController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					IEnumerator<KeyValuePair<int, FurnitureSceneSlotData>> enumerator = oldAreaData.GetSceneSlotDataMap().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, FurnitureSceneSlotData> current = enumerator.Current;
							int key = current.Key;
							FurnitureSceneSlotData value = current.Value;
							furnitureController.UnloadRootFurnitureSceneItem(key);
							for (int i = 0; i < value.GetSubSlotDataListLength(); i++)
							{
								furnitureController.UnloadSubFurnitureSceneItem(key, value.GetSubSlotData(i).GetSlotIndex());
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val = furnitureController.LoadAllFurnitureSceneItemByAreaDataAsync(newAreaData, furnitureController.AllFurnitureFilter).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CChangeAreaFurnitureSceneItemsAsync_003Ed__29>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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
	private struct _003CFurnitureSaveRequestAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureAreaData areaData;

		public FurnitureController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Expected Obj, but got Unknown
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureController furnitureController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val3;
				if (num != 0)
				{
					FurnitureDiySaveRequest val = FurnitureDiySaveRequest.Create();
					val.ActivityId = FurnitureModel.Instance.HandleId;
					val.AreaId = areaData.GetAreaId();
					val.FurnitureDiySlotInfos.Clear();
					val.IsOneClickPreset = areaData.UsePreset;
					IEnumerator<KeyValuePair<int, FurnitureSceneSlotData>> enumerator = areaData.GetSceneSlotDataMap().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, FurnitureSceneSlotData> current = enumerator.Current;
							int key = current.Key;
							FurnitureSceneSlotData value = current.Value;
							FurnitureDiySlotInfo val2 = FurnitureDiySlotInfo.Create();
							val2.SlotEntityCfgId = key;
							val2.RootFurnitureId = value.GetPlacedFurnitureConfigId();
							val2.SubFurnitureIds.Clear();
							for (int i = 0; i < value.GetSubSlotDataListLength(); i++)
							{
								FurnitureSubSlotData subSlotData = value.GetSubSlotData(i);
								val2.SubFurnitureIds.Add(subSlotData.GetPlacedFurnitureConfigId());
							}
							val.FurnitureDiySlotInfos.Add(val2);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val3 = Net.Instance.CallAsync((ERequestMessageId)21389, (IMessage)(object)val, 0).GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CFurnitureSaveRequestAsync_003Ed__5>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				FurnitureDiySaveResponse val4 = (FurnitureDiySaveResponse)val3.GetResult();
				if (val4 == null)
				{
					result = false;
				}
				else if ((int)val4.ErrCode == 0)
				{
					furnitureController.OnFurnitureSaveResponse(areaData, val4.Atmosphere);
					ScrollingTipsController.Instance.ShowTipsByTextId("DIY_SaveSuccess_Tip");
					result = true;
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrCode, 25998);
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadAllFurnitureSceneItemByAreaDataAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureAreaData areaData;

		public Func<int, bool> filter;

		public FurnitureController _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureController furnitureController = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					int mapId = areaData.GetMapId();
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					IEnumerator<KeyValuePair<int, FurnitureSceneSlotData>> enumerator = areaData.GetSceneSlotDataMap().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, FurnitureSceneSlotData> current = enumerator.Current;
							int key = current.Key;
							FurnitureSceneSlotData value = current.Value;
							int placedFurnitureConfigId = value.GetPlacedFurnitureConfigId();
							if (placedFurnitureConfigId <= 0)
							{
								continue;
							}
							if (filter(placedFurnitureConfigId))
							{
								list.Add(furnitureController.LoadRootFurnitureSceneItemAsync(mapId, key, value.GetPlacedFurnitureConfigId(), bShow: true));
							}
							for (int i = 0; i < value.GetSubSlotDataListLength(); i++)
							{
								FurnitureSubSlotData subSlotData = value.GetSubSlotData(i);
								int placedFurnitureConfigId2 = subSlotData.GetPlacedFurnitureConfigId();
								if (placedFurnitureConfigId2 > 0 && filter(placedFurnitureConfigId2))
								{
									list.Add(furnitureController.LoadSubFurnitureSceneItemAsync(mapId, key, value.GetPlacedFurnitureConfigId(), subSlotData.GetSlotIndex(), subSlotData.GetPlacedFurnitureConfigId(), bShow: true));
								}
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CLoadAllFurnitureSceneItemByAreaDataAsync_003Ed__20>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool[] result = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 < result.Length)
					{
						if (!result[num2])
						{
							result2 = false;
							break;
						}
						num2++;
						continue;
					}
					result2 = true;
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CLoadAllFurnitureSceneItemByMapIdAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int mapId;

		public FurnitureController _003C_003E4__this;

		public Func<int, bool> filter;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureController furnitureController = _003C_003E4__this;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					Dictionary<int, FurnitureAreaData>.ValueCollection.Enumerator enumerator = FurnitureModel.Instance.FurnitureAreaDataMap.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FurnitureAreaData current = enumerator.Current;
							if (current.GetMapId() == mapId)
							{
								list.Add(furnitureController.LoadAllFurnitureSceneItemByAreaDataAsync(current, filter));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CLoadAllFurnitureSceneItemByMapIdAsync_003Ed__19>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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
	private struct _003CLoadRootFurnitureSceneItemAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int furnitureConfigId;

		public int slotEntityId;

		public int mapId;

		public bool bShow;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (furnitureConfigId <= 0)
				{
					result = false;
				}
				else
				{
					FurnitureSceneItemManager furnitureSceneItemManager = FurnitureModel.Instance.FurnitureSceneItemManager;
					if (furnitureSceneItemManager.HasRootFurnitureSceneItem(slotEntityId))
					{
						result = false;
					}
					else
					{
						Transform rootFurnitureTransform = FurnitureModel.Instance.GetRootFurnitureTransform(mapId, slotEntityId);
						if (rootFurnitureTransform != null)
						{
							val = furnitureSceneItemManager.LoadRootFurnitureSceneItemAsync(slotEntityId, furnitureConfigId, rootFurnitureTransform, bShow).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadRootFurnitureSceneItemAsync_003Ed__21>(ref val, ref this);
								return;
							}
							goto IL_00c9;
						}
						result = false;
					}
				}
				goto end_IL_0007;
				IL_00c9:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadSubFurnitureSceneItemAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int furnitureConfigId;

		public int slotEntityId;

		public int slotIndex;

		public int mapId;

		public int rootFurnitureConfigId;

		public bool bShow;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (furnitureConfigId <= 0)
				{
					result = false;
				}
				else
				{
					FurnitureSceneItemManager furnitureSceneItemManager = FurnitureModel.Instance.FurnitureSceneItemManager;
					if (furnitureSceneItemManager.HasSubFurnitureSceneItem(slotEntityId, slotIndex))
					{
						result = false;
					}
					else
					{
						Transform subFurnitureTransform = FurnitureModel.Instance.GetSubFurnitureTransform(mapId, slotEntityId, rootFurnitureConfigId, slotIndex);
						if (subFurnitureTransform != null)
						{
							val = furnitureSceneItemManager.LoadSubFurnitureSceneItemAsync(slotEntityId, furnitureConfigId, slotIndex, subFurnitureTransform, bShow).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadSubFurnitureSceneItemAsync_003Ed__22>(ref val, ref this);
								return;
							}
							goto IL_00e1;
						}
						result = false;
					}
				}
				goto end_IL_0007;
				IL_00e1:
				result = val.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COpenFurnitureShopViewAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int goodsId;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0166;
				}
				FurnitureModel instance = FurnitureModel.Instance;
				Nullable gameplayConfigById = FurnitureConfig.Instance.GetGameplayConfigById(instance.HandleId);
				if (gameplayConfigById.HasValue)
				{
					CreatureModel instance2 = CreatureModel.Instance;
					object obj;
					SpringFestival value;
					if (instance2 == null)
					{
						obj = null;
					}
					else
					{
						value = gameplayConfigById.Value;
						obj = instance2.GetEntityByPbDataId(value.ShopNpcEntityId);
					}
					bool flag = obj == null;
					FurnitureShopViewOpenData furnitureShopViewOpenData = new FurnitureShopViewOpenData();
					value = gameplayConfigById.Value;
					furnitureShopViewOpenData.ShopId = value.ShopId;
					int npcEntityId;
					if (!flag)
					{
						value = gameplayConfigById.Value;
						npcEntityId = value.ShopNpcEntityId;
					}
					else
					{
						value = gameplayConfigById.Value;
						npcEntityId = value.SpareShopNpcEntityId;
					}
					furnitureShopViewOpenData.NpcEntityId = npcEntityId;
					value = gameplayConfigById.Value;
					furnitureShopViewOpenData.NpcName = value.ShopNpcName;
					value = gameplayConfigById.Value;
					furnitureShopViewOpenData.NpcDesc = value.ShopNpcSpeak;
					value = gameplayConfigById.Value;
					furnitureShopViewOpenData.NpcStartMontagePath = value.ShopNpcStartMontage;
					furnitureShopViewOpenData.GoodsId = goodsId;
					furnitureShopViewOpenData.UseSpareShopNpc = flag;
					FurnitureShopViewOpenData param = furnitureShopViewOpenData;
					val = UiManager.Instance.OpenViewAsync(EUiViewName.FurnitureShopView, param).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenFurnitureShopViewAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0166;
				}
				result = false;
				goto end_IL_0007;
				IL_0166:
				result = val.GetResult().HasValue;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CPlaceFurnitureAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IFurnitureSceneItemPlaceContext placeContext;

		public FurnitureController _003C_003E4__this;

		private int _003CslotEntityId_003E5__2;

		private int _003CsubSlotIndex_003E5__3;

		private FurnitureSceneSlotData _003CsceneSlotData_003E5__4;

		private bool _003CbPlaceRootFurniture_003E5__5;

		private FurnitureSceneItemManager _003CsceneItemManager_003E5__6;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureController furnitureController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ec;
				}
				IFurnitureAreaSlotContext areaSlotContext = placeContext.AreaSlotContext;
				FurnitureAreaData areaData = areaSlotContext.AreaData;
				IFurnitureSlotContext slotContext = areaSlotContext.SlotContext;
				_003CslotEntityId_003E5__2 = slotContext.SlotEntityId;
				_003CsubSlotIndex_003E5__3 = slotContext.SubSlotIndex;
				int furnitureId = placeContext.FurnitureId;
				bool keepSubFurniture = placeContext.KeepSubFurniture;
				_003CsceneSlotData_003E5__4 = areaData.GetSceneSlotData(_003CslotEntityId_003E5__2);
				if (_003CsceneSlotData_003E5__4 != null)
				{
					_003CbPlaceRootFurniture_003E5__5 = _003CsubSlotIndex_003E5__3 == -1;
					FurnitureSceneSlotData furnitureSceneSlotData = new FurnitureSceneSlotData();
					furnitureSceneSlotData.DeepCopy(_003CsceneSlotData_003E5__4);
					areaData.SetSlotPlacedData(_003CslotEntityId_003E5__2, _003CsubSlotIndex_003E5__3, furnitureId);
					if ((_003CbPlaceRootFurniture_003E5__5 & keepSubFurniture) && furnitureSceneSlotData != null)
					{
						List<FurnitureSubSlotData>.Enumerator enumerator = furnitureSceneSlotData.GetSubSlotDataList().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								FurnitureSubSlotData current = enumerator.Current;
								int slotIndex = current.GetSlotIndex();
								int placedFurnitureConfigId = current.GetPlacedFurnitureConfigId();
								if (placedFurnitureConfigId > 0)
								{
									FurnitureSubSlotData subSlotData = _003CsceneSlotData_003E5__4.GetSubSlotData(slotIndex);
									if (subSlotData != null && subSlotData.CheckCanPlace(placedFurnitureConfigId))
									{
										areaData.SetSlotPlacedData(_003CslotEntityId_003E5__2, slotIndex, placedFurnitureConfigId);
									}
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					areaData.UpdateAtmosphere();
					List<UniTask> list = new List<UniTask>();
					_003CsceneItemManager_003E5__6 = FurnitureModel.Instance.FurnitureSceneItemManager;
					if (_003CbPlaceRootFurniture_003E5__5)
					{
						_003CsceneItemManager_003E5__6.MarkFurnitureSceneItemAsNeedUnload(_003CslotEntityId_003E5__2, -1);
						for (int i = 0; i < _003CsceneSlotData_003E5__4.GetSubSlotDataListLength(); i++)
						{
							if (_003CsceneSlotData_003E5__4.GetSubSlotData(i).GetPlacedFurnitureConfigId() > 0)
							{
								_003CsceneItemManager_003E5__6.MarkFurnitureSceneItemAsNeedUnload(_003CslotEntityId_003E5__2, i);
							}
						}
					}
					else
					{
						_003CsceneItemManager_003E5__6.MarkFurnitureSceneItemAsNeedUnload(_003CslotEntityId_003E5__2, _003CsubSlotIndex_003E5__3);
					}
					int mapId = areaData.GetMapId();
					if (_003CbPlaceRootFurniture_003E5__5)
					{
						list.Add(furnitureController.LoadRootFurnitureSceneItemAsync(mapId, _003CslotEntityId_003E5__2, furnitureId, bShow: false).AsUniTask());
						for (int j = 0; j < _003CsceneSlotData_003E5__4.GetSubSlotDataListLength(); j++)
						{
							FurnitureSubSlotData subSlotData2 = _003CsceneSlotData_003E5__4.GetSubSlotData(j);
							if (subSlotData2.GetPlacedFurnitureConfigId() > 0)
							{
								list.Add(furnitureController.LoadSubFurnitureSceneItemAsync(mapId, _003CslotEntityId_003E5__2, furnitureId, j, subSlotData2.GetPlacedFurnitureConfigId(), bShow: false).AsUniTask());
							}
						}
					}
					else
					{
						list.Add(furnitureController.LoadSubFurnitureSceneItemAsync(mapId, _003CslotEntityId_003E5__2, _003CsceneSlotData_003E5__4.GetPlacedFurnitureConfigId(), _003CsubSlotIndex_003E5__3, furnitureId, bShow: false).AsUniTask());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaceFurnitureAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_02ec;
				}
				goto end_IL_000e;
				IL_02ec:
				val.GetResult();
				_003CsceneItemManager_003E5__6.DoUnloadNeedUnloadedSceneItem();
				if (_003CbPlaceRootFurniture_003E5__5)
				{
					_003CsceneItemManager_003E5__6.ShowRootFurnitureSceneItem(_003CslotEntityId_003E5__2);
					for (int k = 0; k < _003CsceneSlotData_003E5__4.GetSubSlotDataListLength(); k++)
					{
						if (_003CsceneSlotData_003E5__4.GetSubSlotData(k).GetPlacedFurnitureConfigId() > 0)
						{
							_003CsceneItemManager_003E5__6.ShowSubFurnitureSceneItem(_003CslotEntityId_003E5__2, k);
						}
					}
				}
				else
				{
					_003CsceneItemManager_003E5__6.ShowSubFurnitureSceneItem(_003CslotEntityId_003E5__2, _003CsubSlotIndex_003E5__3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsceneSlotData_003E5__4 = null;
				_003CsceneItemManager_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsceneSlotData_003E5__4 = null;
			_003CsceneItemManager_003E5__6 = null;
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
	private struct _003CTeleportToAreaAsync_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int areaId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Expected Obj, but got Unknown
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(areaId);
				if (furnitureAreaConfig.HasValue)
				{
					SpringFestivalArea value = furnitureAreaConfig.Value;
					Vector value2 = value.TeleportLocation.Value;
					double num2 = value2.X;
					value = furnitureAreaConfig.Value;
					value2 = value.TeleportLocation.Value;
					double num3 = value2.Y;
					value = furnitureAreaConfig.Value;
					value2 = value.TeleportLocation.Value;
					Vector val2 = Vector.Create(num2, num3, (double)value2.Z);
					value = furnitureAreaConfig.Value;
					Nullable teleportRotator = value.TeleportRotator;
					value2 = teleportRotator.Value;
					float y = value2.Y;
					value2 = teleportRotator.Value;
					float z = value2.Z;
					value2 = teleportRotator.Value;
					Rotator val3 = new Rotator(y, z, value2.X);
					val = TeleportController.Instance.TeleportPlayer(new ITeleportContextParam
					{
						ClientReason = "TeleportToAreaAsync",
						TargetPosition = val2.ToUeVector(false),
						TargetRotation = (IRotator?)(object)val3.ToUeRotator(),
						TeleportMode = ETeleportMode.NoLoading
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportToAreaAsync_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				goto end_IL_0007;
				IL_017a:
				val.GetResult();
				end_IL_0007:;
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

	private static FurnitureController? _Instance;

	public static FurnitureController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnAddEntity));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnAddEntity));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)16024, (Action<IMessage, CallbackStatus>)OnUnlockAreaNotify);
		Net.Instance.Register((ENotifyMessageId)29232, (Action<IMessage, CallbackStatus>)OnFurnitureUnlockNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16024);
		Net.Instance.UnRegister((ENotifyMessageId)29232);
	}

	public void UpdateData(int protoHandleId, int mapId, AreaInfo[] areaInfos, int[] unlockFurnitureIds)
	{
		FurnitureModel.Instance.UpdateFurnitureInfo(protoHandleId, mapId, areaInfos, unlockFurnitureIds);
		CheckToLoadAllFurnitureSceneItem();
		EventSystem.Instance.Emit(EEventName.UpdateFurnitureEntranceRedDot);
	}

	[AsyncStateMachine(typeof(_003CFurnitureSaveRequestAsync_003Ed__5))]
	public UniTask<bool> FurnitureSaveRequestAsync(FurnitureAreaData areaData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFurnitureSaveRequestAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.areaData = areaData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFurnitureSaveRequestAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnFurnitureSaveResponse(FurnitureAreaData areaData, int newAtmosphere)
	{
		areaData.SetAtmosphere(newAtmosphere);
		FurnitureAreaData furnitureAreaData = new FurnitureAreaData();
		furnitureAreaData.DeepCopy(areaData);
		FurnitureModel.Instance.FurnitureAreaDataMap[areaData.GetAreaId()] = furnitureAreaData;
	}

	private void OnUnlockAreaNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		SpringFestivalAreaUnlockNotify val = (SpringFestivalAreaUnlockNotify)msg;
		if (val == null)
		{
			return;
		}
		FurnitureModel instance = FurnitureModel.Instance;
		int handleId = instance.HandleId;
		if (handleId != val.ActivityId)
		{
			return;
		}
		if (val.IsFullLoad)
		{
			instance.ClearCurrentAreaData();
		}
		instance.AddUnlockAreaData((IReadOnlyList<AreaInfo>)val.AreaInfos);
		if (CheckInMap())
		{
			instance.FurnitureEntityVisibleManager.EnableAllFurnitureEntity();
			foreach (AreaInfo areaInfo in val.AreaInfos)
			{
				FurnitureAreaData areaData = instance.GetAreaData(areaInfo.AreaId);
				if (areaData != null)
				{
					LoadAllFurnitureSceneItemByAreaDataAsync(areaData, NonServerFurnitureEntityFilter);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnFurnitureAreaUnlockNotify, handleId, (IReadOnlyList<AreaInfo>)new List<AreaInfo>((IEnumerable<AreaInfo>)val.AreaInfos));
	}

	private void OnFurnitureUnlockNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FurnitureUnlockNotify val = (FurnitureUnlockNotify)msg;
		if (val == null)
		{
			return;
		}
		FurnitureModel instance = FurnitureModel.Instance;
		foreach (int furnitureId in val.FurnitureIds)
		{
			instance.UnlockFurnitureIdSet.Add(furnitureId);
		}
		EventSystem.Instance.Emit(EEventName.OnFurnitureUnlockNotify, instance.HandleId, (IReadOnlyList<int>)val.FurnitureIds);
	}

	private void OnWorldDone()
	{
		CheckToLoadAllFurnitureSceneItem();
	}

	protected override bool OnLeaveLevel()
	{
		UnloadAllFurnitureSceneItem();
		return true;
	}

	private void OnAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		if (CheckInMap())
		{
			FurnitureModel.Instance.FurnitureEntityVisibleManager.TryEnableFurnitureEntity(handle);
		}
	}

	private void CheckToLoadAllFurnitureSceneItem()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (CheckInMap())
		{
			FurnitureModel instance = FurnitureModel.Instance;
			instance.FurnitureEntityVisibleManager.EnableAllFurnitureEntity();
			LoadAllFurnitureSceneItemByMapIdAsync(instance.MapId, NonServerFurnitureEntityFilter);
		}
	}

	public bool CheckInMap()
	{
		if (!WorldMapModel.Instance.IsPlayerInBigWorldInstanceDungeon())
		{
			return false;
		}
		int mapId = FurnitureModel.Instance.MapId;
		return GameModeModel.Instance.MapId == mapId;
	}

	[AsyncStateMachine(typeof(_003COpenFurnitureShopViewAsync_003Ed__14))]
	public UniTask<bool> OpenFurnitureShopViewAsync(int goodsId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenFurnitureShopViewAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.goodsId = goodsId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenFurnitureShopViewAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public Dictionary<int, FurnitureAreaData>? StartEditArea()
	{
		Dictionary<int, FurnitureAreaData> curEditorAreaDataMap = FurnitureModel.Instance.CurEditorAreaDataMap;
		curEditorAreaDataMap.Clear();
		Dictionary<int, FurnitureAreaData> furnitureAreaDataMap = FurnitureModel.Instance.FurnitureAreaDataMap;
		if (furnitureAreaDataMap == null || furnitureAreaDataMap.Count == 0)
		{
			return null;
		}
		foreach (FurnitureAreaData value in furnitureAreaDataMap.Values)
		{
			FurnitureAreaData furnitureAreaData = new FurnitureAreaData();
			furnitureAreaData.DeepCopy(value);
			curEditorAreaDataMap[value.GetAreaId()] = furnitureAreaData;
		}
		return curEditorAreaDataMap;
	}

	public void EndEditArea()
	{
		Dictionary<int, FurnitureAreaData> curEditorAreaDataMap = FurnitureModel.Instance.CurEditorAreaDataMap;
		if (curEditorAreaDataMap != null && curEditorAreaDataMap.Count != 0)
		{
			curEditorAreaDataMap.Clear();
		}
	}

	[AsyncStateMachine(typeof(_003CApplyFurniturePresetAsync_003Ed__17))]
	public UniTask ApplyFurniturePresetAsync(FurnitureAreaData areaData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyFurniturePresetAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.areaData = areaData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyFurniturePresetAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaceFurnitureAsync_003Ed__18))]
	public UniTask PlaceFurnitureAsync(IFurnitureSceneItemPlaceContext placeContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaceFurnitureAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.placeContext = placeContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaceFurnitureAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAllFurnitureSceneItemByMapIdAsync_003Ed__19))]
	public UniTask LoadAllFurnitureSceneItemByMapIdAsync(int mapId, Func<int, bool> filter)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAllFurnitureSceneItemByMapIdAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.filter = filter;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAllFurnitureSceneItemByMapIdAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadAllFurnitureSceneItemByAreaDataAsync_003Ed__20))]
	public UniTask<bool> LoadAllFurnitureSceneItemByAreaDataAsync(FurnitureAreaData areaData, Func<int, bool> filter)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAllFurnitureSceneItemByAreaDataAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.areaData = areaData;
		obj.filter = filter;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAllFurnitureSceneItemByAreaDataAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadRootFurnitureSceneItemAsync_003Ed__21))]
	public UniTask<bool> LoadRootFurnitureSceneItemAsync(int mapId, int slotEntityId, int furnitureConfigId, bool bShow)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRootFurnitureSceneItemAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.mapId = mapId;
		obj.slotEntityId = slotEntityId;
		obj.furnitureConfigId = furnitureConfigId;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRootFurnitureSceneItemAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadSubFurnitureSceneItemAsync_003Ed__22))]
	public UniTask<bool> LoadSubFurnitureSceneItemAsync(int mapId, int slotEntityId, int rootFurnitureConfigId, int slotIndex, int furnitureConfigId, bool bShow)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSubFurnitureSceneItemAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.mapId = mapId;
		obj.slotEntityId = slotEntityId;
		obj.rootFurnitureConfigId = rootFurnitureConfigId;
		obj.slotIndex = slotIndex;
		obj.furnitureConfigId = furnitureConfigId;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSubFurnitureSceneItemAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UnloadRootFurnitureSceneItem(int slotEntityId)
	{
		FurnitureModel.Instance.FurnitureSceneItemManager.UnloadRootFurnitureSceneItem(slotEntityId);
	}

	public void UnloadSubFurnitureSceneItem(int slotEntityId, int slotIndex)
	{
		FurnitureModel.Instance.FurnitureSceneItemManager.UnloadSubFurnitureSceneItem(slotEntityId, slotIndex);
	}

	public void UnloadAllSubFurnitureSceneItem(int slotEntityId)
	{
		FurnitureModel.Instance.FurnitureSceneItemManager.UnloadAllSubFurnitureSceneItem(slotEntityId);
	}

	public void UnloadAllFurnitureSceneItem()
	{
		FurnitureModel.Instance.FurnitureSceneItemManager.UnloadAllFurnitureSceneItem();
	}

	public void UnloadAllServerFurnitureSceneItem()
	{
		FurnitureSceneItemManager furnitureSceneItemManager = FurnitureModel.Instance.FurnitureSceneItemManager;
		foreach (KeyValuePair<int, ISceneSlotItemInfo> item in furnitureSceneItemManager.GetSceneSlotItemInfoMap())
		{
			int key = item.Key;
			ISceneSlotItemInfo value = item.Value;
			FurnitureSceneItemBase rootFurnitureSceneItem = value.RootFurnitureSceneItem;
			if (rootFurnitureSceneItem != null)
			{
				int furnitureConfigId = rootFurnitureSceneItem.FurnitureConfigId;
				if (ServerFurnitureEntityFilter(furnitureConfigId))
				{
					furnitureSceneItemManager.UnloadRootFurnitureSceneItem(key);
				}
			}
			foreach (KeyValuePair<int, FurnitureSceneItemBase> item2 in value.SubFurnitureSceneItemMap)
			{
				int key2 = item2.Key;
				int furnitureConfigId2 = item2.Value.FurnitureConfigId;
				if (ServerFurnitureEntityFilter(furnitureConfigId2))
				{
					furnitureSceneItemManager.UnloadSubFurnitureSceneItem(key, key2);
				}
			}
		}
	}

	public void DoUnloadNeedUnloadedSceneItem()
	{
		FurnitureModel.Instance.FurnitureSceneItemManager.DoUnloadNeedUnloadedSceneItem();
	}

	[AsyncStateMachine(typeof(_003CChangeAreaFurnitureSceneItemsAsync_003Ed__29))]
	public UniTask ChangeAreaFurnitureSceneItemsAsync(FurnitureAreaData oldAreaData, FurnitureAreaData newAreaData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeAreaFurnitureSceneItemsAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.oldAreaData = oldAreaData;
		obj.newAreaData = newAreaData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeAreaFurnitureSceneItemsAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool FurnitureEntityFilter(int furnitureConfigId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(furnitureConfigId);
		if (!furnitureConfig.HasValue)
		{
			return false;
		}
		Furniture value = furnitureConfig.Value;
		return value.EntityId > 0;
	}

	public bool NonServerFurnitureEntityFilter(int furnitureConfigId)
	{
		return !ServerFurnitureEntityFilter(furnitureConfigId);
	}

	public bool ServerFurnitureEntityFilter(int furnitureConfigId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureConfig = FurnitureConfig.Instance.GetFurnitureConfig(furnitureConfigId);
		if (!furnitureConfig.HasValue)
		{
			return false;
		}
		Furniture value = furnitureConfig.Value;
		if (value.EntityId <= 0)
		{
			return false;
		}
		value = furnitureConfig.Value;
		if (value.IsEntityGroup)
		{
			return true;
		}
		return FurnitureModel.Instance.IsSingleEntityFurnitureCanInteract(furnitureConfig.Value);
	}

	public bool AllFurnitureFilter(int furnitureConfigId)
	{
		return true;
	}

	public void SetFurnitureAreaRedDotAsRead(int areaId)
	{
		FurnitureModel instance = FurnitureModel.Instance;
		if (instance.SaveLocalDataDelegate != null)
		{
			instance.SaveLocalDataDelegate(instance.HandleId, 0, areaId, 1, 1);
		}
	}

	public void SetFurnitureHandBookItemRedDotAsRead(int furnitureId)
	{
		FurnitureModel instance = FurnitureModel.Instance;
		if (instance.SaveLocalDataDelegate != null)
		{
			instance.SaveLocalDataDelegate(instance.HandleId, 0, furnitureId, 2, 1);
		}
	}

	public void SetAllFurnitureHandBookItemRedDotAsRead()
	{
		FurnitureModel instance = FurnitureModel.Instance;
		if (instance.SaveLocalDataDelegate == null)
		{
			return;
		}
		foreach (int item in instance.UnlockFurnitureIdSet)
		{
			SetFurnitureHandBookItemRedDotAsRead(item);
		}
	}

	public void SetFurnitureShopItemRedDotAsRead(int goodsId)
	{
		FurnitureModel instance = FurnitureModel.Instance;
		if (instance.SaveLocalDataDelegate != null)
		{
			instance.SaveLocalDataDelegate(instance.HandleId, 0, goodsId, 4, 1);
		}
	}

	public void SetAllFurnitureShopItemRedDotAsRead()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfigById = FurnitureConfig.Instance.GetGameplayConfigById(FurnitureModel.Instance.HandleId);
		if (!gameplayConfigById.HasValue)
		{
			return;
		}
		SpringFestival value = gameplayConfigById.Value;
		int shopId = value.ShopId;
		List<PayShopGoods> payShopTabData = PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)shopId);
		if (payShopTabData == null)
		{
			return;
		}
		foreach (PayShopGoods item in payShopTabData)
		{
			if (FurnitureModel.Instance.CheckFurnitureShopItemRedDotByData(item))
			{
				SetFurnitureShopItemRedDotAsRead(item.GetGoodsId());
			}
		}
	}

	public void SetFurnitureDesignItemRedDotAsRead(int furnitureId)
	{
		FurnitureModel instance = FurnitureModel.Instance;
		if (instance.SaveLocalDataDelegate != null)
		{
			instance.SaveLocalDataDelegate(instance.HandleId, 0, furnitureId, 3, 1);
		}
	}

	public void TryJumpToFurnitureGift(Furniture furnitureConfig)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (furnitureConfig.SourceType != 2)
		{
			return;
		}
		int getWayId = furnitureConfig.GetWayId;
		if (getWayId <= 0)
		{
			return;
		}
		if ((int)QuestNewModel.Instance.GetQuestState(getWayId) == 2)
		{
			UiManager.Instance.OpenView(EUiViewName.SpringManorQuestView, getWayId);
			return;
		}
		IQuest questConfig = QuestNewModel.Instance.GetQuestConfig(getWayId);
		if (questConfig != null)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(questConfig.TidName, (string)null);
			ScrollingTipsController.Instance.ShowTipsByTextId("DIY_RolePresentTip", localTextNew);
		}
	}

	public void OpenFurnitureAreaSelectView()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		FurnitureModel instance = FurnitureModel.Instance;
		IReadOnlyList<SpringFestivalArea> furnitureAreaConfigList = FurnitureConfig.Instance.GetFurnitureAreaConfigList();
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		int? num = entityHandle?.Id;
		if (!num.HasValue)
		{
			return;
		}
		WorldEntity entity = entityHandle.Entity;
		if (entity == null)
		{
			return;
		}
		CharacterActionComponent characterActionComponent = ((Entity)entity).CheckGetComponent<CharacterActionComponent>();
		if (characterActionComponent != null && characterActionComponent.IsSitDown)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DIY_SitDecBanned_Tips");
			return;
		}
		int num2 = 0;
		foreach (SpringFestivalArea item in furnitureAreaConfigList)
		{
			SpringFestivalArea current = item;
			int id = current.Id;
			if (!instance.GetAreaIsUnlock(id))
			{
				continue;
			}
			int[] rangeEntityListArray = current.GetRangeEntityListArray();
			CreatureModel instance2 = CreatureModel.Instance;
			int[] array = rangeEntityListArray;
			foreach (int pbDataId in array)
			{
				int entityIdByPbDataId = instance2.GetEntityIdByPbDataId(pbDataId);
				EntityHandle entityById = instance2.GetEntityById(entityIdByPbDataId);
				if (entityById != null)
				{
					WorldEntity? entity2 = entityById.Entity;
					RangeComponent rangeComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<RangeComponent>() : null);
					if (rangeComponent != null && rangeComponent.IsEntityInRange(num.Value))
					{
						num2 = id;
						break;
					}
				}
			}
			if (num2 > 0)
			{
				break;
			}
		}
		UiManager.Instance.OpenView(EUiViewName.FurnitureAreaSelectView, num2);
	}

	[AsyncStateMachine(typeof(_003CTeleportToAreaAsync_003Ed__42))]
	public UniTask TeleportToAreaAsync(int areaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportToAreaAsync_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.areaId = areaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportToAreaAsync_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FurnitureDesignReport(IFurnitureDesignReportContext context)
	{
		FurnitureDesignLogEvent furnitureDesignLogEvent = new FurnitureDesignLogEvent();
		FurnitureModel instance = FurnitureModel.Instance;
		furnitureDesignLogEvent.i_area_id = context.AreaId;
		furnitureDesignLogEvent.i_type = (int)context.OperationType;
		furnitureDesignLogEvent.i_old_furniture_id = context.OldFurnitureId.GetValueOrDefault();
		furnitureDesignLogEvent.i_new_furniture_id = context.NewFurnitureId.GetValueOrDefault();
		furnitureDesignLogEvent.i_slot_id = context.SlotContext?.SlotEntityId ?? 0;
		furnitureDesignLogEvent.i_sub_slot_index = context.SlotContext?.SubSlotIndex ?? 0;
		furnitureDesignLogEvent.i_if_finish = (instance.GetFurniturePresetFunctionIsUnlocked() ? 1 : 0);
		furnitureDesignLogEvent.s_trace_id = TimeUtil.Instance.GetServerTimeStamp().ToString();
		LogReportController.Instance.LogReport(furnitureDesignLogEvent);
	}

	public void FurnitureSaveReport(IFurnitureSaveReportContext context)
	{
		FurnitureSaveLogEvent furnitureSaveLogEvent = new FurnitureSaveLogEvent();
		furnitureSaveLogEvent.i_area_id = context.AreaId;
		FurnitureAreaData oldAreaData = context.OldAreaData;
		FurnitureAreaData newAreaData = context.NewAreaData;
		furnitureSaveLogEvent.o_old_place = CoverAreaDataToReportData(oldAreaData);
		furnitureSaveLogEvent.o_new_place = CoverAreaDataToReportData(newAreaData);
		furnitureSaveLogEvent.o_diff = GetAreaDataDiffToLogData(oldAreaData, newAreaData);
		furnitureSaveLogEvent.i_old_atmosphere = oldAreaData.GetAtmosphere();
		furnitureSaveLogEvent.i_new_atmosphere = newAreaData.GetAtmosphere();
		furnitureSaveLogEvent.i_is_save = (context.IsSave ? 1 : 0);
		furnitureSaveLogEvent.s_trace_id = TimeUtil.Instance.GetServerTimeStamp().ToString();
		LogReportController.Instance.LogReport(furnitureSaveLogEvent);
	}

	public List<FurniturePlaceLogData> CoverAreaDataToReportData(FurnitureAreaData areaData)
	{
		List<FurniturePlaceLogData> list = new List<FurniturePlaceLogData>();
		foreach (KeyValuePair<int, FurnitureSceneSlotData> item in areaData.GetSceneSlotDataMap())
		{
			int key = item.Key;
			FurnitureSceneSlotData value = item.Value;
			FurniturePlaceLogData furniturePlaceLogData = new FurniturePlaceLogData();
			furniturePlaceLogData.i_furniture_id = value.GetPlacedFurnitureConfigId();
			furniturePlaceLogData.i_slot_id = key;
			furniturePlaceLogData.i_sub_slot_index = -1;
			list.Add(furniturePlaceLogData);
			foreach (FurnitureSubSlotData subSlotData in value.GetSubSlotDataList())
			{
				FurniturePlaceLogData furniturePlaceLogData2 = new FurniturePlaceLogData();
				furniturePlaceLogData2.i_furniture_id = subSlotData.GetPlacedFurnitureConfigId();
				furniturePlaceLogData2.i_slot_id = key;
				furniturePlaceLogData2.i_sub_slot_index = subSlotData.GetSlotIndex();
				list.Add(furniturePlaceLogData2);
			}
		}
		return list;
	}

	public List<FurniturePlaceDiffLogData> GetAreaDataDiffToLogData(FurnitureAreaData oldAreaData, FurnitureAreaData newAreaData)
	{
		List<FurniturePlaceDiffLogData> list = new List<FurniturePlaceDiffLogData>();
		foreach (KeyValuePair<int, FurnitureSceneSlotData> item in oldAreaData.GetSceneSlotDataMap())
		{
			int key = item.Key;
			FurnitureSceneSlotData value = item.Value;
			FurnitureSceneSlotData sceneSlotData = newAreaData.GetSceneSlotData(key);
			int placedFurnitureConfigId = value.GetPlacedFurnitureConfigId();
			int placedFurnitureConfigId2 = sceneSlotData.GetPlacedFurnitureConfigId();
			if (placedFurnitureConfigId != placedFurnitureConfigId2)
			{
				FurniturePlaceDiffLogData furniturePlaceDiffLogData = new FurniturePlaceDiffLogData();
				furniturePlaceDiffLogData.i_slot_id = key;
				furniturePlaceDiffLogData.i_sub_slot_index = -1;
				furniturePlaceDiffLogData.i_old_furniture_id = placedFurnitureConfigId;
				furniturePlaceDiffLogData.i_new_furniture_id = placedFurnitureConfigId2;
				list.Add(furniturePlaceDiffLogData);
			}
			int subSlotDataListLength = value.GetSubSlotDataListLength();
			for (int i = 0; i < subSlotDataListLength; i++)
			{
				FurnitureSubSlotData subSlotData = value.GetSubSlotData(i);
				FurnitureSubSlotData subSlotData2 = sceneSlotData.GetSubSlotData(i);
				int placedFurnitureConfigId3 = subSlotData.GetPlacedFurnitureConfigId();
				int num = 0;
				if (subSlotData2 != null)
				{
					num = subSlotData2.GetPlacedFurnitureConfigId();
				}
				if (placedFurnitureConfigId3 != num)
				{
					FurniturePlaceDiffLogData furniturePlaceDiffLogData2 = new FurniturePlaceDiffLogData();
					furniturePlaceDiffLogData2.i_slot_id = key;
					furniturePlaceDiffLogData2.i_sub_slot_index = i;
					furniturePlaceDiffLogData2.i_old_furniture_id = placedFurnitureConfigId3;
					furniturePlaceDiffLogData2.i_new_furniture_id = num;
					list.Add(furniturePlaceDiffLogData2);
				}
			}
			int subSlotDataListLength2 = sceneSlotData.GetSubSlotDataListLength();
			for (int j = subSlotDataListLength; j < subSlotDataListLength2; j++)
			{
				int placedFurnitureConfigId4 = sceneSlotData.GetSubSlotData(j).GetPlacedFurnitureConfigId();
				FurniturePlaceDiffLogData furniturePlaceDiffLogData3 = new FurniturePlaceDiffLogData();
				furniturePlaceDiffLogData3.i_slot_id = key;
				furniturePlaceDiffLogData3.i_sub_slot_index = j;
				furniturePlaceDiffLogData3.i_old_furniture_id = 0;
				furniturePlaceDiffLogData3.i_new_furniture_id = placedFurnitureConfigId4;
				list.Add(furniturePlaceDiffLogData3);
			}
		}
		return list;
	}

	public static FurnitureController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FurnitureController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FurnitureController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
