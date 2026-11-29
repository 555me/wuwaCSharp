using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class UpWeaponGachaPoolItem : GachaPoolItem
{
	private enum EComponent
	{
		ContentRootItem,
		DescItem,
		ThemeTextTexture
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public LevelSequencePlayer levelSeqPlayer;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpWeaponGachaPoolItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UpWeaponGachaPoolItem upWeaponGachaPoolItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					upWeaponGachaPoolItem.DescComponent = new WeaponDescribeComponent();
					UniTask val = upWeaponGachaPoolItem.DescComponent.CreateThenShowByActorAsync(((UActorComponent)upWeaponGachaPoolItem.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
	private struct _003CUpdateByWeaponIdAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpWeaponGachaPoolItem _003C_003E4__this;

		public int weaponId;

		private _003C_003Ec__DisplayClass18_0 _003C_003E8__1;

		private string _003CprefabPath_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UpWeaponGachaPoolItem upWeaponGachaPoolItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012f;
				}
				UUIItem val2;
				if (!upWeaponGachaPoolItem.IsDestroyOrDestroying)
				{
					upWeaponGachaPoolItem.DescComponent.Update(weaponId);
					GachaViewInfo value = upWeaponGachaPoolItem.GachaViewInfo.Value;
					upWeaponGachaPoolItem.SetTextureByPath(value.TextTexture, upWeaponGachaPoolItem.GetTexture(2));
					UUIItem item = upWeaponGachaPoolItem.GetItem(0);
					value = upWeaponGachaPoolItem.GachaViewInfo.Value;
					_003CprefabPath_003E5__2 = value.WeaponPrefabPath;
					upWeaponGachaPoolItem.WeaponItemMap.TryGetValue(_003CprefabPath_003E5__2, out UUIItem value2);
					if (value2 == null || value2 != upWeaponGachaPoolItem.CurWeaponItem)
					{
						upWeaponGachaPoolItem.ResetCurrentShowWeaponItem();
						val2 = value2;
						if (val2 == null)
						{
							_003C_003E8__1 = new _003C_003Ec__DisplayClass18_0();
							val = LguiUtil.Instance.LoadPrefabByAsync(_003CprefabPath_003E5__2, item, null, (EResourceLoadPriority)100).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CUpdateByWeaponIdAsync_003Ed__18>(ref val, ref this);
								return;
							}
							goto IL_012f;
						}
						goto IL_01de;
					}
				}
				goto end_IL_000e;
				IL_012f:
				AActor result = val.GetResult();
				if (result != null)
				{
					UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					val2 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
					if (!upWeaponGachaPoolItem.LevelSequencePlayerMap.TryGetValue(val2, out _003C_003E8__1.levelSeqPlayer))
					{
						_003C_003E8__1.levelSeqPlayer = new LevelSequencePlayer(val2);
						upWeaponGachaPoolItem.LevelSequencePlayerMap.Add(val2, _003C_003E8__1.levelSeqPlayer);
					}
					AActor owner = ((UActorComponent)val2).GetOwner();
					((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).OnSequencePlayEvent.Bind((Action<string, string>)OnSeqEvent);
					upWeaponGachaPoolItem.WeaponItemMap.Add(_003CprefabPath_003E5__2, val2);
					_003C_003E8__1 = null;
					goto IL_01de;
				}
				goto end_IL_000e;
				IL_01de:
				val2.SetUIActive(true);
				upWeaponGachaPoolItem.PlayWeaponStartSeq(val2);
				upWeaponGachaPoolItem.CurWeaponItem = val2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CprefabPath_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CprefabPath_003E5__2 = null;
			_003C_003Et__builder.SetResult();
			void OnSeqEvent(string sequenceName, string eventName)
			{
				if (((_003C_003Ec__DisplayClass18_0)(object)this).levelSeqPlayer != null && ((_003C_003Ec__DisplayClass18_0)(object)this).levelSeqPlayer.IsValid() && sequenceName == "Start" && eventName == "PlayLoop")
				{
					((_003C_003Ec__DisplayClass18_0)(object)this).levelSeqPlayer.PlayLevelSequenceByName("Loop");
				}
			}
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

	private WeaponDescribeComponent? DescComponent;

	private readonly Dictionary<string, UUIItem> WeaponItemMap = new Dictionary<string, UUIItem>();

	private readonly Dictionary<UUIItem, LevelSequencePlayer> LevelSequencePlayerMap = new Dictionary<UUIItem, LevelSequencePlayer>();

	private UUIItem? CurWeaponItem;

	private readonly Queue<int> OperationQueue = new Queue<int>(4);

	private bool Operating;

	private bool IsLock => Operating;

	public UpWeaponGachaPoolItem(GachaDefine.EGachaViewType gachaType)
		: base(gachaType)
	{
	}

	private void Lock()
	{
		Operating = true;
	}

	private void Unlock()
	{
		Operating = false;
		if (OperationQueue.Size != 0)
		{
			int weaponId = OperationQueue.Pop();
			UpdateByWeaponId(weaponId);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnPlayStartSeq()
	{
		if (CurWeaponItem != null)
		{
			PlayWeaponStartSeq(CurWeaponItem);
		}
	}

	protected override void OnAfterHide()
	{
		ResetCurrentShowWeaponItem();
	}

	public override void Refresh()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (GachaViewInfo.HasValue)
		{
			GachaViewInfo value = GachaViewInfo.Value;
			int weaponId = value.GetShowIdListArray()[0];
			UpdateByWeaponId(weaponId);
		}
	}

	private void UpdateByWeaponId(int weaponId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IsLock)
		{
			OperationQueue.Push(weaponId);
			return;
		}
		Lock();
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(UpdateByWeaponIdAsync(weaponId), (Action)Unlock));
	}

	[AsyncStateMachine(typeof(_003CUpdateByWeaponIdAsync_003Ed__18))]
	private UniTask UpdateByWeaponIdAsync(int weaponId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateByWeaponIdAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.weaponId = weaponId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateByWeaponIdAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayWeaponStartSeq(UUIItem weaponItem)
	{
		if (LevelSequencePlayerMap.TryGetValue(weaponItem, out LevelSequencePlayer value))
		{
			value.StopSequenceByKey("Loop");
			value.PlayOrReplaySequenceByName("Start");
		}
	}

	private void StopPlayWeaponItemSequence(UUIItem? weaponItem)
	{
		if (weaponItem != null && LevelSequencePlayerMap.TryGetValue(weaponItem, out LevelSequencePlayer value))
		{
			value.StopCurrentSequence();
		}
	}

	private void ResetCurrentShowWeaponItem()
	{
		if (CurWeaponItem != null)
		{
			CurWeaponItem.SetUIActive(false);
			StopPlayWeaponItemSequence(CurWeaponItem);
			CurWeaponItem = null;
		}
	}
}
