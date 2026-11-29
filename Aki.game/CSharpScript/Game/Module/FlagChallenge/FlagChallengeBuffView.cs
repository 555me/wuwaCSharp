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

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeBuffView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBuffList_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeBuffView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeBuffView flagChallengeBuffView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem item = flagChallengeBuffView.GetItem(4);
					UUIItem item2 = flagChallengeBuffView.GetItem(5);
					UUIItem item3 = flagChallengeBuffView.GetItem(6);
					for (int i = 0; i < flagChallengeBuffView.BuffDataList.Count; i++)
					{
						FlagChallengeBuffData flagChallengeBuffData = flagChallengeBuffView.BuffDataList[i];
						UUIItem item4 = ((i % 2 == 0) ? item2 : item3);
						UUIItem val = LguiUtil.Instance.CopyItem(item4, (USceneComponent?)(object)item);
						FlagChallengeBuffItem flagChallengeBuffItem = new FlagChallengeBuffItem(flagChallengeBuffData);
						list.Add(flagChallengeBuffItem.CreateThenShowByActorAsync(((UActorComponent)val).GetOwner()));
						flagChallengeBuffItem.SetClickCallback(flagChallengeBuffView.OnBuffItemClick);
						flagChallengeBuffView.BuffItemList.Add(flagChallengeBuffItem);
						flagChallengeBuffView.BuffItemMap.Add(flagChallengeBuffData.Id, flagChallengeBuffItem);
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBuffList_003Ed__16>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeBuffView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			//IL_036d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0332: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeBuffView flagChallengeBuffView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					FlagChallengeBuffViewParams openParam = flagChallengeBuffView.OpenParam;
					flagChallengeBuffView.ActivityId = openParam.ActivityId;
					FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(flagChallengeBuffView.ActivityId);
					flagChallengeData.SetBuffNewlyUnlocked(value: false);
					int totalLevel = FlagChallengeModel.Instance.GetTotalLevel(flagChallengeBuffView.ActivityId);
					flagChallengeBuffView.BuffDataList = flagChallengeData.GetBuffDataList();
					FlagChallengeBuffData flagChallengeBuffData = null;
					List<FlagChallengeBuffData>.Enumerator enumerator = flagChallengeBuffView.BuffDataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FlagChallengeBuffData current = enumerator.Current;
							if (current.Id == openParam.BuffId)
							{
								flagChallengeBuffData = current;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (flagChallengeBuffData == null)
					{
						flagChallengeBuffData = flagChallengeData.GetBuffDataByLevel(totalLevel);
					}
					flagChallengeBuffView.SetSelectBuff(flagChallengeBuffData);
					flagChallengeBuffView.GetItem(5).SetUIActive(false);
					flagChallengeBuffView.GetItem(6).SetUIActive(false);
					((UUIItem)flagChallengeBuffView.GetSprite(2)).SetUIActive(false);
					((UUIItem)flagChallengeBuffView.GetSprite(3)).SetUIActive(false);
					flagChallengeBuffView.GetItem(10).SetUIActive(false);
					string allRoleAttrAddDesc = FlagChallengeModel.Instance.GetAllRoleAttrAddDesc(flagChallengeBuffView.ActivityId);
					flagChallengeBuffView.GetText(14).SetText(allRoleAttrAddDesc, true);
					flagChallengeBuffView.PopupCaption = new PopupCaptionItem(flagChallengeBuffView.GetItem(0));
					flagChallengeBuffView.PopupCaption.SetCloseCallBack(flagChallengeBuffView.OnCloseClick);
					FlagChallengeConfig.Instance.GetBuffHelpId();
					flagChallengeBuffView.PopupCaption.SetHelpBtnActive(state: true);
					flagChallengeBuffView.PopupCaption.SetHelpCallBack(flagChallengeBuffView.OnHelpClick);
					flagChallengeBuffView.BuffInfoPanel = new FlagChallengeBuffInfoPanel();
					val2 = flagChallengeBuffView.BuffInfoPanel.CreateByActorAsync(((UActorComponent)flagChallengeBuffView.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0217;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0217;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0279;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0300;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0279:
					val.GetResult();
					flagChallengeBuffView.LevelInfoItem = new FlagChallengeLevelInfoItem(flagChallengeBuffView.ActivityId);
					val2 = flagChallengeBuffView.LevelInfoItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeBuffView.GetItem(11)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0300;
					IL_0300:
					val.GetResult();
					flagChallengeBuffView.RoleAttrAddPanel = new FlagChallengeBuffAddPanel(flagChallengeBuffView.ActivityId);
					val2 = flagChallengeBuffView.RoleAttrAddPanel.CreateByActorAsync(((UActorComponent)flagChallengeBuffView.GetItem(15)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
					IL_0217:
					val.GetResult();
					val2 = flagChallengeBuffView.InitBuffList();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0279;
				}
				val.GetResult();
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

	private int ActivityId;

	private List<FlagChallengeBuffData> BuffDataList;

	private FlagChallengeBuffData? SelectBuff;

	private PopupCaptionItem PopupCaption;

	private FlagChallengeBuffInfoPanel BuffInfoPanel;

	private FlagChallengeLevelInfoItem LevelInfoItem;

	private FlagChallengeBuffAddPanel RoleAttrAddPanel;

	private readonly List<FlagChallengeBuffItem> BuffItemList = new List<FlagChallengeBuffItem>();

	private readonly Dictionary<int, FlagChallengeBuffItem> BuffItemMap = new Dictionary<int, FlagChallengeBuffItem>();

	public new FlagChallengeBuffViewParams? OpenParam => base.OpenParam as FlagChallengeBuffViewParams;

	public FlagChallengeBuffView(UiViewInfo viewInfo)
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
			(17, typeof(UUIItem)),
			(18, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnBuffDetailButtonClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		UUIScrollViewWithScrollbarComponent scroll = GetScrollViewWithScrollbar(13);
		((ULGUIBehaviour)scroll).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected Obj, but got Unknown
			TimerSystem.Instance.Next((TTimerAction)UpdateProgressAndJump, (Stat)null, (string)null);
			UUIScrollViewWithScrollbarComponent val = scroll;
			if (val != null)
			{
				((FScriptDelegate)((ULGUIBehaviour)val).OnLateUpdate).Unbind();
			}
		}));
	}

	protected override void OnBeforeDestroy()
	{
		FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).ClearBuffNewlyUnlocked();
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

	private void RefreshView()
	{
		foreach (FlagChallengeBuffItem buffItem in BuffItemList)
		{
			buffItem.RefreshView();
		}
		if (SelectBuff != null)
		{
			BuffInfoPanel.RefreshView(SelectBuff);
			BuffInfoPanel.SetUiActive(visibility: true);
		}
		else
		{
			BuffInfoPanel.SetUiActive(visibility: false);
		}
		LevelInfoItem.RefreshView();
		int num = 0;
		foreach (FlagChallengeBuffData buffData in BuffDataList)
		{
			if (buffData.IsActiveOrTempActive())
			{
				num++;
			}
		}
		GetArtText(7).SetText(num.ToString());
		GetArtText(8).SetText(BuffDataList.Count.ToString());
		RefreshBoxLevel();
	}

	private void RefreshBoxLevel()
	{
		UUIText text = GetText(18);
		if (!FlagChallengeUtils.IsInFlagChallengeDungeon())
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		int boxLevel = FlagChallengeBattleModel.Instance.GetBoxLevel();
		LguiUtil.Instance.SetLocalTextNew(text, "Morale_32_Buff_ChestLv", new _003C_003Ez__ReadOnlySingleElementList<object>(boxLevel));
	}

	private void UpdateProgressAndJump(float delta)
	{
		if (!IsDestroyOrDestroying)
		{
			UpdateLevelProgress();
			UpdateScrollJumpPos();
		}
	}

	private void UpdateLevelProgress(int? fixedLevel = null, int? tempLevel = null)
	{
		UUISprite sprite = GetSprite(2);
		float num = ((sprite != null) ? ((UUIItem)sprite).GetWidth() : 0f);
		if (num <= 0f)
		{
			return;
		}
		int num2 = fixedLevel ?? FlagChallengeModel.Instance.GetCalculatedLevel(ActivityId);
		float levelProgress = GetLevelProgress(num2);
		if (sprite != null)
		{
			sprite.SetFillAmount(levelProgress);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		int num3 = tempLevel ?? FlagChallengeModel.Instance.GetTempLevel(ActivityId);
		bool flag = num3 > 0 || levelProgress < 1f;
		UUISprite sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		if (flag)
		{
			float stretchLeft = num * levelProgress;
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetStretchLeft(stretchLeft);
			}
			int level = num2 + num3;
			float levelProgress2 = GetLevelProgress(level);
			float num4 = 1f - levelProgress2;
			float stretchRight = num * num4;
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetStretchRight(stretchRight);
			}
		}
	}

	public float GetLevelProgress(int level)
	{
		int num = BuffItemList.Count * 2 - 1;
		FlagChallengeBuffData buffDataByLevel = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).GetBuffDataByLevel(level);
		int num2 = Math.Max(buffDataByLevel.GetStartLevel() - 1, 0);
		int num3 = ((buffDataByLevel.GetIndex() <= 0) ? 1 : 2);
		int num4 = (level - num2) / (buffDataByLevel.GetEndLevel() - num2) * num3;
		return (Math.Max(buffDataByLevel.GetIndex() * 2 - 1, 0) + num4) / num;
	}

	private void UpdateScrollJumpPos()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (SelectBuff == null)
		{
			return;
		}
		int num = 2;
		int num2 = Math.Max(0, SelectBuff.GetIndex() - num);
		if (num2 < BuffItemList.Count)
		{
			FlagChallengeBuffItem flagChallengeBuffItem = BuffItemList[num2];
			if (flagChallengeBuffItem != null)
			{
				UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(13);
				FVector relativeLocation = ((USceneComponent)((UUIScrollViewComponent)scrollViewWithScrollbar).ContentUIItem.Get()).RelativeLocation;
				FVector2D val = new FVector2D(ref relativeLocation);
				scrollViewWithScrollbar.ScrollToLeft(ref val, flagChallengeBuffItem.GetRootItem(), false);
			}
		}
	}

	private void SetSelectBuff(FlagChallengeBuffData? buff)
	{
		SelectBuff = buff;
		UpdateSelectBuffState();
	}

	private void UpdateSelectBuffState()
	{
		foreach (FlagChallengeBuffData buffData in BuffDataList)
		{
			buffData.IsSelected = buffData.Id == SelectBuff?.Id;
		}
	}

	private void OnCloseClick()
	{
		CloseMe();
	}

	private void OnHelpClick()
	{
		int buffHelpId = FlagChallengeConfig.Instance.GetBuffHelpId();
		HelpController.Instance.OpenHelpById(buffHelpId);
	}

	private void OnBuffItemClick(FlagChallengeBuffData data)
	{
		SetSelectBuff(data);
		BuffInfoPanel.RefreshView(data);
		foreach (FlagChallengeBuffItem buffItem in BuffItemList)
		{
			buffItem.UpdateToggleState();
		}
		FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).SetBuffNewlyUnlockedState(data.Id, value: false);
	}

	private void OnBuffDetailButtonClick()
	{
		RoleAttrAddPanel.SetActive(visibility: true);
	}
}
