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

namespace CSharpScript.Game.Module.Item.Views;

public class NewItemTipsView : UiTickViewBase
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
	private struct _003CCreateGridItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewItemTipsView _003C_003E4__this;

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
			NewItemTipsView newItemTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					newItemTipsView.GridItem = new SmallItemGrid();
					UniTask val = newItemTipsView.GridItem.CreateThenShowByActorAsync(((UActorComponent)newItemTipsView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridItem_003Ed__6>(ref val2, ref this);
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

		public NewItemTipsView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected Obj, but got Unknown
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewItemTipsView newItemTipsView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ac;
				}
				NewItemTipsView newItemTipsView2 = _003C_003E4__this;
				int num2 = ((newItemTipsView.OpenParam is int num3) ? num3 : 0);
				if (num2 == 0)
				{
					Log.Instance.Error((ELogModule)52, (ELogAuthor)8, "新物品提示错误, 没有物品id!", default(ReadOnlySpan<(string, object)>));
					newItemTipsView.CloseMe();
				}
				else
				{
					CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num2);
					if (itemConfigData != null)
					{
						TItemQualityConfig itemQualityByConfig = InventoryConfig.Instance.GetItemQualityByConfig(itemConfigData);
						FColor color = FColor.FromHex(itemQualityByConfig.TextColor);
						newItemTipsView.IsGolden = itemQualityByConfig.Id >= 5;
						string resourcePath = UiResourceConfig.Instance.GetResourcePath(newItemTipsView.IsGolden ? "NS_Fx_LGUI_Item_Golden" : "NS_Fx_LGUI_Item_Other");
						CustomPromise customPromise = new CustomPromise();
						ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(resourcePath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _1) =>
						{
							//IL_0042: Unknown result type (might be due to invalid IL or missing references)
							UUINiagara uiNiagara = newItemTipsView2.GetUiNiagara(5);
							uiNiagara.SetNiagaraSystem(niagaraSystem);
							if (!newItemTipsView2.IsGolden)
							{
								FKuroCurveLinearColor val2 = uiNiagara.ColorParameter.Get("Color");
								if ((UnrealScriptStructProxy)(object)val2 != (UnrealScriptStructProxy)null)
								{
									val2.Constant = FLinearColor.FromSRGBColor(ref color);
								}
							}
							customPromise.SetResult();
						}), 100, newItemTipsView.MemoryTag);
						UniTask promise = customPromise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateNiagaraSystem_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_01ac;
					}
					Log.Instance.Error((ELogModule)52, (ELogAuthor)8, "新物品提示错误, 没有物品配置!", new ReadOnlySpan<(string, object)>(("itemId", (object)num2)));
					newItemTipsView.CloseMe();
				}
				goto end_IL_000e;
				IL_01ac:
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

		public NewItemTipsView _003C_003E4__this;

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
			NewItemTipsView newItemTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						newItemTipsView.CreateNiagaraSystem(),
						newItemTipsView.CreateGridItem()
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

	protected SmallItemGrid? GridItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsGolden;

	public NewItemTipsView(UiViewInfo viewInfo)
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

	[AsyncStateMachine(typeof(_003CCreateGridItem_003Ed__6))]
	private UniTask CreateGridItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		int num = ((OpenParam is int num2) ? num2 : 0);
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)8, "新物品提示错误, 没有物品id!", default(ReadOnlySpan<(string, object)>));
			CloseMe();
			return;
		}
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(num);
		if (itemConfigData == null)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)8, "新物品提示错误, 没有物品配置!", new ReadOnlySpan<(string, object)>(("itemId", (object)num)));
			CloseMe();
			return;
		}
		TItemQualityConfig itemQualityByConfig = InventoryConfig.Instance.GetItemQualityByConfig(itemConfigData);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), itemConfigData.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), itemConfigData.ObtainedShowDescription);
		RefreshQualityTexture(itemQualityByConfig.TextureAcquireBg, itemQualityByConfig.TextureAcquireFlow);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Golden".ToString() || sequenceName == "Start01".ToString())
			{
				CloseMe();
			}
		});
		Nullable mainTypeConfig = ItemConfig.Instance.GetMainTypeConfig((int)itemConfigData.MainTypeId);
		if (mainTypeConfig.HasValue)
		{
			ItemMainType value = mainTypeConfig.Value;
			if (!string.IsNullOrEmpty(value.IconFirstAchieve))
			{
				value = mainTypeConfig.Value;
				SetTextureByPath(value.IconFirstAchieve, GetTexture(0));
			}
		}
		ApplyGridItem(num);
	}

	private void RefreshQualityTexture(string bgPath, string flowPath)
	{
		SetTextureByPath(bgPath, GetTexture(4));
		SetTextureByPath(flowPath, GetTexture(7));
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName(IsGolden ? "Golden" : "Start01");
	}

	protected override void OnBeforeDestroy()
	{
		ItemModel.Instance.LastCloseTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
	}
}
