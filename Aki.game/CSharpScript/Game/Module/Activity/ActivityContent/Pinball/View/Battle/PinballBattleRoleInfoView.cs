using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattleRoleInfoView : UiPanelBase
{
	private enum EComponent
	{
		TexRoleType,
		TxtRoleName,
		TxtRoleLevel,
		TxtHpNum,
		SpriteHpBar,
		TxtShieldNum,
		SpriteShieldBar,
		DetailTabLayout,
		DetailTabLayoutItem,
		DetailEmpty,
		ScrollSkill,
		ScrollSkillItem,
		ScrollAttr,
		ScrollAttrItem,
		ScrollBuff,
		BuffLayoutItem,
		SpineRole,
		RoleHeadLayout,
		RoleHeadLayoutItem,
		PnlShiledNum
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRole_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballBattleRoleInfoView _003C_003E4__this;

		public PinballRoleConfig config;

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
			PinballBattleRoleInfoView pinballBattleRoleInfoView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = pinballBattleRoleInfoView.SetSpineAssetByPath(config.SpineAtlasPath, config.SpineSkeletonDataPath, pinballBattleRoleInfoView.GetSpine(16));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshRole_003Ed__22>(ref val2, ref this);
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
				USpineSkeletonAnimationComponent? spine = pinballBattleRoleInfoView.GetSpine(16);
				if (spine != null)
				{
					spine.SetAnimation(0, "Idle_Fight", true);
				}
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

	private GenericLayout<PinballRoleHeadItem, IPinballRoleHeadItemData>? RoleLayout;

	private GenericLayout<PinballBattleRoleDetailTabItem, EPinballBattleRoleDetailTabType>? DetailTabLayout;

	private GenericScrollViewNew<PinballBattleRoleDetailSkillItem, int>? SkillScroll;

	private GenericScrollViewNew<PinballAttributeItem, IPinballAttributeItemData>? AttrScroll;

	private GenericScrollViewNew<PinballBattleRoleDetailBuffItem, BuffView>? BuffScroll;

	private float OriginalHpBarWidth;

	private float OriginalShieldBarWidth;

	private PinballRoleHeadItemData? SelectedRoleHeadData;

	public new IPinballBattleRoleInfoViewParam OpenParam { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (17, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitRoleLayout();
		InitDetailTabLayout();
		InitSkillScroll();
		InitAttrScroll();
		InitBuffScroll();
		UUISprite? sprite = GetSprite(4);
		OriginalHpBarWidth = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
		UUISprite? sprite2 = GetSprite(6);
		OriginalShieldBarWidth = ((sprite2 != null) ? ((UUIItem)sprite2).GetWidth() : 0f);
	}

	protected override void OnBeforeShow()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		List<PinballRoleHeadItemData> list = new List<PinballRoleHeadItemData>();
		for (int i = 0; i < OpenParam.RoleList.Count; i++)
		{
			int id = OpenParam.RoleList[i];
			Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(id);
			PinballRoleHeadItemData pinballRoleHeadItemData = new PinballRoleHeadItemData
			{
				RoleConfig = pinballRoleConfigById.Value,
				IsSelected = (i == 0),
				IsLocked = false
			};
			PinballRoleConfig value = pinballRoleConfigById.Value;
			pinballRoleHeadItemData.IsTrail = value.IsTrail;
			pinballRoleHeadItemData.NeedRedDot = false;
			PinballRoleHeadItemData item = pinballRoleHeadItemData;
			list.Add(item);
		}
		RoleLayout?.RefreshByData(list);
		OnRoleHeadItemSelect(list[0]);
	}

	private void InitRoleLayout()
	{
		RoleLayout = new GenericLayout<PinballRoleHeadItem, IPinballRoleHeadItemData>((UUILayoutBase)(object)GetVerticalLayout(17), CreateRoleHeadItem);
	}

	private PinballRoleHeadItem CreateRoleHeadItem()
	{
		return new PinballRoleHeadItem
		{
			OnSelectCallBack = (IPinballRoleHeadItemData d) =>
			{
				OnRoleHeadItemSelect((PinballRoleHeadItemData)d);
			}
		};
	}

	private void SelectRoleHeadData(PinballRoleHeadItemData data)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		PinballRoleConfig roleConfig;
		if (SelectedRoleHeadData != null)
		{
			SelectedRoleHeadData.IsSelected = false;
			GenericLayout<PinballRoleHeadItem, IPinballRoleHeadItemData>? roleLayout = RoleLayout;
			if (roleLayout != null)
			{
				roleConfig = SelectedRoleHeadData.RoleConfig;
				roleLayout.RefreshGridProxyByKey(roleConfig.Id);
			}
		}
		data.IsSelected = true;
		SelectedRoleHeadData = data;
		GenericLayout<PinballRoleHeadItem, IPinballRoleHeadItemData>? roleLayout2 = RoleLayout;
		if (roleLayout2 != null)
		{
			roleConfig = data.RoleConfig;
			roleLayout2.RefreshGridProxyByKey(roleConfig.Id);
		}
	}

	private void OnRoleHeadItemSelect(PinballRoleHeadItemData data)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		SelectRoleHeadData(data);
		UniTaskExtensions.Forget(RefreshRole(data.RoleConfig));
		PinballConfig instance = PinballConfig.Instance;
		PinballRoleConfig roleConfig = data.RoleConfig;
		Nullable pinballBdConfigById = instance.GetPinballBdConfigById(roleConfig.Bd);
		object path;
		if (!pinballBdConfigById.HasValue)
		{
			path = null;
		}
		else
		{
			PinballBdConfig valueOrDefault = pinballBdConfigById.GetValueOrDefault();
			path = valueOrDefault.MiddleIcon;
		}
		TrySetTextureByPath((string?)path, GetTexture(0));
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), PinballModel.Instance.GetRoleNameByPinballRoleConfig(data.RoleConfig));
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(2);
		roleConfig = data.RoleConfig;
		int num;
		if (!roleConfig.IsTrail)
		{
			PinballModel instance3 = PinballModel.Instance;
			roleConfig = data.RoleConfig;
			num = instance3.GetRoleLevel(roleConfig.Id);
		}
		else
		{
			roleConfig = data.RoleConfig;
			num = roleConfig.InitLevelId;
		}
		instance2.TrySetLocalTextNew(text, "Pinball_Character_List_01", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		PinballBattleSubModel obj = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		roleConfig = data.RoleConfig;
		KscEntityHandle kscEntityByRoleId = obj.GetKscEntityByRoleId(roleConfig.Id);
		if (kscEntityByRoleId == null)
		{
			Log instance4 = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler.AppendLiteral("找不到角色id对应的KSC实体！RoleId：");
			roleConfig = data.RoleConfig;
			defaultInterpolatedStringHandler.AppendFormatted(roleConfig.Id);
			instance4.Error((ELogModule)335, (ELogAuthor)91, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			return;
		}
		AKSC_Entity? kscEntity = kscEntityByRoleId.KscEntity;
		UKSC_SkillComp val = ((kscEntity != null) ? kscEntity.GetSkillComp() : null);
		if (val == null)
		{
			Log instance5 = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
			defaultInterpolatedStringHandler.AppendLiteral("找不到角色id对应的技能组件！RoleId：");
			roleConfig = data.RoleConfig;
			defaultInterpolatedStringHandler.AppendFormatted(roleConfig.Id);
			instance5.Error((ELogModule)335, (ELogAuthor)91, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKSC_AttrSet attrSet_ = val.AttrSet_;
		if (attrSet_ == null)
		{
			Log instance6 = Log.Instance;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral("找不到角色id对应的技能属性组件！RoleId：");
			roleConfig = data.RoleConfig;
			defaultInterpolatedStringHandler.AppendFormatted(roleConfig.Id);
			instance6.Error((ELogModule)335, (ELogAuthor)91, defaultInterpolatedStringHandler.ToStringAndClear(), default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num2 = default;
		attrSet_.Attrs_.TryGetValue((EKSC_AttrType)3, ref num2);
		int num3 = default;
		attrSet_.Attrs_.TryGetValue((EKSC_AttrType)2, ref num3);
		float num4 = (float)num2 / (float)num3;
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetWidth(num4 * OriginalHpBarWidth);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText($"{num2}/{num3}", true);
		}
		int num5 = default;
		attrSet_.Attrs_.TryGetValue((EKSC_AttrType)4, ref num5);
		int num6 = default;
		attrSet_.Attrs_.TryGetValue((EKSC_AttrType)50, ref num6);
		GetItem(19).SetUIActive(num5 > 0);
		((UUIItem)GetSprite(6)).SetUIActive(num5 > 0);
		if (num5 > 0)
		{
			float num7 = (float)num5 / (float)num6;
			((UUIItem)GetSprite(6)).SetWidth(num7 * OriginalShieldBarWidth);
			GetText(5).SetText($"{num5}/{num6}", true);
		}
		List<int> list = new List<int>();
		int num8 = 0;
		while (true)
		{
			int num9 = num8;
			roleConfig = data.RoleConfig;
			if (num9 >= roleConfig.SkillDisplayListLength)
			{
				break;
			}
			roleConfig = data.RoleConfig;
			list.Add(roleConfig.SkillDisplayList(num8));
			num8++;
		}
		SkillScroll?.RefreshByData(list);
		List<PinballAttributeItemData> data2 = BuildAttrDataList(attrSet_.Attrs_);
		AttrScroll?.RefreshByData(data2);
		RefreshBuffScroll(val);
	}

	private void RefreshBuffScroll(UKSC_SkillComp skillComp)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TMap<UKSC_DA_Buff, int> val = new TMap<UKSC_DA_Buff, int>();
		skillComp.GetAllBuffs(ref val);
		List<BuffView> list = new List<BuffView>();
		Enumerator<UKSC_DA_Buff, int> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, buffCount) = enumerator.Current;
				UKuroSimpleCombatSubsystem? kscSubsystem = KscEnv.Instance.KscSubsystem;
				int? num2;
				if (kscSubsystem == null)
				{
					num2 = null;
				}
				else
				{
					UKSC_World kSCWorld = kscSubsystem.GetKSCWorld();
					num2 = ((kSCWorld != null) ? new int?(kSCWorld.LoadedBuffDa.Get(val3)) : ((int?)null));
				}
				int? num3 = num2;
				if (num3.HasValue)
				{
					BuffView buffView = PinballModel.Instance.CreateBuffView(num3.Value, buffCount);
					if (buffView != null)
					{
						list.Add(buffView);
					}
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (list.Count > 0)
		{
			list.Sort((BuffView a, BuffView b) => b.Sort - a.Sort);
			BuffScroll?.RefreshByData(list);
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else
		{
			BuffScroll?.RefreshByData(list);
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
		}
	}

	private List<PinballAttributeItemData> BuildAttrDataList(TMap<EKSC_AttrType, int> attrs)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		List<PinballAttributeItemData> list = new List<PinballAttributeItemData>();
		int id = PinballModel.Instance.ActivityData.Id;
		Nullable pinballActivityConfigByActivityId = PinballConfig.Instance.GetPinballActivityConfigByActivityId(id);
		if (!pinballActivityConfigByActivityId.HasValue)
		{
			return list;
		}
		PinballActivity value = pinballActivityConfigByActivityId.Value;
		int battleAttrShowListLength = value.BattleAttrShowListLength;
		int num5 = default;
		int num6 = default;
		int num7 = default;
		int num4 = default;
		int num3 = default;
		for (int i = 0; i < battleAttrShowListLength; i++)
		{
			value = pinballActivityConfigByActivityId.Value;
			int num = value.BattleAttrShowList(i);
			Nullable pinballPropertyIndexConfigById = PinballConfig.Instance.GetPinballPropertyIndexConfigById(num);
			if (!pinballPropertyIndexConfigById.HasValue)
			{
				Log.Instance.Warn((ELogModule)330, (ELogAuthor)88, "属性配置不存在", new ReadOnlySpan<(string, object)>(("attrId", (object)num)));
				continue;
			}
			int num2 = 0;
			switch ((EPinballAttr)num)
			{
			case EPinballAttr.Atk:
				attrs.TryGetValue((EKSC_AttrType)7, ref num5);
				attrs.TryGetValue((EKSC_AttrType)11, ref num6);
				attrs.TryGetValue((EKSC_AttrType)54, ref num7);
				num2 = (int)Math.Ceiling((float)num5 * (1f + (float)num6 * 0.0001f) + (float)num7);
				break;
			case EPinballAttr.CritDamage:
				attrs.TryGetValue((EKSC_AttrType)9, ref num4);
				num2 = num4 + 10000;
				break;
			default:
			{
				PinballPropertyIndex value2 = pinballPropertyIndexConfigById.Value;
				attrs.TryGetValue((EKSC_AttrType)(byte)value2.KscAttrType, ref num3);
				num2 = num3;
				break;
			}
			}
			PinballAttributeItemData item = new PinballAttributeItemData
			{
				IsBgShow = (i % 2 == 1),
				AttributeConfig = pinballPropertyIndexConfigById.Value,
				AttributeValue = num2
			};
			list.Add(item);
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CRefreshRole_003Ed__22))]
	private UniTask RefreshRole(PinballRoleConfig config)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRole_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRole_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDetailTabLayout()
	{
		DetailTabLayout = new GenericLayout<PinballBattleRoleDetailTabItem, EPinballBattleRoleDetailTabType>((UUILayoutBase)(object)GetHorizontalLayout(7), CreateDetailTabItem);
		List<EPinballBattleRoleDetailTabType> data = new List<EPinballBattleRoleDetailTabType>
		{
			EPinballBattleRoleDetailTabType.Buff,
			EPinballBattleRoleDetailTabType.Attr,
			EPinballBattleRoleDetailTabType.Skill
		};
		DetailTabLayout?.RefreshByData(data, () =>
		{
			DetailTabLayout?.SelectGridProxy(0, fireEvent: true);
		});
	}

	private PinballBattleRoleDetailTabItem CreateDetailTabItem()
	{
		return new PinballBattleRoleDetailTabItem
		{
			OnSelectCallBack = OnDetailTabItemSelect
		};
	}

	private void OnDetailTabItemSelect(EPinballBattleRoleDetailTabType data)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		switch (data)
		{
		case EPinballBattleRoleDetailTabType.Buff:
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar4 = GetScrollViewWithScrollbar(14);
			if (scrollViewWithScrollbar4 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar4).RootUIComp.Get().SetUIActive(true);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar5 = GetScrollViewWithScrollbar(12);
			if (scrollViewWithScrollbar5 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar5).RootUIComp.Get().SetUIActive(false);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar6 = GetScrollViewWithScrollbar(10);
			if (scrollViewWithScrollbar6 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar6).RootUIComp.Get().SetUIActive(false);
			}
			break;
		}
		case EPinballBattleRoleDetailTabType.Attr:
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar7 = GetScrollViewWithScrollbar(14);
			if (scrollViewWithScrollbar7 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar7).RootUIComp.Get().SetUIActive(false);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar8 = GetScrollViewWithScrollbar(12);
			if (scrollViewWithScrollbar8 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar8).RootUIComp.Get().SetUIActive(true);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar9 = GetScrollViewWithScrollbar(10);
			if (scrollViewWithScrollbar9 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar9).RootUIComp.Get().SetUIActive(false);
			}
			break;
		}
		case EPinballBattleRoleDetailTabType.Skill:
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(14);
			if (scrollViewWithScrollbar != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(false);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(12);
			if (scrollViewWithScrollbar2 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar2).RootUIComp.Get().SetUIActive(false);
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar3 = GetScrollViewWithScrollbar(10);
			if (scrollViewWithScrollbar3 != null)
			{
				((ULGUIBehaviour)scrollViewWithScrollbar3).RootUIComp.Get().SetUIActive(true);
			}
			break;
		}
		}
	}

	private void InitSkillScroll()
	{
		SkillScroll = new GenericScrollViewNew<PinballBattleRoleDetailSkillItem, int>(GetScrollViewWithScrollbar(10), CreateSkillItem);
	}

	private PinballBattleRoleDetailSkillItem CreateSkillItem()
	{
		return new PinballBattleRoleDetailSkillItem();
	}

	private void InitAttrScroll()
	{
		AttrScroll = new GenericScrollViewNew<PinballAttributeItem, IPinballAttributeItemData>(GetScrollViewWithScrollbar(12), CreateAttrItem);
	}

	private PinballAttributeItem CreateAttrItem()
	{
		return new PinballAttributeItem();
	}

	private void InitBuffScroll()
	{
		BuffScroll = new GenericScrollViewNew<PinballBattleRoleDetailBuffItem, BuffView>(GetScrollViewWithScrollbar(14), CreateBuffItem);
	}

	private PinballBattleRoleDetailBuffItem CreateBuffItem()
	{
		return new PinballBattleRoleDetailBuffItem();
	}
}
