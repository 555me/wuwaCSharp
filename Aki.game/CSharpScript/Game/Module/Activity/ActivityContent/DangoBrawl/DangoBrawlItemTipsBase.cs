using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlItemTipsBase : UiPanelBase
{
	private enum EComponent
	{
		TexQuality = 0,
		TxtName = 1,
		PnlItemOccupation = 2,
		TexItemOccupation = 3,
		TxtItemOccupation = 4,
		PnlItemType = 5,
		TexItemType = 6,
		TxtItemType = 7,
		AttrLayout = 8,
		AttrItem = 9,
		DescLayout = 10,
		DescItem = 11,
		PnlLine = 12,
		StarContentItem = 13,
		StarDesc = 14,
		BtnCombineInfo = 15,
		BtnSell = 16,
		TxtSell = 17,
		PnlClickEmptyClose = 18,
		PnlPcHover = 19,
		TotalScroll = 21
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefresh_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlItemTipsBase _003C_003E4__this;

		public DangoBrawlItemTipsData data;

		private Nullable _003CitemConfig_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_0330: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0351: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_039e: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0405: Unknown result type (might be due to invalid IL or missing references)
			//IL_040a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_0427: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlItemTipsBase dangoBrawlItemTipsBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_033f;
				}
				dangoBrawlItemTipsBase.ItemData = data;
				_003CitemConfig_003E5__2 = DangoBrawlConfig.Instance.GetItemConfigById(data.ItemId);
				DangoBrawlItem value;
				if (_003CitemConfig_003E5__2.HasValue)
				{
					DangoBrawlConfig instance = DangoBrawlConfig.Instance;
					value = _003CitemConfig_003E5__2.Value;
					Nullable itemQualityConfigById = instance.GetItemQualityConfigById(value.Quality);
					DangoBrawlConfig instance2 = DangoBrawlConfig.Instance;
					value = _003CitemConfig_003E5__2.Value;
					Nullable itemTypeConfigById = instance2.GetItemTypeConfigById(value.Type);
					LguiUtil instance3 = LguiUtil.Instance;
					UUIText? text = dangoBrawlItemTipsBase.GetText(1);
					value = _003CitemConfig_003E5__2.Value;
					instance3.SetLocalTextNew(text, value.Name);
					LguiUtil instance4 = LguiUtil.Instance;
					UUIText? text2 = dangoBrawlItemTipsBase.GetText(7);
					DangoBrawlItemType value2 = itemTypeConfigById.Value;
					instance4.SetLocalTextNew(text2, value2.Name);
					value = _003CitemConfig_003E5__2.Value;
					int occupationId = value.OccupationId;
					string path;
					if (occupationId > 0)
					{
						Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(occupationId);
						DangoBrawlOccupation value3 = occupationConfigById.Value;
						path = value3.IconTransparent;
						LguiUtil instance5 = LguiUtil.Instance;
						UUIText? text3 = dangoBrawlItemTipsBase.GetText(4);
						value3 = occupationConfigById.Value;
						instance5.SetLocalTextNew(text3, value3.Name);
					}
					else
					{
						path = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_GeneralOccupation");
						LguiUtil.Instance.SetLocalTextNew(dangoBrawlItemTipsBase.GetText(4), "DangoBrawlGeneral_1007");
					}
					int? damage = data.Damage;
					int num2;
					if (!damage.HasValue)
					{
						value = _003CitemConfig_003E5__2.Value;
						num2 = value.Damage;
					}
					else
					{
						num2 = damage.GetValueOrDefault();
					}
					int damage2 = num2;
					damage = data.Cd;
					float num3;
					if (!damage.HasValue)
					{
						value = _003CitemConfig_003E5__2.Value;
						num3 = (float)value.Cd / 1000f;
					}
					else
					{
						num3 = damage.GetValueOrDefault();
					}
					float cd = num3;
					damage = data.Cost;
					int num4;
					if (!damage.HasValue)
					{
						value = _003CitemConfig_003E5__2.Value;
						num4 = value.Cost;
					}
					else
					{
						num4 = damage.GetValueOrDefault();
					}
					int cost = num4;
					List<DangoBrawlItemTipsAttrData> attrList = dangoBrawlItemTipsBase.GetAttrList(damage2, cd, cost);
					List<DangoBrawlItemTipsDescData> descList = dangoBrawlItemTipsBase.GetDescList(_003CitemConfig_003E5__2.Value);
					List<UniTask> list = new List<UniTask>(3);
					DangoBrawlItemQuality value4 = itemQualityConfigById.Value;
					list.Add(dangoBrawlItemTipsBase.SetTextureAsync(value4.TipsBgIcon, dangoBrawlItemTipsBase.GetTexture(0)));
					value2 = itemTypeConfigById.Value;
					list.Add(dangoBrawlItemTipsBase.SetTextureAsync(value2.Icon, dangoBrawlItemTipsBase.GetTexture(6)));
					list.Add(dangoBrawlItemTipsBase.SetTextureAsync(path, dangoBrawlItemTipsBase.GetTexture(3)));
					List<UniTask> list2 = list;
					if (dangoBrawlItemTipsBase.AttrLayout != null)
					{
						list2.Add(dangoBrawlItemTipsBase.AttrLayout.RefreshByDataAsync(attrList));
					}
					if (dangoBrawlItemTipsBase.DescLayout != null)
					{
						list2.Add(dangoBrawlItemTipsBase.DescLayout.RefreshByDataAsync(descList));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefresh_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_033f;
				}
				goto end_IL_000e;
				IL_033f:
				val.GetResult();
				value = _003CitemConfig_003E5__2.Value;
				bool flag = !StringUtils.IsBlank(value.StarDesc);
				dangoBrawlItemTipsBase.GetItem(12).SetUIActive(flag);
				dangoBrawlItemTipsBase.GetItem(13).SetUIActive(flag);
				if (flag)
				{
					LguiUtil instance6 = LguiUtil.Instance;
					UUIText? text4 = dangoBrawlItemTipsBase.GetText(14);
					value = _003CitemConfig_003E5__2.Value;
					instance6.SetLocalTextNew(text4, value.StarDesc, GetStarDescParams(_003CitemConfig_003E5__2.Value));
				}
				bool flag2 = data.OperationMode == EDangoBrawlTipsOperationMode.Hover;
				bool flag3 = DangoBrawlCombineUtil.HasCombineInfo(data.ItemId);
				bool uIActive = ((data.ShowCombine == true) & flag3) && !flag2;
				((ULGUIBehaviour)dangoBrawlItemTipsBase.GetButton(15)).RootUIComp.Get().SetUIActive(uIActive);
				((ULGUIBehaviour)dangoBrawlItemTipsBase.GetButton(16)).RootUIComp.Get().SetUIActive(data.ShowSell == true);
				dangoBrawlItemTipsBase.RefreshClickEmptyClose();
				dangoBrawlItemTipsBase.LastTipsHeight = 0f;
				dangoBrawlItemTipsBase.CheckTipsLocation();
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = dangoBrawlItemTipsBase.GetScrollViewWithScrollbar(21);
				if (scrollViewWithScrollbar != null)
				{
					((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
				}
				dangoBrawlItemTipsBase.UpdateHoverScrollListener();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemConfig_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemConfig_003E5__2 = null;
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
	private struct _003CRefreshAndShow_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlItemTipsBase _003C_003E4__this;

		public DangoBrawlItemTipsData data;

		private int _003Cseq_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlItemTipsBase dangoBrawlItemTipsBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Cseq_003E5__2 = ++dangoBrawlItemTipsBase.ShowSeq;
					UniTask val = dangoBrawlItemTipsBase.Refresh(data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAndShow_003Ed__32>(ref val2, ref this);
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
				if (_003Cseq_003E5__2 == dangoBrawlItemTipsBase.ShowSeq)
				{
					dangoBrawlItemTipsBase.SetTipsVisible(isVisible: true);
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

	private const int GAP_WITH_STAR = 2;

	private const int GAP_WITHOUT_STAR = 1;

	private const int ADAPTIVE_GAP_RATE = 2;

	private const int ADAPTIVE_BOTTOM_OFFSET = 300;

	private const int ADAPTIVE_TOP_OFFSET = 100;

	private const string DAMAGE_ICON_PATH = "T_DangoBrawl_TipsIconDamage";

	private const string CD_ICON_PATH = "T_DangoBrawl_TipsIconCd";

	private const string COST_ICON_PATH = "T_DangoBrawl_TipsIconCost";

	private const string OCCUPATION_GENERAL_ICON_PATH = "T_DangoBrawl_GeneralOccupation";

	private UUIButtonComponent? MaskButton;

	private GenericLayout<DangoBrawlItemTipsAttrItem, DangoBrawlItemTipsAttrData>? AttrLayout;

	private GenericLayout<DangoBrawlItemTipsDescItem, DangoBrawlItemTipsDescData>? DescLayout;

	private DangoBrawlItemTipsData? ItemData;

	private UiBehaviorLevelSequence? TipsSequence;

	private bool TipsWantVisible;

	private int ShowSeq;

	private bool HoverScrollListenerActive;

	private float LastTipsHeight;

	public Action<DangoBrawlItemTipsData>? OnCombineInfoClick;

	private readonly Vector2D DefaultVector = Vector2D.Create();

	private readonly Vector WorldVector = Vector.Create();

	private List<DangoBrawlItemTipsAttrData> GetAttrList(int damage, float cd, int cost)
	{
		List<DangoBrawlItemTipsAttrData> list = new List<DangoBrawlItemTipsAttrData>();
		if (damage > 0)
		{
			list.Add(new DangoBrawlItemTipsAttrData
			{
				AttrIcon = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_TipsIconDamage"),
				AttrName = "DangoBrawlGeneral_1004",
				AttrValue = damage.ToString()
			});
		}
		if (cd > 0f)
		{
			string text = ConfigMultiTextLang.GetLocalTextNew("DangoBrawlBattleUIText_040", (string)null) ?? "";
			list.Add(new DangoBrawlItemTipsAttrData
			{
				AttrIcon = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_TipsIconCd"),
				AttrName = "DangoBrawlGeneral_1005",
				AttrValue = StringUtils.Format(text, new string[1] { cd.ToString("0.#") })
			});
		}
		if (cost > 0)
		{
			list.Add(new DangoBrawlItemTipsAttrData
			{
				AttrIcon = UiResourceConfig.Instance.GetResourcePath("T_DangoBrawl_TipsIconCost"),
				AttrName = "DangoBrawlGeneral_1006",
				AttrValue = cost.ToString()
			});
		}
		return list;
	}

	private List<DangoBrawlItemTipsDescData> GetDescList(DangoBrawlItem itemConfig)
	{
		List<DangoBrawlItemTipsDescData> list = new List<DangoBrawlItemTipsDescData>();
		for (int i = 0; i < itemConfig.SpeEffectDescLength; i++)
		{
			Nullable stringArray = ((i < itemConfig.SpeEffectDescParamLength) ? itemConfig.SpeEffectDescParam(i) : ((Nullable)null));
			list.Add(new DangoBrawlItemTipsDescData
			{
				Desc = (itemConfig.SpeEffectDesc(i) ?? string.Empty),
				DescParams = GetStringArray(stringArray)
			});
		}
		return list;
	}

	private string[] GetStringArray(Nullable stringArray)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!stringArray.HasValue)
		{
			return Array.Empty<string>();
		}
		StringArray value = stringArray.Value;
		string[] array = new string[value.ArrayStringLength];
		for (int i = 0; i < value.ArrayStringLength; i++)
		{
			array[i] = value.ArrayString(i) ?? string.Empty;
		}
		return array;
	}

	private static string[] GetStarDescParams(DangoBrawlItem itemConfig)
	{
		string[] array = new string[itemConfig.StarDescParamLength];
		for (int i = 0; i < itemConfig.StarDescParamLength; i++)
		{
			array[i] = itemConfig.StarDescParam(i) ?? string.Empty;
		}
		return array;
	}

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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (15, new Action(OnCombineInfoBtnClick));
		num++;
		span2[num] = (16, new Action(OnSellBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreateImplement()
	{
		TipsSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(TipsSequence);
		TipsSequence.AddSequenceStartEvent("Start", OnTipsStartSequenceStart);
		TipsSequence.AddSequenceFinishEvent("Close", OnTipsCloseSequenceFinish);
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(8);
		Func<DangoBrawlItemTipsAttrItem> gridProxyCreateFunction = CreateAttrItem;
		AActor owner = ((UActorComponent)GetItem(9)).GetOwner();
		AttrLayout = new GenericLayout<DangoBrawlItemTipsAttrItem, DangoBrawlItemTipsAttrData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(10);
		Func<DangoBrawlItemTipsDescItem> gridProxyCreateFunction2 = CreateDescItem;
		AActor owner2 = ((UActorComponent)GetItem(11)).GetOwner();
		DescLayout = new GenericLayout<DangoBrawlItemTipsDescItem, DangoBrawlItemTipsDescData>((UUILayoutBase)(object)verticalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		ActivityDangoBrawlController.Instance.RegisterTermHyperlink(GetText(14));
		((ULGUIBehaviour)GetScrollViewWithScrollbar(21)).OnLateUpdate.Bind((Action<float>)OnTotalScrollLateUpdate);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(21);
		if (scrollViewWithScrollbar != null)
		{
			((FScriptDelegate)((ULGUIBehaviour)scrollViewWithScrollbar).OnLateUpdate).Unbind();
		}
		SetHoverScrollListenerActive(active: false);
		ActivityDangoBrawlController.Instance.UnRegisterTermHyperlink(GetText(14));
	}

	private DangoBrawlItemTipsAttrItem CreateAttrItem()
	{
		return new DangoBrawlItemTipsAttrItem();
	}

	private DangoBrawlItemTipsDescItem CreateDescItem()
	{
		return new DangoBrawlItemTipsDescItem();
	}

	[AsyncStateMachine(typeof(_003CRefreshAndShow_003Ed__32))]
	public UniTask RefreshAndShow(DangoBrawlItemTipsData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAndShow_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAndShow_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefresh_003Ed__33))]
	public UniTask Refresh(DangoBrawlItemTipsData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefresh_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefresh_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		RefreshClickEmptyClose();
	}

	private void RefreshClickEmptyClose()
	{
		DangoBrawlItemTipsData? itemData = ItemData;
		bool uIActive = itemData != null && itemData.OperationMode == EDangoBrawlTipsOperationMode.Selected && !Info.Instance.IsInGamepad();
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnTotalScrollLateUpdate(float _)
	{
		if (ItemData == null)
		{
			return;
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null && ((UnrealObject)rootItem).IsValid())
		{
			float height = RootItem.GetHeight();
			if (height != LastTipsHeight)
			{
				LastTipsHeight = height;
				CheckTipsLocation();
			}
		}
	}

	private void CheckTipsLocation()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData == null)
		{
			return;
		}
		UUIItem? rootItem = RootItem;
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return;
		}
		EDangoBrawlItemTipsFrom eDangoBrawlItemTipsFrom = ItemData.From;
		if (eDangoBrawlItemTipsFrom == EDangoBrawlItemTipsFrom.Fixed)
		{
			return;
		}
		UUIItem gridItem = ItemData.GridItem;
		if (gridItem == null)
		{
			return;
		}
		float num = ItemData.GridSize.GetValueOrDefault();
		if (num == 0f)
		{
			num = gridItem.Width;
		}
		float num2 = (float)GetTipsGapGridCount() * num;
		float width = RootItem.GetWidth();
		FVector uIWorldPosition = gridItem.GetUIWorldPosition();
		float num3 = width / 2f;
		float num4 = gridItem.Width / 2f;
		float num5 = ItemData.ChangeY ?? uIWorldPosition.Z;
		switch (eDangoBrawlItemTipsFrom)
		{
		case EDangoBrawlItemTipsFrom.Shop:
		{
			DefaultVector.Set(0.5, 1.0);
			RootItem.SetPivot(DefaultVector.ToUeVector2D(false));
			float num6 = uIWorldPosition.X - num4 - num3;
			WorldVector.X = num6 - num2;
			WorldVector.Z = num5;
			UUIItem? rootItem3 = RootItem;
			FVector val = WorldVector.ToUeVectorOld();
			rootItem3.SetUIWorldLocation(ref val);
			break;
		}
		case EDangoBrawlItemTipsFrom.Bag:
		{
			DefaultVector.Set(0.5, 1.0);
			RootItem.SetPivot(DefaultVector.ToUeVector2D(false));
			float num7 = uIWorldPosition.X + num4 + num3;
			WorldVector.X = num7 + num2;
			WorldVector.Z = num5;
			UUIItem? rootItem4 = RootItem;
			FVector val = WorldVector.ToUeVectorOld();
			rootItem4.SetUIWorldLocation(ref val);
			break;
		}
		case EDangoBrawlItemTipsFrom.Bench:
		{
			DefaultVector.Set(0.5, 0.0);
			RootItem.SetPivot(DefaultVector.ToUeVector2D(false));
			float realWidth2 = (float)(GetTipsGapGridCount() * 2) * num + width;
			Vector adaptiveTipsPositionByParam2 = LguiUtil.Instance.GetAdaptiveTipsPositionByParam(gridItem, RootItem, new AdaptiveTipsPositionParam
			{
				RealWidth = realWidth2
			});
			adaptiveTipsPositionByParam2.Z = num5;
			UUIItem? rootItem5 = RootItem;
			FVector val = adaptiveTipsPositionByParam2.ToUeVectorOld();
			rootItem5.SetUIWorldLocation(ref val);
			break;
		}
		case EDangoBrawlItemTipsFrom.Battle:
		{
			float realWidth = 2f * num + width;
			AdaptiveTipsPositionParam adaptiveTipsPositionParam = new AdaptiveTipsPositionParam
			{
				RealWidth = realWidth,
				BottomOffset = 300f
			};
			if (IsLastRowGridItem())
			{
				adaptiveTipsPositionParam.TopOffset = 100f;
			}
			Vector adaptiveTipsPositionByParam = LguiUtil.Instance.GetAdaptiveTipsPositionByParam(gridItem, RootItem, adaptiveTipsPositionParam);
			UUIItem? rootItem2 = RootItem;
			FVector val = adaptiveTipsPositionByParam.ToUeVectorOld();
			rootItem2.SetUIWorldLocation(ref val);
			break;
		}
		}
	}

	private bool IsLastRowGridItem()
	{
		PanelPos? panelPos = ItemData?.ItemLeftTopPos;
		if (!panelPos.HasValue)
		{
			return false;
		}
		return panelPos.Value.RowIndex >= 5;
	}

	private int GetTipsGapGridCount()
	{
		if (ItemData == null || ItemData.ItemId <= 0)
		{
			return 1;
		}
		if (DangoBrawlUtil.GetTemplateStarPanelPosList(DangoBrawlUtil.GetTemplateId(ItemData.ItemId)).Length == 0)
		{
			return 1;
		}
		return 2;
	}

	public void SetAutoLocation(UUIItem gridItem, float gridSize, float changeY)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)(GetTipsGapGridCount() * 2) * gridSize;
		float width = RootItem.GetWidth();
		float realWidth = num + width;
		Vector adaptiveTipsPosition = LguiUtil.Instance.GetAdaptiveTipsPosition(gridItem, RootItem, realWidth);
		adaptiveTipsPosition.Z = changeY;
		UUIItem? rootItem = RootItem;
		FVector val = adaptiveTipsPosition.ToUeVectorOld();
		rootItem.SetUIWorldLocation(ref val);
	}

	public void SetMaskAttach(UUIButtonComponent maskButton)
	{
		MaskButton = maskButton;
	}

	public void SetTipsVisible(bool isVisible)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (isVisible)
		{
			DangoBrawlItemTipsData? itemData = ItemData;
			bool uIActive = itemData == null || itemData.OperationMode != EDangoBrawlTipsOperationMode.Hover;
			UUIButtonComponent? maskButton = MaskButton;
			if (maskButton != null)
			{
				UUIItem val = ((ULGUIBehaviour)maskButton).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(uIActive);
				}
			}
			if (TipsWantVisible)
			{
				UpdateHoverScrollListener();
				return;
			}
			TipsWantVisible = true;
			TipsSequence?.StopSequenceByKey("Close");
			TipsSequence?.PlaySequence("Start");
			UpdateHoverScrollListener();
			return;
		}
		ShowSeq++;
		UUIButtonComponent? maskButton2 = MaskButton;
		if (maskButton2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)maskButton2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
		if (!TipsWantVisible)
		{
			SetUiActive(visibility: false);
			SetHoverScrollListenerActive(active: false);
			return;
		}
		TipsWantVisible = false;
		TipsSequence?.PlaySequence("Close");
		ItemData = null;
		SetHoverScrollListenerActive(active: false);
	}

	private void UpdateHoverScrollListener()
	{
		int num;
		if (TipsWantVisible)
		{
			DangoBrawlItemTipsData? itemData = ItemData;
			num = ((itemData != null && itemData.OperationMode == EDangoBrawlTipsOperationMode.Hover) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool hoverScrollListenerActive = (byte)num != 0;
		SetHoverScrollListenerActive(hoverScrollListenerActive);
	}

	private void SetHoverScrollListenerActive(bool active)
	{
		if (!Info.Instance.IsPcPlatform() || HoverScrollListenerActive == active)
		{
			return;
		}
		ULGUIEventSystem lguiEventSystem = LguiEventSystemManager.Instance.LguiEventSystem;
		if (lguiEventSystem != null)
		{
			HoverScrollListenerActive = active;
			if (active)
			{
				lguiEventSystem.OnScrollTriggeredDelegate.Bind((Action<ULGUIPointerEventData>)OnHoverScrollTriggered);
			}
			else
			{
				((FScriptDelegate)lguiEventSystem.OnScrollTriggeredDelegate).Unbind();
			}
		}
	}

	private void OnHoverScrollTriggered(ULGUIPointerEventData? eventData)
	{
		if (!TipsWantVisible)
		{
			return;
		}
		DangoBrawlItemTipsData? itemData = ItemData;
		if (itemData != null && itemData.OperationMode == EDangoBrawlTipsOperationMode.Hover)
		{
			UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(21);
			if (scrollViewWithScrollbar != null && ((UnrealObject)scrollViewWithScrollbar).IsValid())
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).TriggerScrollEventManually(eventData);
			}
		}
	}

	private void OnTipsStartSequenceStart(string _)
	{
		SetUiActive(visibility: true);
	}

	private void OnTipsCloseSequenceFinish(string _)
	{
		if (!TipsWantVisible)
		{
			SetUiActive(visibility: false);
		}
	}

	private void OnCombineInfoBtnClick()
	{
		if (ItemData != null && ItemData.ItemId > 0 && DangoBrawlCombineUtil.HasCombineInfo(ItemData.ItemId))
		{
			if (OnCombineInfoClick == null)
			{
				Log.Instance.Warn((ELogModule)348, (ELogAuthor)78, "ItemTips 未设置 OnCombineInfoClick，无法打开合成界面", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				OnCombineInfoClick(ItemData);
			}
		}
	}

	private void OnSellBtnClick()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData == null)
		{
			return;
		}
		int? itemUid = ItemData.ItemUid;
		if (!itemUid.HasValue || itemUid.GetValueOrDefault() <= 0)
		{
			return;
		}
		bool isFromBench = ItemData.From == EDangoBrawlItemTipsFrom.Bench;
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("DangoBrawlSellItemQuality").GetValueOrDefault();
		Nullable itemConfigById = DangoBrawlConfig.Instance.GetItemConfigById(ItemData.ItemId);
		int num;
		if (!itemConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			DangoBrawlItem valueOrDefault2 = itemConfigById.GetValueOrDefault();
			num = valueOrDefault2.Quality;
		}
		if (num >= valueOrDefault)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DangoBrawlSellConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				ActivityDangoBrawlController instance2 = ActivityDangoBrawlController.Instance;
				if (instance2 != null)
				{
					UniTaskExtensions.Forget<bool>(instance2.RequestShopSell(itemUid.Value, isFromBench));
				}
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			ActivityDangoBrawlController instance = ActivityDangoBrawlController.Instance;
			if (instance != null)
			{
				UniTaskExtensions.Forget<bool>(instance.RequestShopSell(itemUid.Value, isFromBench));
			}
		}
	}

	public UUIItem? GetCombineInfoBtnItem()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(15);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).RootUIComp.Get();
	}
}
