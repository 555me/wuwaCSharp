using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeDetailRoleTabView : UiTabViewBase
{
	private enum EComponents
	{
		SpineRole,
		PnlElementBigIcon,
		TxtAttributeLabel,
		TxtRoleName,
		ItemCardSpoils,
		AttributeLayout,
		AttributeItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeDetailRoleTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeDetailRoleTabView roverlikeDetailRoleTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask> { roverlikeDetailRoleTabView.RefreshRoleSpineAsync() };
					roverlikeDetailRoleTabView.ElementIcon = new BigElementItem();
					list.Add(roverlikeDetailRoleTabView.ElementIcon.CreateThenShowByActorAsync(((UActorComponent)roverlikeDetailRoleTabView.GetItem(1)).GetOwner()));
					roverlikeDetailRoleTabView.LootCard = new RoverlikeLootCardItem();
					list.Add(roverlikeDetailRoleTabView.LootCard.CreateThenShowByActorAsync(((UActorComponent)roverlikeDetailRoleTabView.GetItem(4)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
	private struct _003CRefreshRoleSpineAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeDetailRoleTabView _003C_003E4__this;

		private USpineSkeletonAnimationComponent _003CroleSpine_003E5__2;

		private UUIItem _003CroleItem_003E5__3;

		private float[] _003Cparam_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeDetailRoleTabView roverlikeDetailRoleTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010a;
				}
				int mainRoleId = RoverlikeModel.Instance.GetMainRoleId();
				RoverRogueRole value = RoverlikeConfig.Instance.GetRoleConfig(mainRoleId).Value;
				int roleSkinId = value.RoleSkinId;
				if (roleSkinId > 0)
				{
					_003CroleSpine_003E5__2 = roverlikeDetailRoleTabView.GetSpine(0);
					RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
					UActorComponent componentByClass = ((UActorComponent)_003CroleSpine_003E5__2).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
					_003CroleItem_003E5__3 = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
					_003Cparam_003E5__4 = value2.SpineParam();
					UniTask val2 = roverlikeDetailRoleTabView.SetSpineAssetByPath(value2.FormationSpineAtlas, value2.FormationSpineSkeletonData, _003CroleSpine_003E5__2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRoleSpineAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_010a;
				}
				goto end_IL_000e;
				IL_010a:
				val.GetResult();
				_003CroleItem_003E5__3.SetAnchorOffsetX(_003Cparam_003E5__4[0]);
				_003CroleItem_003E5__3.SetAnchorOffsetY(_003Cparam_003E5__4[1]);
				_003CroleItem_003E5__3.SetUIItemScale(new FVector(_003Cparam_003E5__4[2], _003Cparam_003E5__4[2], _003Cparam_003E5__4[2]));
				_003CroleSpine_003E5__2.SetAnimation(0, ESpineAnimation.Idle.ToString(), true);
				_003CroleSpine_003E5__2 = null;
				_003CroleItem_003E5__3 = null;
				_003Cparam_003E5__4 = null;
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

	private GenericScrollViewNew<RoverlikeRoleAttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	private BigElementItem? ElementIcon;

	private RoverlikeLootCardItem? LootCard;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		Func<RoverlikeRoleAttributeItem> gridProxyCreateFunction = () => new RoverlikeRoleAttributeItem();
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		AttributeLayout = new GenericScrollViewNew<RoverlikeRoleAttributeItem, CSharpScript.Game.Module.Common.AttributeData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshRoleInfo();
	}

	private void RefreshRoleInfo()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		int mainRoleId = RoverlikeModel.Instance.GetMainRoleId();
		int roleType = RoverlikeModel.Instance.InstanceData.RoleType;
		RoverRogueRoleType value = RoverlikeConfig.Instance.GetRoleTypeConfig(roleType).Value;
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(value.ElementId);
		if (elementConfig.HasValue)
		{
			GetText(3).SetText(FunctionModel.Instance.GetPlayerName(), true);
			ElementIcon?.Refresh(value.ElementId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			ElementInfo value2 = elementConfig.Value;
			instance.SetLocalTextNew(text, value2.Name);
			value2 = elementConfig.Value;
			FColor color = FColor.FromHex(value2.ElementColor);
			((UUIItem)GetText(2)).SetColor(color);
			RefreshAttributeList(mainRoleId);
			RefreshLootCard();
		}
	}

	private void RefreshAttributeList(int roleId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		RoverRogueActivity value = (RoverlikeActivityController.Instance?.GetCurrentActivityData()).GetParamConfig().Value;
		int[] array = value.AttributeList();
		List<CSharpScript.Game.Module.Common.AttributeData> list = new List<CSharpScript.Game.Module.Common.AttributeData>();
		for (int i = 0; i < array.Length; i++)
		{
			int id = array[i];
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id);
			if (propertyIndexInfo.HasValue)
			{
				CSharpScript.Game.Module.Common.AttributeData attributeData = new CSharpScript.Game.Module.Common.AttributeData
				{
					Id = id
				};
				PropertyIndex value2 = propertyIndexInfo.Value;
				attributeData.IsRatio = value2.IsPercent;
				attributeData.CurValue = roleDataById.GetShowAttributeValueById(id);
				attributeData.BgActive = array.Length > 2 && i % 2 == 0;
				CSharpScript.Game.Module.Common.AttributeData item = attributeData;
				list.Add(item);
			}
		}
		AttributeLayout.RefreshByData(list, null, playGridAnim: true);
	}

	private void RefreshLootCard()
	{
		List<RoverlikeLootGainEntry> list = RoverlikeModel.Instance.InstanceData?.GetLootItemList() ?? new List<RoverlikeLootGainEntry>();
		RoverlikeLootGainEntry roverlikeLootGainEntry = ((list.Count > 0) ? list[0] : null);
		if (roverlikeLootGainEntry != null)
		{
			LootCard?.Refresh(roverlikeLootGainEntry);
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpineAsync_003Ed__10))]
	private UniTask RefreshRoleSpineAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpineAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpineAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
