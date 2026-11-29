using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlLoadingView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		TxtMode,
		TxtTitle,
		TxtContentLeft,
		TxtContentRight,
		TexIconBlue,
		TxtNameBlue,
		TexIconRed,
		TxtNameRed,
		UIView_BackpackBrawlLoading
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoOnFinishShow_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlLoadingView dangoBrawlLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = DangoBrawlModel.Instance.GetBattleManager().GetBattleFsm().ChangeState(EDangoBrawlFsmState.FightingState);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoOnFinishShow_003Ed__16>(ref val2, ref this);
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
				dangoBrawlLoadingView.CloseMe();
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
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlLoadingView _003C_003E4__this;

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
			DangoBrawlLoadingView dangoBrawlLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					AUIBaseActor? rootActor = dangoBrawlLoadingView.RootActor;
					if (rootActor != null)
					{
						rootActor.OnSequencePlayEvent.Bind((Action<string, string>)dangoBrawlLoadingView.OnPlaySequenceEvent);
					}
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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

	private string SelfTrashTalkTextKey = string.Empty;

	private string OpponentTrashTalkTextKey = string.Empty;

	private string SelfTrashTalkAudioEvent = string.Empty;

	private string OpponentTrashTalkAudioEvent = string.Empty;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshInfo();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (eventName == "TrashTalkSelf")
		{
			PostTrashTalkAudio(isSelf: true, SelfTrashTalkAudioEvent);
		}
		else if (eventName == "TrashTalkOpponent")
		{
			PostTrashTalkAudio(isSelf: false, OpponentTrashTalkAudioEvent);
		}
	}

	private void PostTrashTalkAudio(bool isSelf, string eventName)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			ACharacter val = DangoBrawlModel.Instance.GetBattleManager()?.GetEntity(isSelf)?.GetComponent<DangoBrawlActorComponent>()?.SpawnedActor;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				AudioSystem.Instance.PostEvent(eventName, (AActor)(object)val, (Nullable)null);
			}
		}
	}

	protected override void OnFinishShow()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(DoOnFinishShow());
	}

	private void RefreshInfo()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		ActivityDangoBrawlData myActivityData = ActivityDangoBrawlController.Instance.MyActivityData;
		DangoBrawlInstBaseNotify val = myActivityData?.InstBase;
		if (val == null)
		{
			return;
		}
		DangoBrawlBattleManager battleManager = DangoBrawlModel.Instance.GetBattleManager();
		if (battleManager != null)
		{
			int challengeId = val.ChallengeId;
			DangoBrawlLevelData? dangoBrawlLevelData = myActivityData?.GetOutGameData()?.GetLevelData(challengeId);
			Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(challengeId);
			string textStringId = (((dangoBrawlLevelData?.Mode ?? EDangoBrawlLevelMode.Normal) == EDangoBrawlLevelMode.Normal) ? "DangoBrawlGeneral_1002" : "DangoBrawlGeneral_1003");
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			DangoBrawlChallenge value = challengeConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(battleManager.GetDangoId(isSelf: true));
			if (roleConfigById.HasValue)
			{
				LguiUtil instance2 = LguiUtil.Instance;
				UUIText? text2 = GetText(5);
				DangoBrawlRole value2 = roleConfigById.Value;
				instance2.SetLocalTextNew(text2, value2.Name);
				value2 = roleConfigById.Value;
				int[] trashTalkIdListArray = value2.GetTrashTalkIdListArray();
				(string, string) randomTrashTalkTextKey = GetRandomTrashTalkTextKey(trashTalkIdListArray);
				SelfTrashTalkTextKey = randomTrashTalkTextKey.Item1;
				SelfTrashTalkAudioEvent = randomTrashTalkTextKey.Item2;
				value2 = roleConfigById.Value;
				RefreshOccupationIcon(value2.OccupationId, 4);
			}
			Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(battleManager.GetDangoId(isSelf: false));
			if (opponentConfigById.HasValue)
			{
				LguiUtil instance3 = LguiUtil.Instance;
				UUIText? text3 = GetText(7);
				DangoBrawlOpponent value3 = opponentConfigById.Value;
				instance3.SetLocalTextNew(text3, value3.Name);
				value3 = opponentConfigById.Value;
				int[] trashTalkIdListArray2 = value3.GetTrashTalkIdListArray();
				(string, string) randomTrashTalkTextKey = GetRandomTrashTalkTextKey(trashTalkIdListArray2);
				OpponentTrashTalkTextKey = randomTrashTalkTextKey.Item1;
				OpponentTrashTalkAudioEvent = randomTrashTalkTextKey.Item2;
				value3 = opponentConfigById.Value;
				RefreshOccupationIcon(value3.OccupationId, 6);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), SelfTrashTalkTextKey);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), OpponentTrashTalkTextKey);
		}
	}

	private void RefreshOccupationIcon(int occupationId, int texComp)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable occupationConfigById = DangoBrawlConfig.Instance.GetOccupationConfigById(occupationId);
		if (occupationConfigById.HasValue)
		{
			DangoBrawlOccupation value = occupationConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(texComp));
		}
	}

	private (string TextKey, string AudioEvent) GetRandomTrashTalkTextKey(int[] talkIdList)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (talkIdList == null || talkIdList.Length == 0)
		{
			return (TextKey: string.Empty, AudioEvent: string.Empty);
		}
		int randomItem = MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)talkIdList);
		Nullable config = ConfigDangoTrashTalkById.GetConfig(randomItem, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)107, "[LoadingTrashTalk] ConfigDangoTrashTalk 不存在", new ReadOnlySpan<(string, object)>(("talkId", (object)randomItem)));
			return (TextKey: string.Empty, AudioEvent: string.Empty);
		}
		DangoTrashTalk value = config.Value;
		string textkey = value.Textkey;
		value = config.Value;
		return (TextKey: textkey, AudioEvent: value.AudioEvent);
	}

	[AsyncStateMachine(typeof(_003CDoOnFinishShow_003Ed__16))]
	private UniTask DoOnFinishShow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoOnFinishShow_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoOnFinishShow_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
