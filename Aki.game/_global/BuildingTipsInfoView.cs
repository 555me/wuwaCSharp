using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BuildingTipsInfoView(UiViewInfo info) : UiViewBase(info)
{
	private static class EComponentDefine
	{
		public const int Texture = 0;

		public const int Title = 1;

		public const int Level = 2;

		public const int Content = 3;

		public const int RoleItem = 4;

		public const int RoleIcon = 5;

		public const int RoleDesc = 6;

		public const int ConfirmRootItem = 7;

		public const int CostItem = 8;

		public const int ConfirmItem = 9;

		public const int LockItem = 10;

		public const int LockText = 11;

		public const int MaxItem = 12;

		public const int LeftBtn = 13;

		public const int RightBtn = 14;

		public const int TrackBtn = 15;

		public const int CaptionItem = 16;

		public const int AttributeLayout = 17;

		public const int AttributeItem = 18;

		public const int BuildFrameTexture = 19;

		public const int LevelUpFrameBgTexture = 20;

		public const int LevelUpFrameTexture = 21;

		public const int ConditionBtn = 22;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaption_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingTipsInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingTipsInfoView buildingTipsInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					buildingTipsInfoView.CaptionItem = new PopupCaptionItem(buildingTipsInfoView.GetItem(16));
					buildingTipsInfoView.CaptionItem.SetCloseCallBack(buildingTipsInfoView.Vc.CloseSelf);
					int coinItemId = BusinessConfig.Instance.GetCoinItemId();
					UniTask val = buildingTipsInfoView.CaptionItem.SetCurrencyItemList(new int[1] { coinItemId });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__8>(ref val2, ref this);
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
	private struct _003CInitCostItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingTipsInfoView _003C_003E4__this;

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
			BuildingTipsInfoView buildingTipsInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					buildingTipsInfoView.CostItem = new CommonCostItem();
					UniTask val = buildingTipsInfoView.CostItem.CreateThenShowByActorAsync(((UActorComponent)buildingTipsInfoView.GetItem(8)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCostItem_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingTipsInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingTipsInfoView buildingTipsInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = buildingTipsInfoView.Vc.Refresh();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__12>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BuildingTipsInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingTipsInfoView buildingTipsInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					buildingTipsInfoView.Vc.RegisterView(buildingTipsInfoView);
					buildingTipsInfoView.ConfirmItem = new ButtonItem(buildingTipsInfoView.GetItem(9));
					buildingTipsInfoView.ConfirmItem.SetFunction(buildingTipsInfoView.Vc.UnlockOrLevelUp);
					buildingTipsInfoView.InitLayout();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						buildingTipsInfoView.InitCostItem(),
						buildingTipsInfoView.InitCaption()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CRefreshAttribute_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int buildingId;

		public BuildingTipsInfoView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BuildingTipsInfoView buildingTipsInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
					List<IAdditionData> additionDataList = buildingDataById.GetAdditionDataList(buildingDataById.Level + 1);
					UniTask val = buildingTipsInfoView.AttrLayout.RefreshByDataAsync(additionDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAttribute_003Ed__16>(ref val2, ref this);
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

	protected CommonCostItem CostItem;

	protected ButtonItem ConfirmItem;

	protected PopupCaptionItem CaptionItem;

	protected GenericLayout<BuildingAttributeItem, IAdditionData>? AttrLayout;

	private readonly BuildingTipsInfoViewController Vc = new BuildingTipsInfoViewController();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIItem)),
			(17, typeof(UUILayoutBase)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(Vc.SwitchPrev)),
			(14, new Action(Vc.SwitchNext)),
			(15, new Action(Vc.JumpToMap)),
			(22, new Action(Vc.JumpToConditionTip))
		};
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__8))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCostItem_003Ed__9))]
	private UniTask InitCostItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCostItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCostItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitLayout()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		AttrLayout = new GenericLayout<BuildingAttributeItem, IAdditionData>(GetLayoutBase(17), InitAttributeItem, (AUIBaseActor)((UActorComponent)GetItem(18)).GetOwner());
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__12))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 1)
		{
			return null;
		}
		if (configParams[0] == "Cost".ToString())
		{
			UUIItem costContent = CaptionItem.GetCostContent();
			if (costContent == null)
			{
				return null;
			}
			return new UUIItem[2] { costContent, costContent };
		}
		return null;
	}

	private BuildingAttributeItem InitAttributeItem()
	{
		return new BuildingAttributeItem();
	}

	public void RefreshText(int buildingId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
		UUIText text = GetText(2);
		UUIText text2 = GetText(1);
		UUIText text3 = GetText(3);
		((UUIItem)text).SetUIActive(buildingDataById.IsUnlock);
		Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
		LguiUtil.Instance.SetLocalTextNew(text2, buildingById.Name ?? "");
		LguiUtil.Instance.SetLocalTextNew(text3, buildingById.Desc ?? "");
		LguiUtil.Instance.SetLocalTextNew(text, "Moonfiesta_BuildingLevelShow", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { buildingDataById.Level, buildingDataById.LevelMax }));
	}

	[AsyncStateMachine(typeof(_003CRefreshAttribute_003Ed__16))]
	public UniTask RefreshAttribute(int buildingId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAttribute_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.buildingId = buildingId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAttribute_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RefreshRoleItem(int buildingId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
		UUIItem item = GetItem(4);
		if (!buildingDataById.IsUnlock)
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(!buildingDataById.IsBuild);
		if (!buildingDataById.IsBuild)
		{
			Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
			EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(buildingById.AssociateRole);
			SetTextureByPath(entrustRoleById.SmallHeadIcon, GetTexture(5));
			LguiUtil.Instance.SetLocalTextNew(GetText(6), buildingById.RoleTips ?? "");
		}
	}

	public void RefreshBottom(int buildingId)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
		UUIItem? item = GetItem(7);
		UUIItem item2 = GetItem(10);
		UUIItem item3 = GetItem(12);
		item.SetUIActive(buildingDataById.IsUnlock && !buildingDataById.IsMax);
		item2.SetUIActive(!buildingDataById.IsUnlock);
		item3.SetUIActive(buildingDataById.IsMax);
		if (!buildingDataById.IsUnlock)
		{
			Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
			string textStringId = LevelGeneralCommons.GetConditionGroupHintText(buildingById.UnlockCondition) ?? "";
			LguiUtil.Instance.SetLocalTextNew(GetText(11), textStringId);
		}
		else if (!buildingDataById.IsMax)
		{
			int coinItemId = BusinessConfig.Instance.GetCoinItemId();
			CostItem.UpdateItem(coinItemId, buildingDataById.GetConsumeCount());
			CostItem.RefreshCountEnableState();
			if (buildingDataById.IsBuild)
			{
				ConfirmItem.SetShowText("PrefabTextItem_2996025119_Text");
			}
			else
			{
				ConfirmItem.SetShowText("Moonfiesta_BuildingTips_Building");
			}
		}
	}

	public void RefreshTexture(int buildingId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		BuildingData buildingDataById = MoonChasingBuildingModel.Instance.GetBuildingDataById(buildingId);
		Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
		UUIButtonComponent? button = GetButton(15);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button2 = GetButton(13);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
		}
		UUIButtonComponent? button3 = GetButton(14);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(false);
		}
		if (!buildingDataById.IsUnlock)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_BuildItemBLock");
			SetTextureByPath(resourcePath, GetTexture(0));
		}
		else if (buildingDataById.IsBuild)
		{
			SetTextureByPath(buildingById.BuildingTexture ?? "", GetTexture(0));
		}
		else
		{
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_BuildItemBUnlock");
			SetTextureByPath(resourcePath2, GetTexture(0));
		}
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(!buildingDataById.IsBuild);
		}
		UUIItem? item2 = GetItem(20);
		if (item2 != null)
		{
			item2.SetUIActive(buildingDataById.IsBuild);
		}
		UUIItem? item3 = GetItem(21);
		if (item3 != null)
		{
			item3.SetUIActive(buildingDataById.IsBuild);
		}
	}
}
