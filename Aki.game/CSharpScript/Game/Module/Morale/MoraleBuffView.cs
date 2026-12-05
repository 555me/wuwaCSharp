using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleBuffView : UiViewBase
{
	private class EChildType
	{
		public const int ItemCaption = 0;

		public const int ItemInfo = 1;

		public const int SpriteMoraleLvProgress = 2;

		public const int SpriteTempMoraleLvProgress = 3;

		public const int ItemBuffRoot = 4;

		public const int ItemBuffTemplateDown = 5;

		public const int ItemBuffTemplateUp = 6;

		public const int ArtTextCurrentProgress = 7;

		public const int ArtTextTotalProgress = 8;

		public const int ButtonBuffDetail = 9;

		public const int ItemUnbreakableLv = 10;

		public const int ItemMoraleLv = 11;

		public const int ItemBuffDetailPos = 12;

		public const int ScrollBuff = 13;

		public const int TextLvAddDesc = 14;

		public const int ItemRoleAttrAdd = 15;

		public const int TextExpAddDesc = 16;

		public const int ItemAreaBuffRedDot = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBuffList_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffView moraleBuffView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<MoraleBuffData> buffList = MoraleModel.Instance.BuffList;
					UUIItem item = moraleBuffView.GetItem(4);
					UUIItem item2 = moraleBuffView.GetItem(5);
					UUIItem item3 = moraleBuffView.GetItem(6);
					for (int i = 0; i < buffList.Count; i++)
					{
						MoraleBuffData moraleBuffData = buffList[i];
						UUIItem item4 = ((i % 2 == 0) ? item3 : item2);
						UUIItem item5 = LguiUtil.Instance.CopyItem(item4, (USceneComponent?)(object)item);
						MoraleBuffItem moraleBuffItem = new MoraleBuffItem
						{
							ClickCallback = moraleBuffView.OnClickBuff
						};
						list.Add(moraleBuffItem.Init(item5, moraleBuffData));
						moraleBuffView.BuffItemList.Add(moraleBuffItem);
						moraleBuffView.BuffItemMap[moraleBuffData.Id] = moraleBuffItem;
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBuffList_003Ed__16>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleBuffView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleBuffView moraleBuffView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					moraleBuffView.InitDataParam();
					val2 = ((UiPanelBase)moraleBuffView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0089;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01da;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0238;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02ae;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01da:
					val.GetResult();
					val2 = moraleBuffView.InitBuffList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0238;
					IL_0089:
					val.GetResult();
					moraleBuffView.GetItem(5).SetUIActive(false);
					moraleBuffView.GetItem(6).SetUIActive(false);
					moraleBuffView.RoleAttrAddPanel = new MoraleBuffAddPanel();
					val2 = moraleBuffView.RoleAttrAddPanel.Init(moraleBuffView.GetItem(15));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0119;
					IL_02ae:
					val.GetResult();
					moraleBuffView.UnbreakableLvPanel = new MoraleUnbreakableLvInfoItem();
					val2 = moraleBuffView.UnbreakableLvPanel.Init(moraleBuffView.GetItem(10));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0119:
					val.GetResult();
					moraleBuffView.RoleAttrAddPanel.CloseCallback = moraleBuffView.OnCloseRoleAttrAddPanel;
					moraleBuffView.PopupCaption = new PopupCaptionItem(moraleBuffView.GetItem(0));
					moraleBuffView.PopupCaption.SetCloseCallBack(moraleBuffView.OnBtnClose);
					moraleBuffView.PopupCaption.SetHelpBtnActive(state: false);
					moraleBuffView.BuffInfoPanel = new MoraleBuffInfoPanel();
					val2 = moraleBuffView.BuffInfoPanel.Init(moraleBuffView.GetItem(1));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_01da;
					IL_0238:
					val.GetResult();
					moraleBuffView.MoraleLvPanel = new MoraleLvInfoItem();
					val2 = moraleBuffView.MoraleLvPanel.Init(moraleBuffView.GetItem(11));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_02ae;
				}
				val.GetResult();
				UUISprite? sprite = moraleBuffView.GetSprite(2);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(false);
				}
				UUISprite? sprite2 = moraleBuffView.GetSprite(3);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(false);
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

	public PopupCaptionItem PopupCaption;

	public MoraleBuffInfoPanel BuffInfoPanel;

	public List<MoraleBuffItem> BuffItemList = new List<MoraleBuffItem>();

	public Dictionary<int, MoraleBuffItem> BuffItemMap = new Dictionary<int, MoraleBuffItem>();

	public MoraleLvInfoItem MoraleLvPanel;

	public MoraleUnbreakableLvInfoItem UnbreakableLvPanel;

	public MoraleBuffData? SelectBuff;

	public List<MoraleBuffData> BuffDataList = new List<MoraleBuffData>();

	public MoraleBuffAddPanel RoleAttrAddPanel;

	public new MoraleBuffViewParams? OpenParam => base.OpenParam as MoraleBuffViewParams;

	public MoraleBuffView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIArtText)),
			(8, typeof(UUIArtText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIScrollViewWithScrollbarComponent)),
			(14, typeof(UUIText)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnButtonBuffDetail)) };
	}

	private void InitDataParam()
	{
		BuffDataList = new List<MoraleBuffData>(MoraleModel.Instance.BuffList);
		MoraleBuffData moraleBuffData = null;
		foreach (MoraleBuffData buffData in BuffDataList)
		{
			if (buffData.Id == OpenParam?.BuffId)
			{
				moraleBuffData = buffData;
				break;
			}
		}
		SelectBuff = moraleBuffData ?? MoraleModel.Instance.GetStageBuffData();
		SetSelectBuff(SelectBuff);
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

	[AsyncStateMachine(typeof(_003CInitBuffList_003Ed__16))]
	private UniTask InitBuffList()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBuffList_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBuffList_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
		UUIScrollViewWithScrollbarComponent scroll = GetScrollViewWithScrollbar(13);
		((ULGUIBehaviour)scroll).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			TimerSystem.Instance.Next((TTimerAction)UpdateProgressAndJump, (Stat)null, (string)null);
			((FScriptDelegate)((ULGUIBehaviour)scroll).OnLateUpdate).Unbind();
		}));
	}

	protected void UpdateProgressAndJump(float _)
	{
		if (!IsDestroyOrDestroying)
		{
			UpdateLvProgress();
			UpdateScrollJumpPos();
		}
	}

	private void UpdateData()
	{
		foreach (MoraleBuffItem buffItem in BuffItemList)
		{
			buffItem.UpdateData();
		}
		if (SelectBuff != null)
		{
			BuffInfoPanel.UpdateData(SelectBuff);
		}
		MoraleLvPanel.UpdateData();
		UnbreakableLvPanel.UpdateData();
		List<MoraleBuffData> buffList = MoraleModel.Instance.BuffList;
		int num = 0;
		foreach (MoraleBuffData item in buffList)
		{
			if (item.IsActiveOrTempActive())
			{
				num++;
			}
		}
		UUIArtText? artText = GetArtText(7);
		if (artText != null)
		{
			artText.SetText(num.ToString());
		}
		UUIArtText? artText2 = GetArtText(8);
		if (artText2 != null)
		{
			artText2.SetText(buffList.Count.ToString());
		}
		UpdateLvProgress();
		UpdateExpAddDesc();
		UpdateAreaBuffRedDot();
	}

	public void UpdateScrollJumpPos()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (SelectBuff != null)
		{
			int num = Math.Max(0, SelectBuff.Index - 2);
			MoraleBuffItem moraleBuffItem = ((num < BuffItemList.Count) ? BuffItemList[num] : null);
			if (moraleBuffItem != null)
			{
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(13);
				FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get()).RelativeLocation;
				FVector2D val = new FVector2D(ref relativeLocation);
				scrollViewWithScrollbar.ScrollToLeft(ref val, moraleBuffItem.GetRootItem(), false);
			}
		}
	}

	private void SetSelectBuff(MoraleBuffData buff)
	{
		SelectBuff = buff;
		UpdateSelectBuffState();
	}

	private void UpdateSelectBuffState()
	{
		foreach (MoraleBuffData buffData in BuffDataList)
		{
			buffData.SetSelectState(buffData.Id == SelectBuff?.Id);
		}
	}

	private void OnButtonBuffDetail()
	{
		RoleAttrAddPanel.SetActive(visibility: true);
	}

	private void OnClickBuff(MoraleBuffData buff)
	{
		SetSelectBuff(buff);
		BuffInfoPanel.UpdateData(buff);
		foreach (MoraleBuffItem buffItem in BuffItemList)
		{
			buffItem.UpdateToggleState();
		}
	}

	private void OnBtnClose()
	{
		CloseMe();
	}

	public void UpdateLvProgress(int? moraleLv = null, int? tempMoraleLv = null)
	{
		UUISprite sprite = GetSprite(2);
		float num = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
		if (num <= 0f)
		{
			return;
		}
		int num2 = moraleLv ?? MoraleBattleModel.Instance.GetMoraleLevel();
		float lvProgress = GetLvProgress(num2);
		if (sprite != null)
		{
			sprite.SetFillAmount(lvProgress);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		int num3 = tempMoraleLv ?? MoraleBattleModel.Instance.GetTempMoraleLevel();
		bool flag = num3 > 0 || lvProgress < 1f;
		UUISprite sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		if (flag)
		{
			float stretchLeft = num * lvProgress;
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetStretchLeft(stretchLeft);
			}
			int lv = num2 + num3;
			float lvProgress2 = GetLvProgress(lv);
			float num4 = 1f - lvProgress2;
			float stretchRight = num * num4;
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetStretchRight(stretchRight);
			}
		}
	}

	public float GetLvProgress(int lv)
	{
		int num = BuffItemList.Count * 2 - 1;
		MoraleBuffData stageBuffDataByLv = MoraleModel.Instance.GetStageBuffDataByLv(lv);
		int num2 = Math.Max(stageBuffDataByLv.StartStageLv - 1, 0);
		int num3 = ((stageBuffDataByLv.Index <= 0) ? 1 : 2);
		float num4 = (float)(lv - num2) / (float)(stageBuffDataByLv.EndStageLv - num2) * (float)num3;
		return ((float)Math.Max(stageBuffDataByLv.Index * 2 - 1, 0) + num4) / (float)num;
	}

	public void UpdateExpAddDesc()
	{
		UUIText text = GetText(16);
		float num = (float)MoraleBattleModel.Instance.GetExpRatio() / 100f;
		bool flag = num > 100f;
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "Morale_title_37", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
		}
	}

	public void UpdateAreaBuffRedDot()
	{
		bool uIActive = MoraleModel.Instance.RedDotAreaBuff();
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void OnCloseRoleAttrAddPanel()
	{
		MoraleModel.Instance.ClearNewActiveAreaBuff();
		UpdateAreaBuffRedDot();
	}
}
