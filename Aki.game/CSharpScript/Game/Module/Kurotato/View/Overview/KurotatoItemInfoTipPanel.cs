using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Kurotato.Data;
using CSharpScript.Game.Module.Kurotato.View.AttrSelect;
using CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class KurotatoItemInfoTipPanel : UiPanelBase
{
	private enum EComponents
	{
		TextName,
		TextQuality,
		TextureIcon,
		VerticalLayoutAttr,
		AttrItem,
		ItemMiddleLine,
		PanelTag,
		ItemTog,
		ToggleTabNameItem,
		PanelType,
		TextType,
		PanelTipsLeft,
		PanelTipsRight,
		TagTipLeftItem,
		TagTipRightItem,
		VerticalSkillData,
		SkillInfo,
		TextureQuality,
		PanelHarm,
		TextHarm,
		SpriteLockIcon,
		ItemBgDescLine,
		ItemBgDescPanel,
		TextBgDesc,
		ItemLockPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateBuildTagItemAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoItemInfoTipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoItemInfoTipPanel kurotatoItemInfoTipPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoItemInfoTipPanel.BuildTagItem.IsOutside = kurotatoItemInfoTipPanel.IsOutside;
					UniTask val = kurotatoItemInfoTipPanel.BuildTagItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoItemInfoTipPanel.GetItem(6)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateBuildTagItemAsync_003Ed__20>(ref val2, ref this);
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
				kurotatoItemInfoTipPanel.BuildTagItem.SetClickCb(kurotatoItemInfoTipPanel.OnClickBuildTag);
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
	private struct _003CCreateLockPanelAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoItemInfoTipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoItemInfoTipPanel kurotatoItemInfoTipPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (kurotatoItemInfoTipPanel.IsInHandBook)
				{
					UniTask val2 = kurotatoItemInfoTipPanel.LockPanel.CreateThenShowByActorAsync(((UActorComponent)kurotatoItemInfoTipPanel.GetItem(24)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateLockPanelAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				goto end_IL_000e;
				IL_0086:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateToggleTabItemAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoItemInfoTipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoItemInfoTipPanel kurotatoItemInfoTipPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0085;
				}
				if (!kurotatoItemInfoTipPanel.IsOutside)
				{
					UniTask val2 = kurotatoItemInfoTipPanel.ToggleTabItem.CreateThenShowByActorAsync(((UActorComponent)kurotatoItemInfoTipPanel.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateToggleTabItemAsync_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0085;
				}
				goto end_IL_000e;
				IL_0085:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KurotatoItemInfoTipPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KurotatoItemInfoTipPanel kurotatoItemInfoTipPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					kurotatoItemInfoTipPanel.CreateAttrSelectLayout();
					kurotatoItemInfoTipPanel.CreateBuildInfoPanel();
					kurotatoItemInfoTipPanel.CreateSkillLayout();
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						kurotatoItemInfoTipPanel.CreateToggleTabItemAsync(),
						kurotatoItemInfoTipPanel.CreateLockPanelAsync(),
						kurotatoItemInfoTipPanel.CreateBuildTagItemAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	private readonly PopupCaptionToggleItem ToggleTabItem = new PopupCaptionToggleItem();

	private readonly FunctionalPanelConditionLock LockPanel = new FunctionalPanelConditionLock();

	private readonly KurotatoWeaponTagItem BuildTagItem = new KurotatoWeaponTagItem();

	private GenericLayout<PropertyInfoItem, IKurotatoAttrDisplay>? PropertyLayout;

	private GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>? BuildLeftInfoLayout;

	private GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>? BuildRightInfoLayout;

	private GenericLayout<SkillItem, string>? SkillLayout;

	private EKurotatoCardType SelectedType;

	private int SelectedId;

	private bool TipShowLeft = true;

	private int? PreWaveDealtDamage;

	public bool IsOutside;

	public bool IsInHandBook;

	protected override void OnRegisterComponent()
	{
		int num = 25;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateAttrSelectLayout()
	{
		PropertyLayout = new GenericLayout<PropertyInfoItem, IKurotatoAttrDisplay>((UUILayoutBase)(object)GetVerticalLayout(3), () => new PropertyInfoItem());
	}

	[AsyncStateMachine(typeof(_003CCreateToggleTabItemAsync_003Ed__17))]
	private UniTask CreateToggleTabItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateToggleTabItemAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateToggleTabItemAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateLockPanelAsync_003Ed__18))]
	private UniTask CreateLockPanelAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateLockPanelAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateLockPanelAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateBuildInfoPanel()
	{
		BuildLeftInfoLayout = new GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>((UUILayoutBase)(object)GetVerticalLayout(11), () => new KurotatoPopupWeaponBuildItem());
		BuildRightInfoLayout = new GenericLayout<KurotatoPopupWeaponBuildItem, IKurotatoWeaponBuildInfoPanel>((UUILayoutBase)(object)GetVerticalLayout(12), () => new KurotatoPopupWeaponBuildItem());
	}

	[AsyncStateMachine(typeof(_003CCreateBuildTagItemAsync_003Ed__20))]
	private UniTask CreateBuildTagItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateBuildTagItemAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateBuildTagItemAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CreateSkillLayout()
	{
		SkillLayout = new GenericLayout<SkillItem, string>((UUILayoutBase)(object)GetVerticalLayout(15), () => new SkillItem());
	}

	protected override void OnStart()
	{
		ToggleTabItem.SetUiActive(visibility: false);
	}

	public void RefreshBuildInfoByCheckedTags()
	{
		if (!BuildTagItem.IsChecked())
		{
			CloseBuildInfo();
			return;
		}
		List<IKurotatoWeaponBuildData> dataList = BuildTagItem.GetDataList();
		if (dataList == null || dataList.Count == 0)
		{
			CloseBuildInfo();
			return;
		}
		List<IKurotatoWeaponBuildInfoPanel> list = new List<IKurotatoWeaponBuildInfoPanel>(dataList.Count);
		foreach (IKurotatoWeaponBuildData item in dataList)
		{
			list.Add(new KurotatoWeaponBuildInfoPanel
			{
				BuildId = item.BuildId,
				BuildLevel = KurotatoModel.Instance.GetWeaponBuildLevelByBuildId(item.BuildId)
			});
		}
		if (TipShowLeft)
		{
			ShowBuildInfoLeft(list);
		}
		else
		{
			ShowBuildInfoRight(list);
		}
	}

	public void ShowBuildInfoLeft(IReadOnlyList<IKurotatoWeaponBuildInfoPanel> data)
	{
		BuildLeftInfoLayout.SetActive(bActive: true);
		BuildRightInfoLayout.SetActive(bActive: false);
		BuildLeftInfoLayout.RefreshByData(data);
	}

	public void ShowBuildInfoRight(IReadOnlyList<IKurotatoWeaponBuildInfoPanel> data)
	{
		BuildRightInfoLayout.SetActive(bActive: true);
		BuildLeftInfoLayout.SetActive(bActive: false);
		BuildRightInfoLayout.RefreshByData(data);
	}

	public void CloseBuildInfo()
	{
		BuildLeftInfoLayout.SetActive(bActive: false);
		BuildRightInfoLayout.SetActive(bActive: false);
	}

	private void OnClickBuildTag(IReadOnlyList<IKurotatoWeaponBuildData> dataList, EToggleState state)
	{
		RefreshBuildInfoByCheckedTags();
	}

	public void Refresh(EKurotatoCardType selectedType, int selectedId, bool tipShowLeft = true, bool showBuildInfo = true, int? preWaveDealtDamage = null)
	{
		SelectedType = selectedType;
		SelectedId = selectedId;
		TipShowLeft = tipShowLeft;
		PreWaveDealtDamage = preWaveDealtDamage;
		RefreshInfo(showBuildInfo);
	}

	private void RefreshInfo(bool showBuildInfo = true)
	{
		CloseBuildInfo();
		BuildTagItem.SetChecked(isChecked: false);
		if (SelectedId > 0)
		{
			if (SelectedType == EKurotatoCardType.Weapon)
			{
				RefreshWeaponInfo(showBuildInfo);
			}
			else
			{
				RefreshItemInfo();
			}
		}
	}

	private void RefreshItemInfo()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoItem value = instance.GetItemConfigByItemId(SelectedId).Value;
		KurotatoQuality value2 = instance.GetQualityByQuality(value.Quality).Value;
		BuildTagItem.SetUiActive(visibility: false);
		GetItem(9).SetUIActive(!StringUtils.IsEmpty(value.Tag));
		GetText(0).ShowTextNew(value.Name);
		GetText(1).ShowTextNew(value2.QualityName);
		((UUIItem)GetText(1)).SetColor(FColor.FromHex(value2.QualityColor));
		SetTextureByPath(value2.InfoQualityTexture, GetTexture(17));
		SetTextureByPath(value.Icon, GetTexture(2));
		List<IKurotatoAttrDisplay> itemAttrDisplayList = KurotatoUtil.GetItemAttrDisplayList(new List<int>(value.EffectIter()), colorCompare: false, showName: false, colorBySign: true);
		PropertyLayout.RefreshByData(itemAttrDisplayList);
		string cardDesc = KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter()));
		bool flag = cardDesc != "";
		SkillLayout.RefreshByData(flag ? new List<string> { cardDesc } : new List<string>());
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive((itemAttrDisplayList.Count > 0) & flag);
		}
		if (!StringUtils.IsEmpty(value.Tag))
		{
			GetText(10).ShowTextNew(value.Tag);
		}
		GetItem(18).SetUIActive(false);
		RefreshBgDesc(value.BgDesc);
		if (IsInHandBook)
		{
			CSharpScript.Game.Module.Kurotato.Data.KurotatoItemData kurotatoItemData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoItemData(SelectedId);
			LockPanel?.SetUiActive(!kurotatoItemData.IsUnLock);
			UUISprite? sprite = GetSprite(20);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!kurotatoItemData.IsUnLock);
			}
			if (!kurotatoItemData.IsUnLock)
			{
				string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(kurotatoItemData.ConditionId);
				LockPanel?.SetTextByTextId(conditionGroupHintText);
			}
		}
	}

	private void RefreshWeaponInfo(bool showBuildInfo = true)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoModel instance2 = KurotatoModel.Instance;
		IKurotatoWeaponData weaponDataByIncId = instance2.GetWeaponDataByIncId(SelectedId);
		bool flag = !IsOutside && weaponDataByIncId != null;
		int weaponId = (flag ? weaponDataByIncId.WeaponId : SelectedId);
		KurotatoWeapon value = instance.GetWeaponConfigByWeaponId(weaponId).Value;
		KurotatoWeaponGroup value2 = instance.GetWeaponGroupConfigByWeaponId(weaponId).Value;
		KurotatoQuality value3 = instance.GetQualityByQuality(value.Quality).Value;
		bool flag2 = false;
		using (IEnumerator<int> enumerator = value2.WeaponBuildIdsIter().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				flag2 = true;
			}
		}
		BuildTagItem.SetUiActive(flag2);
		GetItem(9).SetUIActive(false);
		GetText(0).ShowTextNew(value.Name);
		GetText(1).ShowTextNew(value3.QualityName);
		((UUIItem)GetText(1)).SetColor(FColor.FromHex(value3.QualityColor));
		SetTextureByPath(value3.InfoQualityTexture, GetTexture(17));
		SetTextureByPath(value2.Icon, GetTexture(2));
		int weaponIncId = (flag ? SelectedId : 0);
		List<IKurotatoAttrDisplay> weaponPropertyDisplayList = KurotatoUtil.GetWeaponPropertyDisplayList(new List<int>(value.ShowPropertyIter()), weaponId, weaponIncId);
		if (!StringUtils.IsEmpty(value.AttackDes))
		{
			string cardDesc = KurotatoUtil.GetCardDesc(value.AttackDes, new List<string>(value.AttackDesParamIter()), weaponId, weaponIncId, colorCompare: true);
			Nullable propertyById = instance.GetPropertyById(7);
			KurotatoAttrDisplay kurotatoAttrDisplay = new KurotatoAttrDisplay();
			object obj;
			KurotatoProperty valueOrDefault;
			if (!propertyById.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = propertyById.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			kurotatoAttrDisplay.Icon = (string)obj;
			kurotatoAttrDisplay.Text = cardDesc;
			int propertyId;
			if (!propertyById.HasValue)
			{
				propertyId = 0;
			}
			else
			{
				valueOrDefault = propertyById.GetValueOrDefault();
				propertyId = valueOrDefault.Id;
			}
			kurotatoAttrDisplay.PropertyId = propertyId;
			weaponPropertyDisplayList.Insert(0, kurotatoAttrDisplay);
		}
		PropertyLayout.RefreshByData(weaponPropertyDisplayList);
		string cardDesc2 = KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter()), weaponId, weaponIncId);
		bool flag3 = cardDesc2 != "";
		SkillLayout.RefreshByData(flag3 ? new List<string> { cardDesc2 } : new List<string>());
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive((weaponPropertyDisplayList.Count > 0) & flag3);
		}
		if (showBuildInfo)
		{
			List<IKurotatoWeaponBuildInfoPanel> list = new List<IKurotatoWeaponBuildInfoPanel>();
			foreach (int item2 in value2.WeaponBuildIdsIter())
			{
				list.Add(new KurotatoWeaponBuildInfoPanel
				{
					BuildId = item2,
					BuildLevel = instance2.GetWeaponBuildLevelByBuildId(item2)
				});
			}
			ShowBuildInfoLeft(list);
		}
		if (flag2)
		{
			List<IKurotatoWeaponBuildData> list2 = new List<IKurotatoWeaponBuildData>();
			foreach (int item3 in value2.WeaponBuildIdsIter())
			{
				list2.Add(new KurotatoWeaponBuildData
				{
					BuildId = item3,
					WeaponId = weaponId
				});
			}
			BuildTagItem.Refresh(list2);
		}
		GetItem(18).SetUIActive(!IsOutside || PreWaveDealtDamage.HasValue);
		int num = PreWaveDealtDamage ?? weaponDataByIncId?.PreWaveDealtDamage ?? 0;
		GetText(19).SetText(num.ToString(), true);
		RefreshBgDesc(value.BgDesc);
		if (IsInHandBook)
		{
			CSharpScript.Game.Module.Kurotato.Data.KurotatoWeaponData kurotatoWeaponData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoWeaponData(SelectedId);
			LockPanel?.SetUiActive(!kurotatoWeaponData.IsUnLock);
			UUISprite? sprite = GetSprite(20);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(!kurotatoWeaponData.IsUnLock);
			}
			if (!kurotatoWeaponData.IsUnLock)
			{
				string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(kurotatoWeaponData.ConditionId);
				LockPanel?.SetTextByTextId(conditionGroupHintText);
			}
		}
	}

	private void RefreshBgDesc(string text)
	{
		bool flag = text == "";
		UUIItem? item = GetItem(21);
		if (item != null)
		{
			item.SetUIActive(!flag && IsInHandBook);
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(!flag && IsInHandBook);
		}
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(23), text);
		}
	}
}
