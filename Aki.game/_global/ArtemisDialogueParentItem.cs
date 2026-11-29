using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ArtemisDialogueParentItem : UiPanelBase
{
	private class EComponents
	{
		public const int LeftItem = 0;

		public const int RightItem = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddDialogueItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isLeft;

		public ArtemisDialogueParentItem _003C_003E4__this;

		public IArtemisChatItemData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisDialogueParentItem artemisDialogueParentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008b;
				}
				if (num != 1)
				{
					UniTask val2;
					if (isLeft)
					{
						artemisDialogueParentItem.LeftIndex++;
						val2 = artemisDialogueParentItem.AddLeftItem(data);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDialogueItem_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_008b;
					}
					artemisDialogueParentItem.RightIndex++;
					val2 = artemisDialogueParentItem.AddRightItem(data);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddDialogueItem_003Ed__11>(ref val, ref this);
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
				goto end_IL_000e;
				IL_008b:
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
	private struct _003CAddLeftItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IArtemisChatItemData data;

		public ArtemisDialogueParentItem _003C_003E4__this;

		private ArtemisChatLeftItem _003CchatItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisDialogueParentItem artemisDialogueParentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ee;
				}
				if (data != null)
				{
					if (artemisDialogueParentItem.LeftIndex >= (artemisDialogueParentItem.LeftItemList?.Count ?? 0))
					{
						UUIItem item = artemisDialogueParentItem.GetItem(0);
						if (item != null)
						{
							_003CchatItem_003E5__2 = new ArtemisChatLeftItem();
							UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)artemisDialogueParentItem.RootItem);
							artemisDialogueParentItem.LeftItemList.Add(_003CchatItem_003E5__2);
							artemisDialogueParentItem.CacheItemList.Add(val2);
							UniTask val3 = _003CchatItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddLeftItem_003Ed__15>(ref val, ref this);
								return;
							}
							goto IL_00ee;
						}
					}
					else
					{
						ArtemisChatLeftItem artemisChatLeftItem = artemisDialogueParentItem.LeftItemList[artemisDialogueParentItem.LeftIndex];
						artemisChatLeftItem?.SetUiActive(visibility: true);
						artemisChatLeftItem?.SetContent(data);
						UUIItem val4 = artemisChatLeftItem?.GetRootItem();
						if (val4 != null)
						{
							artemisDialogueParentItem.CacheItemList.Add(val4);
						}
					}
				}
				goto end_IL_000e;
				IL_00ee:
				val.GetResult();
				_003CchatItem_003E5__2.SetContent(data);
				_003CchatItem_003E5__2 = null;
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
	private struct _003CAddRightItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisDialogueParentItem _003C_003E4__this;

		public IArtemisChatItemData data;

		private ArtemisChatRightItem _003CchatItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisDialogueParentItem artemisDialogueParentItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				if (artemisDialogueParentItem.RightIndex >= (artemisDialogueParentItem.RightItemList?.Count ?? 0))
				{
					UUIItem item = artemisDialogueParentItem.GetItem(1);
					if (item != null)
					{
						_003CchatItem_003E5__2 = new ArtemisChatRightItem();
						UUIItem val2 = LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)artemisDialogueParentItem.RootItem);
						artemisDialogueParentItem.RightItemList.Add(_003CchatItem_003E5__2);
						artemisDialogueParentItem.CacheItemList.Add(val2);
						UniTask val3 = _003CchatItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddRightItem_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_00e1;
					}
				}
				else
				{
					ArtemisChatRightItem artemisChatRightItem = artemisDialogueParentItem.RightItemList[artemisDialogueParentItem.RightIndex];
					artemisChatRightItem?.SetUiActive(visibility: true);
					artemisChatRightItem?.SetContent(data);
					UUIItem val4 = artemisChatRightItem?.GetRootItem();
					if (val4 != null)
					{
						artemisDialogueParentItem.CacheItemList.Add(val4);
					}
				}
				goto end_IL_000e;
				IL_00e1:
				val.GetResult();
				_003CchatItem_003E5__2.SetContent(data);
				_003CchatItem_003E5__2 = null;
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
	private struct _003CRefreshChatUiItemAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArtemisDialogueParentItem _003C_003E4__this;

		public int[] ids;

		public bool isLockStatus;

		public bool isShowEffect;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ArtemisDialogueParentItem artemisDialogueParentItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					artemisDialogueParentItem.LeftIndex = 0;
					artemisDialogueParentItem.RightIndex = 0;
					artemisDialogueParentItem.CacheItemList.Clear();
					artemisDialogueParentItem.HideAllChatItem();
					List<UniTask> list = new List<UniTask>();
					int[] array = ids;
					foreach (int num2 in array)
					{
						if (num2 <= 0)
						{
							continue;
						}
						Nullable artemisChatConfigById = ArtemisActivityConfig.Instance.GetArtemisChatConfigById(num2);
						if (artemisChatConfigById.HasValue)
						{
							ArtemisChat value;
							string text;
							if (!isLockStatus)
							{
								value = artemisChatConfigById.Value;
								text = value.ChatContent;
							}
							else
							{
								value = artemisChatConfigById.Value;
								text = value.LockChatContent;
							}
							string text2 = text;
							string text3;
							if (!isLockStatus)
							{
								value = artemisChatConfigById.Value;
								text3 = value.ChatTexture;
							}
							else
							{
								value = artemisChatConfigById.Value;
								text3 = value.LockChatTexture;
							}
							string text4 = text3;
							ArtemisChatItemData data = new ArtemisChatItemData
							{
								Content = (text2 ?? ""),
								PicturePath = (text4 ?? ""),
								IsLock = isLockStatus,
								IsShowEffect = isShowEffect
							};
							value = artemisChatConfigById.Value;
							list.Add(artemisDialogueParentItem.AddDialogueItem(value.IsLeft, data));
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshChatUiItemAsync_003Ed__10>(ref val2, ref this);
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
				artemisDialogueParentItem.WaitCallback?.Invoke();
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

	private int LeftIndex;

	private int RightIndex;

	private readonly List<ArtemisChatLeftItem> LeftItemList = new List<ArtemisChatLeftItem>();

	private readonly List<ArtemisChatRightItem> RightItemList = new List<ArtemisChatRightItem>();

	private readonly List<UUIItem> CacheItemList = new List<UUIItem>();

	public Action? WaitCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnBeforeShow()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void RefreshChatUiItem(int[] ids, bool isLockStatus, bool isShowEffect)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshChatUiItemAsync(ids, isLockStatus, isShowEffect));
	}

	[AsyncStateMachine(typeof(_003CRefreshChatUiItemAsync_003Ed__10))]
	public UniTask RefreshChatUiItemAsync(int[] ids, bool isLockStatus, bool isShowEffect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshChatUiItemAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj.isLockStatus = isLockStatus;
		obj.isShowEffect = isShowEffect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshChatUiItemAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddDialogueItem_003Ed__11))]
	public UniTask AddDialogueItem(bool isLeft, IArtemisChatItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CAddDialogueItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isLeft = isLeft;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddDialogueItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideAllChatItem()
	{
		List<ArtemisChatLeftItem> leftItemList = LeftItemList;
		if (leftItemList != null && leftItemList.Count > 0)
		{
			foreach (ArtemisChatLeftItem leftItem in LeftItemList)
			{
				leftItem?.SetUiActive(visibility: false);
			}
		}
		List<ArtemisChatRightItem> rightItemList = RightItemList;
		if (rightItemList == null || rightItemList.Count <= 0)
		{
			return;
		}
		foreach (ArtemisChatRightItem rightItem in RightItemList)
		{
			rightItem?.SetUiActive(visibility: false);
		}
	}

	public UUIItem? GetFirstItem()
	{
		List<UUIItem> cacheItemList = CacheItemList;
		if (cacheItemList != null && cacheItemList.Count > 0)
		{
			return CacheItemList[0];
		}
		return null;
	}

	public UUIItem? GetLastItem()
	{
		List<UUIItem> cacheItemList = CacheItemList;
		if (cacheItemList != null && cacheItemList.Count > 0)
		{
			return CacheItemList[CacheItemList.Count - 1];
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CAddLeftItem_003Ed__15))]
	private UniTask AddLeftItem(IArtemisChatItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddLeftItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddLeftItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddRightItem_003Ed__16))]
	private UniTask AddRightItem(IArtemisChatItemData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddRightItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddRightItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LeftPlayFixDoneLevelSequence()
	{
		List<ArtemisChatLeftItem> leftItemList = LeftItemList;
		if (leftItemList == null || leftItemList.Count <= 0)
		{
			return;
		}
		foreach (ArtemisChatLeftItem leftItem in LeftItemList)
		{
			if (leftItem != null && leftItem.GetActive())
			{
				leftItem.PlayFixDoneLevelSequence();
			}
		}
	}
}
