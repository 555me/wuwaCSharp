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

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingSummaryView : UiViewBase
{
	private class EComponents
	{
		public const int SummaryScrollView = 0;

		public const int PlayerNameText = 1;

		public const int PlayerHeadTexture = 2;

		public const int StudentCouncilNameText = 3;

		public const int ClubUnionNameText = 4;

		public const int SummaryLayout = 5;

		public const int SummaryItemTemplate = 6;

		public const int SkipPresentationButton = 7;

		public const int MalePicTexture = 8;

		public const int FemalePicTexture = 9;

		public const int MalePic10Texture = 10;

		public const int FemalePic10Texture = 11;

		public const int MalePic03Texture = 12;

		public const int FemalePic03Texture = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolEndingSummaryView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolEndingSummaryView solarSchoolEndingSummaryView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024b;
				}
				solarSchoolEndingSummaryView.Param = solarSchoolEndingSummaryView.OpenParam as SolarSchoolEndingSummaryViewParam;
				if (solarSchoolEndingSummaryView.Param == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("viewName", solarSchoolEndingSummaryView.ViewInfo?.Name);
					buffer[1] = ("openParamType", solarSchoolEndingSummaryView.OpenParam?.GetType().Name ?? "null");
					instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 结局总结界面打开参数缺失或类型错误", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					solarSchoolEndingSummaryView.SummaryConfig = SolarSchoolConfig.Instance.GetEndingSummary(solarSchoolEndingSummaryView.Param.ActivityId);
					if (solarSchoolEndingSummaryView.SummaryConfig.HasValue)
					{
						UUIVerticalLayout? verticalLayout = solarSchoolEndingSummaryView.GetVerticalLayout(5);
						Func<SolarSchoolEndingSummaryItem> gridProxyCreateFunction = () => new SolarSchoolEndingSummaryItem();
						UUIItem? item = solarSchoolEndingSummaryView.GetItem(6);
						AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
						solarSchoolEndingSummaryView.SummaryLayout = new GenericLayout<SolarSchoolEndingSummaryItem, SolarSchoolEndingSummaryItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
						UniTask val2 = solarSchoolEndingSummaryView.SummaryLayout.RefreshByDataAsync(solarSchoolEndingSummaryView.BuildSummaryItems(solarSchoolEndingSummaryView.Param.ActivityId));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_024b;
					}
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("viewName", solarSchoolEndingSummaryView.ViewInfo?.Name);
					buffer2[1] = ("activityId", solarSchoolEndingSummaryView.Param.ActivityId);
					instance2.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 结局总结配置缺失", (ReadOnlySpan<(string, object)>)buffer2);
				}
				goto end_IL_000e;
				IL_024b:
				val.GetResult();
				solarSchoolEndingSummaryView.RefreshFixedContent();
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

	private const int TimerIntervalMs = 50;

	private const int ScrollViewReadyLateUpdateCount = 2;

	private GenericLayout<SolarSchoolEndingSummaryItem, SolarSchoolEndingSummaryItemData>? SummaryLayout;

	private SolarSchoolEndingSummaryViewParam? Param;

	private Nullable SummaryConfig;

	private TimerHandle? ScrollTimer;

	private TimerHandle? EndStayTimer;

	private TimerHandle? FirstScreenWaitTimer;

	private int AudioHandle;

	private float ScrollElapsedMs;

	private int ScrollViewLateUpdateCount;

	private bool PresentFinished;

	private bool FirstScreenCoverReleased;

	public SolarSchoolEndingSummaryView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnSkipClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UiViewSequence.AddSequenceFinishEvent("Start01", OnStart01SequenceFinished);
		UiViewSequence.AddSequenceFinishEvent("Start02", OnStart02SequenceFinished);
		UiViewSequence.AddSequenceFinishEvent("Start03", OnStart03SequenceFinished);
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PlayAudio();
		return UniTask.CompletedTask;
	}

	protected override void OnFinishShow()
	{
		if (SummaryLayout != null)
		{
			SummaryLayout.UnBindLateUpdate();
			ScrollViewLateUpdateCount = 0;
			SummaryLayout.BindLateUpdate(OnSummaryLayoutLateUpdate);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UiViewSequence?.RemoveSequenceFinishEvent("Start01", OnStart01SequenceFinished);
		UiViewSequence?.RemoveSequenceFinishEvent("Start02", OnStart02SequenceFinished);
		UiViewSequence?.RemoveSequenceFinishEvent("Start03", OnStart03SequenceFinished);
		ClearTimers();
		SummaryLayout?.UnBindLateUpdate();
		SummaryLayout?.ClearChildren();
		SummaryLayout = null;
		NotifyPresentFinished();
		Param = null;
		SummaryConfig = null;
		if (FirstScreenCoverReleased)
		{
			SolarSchoolModel.Instance.OnLoadingViewHidden();
		}
	}

	protected override void OnBeforeHide()
	{
		ClearTimers();
		SummaryLayout?.UnBindLateUpdate();
		StopPresentationSequence("Start");
		StopPresentationSequence("Start01");
		StopPresentationSequence("Start02");
		StopPresentationSequence("Start03");
		if (AudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AudioHandle, (EAudioActionType)0, (Nullable)null);
			AudioHandle = 0;
		}
	}

	private void OnSummaryLayoutLateUpdate(float _)
	{
		ScrollViewLateUpdateCount++;
		if (ScrollViewLateUpdateCount >= 2)
		{
			SummaryLayout?.UnBindLateUpdate();
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
			StartPresentation();
		}
	}

	private void RefreshFixedContent()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		EPlayerGender playerGender = SolarSchoolGamePlayModel.Instance.GetPlayerGender();
		bool flag = playerGender == EPlayerGender.Male;
		UUITexture? texture = GetTexture(8);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUITexture? texture2 = GetTexture(9);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag);
		}
		UUITexture? texture3 = GetTexture(10);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag);
		}
		UUITexture? texture4 = GetTexture(11);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(!flag);
		}
		UUITexture? texture5 = GetTexture(12);
		if (texture5 != null)
		{
			((UUIItem)texture5).SetUIActive(flag);
		}
		UUITexture? texture6 = GetTexture(13);
		if (texture6 != null)
		{
			((UUIItem)texture6).SetUIActive(!flag);
		}
		int id = ((playerGender == EPlayerGender.Male) ? 101 : 102);
		Nullable role = SolarSchoolConfig.Instance.GetRole(id);
		if (role.HasValue)
		{
			SolarSchoolRole value = role.Value;
			SetTextureShowUntilLoaded(value.HeadIcon, GetTexture(2));
		}
		RefreshInfluenceName(3, ESolarSchoolInfluence.StudentCouncil);
		RefreshInfluenceName(4, ESolarSchoolInfluence.LeagueOfSocieties);
	}

	private void RefreshInfluenceName(int componentIndex, ESolarSchoolInfluence influence)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(componentIndex);
		if (text == null)
		{
			return;
		}
		int influenceLevel = SolarSchoolGamePlayModel.Instance.PlayerData.GetInfluenceLevel(influence);
		if (influenceLevel <= 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "SolarSchool_FactionNotJoined");
			return;
		}
		Nullable influenceLevelConfig = SolarSchoolConfig.Instance.GetInfluenceLevelConfig(influence, influenceLevel);
		if (influenceLevelConfig.HasValue)
		{
			SolarSchoolInfluenceLevel value = influenceLevelConfig.Value;
			if (!string.IsNullOrEmpty(value.Name))
			{
				LguiUtil instance = LguiUtil.Instance;
				value = influenceLevelConfig.Value;
				instance.SetLocalTextNew(text, value.Name);
				return;
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("influence", influence);
		buffer[1] = ("level", influenceLevel);
		instance2.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 阵营等级配置或名称为空", (ReadOnlySpan<(string, object)>)buffer);
		text.SetText(string.Empty, true);
	}

	private IReadOnlyList<SolarSchoolEndingSummaryItemData> BuildSummaryItems(int activityId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolSummaryItem> endingSummaryItemList = SolarSchoolConfig.Instance.GetEndingSummaryItemList(activityId);
		List<SolarSchoolEndingSummaryItemData> list = new List<SolarSchoolEndingSummaryItemData>(endingSummaryItemList.Count);
		foreach (SolarSchoolSummaryItem item in endingSummaryItemList)
		{
			SolarSchoolSummaryItem current = item;
			if (TryBuildContentParams((ESolarSchoolEndingSummaryContentType)current.ContentType, out IReadOnlyList<string> contentParams))
			{
				list.Add(new SolarSchoolEndingSummaryItemData(current.TitleText, current.ContentText, contentParams));
			}
		}
		return list;
	}

	private bool TryBuildContentParams(ESolarSchoolEndingSummaryContentType type, out IReadOnlyList<string> contentParams)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		switch (type)
		{
		case ESolarSchoolEndingSummaryContentType.Money:
			contentParams = new _003C_003Ez__ReadOnlySingleElementList<string>(instance.SummaryRecordData.TotalSummaryData.GainedMoney.ToString());
			return true;
		case ESolarSchoolEndingSummaryContentType.Popularity:
			contentParams = new _003C_003Ez__ReadOnlySingleElementList<string>(instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Popularity).ToString());
			return true;
		case ESolarSchoolEndingSummaryContentType.MaxFavorRoleNames:
		{
			List<string> list = new List<string>();
			foreach (int maxFavorRoleId in instance.FriendData.GetMaxFavorRoleIds())
			{
				Nullable role = SolarSchoolConfig.Instance.GetRole(maxFavorRoleId);
				object obj;
				if (!role.HasValue)
				{
					obj = null;
				}
				else
				{
					SolarSchoolRole valueOrDefault = role.GetValueOrDefault();
					obj = valueOrDefault.Name;
				}
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					string localTextNew = ConfigMultiTextLang.GetLocalTextNew(text, (string)null);
					if (!string.IsNullOrEmpty(localTextNew))
					{
						list.Add(localTextNew);
					}
				}
			}
			contentParams = new _003C_003Ez__ReadOnlySingleElementList<string>(string.Join("、", list));
			return list.Count > 0;
		}
		case ESolarSchoolEndingSummaryContentType.CompletedSpecialCount:
			contentParams = new _003C_003Ez__ReadOnlySingleElementList<string>(instance.SummaryRecordData.TotalSummaryData.CompletedNoticeCount.ToString());
			return true;
		case ESolarSchoolEndingSummaryContentType.CompetitionRank:
		case ESolarSchoolEndingSummaryContentType.ExamScore:
			contentParams = Array.Empty<string>();
			return false;
		default:
			Log.Instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 结局总结条目类型无效", new ReadOnlySpan<(string, object)>(("contentType", (object)(int)type)));
			contentParams = Array.Empty<string>();
			return false;
		}
	}

	private void StartPresentation()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		Nullable summaryConfig = SummaryConfig;
		if (summaryConfig.HasValue)
		{
			SolarSchoolEndingSummary valueOrDefault = summaryConfig.GetValueOrDefault();
			PlayAudio();
			if (valueOrDefault.ScrollDurationMs <= 0)
			{
				FinishScroll();
			}
			else
			{
				ScrollElapsedMs = 0f;
				ScrollTimer = TimerSystem.Instance.Forever((TTimerAction)TickScroll, 50f, 1f, (Stat)null, (string)null, true);
			}
			PlaySequence("Start01");
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("viewName", ViewInfo?.Name);
			buffer[1] = ("activityId", Param?.ActivityId);
			instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 结局总结播放时配置为空", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void PlayAudio()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (AudioHandle != 0)
		{
			return;
		}
		Nullable summaryConfig = SummaryConfig;
		if (summaryConfig.HasValue)
		{
			SolarSchoolEndingSummary valueOrDefault = summaryConfig.GetValueOrDefault();
			if (!string.IsNullOrEmpty(valueOrDefault.AudioResource))
			{
				AudioHandle = AudioSystem.Instance.PostEvent(valueOrDefault.AudioResource);
			}
		}
	}

	private void TickScroll(float deltaMs)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Nullable summaryConfig = SummaryConfig;
		if (summaryConfig.HasValue)
		{
			SolarSchoolEndingSummary valueOrDefault = summaryConfig.GetValueOrDefault();
			if (valueOrDefault.ScrollDurationMs > 0)
			{
				ScrollElapsedMs += deltaMs;
				float num = Math.Clamp(ScrollElapsedMs / (float)valueOrDefault.ScrollDurationMs, 0f, 1f);
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
				if (scrollViewWithScrollbar != null)
				{
					((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(num);
				}
				if (num >= 1f)
				{
					FinishScroll();
				}
				return;
			}
		}
		FinishScroll();
	}

	private void FinishScroll()
	{
		ClearScrollTimer();
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(0);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(1f);
		}
	}

	private void OnStart01SequenceFinished(string _)
	{
		FinishScroll();
		PlaySequence("Start02", null, blockClick: true);
	}

	private void OnStart02SequenceFinished(string _)
	{
		PlaySequence("Start03", null, blockClick: true);
	}

	private void OnStart03SequenceFinished(string _)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		ref Nullable summaryConfig = ref SummaryConfig;
		int num;
		if (!summaryConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolEndingSummary valueOrDefault = summaryConfig.GetValueOrDefault();
			num = valueOrDefault.EndStayDurationMs;
		}
		int num2 = num;
		if (num2 <= 0)
		{
			FinishPresentation();
			return;
		}
		EndStayTimer = TimerSystem.Instance.Delay((TTimerAction)((float num3) =>
		{
			EndStayTimer = null;
			FinishPresentation();
		}), (float)num2, (Stat)null, (string)null, true, 1f);
		if (EndStayTimer == null)
		{
			FinishPresentation();
		}
	}

	private void FinishPresentation()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		NotifyPresentFinished();
		FirstScreenWaitTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			TryReleaseFirstScreenCover();
		}), 50f, 1f, (Stat)null, (string)null, true);
		if (FirstScreenWaitTimer == null)
		{
			CloseSelf();
		}
	}

	private void NotifyPresentFinished()
	{
		if (!PresentFinished)
		{
			PresentFinished = true;
			Param?.OnPresentFinished?.Invoke();
		}
	}

	private void TryReleaseFirstScreenCover()
	{
		if (!FirstScreenCoverReleased && SolarSchoolModel.Instance.IsFirstScreenReady)
		{
			ClearFirstScreenWaitTimer();
			FirstScreenCoverReleased = true;
			CloseSelf();
		}
	}

	private void OnSkipClick()
	{
		if (UiViewSequence != null && UiViewSequence.HasSequenceNameInPlaying("Start01"))
		{
			FinishScroll();
			UiViewSequence.StopSequenceByKey("Start01", needEvent: true, toLastFrame: true);
		}
	}

	private void StopPresentationSequence(string sequenceName)
	{
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		if (uiViewSequence != null && uiViewSequence.HasSequenceNameInPlaying(sequenceName))
		{
			UiViewSequence.StopSequenceByKey(sequenceName);
		}
	}

	private void ClearScrollTimer()
	{
		if (ScrollTimer != null)
		{
			ScrollTimer.Remove();
			ScrollTimer = null;
		}
	}

	private void ClearFirstScreenWaitTimer()
	{
		if (FirstScreenWaitTimer != null)
		{
			FirstScreenWaitTimer.Remove();
			FirstScreenWaitTimer = null;
		}
	}

	private void ClearTimers()
	{
		ClearScrollTimer();
		ClearFirstScreenWaitTimer();
		if (EndStayTimer != null)
		{
			EndStayTimer.Remove();
			EndStayTimer = null;
		}
	}
}
