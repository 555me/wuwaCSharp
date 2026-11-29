using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymThirdBossSelectView : LordGymLordEntranceSelectView
{
	private class EComponent
	{
		public const int ShopHotDot = 6;

		public const int BossNumSprite = 7;

		public const int Content = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSelectAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymThirdBossSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymThirdBossSelectView lordGymThirdBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int num2 = 0;
					int num3 = 0;
					if (LordGymModel.Instance.EntranceEntityId > 0 && UiSceneManager.Instance.HasLordSkeletalHandle())
					{
						num3 = LordGymModel.Instance.EntranceEntityId;
						num2 = lordGymThirdBossSelectView.LordEntranceList.IndexOf(num3);
					}
					else
					{
						num3 = LordGymModel.Instance.LastChallengeLordEntranceId;
						if (num3 > 0)
						{
							num2 = lordGymThirdBossSelectView.LordEntranceList.IndexOf(num3);
						}
					}
					num2 = ((num2 >= 0) ? num2 : 0);
					UniTask val = lordGymThirdBossSelectView.SelectLordEntranceByIndexAsync(num2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSelectAsync_003Ed__18>(ref val2, ref this);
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
				lordGymThirdBossSelectView.RefreshLordGymCurrency();
				LordGymModel instance = LordGymModel.Instance;
				List<int>.Enumerator enumerator = lordGymThirdBossSelectView.LordEntranceList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						instance.RecordNewLordGymEntrance(current);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymThirdBossSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymThirdBossSelectView lordGymThirdBossSelectView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				LordGymLordEntranceSelectViewParam obj;
				switch (num)
				{
				default:
					val2 = ((LordGymLordEntranceSelectView)lordGymThirdBossSelectView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0077;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0077;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00eb:
					val.GetResult();
					obj = lordGymThirdBossSelectView.OpenParam as LordGymLordEntranceSelectViewParam;
					if (obj != null && obj.IsPlaySpecialSequence == true)
					{
						Nullable config = ConfigLordGymEntranceById.GetConfig(lordGymThirdBossSelectView.SelectedEntranceId, true);
						if (config.HasValue)
						{
							LordGymEntrance value = config.Value;
							if (!string.IsNullOrEmpty(value.LordUISceneEffect))
							{
								value = config.Value;
								val2 = lordGymThirdBossSelectView.PreloadSceneEffect(value.LordUISceneEffect);
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
									return;
								}
								break;
							}
						}
					}
					goto end_IL_000e;
					IL_0077:
					val.GetResult();
					if (!UiSceneManager.Instance.HasLordSkeletalHandle())
					{
						UiSceneManager.Instance.InitLordSkeletalHandle();
					}
					val2 = lordGymThirdBossSelectView.InitSelectAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00eb;
				}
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
	private struct _003COnHandlePostLoadSceneAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneLoad;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_006b;
				}
				if (isSceneLoad)
				{
					UniTask val2 = LordGymModel.Instance.EnterLordGymThirdBossScene(isStart: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_006b;
				}
				goto end_IL_0007;
				IL_006b:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003COnHandlePreReleaseSceneAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isSceneRelease;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (isSceneRelease)
					{
						LordGymModel.Instance.ExitLordGymThirdBossScene();
						LordGymModel.Instance.DestroyLordGymThirdBossSequenceActor();
					}
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePreReleaseSceneAsync_003Ed__23>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadSceneEffect_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymThirdBossSelectView _003C_003E4__this;

		public string effectPath;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymThirdBossSelectView lordGymThirdBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					CustomPromise customPromise = new CustomPromise();
					EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(lordGymThirdBossSelectView.CacheTransform), effectPath, "LordGymSceneEffect", null, EEffectType.UiScene3D, null, (ELoadEffectResult result, int handle) =>
					{
						customPromise.SetResult();
					}, null, prepare: true);
					UniTask promise = customPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadSceneEffect_003Ed__17>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSelectLordEntranceByIndexAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymThirdBossSelectView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymThirdBossSelectView lordGymThirdBossSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				}
				int num2 = lordGymThirdBossSelectView.LordEntranceList[index];
				if (num2 != 0)
				{
					lordGymThirdBossSelectView.LordEntranceScrollView?.GetGenericLayout()?.SelectGridProxy(index);
					lordGymThirdBossSelectView.SelectedEntranceId = num2;
					UniTask val2 = LordGymController.Instance.LoadLordModelByEntranceId(lordGymThirdBossSelectView.SelectedEntranceId, autoPlayMaterialAnimation: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectLordEntranceByIndexAsync_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				goto end_IL_000e;
				IL_00bf:
				val.GetResult();
				string text = (index + 1).ToString();
				lordGymThirdBossSelectView.SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity30/LordGym/SP_BossNum0{0}.SP_BossNum0{1}", new string[2] { text, text }), lordGymThirdBossSelectView.GetSprite(7), setSize: true);
				lordGymThirdBossSelectView.PlaySequence("Switch");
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

	private bool HasPlayEffect;

	private readonly FTransformDouble CacheTransform = new FTransformDouble();

	private int SceneEffectHandle;

	protected override string ShopTextId => "BossChanllengeShop";

	protected override string ConfirmTextId => "BossChanllengeStart";

	protected override int ShopTabIndex => 4;

	public LordGymThirdBossSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((6, typeof(UUIItem)));
		ComponentRegisterInfos.Add((7, typeof(UUISprite)));
		ComponentRegisterInfos.Add((8, typeof(UUIVerticalLayout)));
	}

	protected override void OpenSelectView()
	{
		LordGymModel.Instance.EntranceEntityId = SelectedEntranceId;
		LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
		{
			LordEntranceSetId = EntranceSetId,
			LordEntranceId = SelectedEntranceId,
			IsPlaySpecialSequence = false
		};
		ALevelSequenceActor lordGymThirdBossSequenceActor = LordGymModel.Instance.GetLordGymThirdBossSequenceActor();
		if (lordGymThirdBossSequenceActor != null)
		{
			ULevelSequencePlayer sequencePlayer = lordGymThirdBossSequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Play();
			}
		}
		UiManager.Instance.OpenView(EUiViewName.LordGymThirdDifficultySelectView, param, (bool _, int _) =>
		{
			UiManager.Instance.CloseView(EUiViewName.LordGymThirdBossSelectView);
		});
	}

	protected override void OnStart()
	{
		if (LordEntranceList != null && LordEntranceList.Count > 7)
		{
			GetVerticalLayout(8).SetAlign((ELGUILayoutAlignmentType)0);
			GetVerticalLayout(8).SetHeightFitToChildren(true);
		}
		CaptionItem?.SetHomeBtnShowState(state: true);
		CaptionItem?.SetCloseCallBack(OnClickClose);
		AddHomeBtnExitDungeonCallback();
		LordGymLordEntranceSelectViewParam obj = OpenParam as LordGymLordEntranceSelectViewParam;
		if (obj != null && obj.IsPlaySpecialSequence == true)
		{
			UiViewSequence.StartSequenceName = "StartZ";
		}
		else
		{
			UiViewSequence.StartSequenceName = "Start01";
		}
	}

	public override string GetBlackScreenTypeOnOpenViewLoadScene()
	{
		LordGymLordEntranceSelectViewParam obj = OpenParam as LordGymLordEntranceSelectViewParam;
		if (obj != null && obj.NeedBlackScreenAnim)
		{
			return "Start";
		}
		return "None";
	}

	protected override void InitSelect()
	{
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

	[AsyncStateMachine(typeof(_003CPreloadSceneEffect_003Ed__17))]
	private UniTask PreloadSceneEffect(string effectPath)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadSceneEffect_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.effectPath = effectPath;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadSceneEffect_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSelectAsync_003Ed__18))]
	protected UniTask InitSelectAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSelectAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSelectAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override LordGymLordEntranceItem CreateItem()
	{
		return new LordGymThirdBossItem
		{
			OnToggleClick = OnLordEntranceToggleClick,
			CanExecuteChangeCallBack = CanLordEntranceToggleChange
		};
	}

	protected override void ReBuildLordEntranceList()
	{
		if (LordEntranceList != null && LordEntranceList.Count < 2)
		{
			LordEntranceList.Add(0);
		}
	}

	protected override void OnHandleLoadScene()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!UiSceneManager.Instance.HasLordSkeletalHandle())
		{
			UiSceneManager.Instance.InitLordSkeletalHandle();
			LordGymController.Instance.CreateLordModelByEntranceId();
			LordGymController.Instance.LoadLordModelByEntranceId(SelectedEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
		}
		else
		{
			LordGymController.Instance.CreateLordModelByEntranceId();
		}
		LordGymLordEntranceSelectViewParam obj = OpenParam as LordGymLordEntranceSelectViewParam;
		if (obj != null && obj.IsPlaySpecialSequence == true && !HasPlayEffect)
		{
			Nullable config = ConfigLordGymEntranceById.GetConfig(SelectedEntranceId, true);
			if (config.HasValue)
			{
				LordGymEntrance value = config.Value;
				if (!string.IsNullOrEmpty(value.LordUISceneEffect))
				{
					EffectSystem instance = EffectSystem.Instance;
					UWorld? world = GlobalData.World;
					Nullable transform = CacheTransform;
					value = config.Value;
					SceneEffectHandle = instance.SpawnEffect((UObject?)(object)world, in transform, value.LordUISceneEffect, "LordGymSceneEffect", null, EEffectType.UiScene3D);
				}
			}
		}
		LordGymController.Instance.PlayLordModelMaterialAnimationByEntranceId(SelectedEntranceId, null, null, HasPlayEffect, !HasPlayEffect);
		HasPlayEffect = true;
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__22))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHandlePreReleaseSceneAsync_003Ed__23))]
	protected override UniTask OnHandlePreReleaseSceneAsync(bool isSceneRelease)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePreReleaseSceneAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isSceneRelease = isSceneRelease;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePreReleaseSceneAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnHandleReleaseScene()
	{
		UiSceneManager.Instance.DestroyLordSkeletalHandle();
		if (EffectSystem.Instance.IsValid(SceneEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(SceneEffectHandle, "[LordGymThirdBossSelectView.OnBeforeDestroy]", immediately: true);
			SceneEffectHandle = 0;
		}
	}

	public override void SelectLordEntranceByIndex(int index)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int num = LordEntranceList[index];
		if (num != 0)
		{
			LordEntranceScrollView?.GetGenericLayout()?.SelectGridProxy(index);
			SelectedEntranceId = num;
			LordGymController.Instance.LoadLordModelByEntranceId(SelectedEntranceId, autoPlayMaterialAnimation: true, playBossAudio: true);
			string text = (index + 1).ToString();
			SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity30/LordGym/SP_BossNum0{0}.SP_BossNum0{1}", new string[2] { text, text }), GetSprite(7), setSize: true);
			PlaySequence("Switch");
		}
	}

	[AsyncStateMachine(typeof(_003CSelectLordEntranceByIndexAsync_003Ed__26))]
	protected UniTask SelectLordEntranceByIndexAsync(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectLordEntranceByIndexAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectLordEntranceByIndexAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		if (EffectSystem.Instance.IsValid(SceneEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(SceneEffectHandle, "[LordGymThirdBossSelectView.OnBeforeDestroy]", immediately: true);
			SceneEffectHandle = 0;
		}
		InstanceDungeonEntranceController.Instance.RestoreDungeonEntranceEntity();
	}

	private void AddHomeBtnExitDungeonCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__28_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__28_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__28_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void OnClickClose()
	{
		if (LordGymController.Instance.IsInLordGymDungeon())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.LordGymExitInstanceConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
				{
					if (UiManager.Instance.IsViewShow(ViewInfo.Name))
					{
						CloseMe();
					}
				}));
			};
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			CloseMe();
		}
	}
}
