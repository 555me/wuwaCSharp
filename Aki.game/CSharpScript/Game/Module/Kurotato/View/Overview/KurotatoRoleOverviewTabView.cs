using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using Aki.Protocol;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class KurotatoRoleOverviewTabView : UiTabViewBase
{
	private enum EChildComp
	{
		SpriteBar,
		TextLevel,
		AttributeViewItem,
		SpineRole,
		TextRoleName,
		VerticalLayoutSkill,
		PanelSkillInfo
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAttributePanelAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoRoleOverviewTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoRoleOverviewTabView kurotatoRoleOverviewTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = kurotatoRoleOverviewTabView.AttributePanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoRoleOverviewTabView.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAttributePanelAsync_003Ed__5>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoRoleOverviewTabView _003C_003E4__this;

		private KurotatoInstInfo _003CsaveInstInfo_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoRoleOverviewTabView kurotatoRoleOverviewTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoRoleOverviewTabView.SkillInfoLayout = new GenericLayout<SkillInfoItem, string>((UUILayoutBase)(object)kurotatoRoleOverviewTabView.GetVerticalLayout(5), () => new SkillInfoItem());
					object? extraParams = kurotatoRoleOverviewTabView.ExtraParams;
					_003CsaveInstInfo_003E5__2 = (KurotatoInstInfo)((extraParams is KurotatoInstInfo) ? extraParams : null);
					if (_003CsaveInstInfo_003E5__2 != null)
					{
						kurotatoRoleOverviewTabView.AttributePanel.SetSavePropertyMap(new Dictionary<int, int>((IDictionary<int, int>)_003CsaveInstInfo_003E5__2.PropertyMap));
					}
					UniTask val = UniTask.WhenAll(new UniTask[1] { kurotatoRoleOverviewTabView.CreateAttributePanelAsync() });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				kurotatoRoleOverviewTabView.RefreshExp(_003CsaveInstInfo_003E5__2);
				kurotatoRoleOverviewTabView.RefreshRoleInfo(_003CsaveInstInfo_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsaveInstInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsaveInstInfo_003E5__2 = null;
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

	private readonly KurotatoAttributePanel AttributePanel = new KurotatoAttributePanel();

	private GenericLayout<SkillInfoItem, string>? SkillInfoLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateAttributePanelAsync_003Ed__5))]
	private UniTask CreateAttributePanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAttributePanelAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAttributePanelAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		GetTabBehavior<UiTabSequence>()?.PlaySequence("Switch");
		object? extraParams = ExtraParams;
		KurotatoInstInfo val = (KurotatoInstInfo)((extraParams is KurotatoInstInfo) ? extraParams : null);
		RefreshExp(val);
		RefreshRoleInfo(val);
		if (val != null)
		{
			AttributePanel.SetSavePropertyMap(new Dictionary<int, int>((IDictionary<int, int>)val.PropertyMap));
		}
		else
		{
			AttributePanel.SetSavePropertyMap(null);
		}
	}

	private void RefreshExp(KurotatoInstInfo? saveInstInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoModel instance2 = KurotatoModel.Instance;
		int characterId = ((saveInstInfo != null) ? saveInstInfo.RoleId : instance2.GetRoleId());
		KurotatoCharacter value = instance.GetCharacterById(characterId).Value;
		int num = ((saveInstInfo != null) ? saveInstInfo.RoleLevel : instance2.BattleData.GetRoleLevel());
		int num2 = ((saveInstInfo != null) ? saveInstInfo.RoleExp : instance2.BattleData.GetRoleExp());
		KurotatoLevel value2 = instance.GetLevelConfig((saveInstInfo != null) ? saveInstInfo.LevelId : instance2.GetCurLevelId()).Value;
		int maxLevel = instance.GetMaxLevel(value2.ActivityId);
		UUISprite sprite = GetSprite(0);
		if (num <= 0)
		{
			sprite.SetFillAmount(0f);
		}
		else if (num >= maxLevel)
		{
			sprite.SetFillAmount(1f);
		}
		else
		{
			int expByLevel = instance.GetExpByLevel(num, value2.ActivityId);
			int expByLevel2 = instance.GetExpByLevel(num + 1, value2.ActivityId);
			sprite.SetFillAmount((float)(num2 - expByLevel) / (float)(expByLevel2 - expByLevel));
		}
		GetText(1).SetText(num.ToString(), true);
		List<string> data = new List<string> { KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter())) };
		SkillInfoLayout.RefreshByData(data);
	}

	private void RefreshRoleInfo(KurotatoInstInfo? saveInstInfo)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		int num = ((saveInstInfo != null) ? saveInstInfo.RoleId : instance.GetRoleId());
		KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(num).Value;
		RoleDataBase roleDataByKurotatoRoleId = instance.GetRoleDataByKurotatoRoleId(num);
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleDataByKurotatoRoleId.GetRoleSkinId()).Value;
		USpineSkeletonAnimationComponent roleSpine = GetSpine(3);
		UActorComponent componentByClass = ((UActorComponent)roleSpine).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UUIItem roleItem = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		List<float> param = new List<float>(value2.SpineParamIter());
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(SetSpineAssetByPath(value2.FormationSpineAtlas, value2.FormationSpineSkeletonData, roleSpine), (Action)(() =>
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
			roleItem.SetAnchorOffsetX(param[0]);
			roleItem.SetAnchorOffsetY(param[1]);
			roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
		})));
		GetText(4).ShowTextNew(value.Name);
	}
}
