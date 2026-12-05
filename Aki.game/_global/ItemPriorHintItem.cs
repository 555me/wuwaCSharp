using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ItemPriorHintItem : ItemHintItem
{
	private enum EItemPriorHintItemCom
	{
		ItemIcon,
		ItemNameText,
		ItemCountText,
		ItemXText,
		QualityTexture,
		QualitySprite
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAsyncLoadUiResource_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ItemPriorHintItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ItemPriorHintItem itemPriorHintItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					itemPriorHintItem.Data = itemPriorHintItem.ShiftData?.Invoke() ?? ItemHintModel.Instance.ShiftPriorInterfaceData();
					TItemQualityConfig itemQualityByItemIdAndQuality = InventoryConfig.Instance.GetItemQualityByItemIdAndQuality(itemPriorHintItem.Data.ItemId, itemPriorHintItem.Data.Quality);
					itemPriorHintItem.SetTextureByPath(itemQualityByItemIdAndQuality.AcquireQualityTexPath, itemPriorHintItem.GetTexture(4));
					itemPriorHintItem.SetSpriteByPath(itemQualityByItemIdAndQuality.AcquireQualitySpritePath, itemPriorHintItem.GetSprite(5), setSize: false);
					CustomPromise<bool> texturePromise = new CustomPromise<bool>();
					itemPriorHintItem.SetItemIcon(itemPriorHintItem.GetTexture(0), itemPriorHintItem.Data.ItemId.Value, null, (bool _) =>
					{
						texturePromise.SetResult(true);
					});
					val = texturePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CAsyncLoadUiResource_003Ed__2>(ref val, ref this);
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

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(3, typeof(UUIText)),
			(2, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite))
		};
	}

	[AsyncStateMachine(typeof(_003CAsyncLoadUiResource_003Ed__2))]
	public override UniTask AsyncLoadUiResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAsyncLoadUiResource_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAsyncLoadUiResource_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
