using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PayShopTabItem : CommonTabItem, ITabViewRegister
{
	private class ECommonTabItem
	{
		public const int NameText = 5;

		public const int ContentItem = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshContentItem_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PayShopTabItem _003C_003E4__this;

		public PayShopDefine.EPayShopTabType payShopId;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PayShopTabItem payShopTabItem = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
				}
				if (payShopTabItem.CurrentPayShopId.HasValue && payShopTabItem.CurrentPayShopId.Value > PayShopDefine.EPayShopTabType.Default && payShopTabItem.ContentItemMap.TryGetValue(payShopTabItem.CurrentPayShopId.Value, out UUIItem value))
				{
					value.SetUIActive(false);
				}
				payShopTabItem.CurrentPayShopId = payShopId;
				PayShopInfoData payShopInfoById = PayShopModel.Instance.GetPayShopInfoById(payShopId);
				if (payShopInfoById != null)
				{
					if (payShopTabItem.ContentItemMap.TryGetValue(payShopId, out UUIItem value2))
					{
						value2.SetUIActive(true);
					}
					else
					{
						string tabContentPath = payShopInfoById.TabContentPath;
						if (!string.IsNullOrEmpty(tabContentPath))
						{
							val = LguiUtil.Instance.LoadPrefabByResourceIdAsync(tabContentPath, payShopTabItem.GetItem(6), null, (EResourceLoadPriority)100).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CRefreshContentItem_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_011e;
						}
					}
				}
				goto end_IL_000e;
				IL_011e:
				AActor result = val.GetResult();
				if (result != null)
				{
					UActorComponent componentByClass = result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					UUIItem val2 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
					payShopTabItem.ContentItemMap[payShopId] = val2;
					val2.SetUIActive(true);
				}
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

	private int? RedDotId;

	private readonly Dictionary<PayShopDefine.EPayShopTabType, UUIItem> ContentItemMap = new Dictionary<PayShopDefine.EPayShopTabType, UUIItem>();

	private PayShopDefine.EPayShopTabType? CurrentPayShopId;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((5, typeof(UUIText)));
		ComponentRegisterInfos.Add((6, typeof(UUIItem)));
	}

	public UUIText GetNameTextComponent()
	{
		return GetText(5);
	}

	[AsyncStateMachine(typeof(_003CRefreshContentItem_003Ed__6))]
	public UniTask RefreshContentItem(PayShopDefine.EPayShopTabType payShopId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshContentItem_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.payShopId = payShopId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshContentItem_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RegisterViewModule(UiTabViewBase tabView)
	{
		tabView.AddUiTabViewBehavior<UiTabSequence>().SetRootItem(tabView);
	}

	public override void Refresh(CommonTabItemData data, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		base.Refresh(data, isSelected, gridIndex);
		((ULGUIBehaviour)GetTabToggle()).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetTabToggle()).RootUIComp.Get().SetUIActive(true);
	}

	public override void BindRedDot(ERedDotName redDotName, int? uId = 0)
	{
		base.BindRedDot(redDotName, uId);
		RedDotId = uId;
	}

	public override void UnBindRedDot()
	{
		UnBindGivenUid(RedDotId);
	}
}
