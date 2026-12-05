using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerVisionHeadItem : RoleVisionCommonItem
{
	private enum EComponent
	{
		ToggleItem,
		CircleItem,
		CircleItemTexture,
		QualitySprite,
		CostItem,
		CostNumText,
		PlusItem,
		SuitElementItem,
		RedItem,
		CircleTextureBlackBg,
		AddIconItem,
		AniLight,
		RemoveItem,
		AddIconItem2,
		LevelItem,
		LevelText,
		ItemOccupyPanel,
		ItemWarningIcon
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitByResource_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerVisionHeadItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerVisionHeadItem roleTowerVisionHeadItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roleTowerVisionHeadItem.SetUiActive(visibility: false);
					UniTask val = roleTowerVisionHeadItem.CreateByResourceIdAsync(roleTowerVisionHeadItem.ResourceId, roleTowerVisionHeadItem.MountItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitByResource_003Ed__14>(ref val2, ref this);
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

	private readonly string ResourceId;

	private readonly UUIItem MountItem;

	private Action<int>? ClickCallback;

	private bool KeepChecked;

	public int Slot { get; private set; } = -1;

	public void SetSlot(int slot)
	{
		Slot = slot;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetKeepChecked(bool keepChecked)
	{
		KeepChecked = keepChecked;
	}

	public void SetChecked(bool isChecked)
	{
		if (GetSelectToggle() != null)
		{
			SetToggleState((EToggleState)(isChecked ? 1 : 0));
		}
	}

	public RoleTowerVisionHeadItem(UUIItem mountItem, string resourceId, EPhantomItemIndex index, RoleDataBase? roleData)
		: base(mountItem, index, roleData)
	{
		MountItem = mountItem;
		ResourceId = resourceId;
	}

	[AsyncStateMachine(typeof(_003CInitByResource_003Ed__14))]
	public UniTask InitByResource()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitByResource_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitByResource_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIDraggableComponent)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state != 1)
		{
			if (KeepChecked)
			{
				UUIExtendToggle? selectToggle = GetSelectToggle();
				if (selectToggle != null)
				{
					selectToggle.SetToggleStateForce((EToggleState)1, false, false, false);
				}
			}
			return;
		}
		if (!KeepChecked)
		{
			UUIExtendToggle? selectToggle2 = GetSelectToggle();
			if (selectToggle2 != null)
			{
				selectToggle2.SetToggleStateForce((EToggleState)0, false, false, false);
			}
		}
		ClickCallback?.Invoke(Slot);
	}

	protected override UUITexture? GetVisionTextureComponent()
	{
		return GetTexture(2);
	}

	protected override UUISprite? GetVisionQualitySprite()
	{
		return GetSprite(3);
	}

	protected override UUIItem? GetVisionCostItem()
	{
		return GetItem(4);
	}

	protected override UUIText? GetVisionCostText()
	{
		return GetText(5);
	}

	public override UUIDraggableComponent? GetDragComponent()
	{
		return GetDraggable(1);
	}

	protected override UUIExtendToggle? GetSelectToggle()
	{
		return GetExtendToggle(0);
	}

	protected override UUIItem? GetPlusItem()
	{
		return GetItem(6);
	}

	protected override void OnUpdateItem(PhantomDataBase? data)
	{
		bool flag = data != null;
		SetUiActive(visibility: true);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(data.GetCost().ToString(), true);
			}
		}
		UUISprite sprite = GetSprite(3);
		if (sprite != null)
		{
			string phantomQualityBgSprite = PhantomBattleConfig.Instance.GetPhantomQualityBgSprite(flag ? data.GetQuality() : 0);
			SetSpriteByPath(phantomQualityBgSprite, sprite, setSize: false);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (flag)
		{
			UUIItem? item3 = GetItem(14);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIText? text2 = GetText(15);
			if (text2 != null)
			{
				text2.SetText($"+{data.GetPhantomLevel()}", true);
			}
		}
		else
		{
			UUIItem? item4 = GetItem(14);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
		UUIItem? item5 = GetItem(10);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIItem? item6 = GetItem(13);
		if (item6 != null)
		{
			item6.SetUIActive(false);
		}
		UUIItem? item7 = GetItem(12);
		if (item7 != null)
		{
			item7.SetUIActive(false);
		}
		UUIItem? item8 = GetItem(8);
		if (item8 != null)
		{
			item8.SetUIActive(false);
		}
		UUIItem? item9 = GetItem(7);
		if (item9 != null)
		{
			item9.SetUIActive(false);
		}
		UUIItem? item10 = GetItem(11);
		if (item10 != null)
		{
			item10.SetUIActive(false);
		}
		UUIItem? item11 = GetItem(16);
		if (item11 != null)
		{
			item11.SetUIActive(false);
		}
		UUIItem? item12 = GetItem(17);
		if (item12 != null)
		{
			item12.SetUIActive(false);
		}
	}
}
