using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueSeasonEntranceView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckDungeonProgress_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueSeasonEntranceView _003C_003E4__this;

		private UUIItem _003Cpanel_003E5__2;

		private Awaiter<RogueResLastInstInfoResponse?> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueSeasonEntranceView rogueSeasonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter<RogueResLastInstInfoResponse> val2;
				Awaiter val;
				RogueResLastInstInfoResponse result;
				RogueResDungeonConfig value;
				UniTask val4;
				RogueResDungeonConfig value2;
				string multiText;
				UUIItem val5;
				Nullable config2;
				string spineAtlasF2;
				switch (num)
				{
				default:
				{
					_003Cpanel_003E5__2 = rogueSeasonEntranceView.GetItem(10);
					UUIItem val3 = _003Cpanel_003E5__2;
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
					val2 = ActivityPermanentRogueController.Instance.RequestRogueResLastInstInfo().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RogueResLastInstInfoResponse>, _003CCheckDungeonProgress_003Ed__12>(ref val2, ref this);
						return;
					}
					goto IL_009c;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b8;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02eb;
					}
					IL_01b8:
					val.GetResult();
					break;
					IL_009c:
					result = val2.GetResult();
					rogueSeasonEntranceView.CurrentDungeon = ((result != null) ? new int?(result.InstId) : ((int?)null));
					if (!rogueSeasonEntranceView.CurrentDungeon.HasValue || rogueSeasonEntranceView.CurrentDungeon <= 0)
					{
						Nullable config = ConfigRogueResDungeonConfigById.GetConfig(ActivityPermanentRogueModel.Instance.GetLatestDungeon(rogueSeasonEntranceView.SeasonId), true);
						if (!config.HasValue)
						{
							break;
						}
						value = config.Value;
						if (StringUtils.IsBlank(value.SpineMainF))
						{
							break;
						}
						value = config.Value;
						string spineAtlasF = value.SpineAtlasF;
						value = config.Value;
						val4 = rogueSeasonEntranceView.SetSpineAssetByPath(spineAtlasF, value.SpineMainF, rogueSeasonEntranceView.GetSpine(14));
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckDungeonProgress_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_01b8;
					}
					value2 = ConfigRogueResDungeonConfigById.GetConfig(rogueSeasonEntranceView.CurrentDungeon.Value, true).Value;
					multiText = TextConfig.Instance.GetMultiText(value2.Title, value2.Title);
					LguiUtil.Instance.SetLocalTextNew(rogueSeasonEntranceView.GetText(8), "RogueRes_Challenge_Progress", new _003C_003Ez__ReadOnlySingleElementList<object>(multiText));
					val5 = _003Cpanel_003E5__2;
					if (val5 != null)
					{
						val5.SetUIActive(true);
					}
					config2 = ConfigRogueResDungeonConfigById.GetConfig(rogueSeasonEntranceView.CurrentDungeon.Value, true);
					if (!config2.HasValue)
					{
						break;
					}
					value = config2.Value;
					if (StringUtils.IsBlank(value.SpineMainF))
					{
						break;
					}
					value = config2.Value;
					spineAtlasF2 = value.SpineAtlasF;
					value = config2.Value;
					val4 = rogueSeasonEntranceView.SetSpineAssetByPath(spineAtlasF2, value.SpineMainF, rogueSeasonEntranceView.GetSpine(14));
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckDungeonProgress_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_02eb;
					IL_02eb:
					val.GetResult();
					break;
				}
				USpineSkeletonAnimationComponent? spine = rogueSeasonEntranceView.GetSpine(14);
				if (spine != null)
				{
					spine.SetAnimation(0, "idle", true);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpanel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpanel_003E5__2 = null;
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueSeasonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueSeasonEntranceView rogueSeasonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Nullable config = ConfigRogueResThemeById.GetConfig(rogueSeasonEntranceView.SeasonId, true);
					RogueResTheme value;
					string text;
					if (PlayerInfoModel.Instance?.GetPlayerGender() != EPlayerGender.Female)
					{
						value = config.Value;
						text = value.CoverM;
					}
					else
					{
						value = config.Value;
						text = value.CoverF;
					}
					string path = text;
					UniTask val = rogueSeasonEntranceView.SetTextureAsync(path, rogueSeasonEntranceView.GetTexture(13));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__15>(ref val2, ref this);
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

		public RogueSeasonEntranceView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueSeasonEntranceView rogueSeasonEntranceView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueSeasonEntranceView.SeasonId = (int)rogueSeasonEntranceView.OpenParam;
					List<UniTask> list = new List<UniTask>();
					EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, rogueSeasonEntranceView.SeasonId);
					rogueSeasonEntranceView.IllustratedBtnComp = new RogueButtonItemA();
					rogueSeasonEntranceView.IllustratedBtnComp.SetOnClickCall(rogueSeasonEntranceView.OnClickIllustrate);
					list.Add(rogueSeasonEntranceView.IllustratedBtnComp.CreateThenShowByActorAsync(((UActorComponent)rogueSeasonEntranceView.GetItem(3)).GetOwner()));
					rogueSeasonEntranceView.TaskBtnComp = new RogueButtonItemA();
					rogueSeasonEntranceView.TaskBtnComp.SetOnClickCall(rogueSeasonEntranceView.OnClickTask);
					list.Add(rogueSeasonEntranceView.TaskBtnComp.CreateThenShowByActorAsync(((UActorComponent)rogueSeasonEntranceView.GetItem(4)).GetOwner()));
					rogueSeasonEntranceView.ShopBtnComp = new RogueButtonItemA();
					rogueSeasonEntranceView.ShopBtnComp.SetOnClickCall(rogueSeasonEntranceView.OnClickShop);
					list.Add(rogueSeasonEntranceView.ShopBtnComp.CreateThenShowByActorAsync(((UActorComponent)rogueSeasonEntranceView.GetItem(5)).GetOwner()));
					rogueSeasonEntranceView.SkillTreeBtnComp = new RogueButtonItemA();
					rogueSeasonEntranceView.SkillTreeBtnComp.SetOnClickCall(rogueSeasonEntranceView.OnClickSkillTree);
					list.Add(rogueSeasonEntranceView.SkillTreeBtnComp.CreateThenShowByActorAsync(((UActorComponent)rogueSeasonEntranceView.GetItem(6)).GetOwner()));
					rogueSeasonEntranceView.EndingBtnComp = new RogueButtonItemA();
					rogueSeasonEntranceView.EndingBtnComp.SetOnClickCall(rogueSeasonEntranceView.OnClickAchievement);
					list.Add(rogueSeasonEntranceView.EndingBtnComp.CreateThenShowByActorAsync(((UActorComponent)rogueSeasonEntranceView.GetItem(7)).GetOwner()));
					list.Add(rogueSeasonEntranceView.CheckDungeonProgress());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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

	private PopupCaptionItem? CaptionItem;

	private int SeasonId;

	private RogueButtonItemA? IllustratedBtnComp;

	private RogueButtonItemA? TaskBtnComp;

	private RogueButtonItemA? ShopBtnComp;

	private RogueButtonItemA? SkillTreeBtnComp;

	private RogueButtonItemA? EndingBtnComp;

	private int? CurrentDungeon;

	private bool CancelDungeonClicked;

	public RogueSeasonEntranceView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUITexture)),
			(14, typeof(USpineSkeletonAnimationComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickHelpInfo)),
			(9, new Action(OnClickCancel)),
			(11, new Action(OnClickEntry)),
			(12, new Action(OnClickTrial))
		};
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

	[AsyncStateMachine(typeof(_003CCheckDungeonProgress_003Ed__12))]
	protected UniTask CheckDungeonProgress()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckDungeonProgress_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckDungeonProgress_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickBack);
		CaptionItem.SetTitleTextActive(value: false);
		CaptionItem.SetTitleIconVisible(bVisible: false);
		CaptionItem.SetHelpBtnActive(state: false);
		long trailEndTime = ActivityPermanentRogueModel.Instance.GetTrailEndTime(SeasonId);
		long cacheTrailOpen = ActivityPermanentRogueModel.Instance.GetCacheTrailOpen(SeasonId);
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(trailEndTime != cacheTrailOpen);
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResThemeById.GetConfig(SeasonId, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		RogueResTheme value = config.Value;
		instance.SetLocalTextNew(text, value.Name);
		RefreshButton();
		BindRedDot();
		RedDotController.Instance.BindRedDot(ERedDotName.RogueResInst, GetItem(16), null, SeasonId);
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__15))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		UnbindRedDot();
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RogueResInst, GetItem(16));
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem = null;
		IllustratedBtnComp = null;
		TaskBtnComp = null;
		ShopBtnComp = null;
		SkillTreeBtnComp = null;
		EndingBtnComp = null;
	}

	protected override void OnAddEventListener()
	{
	}

	protected override void OnRemoveEventListener()
	{
	}

	protected override void OnTick(float delta)
	{
		bool taskIsEnd = ActivityPermanentRogueModel.Instance.GetTaskIsEnd();
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(!taskIsEnd);
		}
		if (!taskIsEnd)
		{
			TaskBtnComp?.SetLimitTime(GetRemainTime());
		}
	}

	protected string GetRemainTime()
	{
		long endTime = MathUtils.Instance.LongToNumber(ActivityPermanentRogueModel.Instance.GetTaskEndTime());
		return ActivityModel.Instance.GetRemainTimeText(endTime, "{0}") ?? "";
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnClickHelpInfo()
	{
		int? seasonHelpId = ActivityPermanentRogueModel.Instance.GetSeasonHelpId(SeasonId);
		if (seasonHelpId.HasValue)
		{
			HelpController.Instance.OpenHelpById(seasonHelpId.Value);
		}
	}

	private void OnClickIllustrate()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueIllustratedView);
	}

	private void OnClickTask()
	{
		long cacheTaskOpen = ActivityPermanentRogueModel.Instance.GetCacheTaskOpen();
		if (TimeUtil.Instance.GetServerTime() >= (double)cacheTaskOpen)
		{
			ActivityPermanentRogueModel.Instance.SetCacheTaskOpen();
			EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
		}
		UiManager.Instance.OpenView(EUiViewName.RogueTaskView);
	}

	private void OnClickShop()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityPermanentRogueModel.Instance.CheckShopRedDot(SeasonId))
		{
			ActivityPermanentRogueModel.Instance.RefreshShopRedDot(SeasonId);
		}
		RogueResTheme value = ConfigRogueResThemeById.GetConfig(SeasonId, true).Value;
		int shopId = value.ShopId;
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = (PayShopDefine.EPayShopTabType)shopId;
		payShopViewData.ShowShopIdList = new List<int> { shopId };
		PayShopController.Instance.OpenPayShopView(payShopViewData, (bool success, int viewId) =>
		{
			int[] shopCount = ActivityPermanentRogueModel.Instance.GetShopCount(SeasonId);
			EventSystem.Instance.Emit(EEventName.RefreshShopAccumulateCurrency, "Item_Cumulative_Acquisition", (IReadOnlyList<string>)new _003C_003Ez__ReadOnlySingleElementList<string>($"{shopCount[0]}/{shopCount[1]}"));
		});
	}

	private void OnClickSkillTree()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueResSkillView, SeasonId);
	}

	private void OnClickAchievement()
	{
		UiManager.Instance.OpenView(EUiViewName.RogueResEndingView, SeasonId);
	}

	private void OnClickCancel()
	{
		if (!CancelDungeonClicked)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RogueResCancelDungeonConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(2, ClickedCancelConfirmFunc);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void ClickedCancelConfirmFunc()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		CancelDungeonClicked = true;
		UniTaskExtensions.ContinueWith(MapRogueController.Instance.RequestInstResultEnd(), (Action)(() =>
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			CancelDungeonClicked = false;
			CurrentDungeon = 0;
		}));
	}

	private void OnClickEntry()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (CancelDungeonClicked)
		{
			Log.Instance.Info((ELogModule)221, (ELogAuthor)78, "肉鸽进度请求中，未返回。", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CurrentDungeon.HasValue && CurrentDungeon > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RogueResDungeonContinue);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(1, OnClickCancel);
			confirmBoxDataNew.FunctionMap.Add(2, OnConfirmDungeonEntry);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			return;
		}
		Nullable config = ConfigRogueResThemeById.GetConfig(SeasonId, true);
		RogueDungeonParam rogueDungeonParam = new RogueDungeonParam();
		rogueDungeonParam.SeasonId = SeasonId;
		RogueResTheme value = config.Value;
		rogueDungeonParam.DungeonList = NoLinq.ToArray<int>(value.InstsIter());
		int? cacheDungeonNewest = ActivityPermanentRogueModel.Instance.GetCacheDungeonNewest(SeasonId);
		int latestDungeon = ActivityPermanentRogueModel.Instance.GetLatestDungeon(SeasonId);
		if (cacheDungeonNewest != latestDungeon)
		{
			ActivityPermanentRogueModel.Instance.SetCacheDungeonNewest(SeasonId);
			EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, SeasonId);
			ActivityPermanentRogueModel.Instance.SetCurrentSelectedInst(latestDungeon);
		}
		UiManager.Instance.OpenView(EUiViewName.RogueDungeonEntryView, rogueDungeonParam);
	}

	private void OnClickTrial()
	{
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		long trailEndTime = ActivityPermanentRogueModel.Instance.GetTrailEndTime(SeasonId);
		long cacheTrailOpen = ActivityPermanentRogueModel.Instance.GetCacheTrailOpen(SeasonId);
		if (trailEndTime != cacheTrailOpen)
		{
			ActivityPermanentRogueModel.Instance.SetCacheTrailOpen(SeasonId);
		}
		UiManager.Instance.OpenView(EUiViewName.RogueResTrialView, SeasonId);
	}

	private void RefreshButton()
	{
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		IllustratedBtnComp?.SetNum("");
		int[] taskCount = instance.GetTaskCount();
		bool taskIsEnd = instance.GetTaskIsEnd();
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(!taskIsEnd);
		}
		if (!taskIsEnd)
		{
			TaskBtnComp?.SetNum($"{taskCount[0]}/{taskCount[1]}");
			TaskBtnComp?.SetLimitTime(GetRemainTime());
		}
		int[] shopCount = instance.GetShopCount(SeasonId);
		ShopBtnComp?.SetNum($"{shopCount[0]}/{shopCount[1]}");
		int skillTreeLevel = instance.GetSkillTreeLevel(SeasonId);
		SkillTreeBtnComp?.SetNum($"Lv.{skillTreeLevel}");
		int[] endingCount = instance.GetEndingCount(SeasonId);
		EndingBtnComp?.SetNum($"{endingCount[0]}/{endingCount[1]}");
	}

	private void BindRedDot()
	{
		IllustratedBtnComp?.BindRedDot(ERedDotName.RogueResIllustrated);
		TaskBtnComp?.BindRedDot(ERedDotName.RogueResTask);
		ShopBtnComp?.BindRedDot(ERedDotName.RogueResShop, SeasonId);
		SkillTreeBtnComp?.BindRedDot(ERedDotName.RogueResSkillTree, SeasonId);
		EndingBtnComp?.BindRedDot(ERedDotName.RogueResEnding, SeasonId);
	}

	private void UnbindRedDot()
	{
		IllustratedBtnComp?.UnBindRedDot();
		TaskBtnComp?.UnBindRedDot();
		ShopBtnComp?.UnBindRedDot();
		EndingBtnComp?.UnBindRedDot();
		SkillTreeBtnComp?.UnBindRedDot();
	}

	private void OnConfirmDungeonEntry()
	{
		(ActivityManager.GetActivityController((ActivityType)45) as ActivityPermanentRogueController).RequestEnterDungeon(CurrentDungeon.Value);
	}
}
