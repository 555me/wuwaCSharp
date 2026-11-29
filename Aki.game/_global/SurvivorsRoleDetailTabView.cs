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

public class SurvivorsRoleDetailTabView : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRoleDetailTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRoleDetailTabView survivorsRoleDetailTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsRoleDetailTabView.RoleCardItem = new RoleCardItem();
					UniTask val = survivorsRoleDetailTabView.RoleCardItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRoleDetailTabView.GetItem(0)).GetOwner());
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
				UUILoopScrollViewComponent? loopScrollViewComponent = survivorsRoleDetailTabView.GetLoopScrollViewComponent(5);
				AActor owner = ((UActorComponent)survivorsRoleDetailTabView.GetItem(6)).GetOwner();
				survivorsRoleDetailTabView.AttributeScrollView = new LoopScrollView<SurvivorsAttributeItem, ISurvivorsAttributeUiData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), survivorsRoleDetailTabView.CreateGridProxy);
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

	private RoleCardItem? RoleCardItem;

	private LoopScrollView<SurvivorsAttributeItem, ISurvivorsAttributeUiData>? AttributeScrollView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIText)),
			(5, typeof(UUILoopScrollViewComponent)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText))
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
		SurvivorsRoleGainData? roleGainData = SurvivorsRogueModel.Instance.GainData.GetRoleGainData();
		int configId = roleGainData.ConfigId;
		int level = roleGainData.Data.Level;
		int currentEvolveId = roleGainData.GetCurrentEvolveId();
		TMap<EKSC_AttrType, int> attrs_ = KuroSimpleCombatController.Instance.CurSubModel.KscPlayerEntity.GetSkillComp().AttrSet_.Attrs_;
		RefreshRoleInfo(configId, level);
		RefreshRoleStatus(attrs_.Get((EKSC_AttrType)3), attrs_.Get((EKSC_AttrType)2), attrs_.Get((EKSC_AttrType)4));
		RefreshAttributeList(configId, attrs_);
		RefreshSkillInfo(currentEvolveId);
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(9),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.SurvivorsRogue
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	private void RefreshRoleInfo(int survivorsRoleId, int level)
	{
		RoleCardItem?.RefreshBySurvivorRoleId(survivorsRoleId);
		RoleCardItem?.SetLevel(level);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}

	private void RefreshRoleStatus(double hp, double maxHp, double dp)
	{
		double num = ((maxHp != 0.0) ? (hp / maxHp) : 0.0);
		double num2 = ((maxHp != 0.0) ? (dp / maxHp) : 0.0);
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)num);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount((float)num2);
		}
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText($"{hp}/{maxHp}", true);
		}
	}

	private void RefreshSkillInfo(int roleEvolveId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRoleEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsRoleEvolve(roleEvolveId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(9);
		SurvivorsRoleEvolve value = survivorsRoleEvolve.Value;
		instance.SetLocalTextNew(text, value.Describe);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(8);
		value = survivorsRoleEvolve.Value;
		instance2.SetLocalTextNew(text2, value.EvolveName);
		value = survivorsRoleEvolve.Value;
		SetTextureByPath(value.Icon, GetTexture(7));
	}

	private void RefreshAttributeList(int survivorsRoleId, TMap<EKSC_AttrType, int> attributeMap)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorsRoleId);
		SurvivorsRole value = survivorsRole.Value;
		HashSet<int> hashSet = new HashSet<int>(value.GetRecommendPropertyArray());
		List<ISurvivorsAttributeUiData> list = new List<ISurvivorsAttributeUiData>();
		value = survivorsRole.Value;
		int[] propertyListArray = value.GetPropertyListArray();
		foreach (int num in propertyListArray)
		{
			Nullable propertyConfig = SurvivorsRogueConfig.Instance.GetPropertyConfig(num);
			double num2 = 0.0;
			SurvivorsProperty value2 = propertyConfig.Value;
			num2 = ((!value2.IsSpecial) ? ((double)attributeMap.Get((EKSC_AttrType)(byte)num)) : ((double)SurvivorsRogueModel.Instance.GainData.GetRoleSpecialPropertyValue(num)));
			if (num2 != 0.0)
			{
				value2 = propertyConfig.Value;
				bool isBasePermyriad = value2.IsBasePermyriad;
				SurvivorsAttributeUiData survivorsAttributeUiData = new SurvivorsAttributeUiData
				{
					AttrId = num,
					IsRecommend = hashSet.Contains(num),
					Value = (isBasePermyriad ? (num2 / 10000.0) : num2)
				};
				value2 = propertyConfig.Value;
				survivorsAttributeUiData.IsAddition = value2.IsSpecial;
				SurvivorsAttributeUiData item = survivorsAttributeUiData;
				list.Add(item);
			}
		}
		list.Sort((ISurvivorsAttributeUiData a, ISurvivorsAttributeUiData b) => (a.IsRecommend != b.IsRecommend) ? ((!a.IsRecommend) ? 1 : (-1)) : (a.AttrId - b.AttrId));
		AttributeScrollView.RefreshByData(list);
	}

	private SurvivorsAttributeItem CreateGridProxy()
	{
		return new SurvivorsAttributeItem();
	}
}
