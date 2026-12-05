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

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrNewTipsView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VillageInfrNewTipsView _003C_003E4__this;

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
			VillageInfrNewTipsView villageInfrNewTipsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					villageInfrNewTipsView.IconItem = new SmallItemGrid();
					UniTask val = villageInfrNewTipsView.IconItem.CreateThenShowByActorAsync(((UActorComponent)villageInfrNewTipsView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private SmallItemGrid? IconItem;

	public VillageInfrNewTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		int configId = (int)OpenParam;
		Nullable infrTreeBuild = VillageInfrConfig.Instance.GetInfrTreeBuild(configId);
		int num = 0;
		InfrV2TreeBuild value = infrTreeBuild.Value;
		using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = value.Requirement().Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = enumerator.Current;
			}
		}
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
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = num,
			ItemConfigId = num
		};
		IconItem.Apply(parameters);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "VillageInfr_Tips_Itemsatisfies", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(itemConfigData.Name)));
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		value = infrTreeBuild.Value;
		instance.SetLocalTextNew(text, "VillageInfr_Tips_Deliverytips", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(value.Name)));
	}

	protected override void OnBeforeDestroy()
	{
		ItemModel.Instance.LastCloseTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}
}
