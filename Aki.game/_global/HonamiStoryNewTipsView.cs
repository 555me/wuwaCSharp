using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryNewTipsView : UiTickViewBase
{
	private class ENewItemTipsViewCom
	{
		public const int MainTypeIconTexture = 0;

		public const int ItemNameText = 1;

		public const int GridItem = 2;

		public const int ItemDescribeText = 3;

		public const int QualityTexture = 4;

		public const int QualityNiagara = 5;

		public const int FlowTexture = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGridItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryNewTipsView _003C_003E4__this;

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
			HonamiStoryNewTipsView honamiStoryNewTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryNewTipsView.GridItem = new SmallItemGrid();
					UniTask val = honamiStoryNewTipsView.GridItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryNewTipsView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridItem_003Ed__7>(ref val2, ref this);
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
	private struct _003CCreateNiagaraSystem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryNewTipsView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryNewTipsView honamiStoryNewTipsView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b6;
				}
				HonamiStoryNewTipsView honamiStoryNewTipsView2 = _003C_003E4__this;
				if (!(honamiStoryNewTipsView.OpenParam is HonamiStoryItemDataBase honamiStoryItemDataBase))
				{
					Log.Instance.Error((ELogModule)54, (ELogAuthor)8, "新物品提示错误, 没有物品数据!", default(ReadOnlySpan<(string, object)>));
					honamiStoryNewTipsView.CloseMe();
				}
				else
				{
					int itemId = honamiStoryItemDataBase.GetItemId();
					CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
					if (itemConfigData != null)
					{
						TItemQualityConfig itemQualityByConfig = InventoryConfig.Instance.GetItemQualityByConfig(itemConfigData);
						FColor color = FColor.FromHex(itemQualityByConfig.TextColor);
						((UUIItem)honamiStoryNewTipsView.GetText(1)).SetColor(color);
						honamiStoryNewTipsView.IsGolden = (itemQualityByConfig?.Id).GetValueOrDefault() >= 5;
						string resourcePath = UiResourceConfig.Instance.GetResourcePath(honamiStoryNewTipsView.IsGolden ? "NS_Fx_LGUI_Item_Golden" : "NS_Fx_LGUI_Item_Other");
						CustomPromise<bool> customPromise = new CustomPromise<bool>();
						ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(resourcePath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _) =>
						{
							//IL_0037: Unknown result type (might be due to invalid IL or missing references)
							UUINiagara uiNiagara = honamiStoryNewTipsView2.GetUiNiagara(5);
							uiNiagara.SetNiagaraSystem(niagaraSystem);
							if (!honamiStoryNewTipsView2.IsGolden)
							{
								uiNiagara.ColorParameter.Get("Color").Constant = FLinearColor.FromSRGBColor(ref color);
							}
							customPromise.SetResult(true);
						}), (EResourceLoadPriority)100, honamiStoryNewTipsView.MemoryTag);
						val = customPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCreateNiagaraSystem_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_01b6;
					}
					Log.Instance.Error((ELogModule)54, (ELogAuthor)8, "新物品提示错误, 没有物品配置!", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
					honamiStoryNewTipsView.CloseMe();
				}
				goto end_IL_000e;
				IL_01b6:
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
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryNewTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryNewTipsView honamiStoryNewTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						honamiStoryNewTipsView.CreateNiagaraSystem(),
						honamiStoryNewTipsView.CreateGridItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private SmallItemGrid? GridItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsGolden;

	public HonamiStoryNewTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUINiagara)),
			(7, typeof(UUITexture))
		};
	}

	private void ApplyGridItem(int itemId)
	{
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = itemId,
			ItemConfigId = itemId,
			IconPath = itemConfigData.Icon
		};
		GridItem.Apply(parameters);
	}

	[AsyncStateMachine(typeof(_003CCreateGridItem_003Ed__7))]
	private UniTask CreateGridItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateNiagaraSystem_003Ed__8))]
	private UniTask CreateNiagaraSystem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateNiagaraSystem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateNiagaraSystem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnStart()
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is HonamiStoryItemDataBase honamiStoryItemDataBase))
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)8, "新物品提示错误, 没有物品数据!", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		int itemId = honamiStoryItemDataBase.GetItemId();
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			Log.Instance.Error((ELogModule)54, (ELogAuthor)8, "新物品提示错误, 没有物品配置!", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			CloseMe();
			return;
		}
		TItemQualityConfig itemQualityByConfig = InventoryConfig.Instance.GetItemQualityByConfig(itemConfigData);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), itemConfigData.Name);
		Nullable honamiStoryItem = HonamiStoryConfig.Instance.GetHonamiStoryItem(itemId);
		HonamiStoryItem value;
		if (honamiStoryItem.HasValue)
		{
			value = honamiStoryItem.Value;
			if (value.ItemType == 1)
			{
				if (!(honamiStoryItemDataBase is HonamiStoryEquipItemData honamiStoryEquipItemData))
				{
					Log.Instance.Error((ELogModule)54, (ELogAuthor)8, "新物品提示错误, 插件物品数据类型错误!", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
					CloseMe();
					return;
				}
				int buffId = honamiStoryEquipItemData.GetBuffTempIdList()[0].BuffId;
				Nullable honamiStoryBuffTemp = HonamiStoryConfig.Instance.GetHonamiStoryBuffTemp(buffId);
				HonamiStoryBuffTemp value2 = honamiStoryBuffTemp.Value;
				string[] array = value2.DescSimpleArgs();
				if (array != null && array.Length != 0)
				{
					LguiUtil instance = LguiUtil.Instance;
					UUIText? text = GetText(3);
					value2 = honamiStoryBuffTemp.Value;
					instance.SetLocalTextNew(text, value2.DescSimple, array);
				}
				else
				{
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text2 = GetText(3);
					value2 = honamiStoryBuffTemp.Value;
					instance2.SetLocalTextNew(text2, value2.DescSimple);
				}
				goto IL_01df;
			}
		}
		if (honamiStoryItem.HasValue)
		{
			value = honamiStoryItem.Value;
			if (value.ItemType == 2)
			{
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text3 = GetText(3);
				value = honamiStoryItem.Value;
				instance3.SetLocalTextNew(text3, value.AttributesDescription);
			}
		}
		goto IL_01df;
		IL_01df:
		SetTextureByPath(itemQualityByConfig.TextureAcquireBg, GetTexture(4));
		SetTextureByPath(itemQualityByConfig.TextureAcquireFlow, GetTexture(7));
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Golden" || sequenceName == "Start01")
			{
				CloseMe();
			}
		});
		Nullable mainTypeConfig = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetMainTypeConfig((int)itemConfigData.MainTypeId);
		object value3;
		ItemMainType val;
		if (!mainTypeConfig.HasValue)
		{
			value3 = null;
		}
		else
		{
			val = mainTypeConfig.GetValueOrDefault();
			value3 = val.IconFirstAchieve;
		}
		if (!string.IsNullOrEmpty((string?)value3))
		{
			val = mainTypeConfig.Value;
			SetTextureByPath(val.IconFirstAchieve, GetTexture(0));
		}
		ApplyGridItem(itemId);
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName(IsGolden ? "Golden" : "Start01");
		AudioSystem.Instance.PostEvent("play_ui_honamistory_pick_up_normal");
	}

	protected override void OnBeforeDestroy()
	{
		ItemModel.Instance.LastCloseTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
	}
}
