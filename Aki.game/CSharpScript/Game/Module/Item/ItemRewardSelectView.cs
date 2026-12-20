using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Item;

public class ItemRewardSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBgPrefabs_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Invalid comparison between Unknown and I4
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectView itemRewardSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(itemRewardSelectView.ItemData.GiftPackageId);
				if (giftPackageConfig.HasValue)
				{
					GiftPackage val2 = giftPackageConfig.GetValueOrDefault();
					if ((int)val2.Type == 6)
					{
						List<UniTask> list = new List<UniTask>();
						val2 = giftPackageConfig.Value;
						Dictionary<int, int>.Enumerator enumerator = val2.Content().GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int key = enumerator.Current.Key;
								SelectRoleItemPerformance value = GachaAccumulateConfig.Instance.GetSelectRoleItemPerformance(key).Value;
								string bgPrefabPath = value.BgPrefabPath;
								list.Add(itemRewardSelectView.LoadBgPrefabAsync(key, bgPrefabPath));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBgPrefabs_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_015f;
					}
				}
				Log.Instance.Error((ELogModule)53, (ELogAuthor)28, "找不到礼包配置", new ReadOnlySpan<(string, object)>(("GiftPackageId", (object)itemRewardSelectView.ItemData.GiftPackageId)));
				goto end_IL_000e;
				IL_015f:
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
	private struct _003CLoadBgPrefabAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string path;

		public ItemRewardSelectView _003C_003E4__this;

		public int itemId;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectView itemRewardSelectView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num != 0)
				{
					val = LguiUtil.Instance.LoadPrefabByAsync(path, itemRewardSelectView.GetItem(0), null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadBgPrefabAsync_003Ed__11>(ref val, ref this);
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
					UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					UUIItem val2 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
					val2.SetUIActive(false);
					itemRewardSelectView.RootPrefabMap[itemId] = val2;
					UiSequencePlayer value = new UiSequencePlayer(val2);
					itemRewardSelectView.BgSequencePlayerMap[itemId] = value;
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectView _003C_003E4__this;

		private ItemRewardSelectContent _003Ccontent_003E5__2;

		private Awaiter<ResonantChainOptionLimitInfo?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectView itemRewardSelectView = _003C_003E4__this;
			try
			{
				Awaiter<ResonantChainOptionLimitInfo> val2;
				Awaiter val;
				UniTask val3;
				ResonantChainOptionLimitInfo result;
				SelectRolePerformance value;
				string prefabPath;
				string resourcePath;
				switch (num)
				{
				default:
					val2 = GachaAccumulateController.Instance.GetResonantChainOptionLimitInfoAsync().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ResonantChainOptionLimitInfo>, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0149:
					val.GetResult();
					itemRewardSelectView.ItemRewardSelectContent = _003Ccontent_003E5__2;
					itemRewardSelectView.ItemRewardSelectContent.SetOnClickBackButtonCallBack(itemRewardSelectView.OnClickBackButton);
					itemRewardSelectView.ItemRewardSelectContent.SetOnSelectItemCallBack(itemRewardSelectView.OnSelectItem);
					itemRewardSelectView.ItemRewardSelectContent.SetOnConfirmButtonCallBack(itemRewardSelectView.OnConfirmButton);
					itemRewardSelectView.ItemRewardSelectContent.SetLimitInfo(itemRewardSelectView.LimitInfo);
					itemRewardSelectView.ItemRewardSelectContent.SetPreviewMode(itemRewardSelectView.ItemData.IsPreview);
					val3 = itemRewardSelectView.InitBgPrefabs();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_007f:
					result = val2.GetResult();
					itemRewardSelectView.LimitInfo = result;
					itemRewardSelectView.ItemData = itemRewardSelectView.OpenParam as ItemRewardSelectViewOpenParam;
					value = GachaAccumulateConfig.Instance.GetSelectRolePerformanceConfig(itemRewardSelectView.ItemData.GiftPackageId).Value;
					prefabPath = value.PrefabPath;
					_003Ccontent_003E5__2 = new ItemRewardSelectContent();
					resourcePath = UiResourceConfig.Instance.GetResourcePath(prefabPath);
					val3 = _003Ccontent_003E5__2.CreateThenShowByPathAsync(resourcePath, itemRewardSelectView.GetItem(1));
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_0149;
				}
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccontent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccontent_003E5__2 = null;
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
	private struct _003COnPlayingCloseSequenceAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectView itemRewardSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (itemRewardSelectView.BgSequencePlayerMap.TryGetValue(itemRewardSelectView.CurrentSelectItemId, out UiSequencePlayer value))
					{
						value.PlaySequencePurely("Close");
					}
					UniTask val = itemRewardSelectView.ItemRewardSelectContent.PlayCloseSequenceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__20>(ref val2, ref this);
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
	private struct _003COnPlayingStartSequenceAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectView itemRewardSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (itemRewardSelectView.BgSequencePlayerMap.TryGetValue(itemRewardSelectView.CurrentSelectItemId, out UiSequencePlayer value))
					{
						value.PlaySequencePurely("Start");
					}
					UniTask val = itemRewardSelectView.ItemRewardSelectContent.PlayStartSequenceAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__19>(ref val2, ref this);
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
	private struct _003CRefreshBgRoot_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemRewardSelectView _003C_003E4__this;

		public int itemId;

		private Awaiter<AActor?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemRewardSelectView itemRewardSelectView = _003C_003E4__this;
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
						goto IL_01e2;
					}
					UUIItem item = itemRewardSelectView.GetItem(0);
					if (itemRewardSelectView.RootPrefabMap.TryGetValue(itemId, out UUIItem value))
					{
						itemRewardSelectView.CurrentShowItem = value;
						goto IL_0137;
					}
					SelectRoleItemPerformance value2 = GachaAccumulateConfig.Instance.GetSelectRoleItemPerformance(itemId).Value;
					string bgPrefabPath = value2.BgPrefabPath;
					val2 = LguiUtil.Instance.LoadPrefabByAsync(bgPrefabPath, item, null, (EResourceLoadPriority)100).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CRefreshBgRoot_003Ed__18>(ref val2, ref this);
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
					UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					itemRewardSelectView.CurrentShowItem = (UUIItem?)(object)((componentByClass is UUIItem) ? componentByClass : null);
					itemRewardSelectView.RootPrefabMap[itemId] = itemRewardSelectView.CurrentShowItem;
					UiSequencePlayer value3 = new UiSequencePlayer(itemRewardSelectView.CurrentShowItem);
					itemRewardSelectView.BgSequencePlayerMap[itemId] = value3;
					goto IL_0137;
				}
				goto end_IL_000e;
				IL_01e9:
				if (itemRewardSelectView.BgSequencePlayerMap.TryGetValue(itemId, out UiSequencePlayer value4))
				{
					value4.PlaySequencePurely("SwitchIn", blockClick: true);
				}
				goto end_IL_000e;
				IL_0137:
				itemRewardSelectView.CurrentShowItem.SetUIActive(true);
				itemRewardSelectView.CurrentShowItem.SetHierarchyIndex(1);
				if (itemRewardSelectView.CurrentSelectItemId != 0 && itemRewardSelectView.BgSequencePlayerMap.TryGetValue(itemRewardSelectView.CurrentSelectItemId, out UiSequencePlayer value5))
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val3 = value5.PlaySequenceAsync("SwitchOut", stopPromise, blockClick: true);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshBgRoot_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_01e2;
				}
				goto IL_01e9;
				IL_01e2:
				val.GetResult();
				goto IL_01e9;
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

	private ItemRewardSelectViewOpenParam? ItemData;

	private ItemRewardSelectContent? ItemRewardSelectContent;

	private int CurrentSelectItemId;

	private readonly Dictionary<int, UUIItem> RootPrefabMap = new Dictionary<int, UUIItem>();

	private readonly Dictionary<int, UiSequencePlayer> BgSequencePlayerMap = new Dictionary<int, UiSequencePlayer>();

	private ResonantChainOptionLimitInfo? LimitInfo;

	private UUIItem? CurrentShowItem;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBgPrefabs_003Ed__10))]
	private UniTask InitBgPrefabs()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBgPrefabs_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBgPrefabs_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadBgPrefabAsync_003Ed__11))]
	private UniTask LoadBgPrefabAsync(int itemId, string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadBgPrefabAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadBgPrefabAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBackButton()
	{
		UiManager.Instance.CloseView(EUiViewName.ItemRewardSelectView, (bool _) =>
		{
			int accumulateSourceId = ItemData.AccumulateSourceId;
			if (accumulateSourceId > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.GachaAccumulateBonusView, accumulateSourceId);
			}
		});
	}

	private void OnConfirmButton(int index, int itemId)
	{
		int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(itemId);
		if (resonantItemRoleId == null || resonantItemRoleId.Length == 0)
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)28, "找不到角色配置", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
		}
		else if (CheckSelectItemIfResonant(itemId))
		{
			if (RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(resonantItemRoleId[0]) <= 0)
			{
				ItemConvertTipsParam itemConvertTipsParam = new ItemConvertTipsParam();
				List<TItem> resonantItemConvertItemResult = RoleModel.Instance.GetResonantItemConvertItemResult(itemId);
				TItem value = new TItem(new InventoryDefine.GetItemData(itemId, 0), 1);
				TItem value2 = resonantItemConvertItemResult[0];
				itemConvertTipsParam.BeforeItemData = value;
				itemConvertTipsParam.AfterItemData = value2;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(InventoryConfig.Instance.GetItemConfigData(value2.ItemData.ItemId).Name, (string)null);
				itemConvertTipsParam.ShowText = string.Format(ConfigMultiTextLang.GetLocalTextNew("WavebandChooseTest_1", (string)null), localTextNew);
				itemConvertTipsParam.OnConfirmCallBack = () =>
				{
					DoSelectItemCallBackAndClose(index, itemId);
				};
				UiManager.Instance.OpenView(EUiViewName.ItemConvertTipsView, itemConvertTipsParam);
			}
			else
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ResonantItemConvertConfirm);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					DoSelectItemCallBackAndClose(index, itemId);
				};
				CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
				if (itemConfigData != null)
				{
					string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
					confirmBoxDataNew.SetTextArgs(localTextNew2);
				}
				UiManager.Instance.OpenView(EUiViewName.ConfirmBoxView, confirmBoxDataNew);
			}
		}
		else
		{
			DoSelectItemCallBackAndClose(index, itemId);
		}
	}

	private void DoSelectItemCallBackAndClose(int index, int itemId)
	{
		ItemData.OnSelectItemCallBack?.Invoke(index, itemId);
		CloseMe();
	}

	private bool CheckSelectItemIfResonant(int itemId)
	{
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return false;
		}
		if (itemConfigData.ShowTypes == null || Array.IndexOf(itemConfigData.ShowTypes, 30) < 0)
		{
			return false;
		}
		return true;
	}

	private void OnSelectItem(int itemId, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshBgRoot(itemId));
		CurrentSelectItemId = itemId;
	}

	protected override void OnBeforeShow()
	{
		ItemRewardSelectContent.Refresh(ItemData.GiftPackageId);
	}

	[AsyncStateMachine(typeof(_003CRefreshBgRoot_003Ed__18))]
	private UniTask RefreshBgRoot(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshBgRoot_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshBgRoot_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__19))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__20))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
