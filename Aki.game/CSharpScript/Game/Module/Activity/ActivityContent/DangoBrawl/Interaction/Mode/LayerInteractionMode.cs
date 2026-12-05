using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;

public sealed class LayerInteractionMode : IInteractionMode
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryExit_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LayerInteractionMode _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private int _003Cround_003E5__2;

		private void MoveNext()
		{
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LayerInteractionMode layerInteractionMode = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011b;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e6;
				}
				if (!layerInteractionMode.IsActive)
				{
					result = true;
				}
				else if (layerInteractionMode.InteractionFsm.IsHolding())
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[LayerInteractionMode] TryExit 拒绝：有道具放不下", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				else
				{
					if (!layerInteractionMode.InteractionFsm.IsSticky())
					{
						List<DangoBrawlBackpackItemData> cleanedItems = new List<DangoBrawlBackpackItemData>();
						DangoBrawlBagOpInfo[] array = layerInteractionMode.CleanupUnplaceableBags(cleanedItems);
						if (!layerInteractionMode.Batched.IsEmpty() || array.Length != 0)
						{
							val = layerInteractionMode.Batched.Flush(array).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryExit_003Ed__16>(ref val, ref this);
								return;
							}
							goto IL_011b;
						}
						goto IL_0235;
					}
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[LayerInteractionMode] TryExit 拒绝：请先放下吸附物品", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_000e;
				IL_0225:
				if (!layerInteractionMode.Batched.IsEmpty())
				{
					if (_003Cround_003E5__2 < 3)
					{
						val = layerInteractionMode.Batched.Flush().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryExit_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_01e6;
					}
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[LayerInteractionMode] 退出补发超过 3 轮仍有新操作，剩余按服务器锚点回滚", default(ReadOnlySpan<(string, object)>));
				}
				goto IL_0235;
				IL_011b:
				if (val.GetResult())
				{
					_003Cround_003E5__2 = 0;
					goto IL_0225;
				}
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[LayerInteractionMode] TryExit 首次 Flush 失败：退出失败，请重试", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_01e6:
				if (val.GetResult())
				{
					_003Cround_003E5__2++;
					goto IL_0225;
				}
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[LayerInteractionMode] TryExit 补发 Flush 失败：退出失败，请重试", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_0235:
				layerInteractionMode.m_IsActive = false;
				DangoBrawlModel.Instance?.GetDataController()?.SetViewLayerMode(value: false);
				layerInteractionMode.Batched.Stop();
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlLayerModeChanged, p1: false);
				result = true;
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

	private readonly ActivityDangoBrawlData Data;

	private readonly BatchedCommitStrategy Batched;

	private readonly InteractionStateMachine InteractionFsm;

	private readonly DropResolver Resolver;

	private bool m_IsActive;

	public EInteractionModeKind Kind => EInteractionModeKind.Layer;

	public bool IsActive => m_IsActive;

	public ICommitStrategy CommitStrategy => Batched;

	public LayerInteractionMode(ActivityDangoBrawlData data, InteractionStateMachine interactionFsm, DropResolver resolver)
	{
		Data = data;
		InteractionFsm = interactionFsm;
		Resolver = resolver;
		Batched = new BatchedCommitStrategy(data);
	}

	public bool AllowInteract(int configId)
	{
		if (IsActive)
		{
			return IsBagConfig(configId);
		}
		return true;
	}

	public bool AllowBuyShopSlot()
	{
		return false;
	}

	private bool IsBagConfig(int configId)
	{
		return DangoBrawlConfig.Instance.GetItemConfigTypeById(configId) == EDangoBrawlItemType.Bag;
	}

	public bool TryEnter()
	{
		if (IsActive)
		{
			return true;
		}
		if (InteractionFsm.IsBlocking())
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[LayerInteractionMode] TryEnter 拒绝：请先处理选中道具", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (ActivityDangoBrawlController.Instance.IsBagOperatePending)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[协议闸门] 拒绝进入分层：上一发背包操作未回包", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		m_IsActive = true;
		Batched.Start();
		DangoBrawlModel.Instance?.GetDataController()?.SetViewLayerMode(value: true);
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlLayerModeChanged, p1: true);
		return true;
	}

	[AsyncStateMachine(typeof(_003CTryExit_003Ed__16))]
	public UniTask<bool> TryExit()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryExit_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryExit_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Discard()
	{
		if (m_IsActive)
		{
			m_IsActive = false;
			DangoBrawlModel.Instance?.GetDataController()?.SetViewLayerMode(value: false);
			Batched.Stop();
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlLayerModeChanged, p1: false);
		}
	}

	public void EnqueueBagToBench(int uid)
	{
		Batched.EnqueueBagToBench(uid);
	}

	private static int CountByTemplateType(List<DangoBrawlBackpackItemData> items, EDangoBrawlTemplateType templateType)
	{
		int num = 0;
		foreach (DangoBrawlBackpackItemData item in items)
		{
			if (item.MyTemplateType == templateType)
			{
				num++;
			}
		}
		return num;
	}

	private DangoBrawlBagOpInfo[] CleanupUnplaceableBags(List<DangoBrawlBackpackItemData> cleanedItems)
	{
		DangoBrawlBackpackData bagpackData = Data.BagpackData;
		DangoBrawlBenchData benchData = Data.BenchData;
		if (bagpackData == null || benchData == null)
		{
			return Array.Empty<DangoBrawlBagOpInfo>();
		}
		List<DangoBrawlBackpackItemData> toRemove = cleanedItems;
		HashSet<int> seenUids = new HashSet<int>();
		foreach (DangoBrawlBackpackItemData item in bagpackData.GetItemList())
		{
			if (item.MyTemplateType != EDangoBrawlTemplateType.Bag)
			{
				continue;
			}
			PanelPos[] panelPosList = DangoBrawlUtil.RotatePanelPosList(item.MyConfigId, item.MyRotation);
			List<DangoBrawlBackpackItemData> overlapItems = bagpackData.GetOverlapItems(item.MyLeftTopPos, panelPosList, item.MyTemplateType, new int[1] { item.MyUid });
			if (overlapItems != null && overlapItems.Count <= 0)
			{
				continue;
			}
			TryAdd(item);
			foreach (DangoBrawlBackpackItemData bagFollowerItem in bagpackData.GetBagFollowerItems(item.MyUid))
			{
				TryAdd(bagFollowerItem);
			}
		}
		foreach (DangoBrawlBackpackItemData item2 in bagpackData.GetItemList())
		{
			if (item2.MyTemplateType == EDangoBrawlTemplateType.Item && !seenUids.Contains(item2.MyUid))
			{
				PanelPos[] panelPosList2 = DangoBrawlUtil.RotatePanelPosList(item2.MyConfigId, item2.MyRotation);
				List<DangoBrawlBackpackItemData> overlapItems2 = bagpackData.GetOverlapItems(item2.MyLeftTopPos, panelPosList2, item2.MyTemplateType, new int[1] { item2.MyUid });
				if (overlapItems2 == null || overlapItems2.Count > 0 || !bagpackData.AreAllCellsHaveBag(item2.MyLeftTopPos, panelPosList2))
				{
					TryAdd(item2);
				}
			}
		}
		if (toRemove.Count == 0)
		{
			return Array.Empty<DangoBrawlBagOpInfo>();
		}
		List<DangoBrawlBagOpInfo> list = new List<DangoBrawlBagOpInfo>(toRemove.Count);
		foreach (DangoBrawlBackpackItemData item3 in toRemove)
		{
			Batched.DropPending(item3.MyUid);
			DangoBrawlBenchItemServerData serverData = DangoBrawlBenchServerData.MakeData(item3.MyUid, item3.MyConfigId);
			bagpackData.RemoveItemData(item3.MyUid);
			benchData.AddItemDataToMap(serverData);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBagOperated, EBagOpKind.BagToBench, item3.MyUid);
			DangoBrawlBagOpInfo val = DangoBrawlBagOpInfo.Create();
			val.FromUid = item3.MyUid;
			val.OpType = (DangoBrawlBagOpType)1;
			list.Add(val);
		}
		return list.ToArray();
		void TryAdd(DangoBrawlBackpackItemData item)
		{
			if (seenUids.Add(item.MyUid))
			{
				toRemove.Add(item);
			}
		}
	}
}
