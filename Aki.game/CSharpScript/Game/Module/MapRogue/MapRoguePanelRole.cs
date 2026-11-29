using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRoguePanelRole : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitRole_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRoguePanelRole _003C_003E4__this;

		private USpineSkeletonAnimationComponent _003CroleSpineL_003E5__2;

		private USpineSkeletonAnimationComponent _003CroleSpineR_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRoguePanelRole mapRoguePanelRole = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CroleSpineL_003E5__2 = mapRoguePanelRole.GetSpine(3);
					_003CroleSpineR_003E5__3 = mapRoguePanelRole.GetSpine(5);
					if (PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Male)
					{
						goto IL_00db;
					}
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						mapRoguePanelRole.SetSpineAssetByPath("/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroL/Avatar_HeroL.Avatar_HeroL-atlas", "/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroL/Avatar_HeroL.Avatar_HeroL-data", _003CroleSpineL_003E5__2),
						mapRoguePanelRole.SetSpineAssetByPath("/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroR/Avatar_HeroR.Avatar_HeroR-atlas", "/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroR/Avatar_HeroR.Avatar_HeroR-data", _003CroleSpineR_003E5__3)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitRole_003Ed__13>(ref val2, ref this);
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
				goto IL_00db;
				IL_00db:
				mapRoguePanelRole.GetItem(4).SetUIActive(false);
				mapRoguePanelRole.GetItem(6).SetUIActive(true);
				_003CroleSpineL_003E5__2.SetAnimation(0, EMapRogueSpineAnim.Idle.ToEnumString(), true);
				_003CroleSpineR_003E5__3.SetAnimation(0, EMapRogueSpineAnim.Idle.ToEnumString(), true);
				mapRoguePanelRole.SetRolePosItemVisible(bVisible: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleSpineL_003E5__2 = null;
				_003CroleSpineR_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleSpineL_003E5__2 = null;
			_003CroleSpineR_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRoguePanelRole _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRoguePanelRole mapRoguePanelRole = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapRoguePanelRole.InitRole();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				mapRoguePanelRole.InitListSlider();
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

	protected ListSliderControl<RogueGetListItem>? ListSliderControl;

	private readonly int ListMaxCount = ConfigCommonParamById.GetIntConfig("MapRogueGetListMaxCount") ?? 1;

	private readonly float ListAddItemTime = ConfigCommonParamById.GetFloatConfig("MapRogueGetListIntervalTime").GetValueOrDefault();

	private const string MALE_L_SPINE_ATLAS = "/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroL/Avatar_HeroL.Avatar_HeroL-atlas";

	private const string MALE_L_SPINE_SKELETON = "/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroL/Avatar_HeroL.Avatar_HeroL-data";

	private const string MALE_R_SPINE_ATLAS = "/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroR/Avatar_HeroR.Avatar_HeroR-atlas";

	private const string MALE_R_SPINE_SKELETON = "/Game/Aki/UI/UIResources/Common/Spine/RogueNanzhu/Avatar_HeroR/Avatar_HeroR.Avatar_HeroR-data";

	protected MapRogueGameInfo GameInfo;

	protected bool DirectionRight = true;

	public MapRoguePanelRole(MapRogueGameInfo gameInfo)
	{
		GameInfo = gameInfo;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(3, typeof(USpineSkeletonAnimationComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(USpineSkeletonAnimationComponent)),
			(6, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnTick(float delta)
	{
		if (IsShow)
		{
			ListSliderControl?.Tick(delta);
		}
	}

	[AsyncStateMachine(typeof(_003CInitRole_003Ed__13))]
	private UniTask InitRole()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitRole_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitRole_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetRoleDirection(bool directionRight)
	{
		DirectionRight = directionRight;
		GetItem(4).SetUIActive(!directionRight);
		GetItem(6).SetUIActive(directionRight);
	}

	public void SetRoleAnim(EMapRogueSpineAnim anim, bool loop = true)
	{
		UTrackEntry trackEntryL = GetSpine(3).SetAnimation(0, anim.ToEnumString(), loop);
		UTrackEntry trackEntryR = GetSpine(5).SetAnimation(0, anim.ToEnumString(), loop);
		if (!loop)
		{
			trackEntryL.AnimationComplete.Add((Action<UTrackEntry>)back2Idle);
			trackEntryR.AnimationComplete.Add((Action<UTrackEntry>)back2Idle);
		}
		void back2Idle(UTrackEntry? _)
		{
			GetSpine(3).SetAnimation(0, EMapRogueSpineAnim.Idle.ToEnumString(), true);
			GetSpine(5).SetAnimation(0, EMapRogueSpineAnim.Idle.ToEnumString(), true);
			trackEntryL.AnimationComplete.Remove((Action<UTrackEntry>)back2Idle);
			trackEntryR.AnimationComplete.Remove((Action<UTrackEntry>)back2Idle);
		}
	}

	public void SetRolePosItemVisible(bool bVisible)
	{
		GetItem(0).SetUIActive(bVisible);
	}

	public void SetListRootItem(Vector scaleVector)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIItemScale(scaleVector.ToUeVectorOld());
	}

	private void InitListSlider()
	{
		ListSliderControlData<RogueGetListItem> listSliderControlData = new ListSliderControlData<RogueGetListItem>(GetItem(2).GetParentAsUIItem(), CreateProxyFunction, CheckNext);
		listSliderControlData.ChildTemplate = GetItem(2);
		listSliderControlData.MaxShowCount = ListMaxCount;
		listSliderControlData.AddItemTime = ListAddItemTime;
		listSliderControlData.TickMode = ETickItemMode.TickOnlyTop;
		listSliderControlData.ItemShowTime = ConfigCommonParamById.GetFloatConfig("MapRogueGetListShowTime");
		listSliderControlData.ItemSliderTime = ConfigCommonParamById.GetFloatConfig("MapRogueGetListSilderTime");
		ListSliderControl = new ListSliderControl<RogueGetListItem>(listSliderControlData);
		ListSliderControl.DisEnableParentLayout();
	}

	private RogueGetListItem CreateProxyFunction()
	{
		return new RogueGetListItem();
	}

	private bool CheckNext()
	{
		return !GameInfo.IsGetItemDataEmpty();
	}
}
