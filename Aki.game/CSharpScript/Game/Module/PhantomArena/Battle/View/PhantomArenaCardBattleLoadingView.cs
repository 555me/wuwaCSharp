using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View;

public class PhantomArenaCardBattleLoadingView : LoadingViewBase
{
	private class EChildType
	{
		public const int Progress = 0;

		public const int TexRoleLeft = 1;

		public const int TxtRoleNameLeft = 2;

		public const int TxtRoleLevelLeft = 3;

		public const int TexRoleRight = 4;

		public const int TxtRoleNameRight = 5;

		public const int TxtRoleLevelRight = 6;

		public const int TextureBg = 7;

		public const int TextureTriangleBg = 8;

		public const int TextureLeftHand = 9;

		public const int TextureRightHand = 10;

		public const int TextureHandShadow = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBg_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaCardBattleLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardBattleLoadingView phantomArenaCardBattleLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
					PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						phantomArenaCardBattleLoadingView.SetTextureAsync(phantomBattleChallenge.BvbLoadingBg, phantomArenaCardBattleLoadingView.GetTexture(7)),
						phantomArenaCardBattleLoadingView.SetTextureAsync(phantomBattleChallenge.BvbLoadingTriangleBg, phantomArenaCardBattleLoadingView.GetTexture(8)),
						phantomArenaCardBattleLoadingView.SetTextureAsync(phantomBattleChallenge.BvbLoadingLeftHand, phantomArenaCardBattleLoadingView.GetTexture(9)),
						phantomArenaCardBattleLoadingView.SetTextureAsync(phantomBattleChallenge.BvbLoadingRightHand, phantomArenaCardBattleLoadingView.GetTexture(10)),
						phantomArenaCardBattleLoadingView.SetTextureAsync(phantomBattleChallenge.BvbLoadingHandShadow, phantomArenaCardBattleLoadingView.GetTexture(11))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBg_003Ed__9>(ref val2, ref this);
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

		public PhantomArenaCardBattleLoadingView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaCardBattleLoadingView phantomArenaCardBattleLoadingView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = phantomArenaCardBattleLoadingView.InitBg();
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

	protected LevelSequencePlayer SequencePlayer;

	public PhantomArenaCardBattleLoadingView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUITexture)),
			(8, typeof(UUITexture)),
			(9, typeof(UUITexture)),
			(10, typeof(UUITexture)),
			(11, typeof(UUITexture))
		};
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

	protected override void OnStart()
	{
		base.OnStart();
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent(OnAnimEnd);
		InitPlayerInfo();
		InitNpcInfo();
	}

	protected override void UpdateProgressRate(float rate)
	{
	}

	protected override void UpdateProgressValue(float value)
	{
		SetTextProgressValue(0, value);
		if (value == 100f)
		{
			SequencePlayer?.StopSequenceByKey("Loop");
		}
	}

	protected override void OnLevelSequencePlayerBandStateChange(bool state)
	{
		SequencePlayer?.PlayLevelSequenceByName("Start");
	}

	[AsyncStateMachine(typeof(_003CInitBg_003Ed__9))]
	private UniTask InitBg()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBg_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBg_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitPlayerInfo()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		string playerName = FunctionModel.Instance.GetPlayerName();
		int challengeId = PhantomArenaBattleModel.Instance.ChallengeId;
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(challengeId);
		int activityId = phantomBattleChallenge.ActivityId;
		int masterLevel = PhantomArenaModel.Instance.GetMasterLevel(activityId);
		int masterTitleId = PhantomArenaModel.Instance.GetMasterTitleId(activityId);
		PhantomBattleMasterTitle phantomBattleMasterTitleById = PhantomArenaConfig.Instance.GetPhantomBattleMasterTitleById(masterTitleId);
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(phantomBattleMasterTitleById.Name, phantomBattleMasterTitleById.Name);
		PhantomBattleEnterCtx loadingConfig = PhantomArenaBattleModel.Instance.LoadingConfig;
		if (loadingConfig == null)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)78, "Cant get Phantom fighter Config", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int cardRoleId = loadingConfig.CardRoleId;
		PhantomBattleCardRole phantomBattleCardRole = PhantomArenaConfig.Instance.GetPhantomBattleCardRole(cardRoleId);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(playerName ?? "", true);
		}
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText($"Lv.{masterLevel} {multiTextByKey}", true);
		}
		SetTextureByPath(phantomBattleCardRole.RoleHeadTexture, GetTexture(1));
	}

	private void InitNpcInfo()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleEnterCtx loadingConfig = PhantomArenaBattleModel.Instance.LoadingConfig;
		if (loadingConfig == null)
		{
			Log.Instance.Error((ELogModule)269, (ELogAuthor)78, "Cant get Phantom fighter Config", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int challengeId = loadingConfig.ChallengeId;
		PhantomBattleChallenge phantomBattleChallengeConfig = PhantomArenaConfig.Instance.GetPhantomBattleChallengeConfig(challengeId);
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(phantomBattleChallengeConfig.NpcName, phantomBattleChallengeConfig.NpcName);
		string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey(phantomBattleChallengeConfig.NpcTitle, phantomBattleChallengeConfig.NpcTitle);
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText(multiTextByKey, true);
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText($"Lv.{phantomBattleChallengeConfig.NpcLevel} {multiTextByKey2}", true);
		}
		SetTextureByPath(phantomBattleChallengeConfig.NpcHead, GetTexture(4));
	}

	private void OnAnimEnd(string name)
	{
		if (name == "Start")
		{
			SequencePlayer?.PlayLevelSequenceByName("Loop");
		}
	}
}
