using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FurnitureSceneItemManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRootFurnitureSceneItemAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int furnitureConfigId;

		public FurnitureSceneItemManager _003C_003E4__this;

		public int slotEntityId;

		public bool bShow;

		public Transform transform;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSceneItemManager furnitureSceneItemManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				if (furnitureConfigId <= 0)
				{
					result = false;
				}
				else
				{
					ISceneSlotItemInfo orCreateSceneSlotItemInfo = furnitureSceneItemManager.GetOrCreateSceneSlotItemInfo(slotEntityId);
					if (orCreateSceneSlotItemInfo.RootFurnitureSceneItem == null)
					{
						FurnitureSceneItemBase furnitureSceneItemBase = (orCreateSceneSlotItemInfo.RootFurnitureSceneItem = furnitureSceneItemManager.CreateFurnitureSceneItem(furnitureConfigId));
						if (bShow)
						{
							val = furnitureSceneItemBase.LoadAndShowAsync(transform).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadRootFurnitureSceneItemAsync_003Ed__8>(ref val, ref this);
								return;
							}
							goto IL_00c7;
						}
						val = furnitureSceneItemBase.LoadAsync(transform).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadRootFurnitureSceneItemAsync_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0133:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00c7:
				result = val.GetResult();
				end_IL_000e:;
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
	private struct _003CLoadSubFurnitureSceneItemAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int furnitureConfigId;

		public FurnitureSceneItemManager _003C_003E4__this;

		public int slotEntityId;

		public int slotIndex;

		public bool bShow;

		public Transform transform;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureSceneItemManager furnitureSceneItemManager = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dd;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				}
				if (furnitureConfigId <= 0)
				{
					result = false;
				}
				else
				{
					ISceneSlotItemInfo orCreateSceneSlotItemInfo = furnitureSceneItemManager.GetOrCreateSceneSlotItemInfo(slotEntityId);
					if (!orCreateSceneSlotItemInfo.SubFurnitureSceneItemMap.ContainsKey(slotIndex))
					{
						FurnitureSceneItemBase furnitureSceneItemBase = furnitureSceneItemManager.CreateFurnitureSceneItem(furnitureConfigId);
						orCreateSceneSlotItemInfo.SubFurnitureSceneItemMap[slotIndex] = furnitureSceneItemBase;
						if (bShow)
						{
							val = furnitureSceneItemBase.LoadAndShowAsync(transform).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadSubFurnitureSceneItemAsync_003Ed__11>(ref val, ref this);
								return;
							}
							goto IL_00dd;
						}
						val = furnitureSceneItemBase.LoadAsync(transform).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadSubFurnitureSceneItemAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0149;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0149:
				result = val.GetResult();
				goto end_IL_000e;
				IL_00dd:
				result = val.GetResult();
				end_IL_000e:;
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

	private readonly Dictionary<int, ISceneSlotItemInfo> SceneSlotItemInfoMap = new Dictionary<int, ISceneSlotItemInfo>();

	private readonly List<FurnitureSceneItemBase> NeedUnloadedSceneItem = new List<FurnitureSceneItemBase>();

	public ISceneSlotItemInfo? GetSceneSlotItemInfo(int slotEntityId)
	{
		if (!SceneSlotItemInfoMap.TryGetValue(slotEntityId, out ISceneSlotItemInfo value))
		{
			return null;
		}
		return value;
	}

	public ISceneSlotItemInfo GetOrCreateSceneSlotItemInfo(int slotEntityId)
	{
		ISceneSlotItemInfo sceneSlotItemInfo = GetSceneSlotItemInfo(slotEntityId);
		if (sceneSlotItemInfo == null)
		{
			sceneSlotItemInfo = new SceneSlotItemInfo
			{
				SlotEntityId = slotEntityId,
				RootFurnitureSceneItem = null,
				SubFurnitureSceneItemMap = new Dictionary<int, FurnitureSceneItemBase>()
			};
			SceneSlotItemInfoMap[slotEntityId] = sceneSlotItemInfo;
		}
		return sceneSlotItemInfo;
	}

	public Dictionary<int, ISceneSlotItemInfo> GetSceneSlotItemInfoMap()
	{
		return SceneSlotItemInfoMap;
	}

	private FurnitureSceneItemBase CreateFurnitureSceneItem(int furnitureConfigId)
	{
		return FurnitureModel.Instance.GetFurnitureSceneItemType(furnitureConfigId) switch
		{
			EFurnitureSceneItemType.SingleLevel => (FurnitureSceneItemBase)new FurnitureSingleLevelItem(furnitureConfigId), 
			EFurnitureSceneItemType.SingleEntity => new FurnitureSingleEntityItem(furnitureConfigId), 
			EFurnitureSceneItemType.GroupEntity => new FurnitureGroupEntityItem(furnitureConfigId), 
			_ => new FurnitureSingleLevelItem(furnitureConfigId), 
		};
	}

	public bool HasRootFurnitureSceneItem(int slotEntityId)
	{
		return GetSceneSlotItemInfo(slotEntityId)?.RootFurnitureSceneItem != null;
	}

	public bool HasSubFurnitureSceneItem(int slotEntityId, int slotIndex)
	{
		return GetSceneSlotItemInfo(slotEntityId)?.SubFurnitureSceneItemMap.ContainsKey(slotIndex) ?? false;
	}

	[AsyncStateMachine(typeof(_003CLoadRootFurnitureSceneItemAsync_003Ed__8))]
	public UniTask<bool> LoadRootFurnitureSceneItemAsync(int slotEntityId, int furnitureConfigId, Transform transform, bool bShow)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRootFurnitureSceneItemAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.slotEntityId = slotEntityId;
		obj.furnitureConfigId = furnitureConfigId;
		obj.transform = transform;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRootFurnitureSceneItemAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UnloadRootFurnitureSceneItem(int slotEntityId)
	{
		ISceneSlotItemInfo sceneSlotItemInfo = GetSceneSlotItemInfo(slotEntityId);
		if (sceneSlotItemInfo != null)
		{
			UnloadRootFurnitureSceneItemInternal(sceneSlotItemInfo);
		}
	}

	private void UnloadRootFurnitureSceneItemInternal(ISceneSlotItemInfo sceneSlotItemInfo)
	{
		FurnitureSceneItemBase rootFurnitureSceneItem = sceneSlotItemInfo.RootFurnitureSceneItem;
		if (rootFurnitureSceneItem != null)
		{
			rootFurnitureSceneItem.Unload();
			sceneSlotItemInfo.RootFurnitureSceneItem = null;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadSubFurnitureSceneItemAsync_003Ed__11))]
	public UniTask<bool> LoadSubFurnitureSceneItemAsync(int slotEntityId, int furnitureConfigId, int slotIndex, Transform transform, bool bShow)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSubFurnitureSceneItemAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.slotEntityId = slotEntityId;
		obj.furnitureConfigId = furnitureConfigId;
		obj.slotIndex = slotIndex;
		obj.transform = transform;
		obj.bShow = bShow;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSubFurnitureSceneItemAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowRootFurnitureSceneItem(int slotEntityId)
	{
		GetSceneSlotItemInfo(slotEntityId)?.RootFurnitureSceneItem?.Show();
	}

	public void ShowSubFurnitureSceneItem(int slotEntityId, int slotIndex)
	{
		ISceneSlotItemInfo sceneSlotItemInfo = GetSceneSlotItemInfo(slotEntityId);
		if (sceneSlotItemInfo != null && sceneSlotItemInfo.SubFurnitureSceneItemMap.TryGetValue(slotIndex, out FurnitureSceneItemBase value))
		{
			value.Show();
		}
	}

	public void UnloadSubFurnitureSceneItem(int slotEntityId, int slotIndex)
	{
		ISceneSlotItemInfo sceneSlotItemInfo = GetSceneSlotItemInfo(slotEntityId);
		if (sceneSlotItemInfo != null)
		{
			UnloadSubFurnitureSceneItemInternal(sceneSlotItemInfo, slotIndex);
		}
	}

	private void UnloadSubFurnitureSceneItemInternal(ISceneSlotItemInfo sceneSlotItemInfo, int slotIndex)
	{
		Dictionary<int, FurnitureSceneItemBase> subFurnitureSceneItemMap = sceneSlotItemInfo.SubFurnitureSceneItemMap;
		if (subFurnitureSceneItemMap.ContainsKey(slotIndex))
		{
			if (subFurnitureSceneItemMap.TryGetValue(slotIndex, out var value))
			{
				value.Unload();
			}
			subFurnitureSceneItemMap.Remove(slotIndex);
		}
	}

	public void UnloadAllSubFurnitureSceneItem(int slotEntityId)
	{
		ISceneSlotItemInfo sceneSlotItemInfo = GetSceneSlotItemInfo(slotEntityId);
		if (sceneSlotItemInfo == null)
		{
			return;
		}
		Dictionary<int, FurnitureSceneItemBase> subFurnitureSceneItemMap = sceneSlotItemInfo.SubFurnitureSceneItemMap;
		foreach (FurnitureSceneItemBase value in subFurnitureSceneItemMap.Values)
		{
			value.Unload();
		}
		subFurnitureSceneItemMap.Clear();
	}

	public void UnloadAllFurnitureSceneItem()
	{
		if (SceneSlotItemInfoMap.Count == 0)
		{
			return;
		}
		foreach (ISceneSlotItemInfo value in SceneSlotItemInfoMap.Values)
		{
			value.RootFurnitureSceneItem?.Unload();
			foreach (FurnitureSceneItemBase value2 in value.SubFurnitureSceneItemMap.Values)
			{
				value2.Unload();
			}
		}
		DoUnloadNeedUnloadedSceneItem();
		SceneSlotItemInfoMap.Clear();
		NeedUnloadedSceneItem.Clear();
	}

	public void MarkFurnitureSceneItemAsNeedUnload(int slotEntityId, int slotIndex)
	{
		ISceneSlotItemInfo orCreateSceneSlotItemInfo = GetOrCreateSceneSlotItemInfo(slotEntityId);
		FurnitureSceneItemBase value;
		if (slotIndex == -1)
		{
			if (orCreateSceneSlotItemInfo.RootFurnitureSceneItem != null)
			{
				MarkSceneItemAsNeedUnloadInternal(orCreateSceneSlotItemInfo.RootFurnitureSceneItem);
				orCreateSceneSlotItemInfo.RootFurnitureSceneItem = null;
			}
		}
		else if (orCreateSceneSlotItemInfo.SubFurnitureSceneItemMap.TryGetValue(slotIndex, out value))
		{
			MarkSceneItemAsNeedUnloadInternal(value);
			orCreateSceneSlotItemInfo.SubFurnitureSceneItemMap.Remove(slotIndex);
		}
	}

	private void MarkSceneItemAsNeedUnloadInternal(FurnitureSceneItemBase sceneItem)
	{
		if (sceneItem != null && !NeedUnloadedSceneItem.Contains(sceneItem))
		{
			sceneItem.MarkAsNeedUnload();
			NeedUnloadedSceneItem.Add(sceneItem);
		}
	}

	public void DoUnloadNeedUnloadedSceneItem()
	{
		if (NeedUnloadedSceneItem.Count == 0)
		{
			return;
		}
		foreach (FurnitureSceneItemBase item in NeedUnloadedSceneItem)
		{
			item.Unload();
		}
		NeedUnloadedSceneItem.Clear();
	}
}
