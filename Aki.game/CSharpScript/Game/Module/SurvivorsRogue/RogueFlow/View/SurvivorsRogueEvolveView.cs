using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.SurvivorsRogue.RogueFlow.View;

public class SurvivorsRogueEvolveView(UiViewInfo viewInfo) : UiViewBase(viewInfo), ISurvivorsRogueCommandView
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefreshNextView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass24_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0179: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
				//IL_0202: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_01df: Unknown result type (might be due to invalid IL or missing references)
				//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_0131: Unknown result type (might be due to invalid IL or missing references)
				//IL_0136: Unknown result type (might be due to invalid IL or missing references)
				//IL_013a: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0153: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass24_0 obj = _003C_003E4__this;
				try
				{
					UniTask val2;
					Awaiter val;
					List<UniTask> list;
					switch (num)
					{
					default:
						if (obj._003C_003E4__this.ShowPromise != null)
						{
							val2 = obj._003C_003E4__this.ShowPromise.Promise;
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshNextView_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							goto IL_008f;
						}
						goto IL_0096;
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_008f;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0188;
					case 2:
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0096:
						list = new List<UniTask>();
						if (obj.refreshContent)
						{
							list.Add(obj._003C_003E4__this.RefreshAsync());
						}
						if (obj.playSwitch)
						{
							if (obj._003C_003E4__this.ViewAnimVisibleState)
							{
								list.Add(obj._003C_003E4__this.UiViewSequence.PlaySequenceAsync("Switch", new CustomPromise<bool>(), blockClick: true));
							}
							else
							{
								list.Add(obj._003C_003E4__this.UiViewSequence.PlaySequenceAsync("Start", new CustomPromise<bool>(), blockClick: true));
							}
							obj._003C_003E4__this.ViewAnimVisibleState = true;
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshNextView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0188;
						IL_0188:
						val.GetResult();
						if (obj._003C_003E4__this.IsSpecialEvolve)
						{
							val2 = obj._003C_003E4__this.UiViewSequence.PlaySequenceAsync("Up", new CustomPromise<bool>(), blockClick: true);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshNextView_003Eb__0_003Ed>(ref val, ref this);
								return;
							}
							break;
						}
						goto end_IL_000e;
						IL_008f:
						val.GetResult();
						goto IL_0096;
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

		public SurvivorsRogueEvolveView _003C_003E4__this;

		public bool refreshContent;

		public bool playSwitch;

		[AsyncStateMachine(typeof(_003C_003CRefreshNextView_003Eb__0_003Ed))]
		internal UniTask _003CRefreshNextView_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshNextView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshNextView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndEvolveFlow_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueEvolveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueEvolveView survivorsRogueEvolveView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				SurvivorsEvolveViewInfo survivorsEvolveViewInfo = ((survivorsRogueEvolveView.CurrentViewInfoIndex < survivorsRogueEvolveView.ViewInfoList.Count) ? survivorsRogueEvolveView.ViewInfoList[survivorsRogueEvolveView.CurrentViewInfoIndex] : null);
				if (survivorsEvolveViewInfo != null && survivorsEvolveViewInfo.PlayTween == true)
				{
					int sourceId = survivorsEvolveViewInfo.SourceId;
					survivorsRogueEvolveView.ViewAnimVisibleState = false;
					survivorsRogueEvolveView.PlayTween(sourceId);
					UniTask val2 = survivorsRogueEvolveView.UiViewSequence.PlaySequenceAsync("LevelUp", new CustomPromise<bool>(), blockClick: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndEvolveFlow_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00e4;
				}
				survivorsRogueEvolveView.ViewAnimVisibleState = true;
				goto end_IL_000e;
				IL_00e4:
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
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueEvolveView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueEvolveView survivorsRogueEvolveView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0149;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				}
				survivorsRogueEvolveView.CommandIncId = (survivorsRogueEvolveView.OpenParam as SurvivorsRogueCommandViewData).CommandIncId;
				UniTask val2;
				if (survivorsRogueEvolveView.CommandIncId == 0)
				{
					Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 界面打开时缺少CommandIncId", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					SurvivorsRogueCommandBase commandByIncId = SurvivorsRogueModel.Instance.CommandQueue.GetCommandByIncId(survivorsRogueEvolveView.CommandIncId);
					if (commandByIncId != null)
					{
						survivorsRogueEvolveView.Command = (SurvivorsRogueCommandEvolve)commandByIncId;
						survivorsRogueEvolveView.GetViewInfo();
						List<UniTask> list = new List<UniTask>();
						survivorsRogueEvolveView.CardItem = new SurvivorsRogueCardBase();
						list.Add(survivorsRogueEvolveView.CardItem.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueEvolveView.GetItem(2)).GetOwner()));
						survivorsRogueEvolveView.RoleStatePanel = new SurvivorsRogueRoleStatePanel(NeedRoleUpdate: true, NeedWeaponUpdate: false);
						list.Add(survivorsRogueEvolveView.RoleStatePanel.CreateThenShowByActorAsync(((UActorComponent)survivorsRogueEvolveView.GetItem(7)).GetOwner()));
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
							return;
						}
						goto IL_0149;
					}
					survivorsRogueEvolveView.CloseMe();
				}
				goto end_IL_000e;
				IL_01ab:
				val.GetResult();
				survivorsRogueEvolveView.RefreshWeaponQuality();
				survivorsRogueEvolveView.RefreshNextView(playSwitch: false, refreshContent: false);
				if (survivorsRogueEvolveView.Command.AfterDelete)
				{
					survivorsRogueEvolveView.CloseMe();
				}
				else
				{
					survivorsRogueEvolveView.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)survivorsRogueEvolveView.OnEventSequence);
					survivorsRogueEvolveView.Command.BindView(survivorsRogueEvolveView);
				}
				goto end_IL_000e;
				IL_0149:
				val.GetResult();
				val2 = survivorsRogueEvolveView.RefreshAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val, ref this);
					return;
				}
				goto IL_01ab;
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
	private struct _003CRefreshAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsRogueEvolveView _003C_003E4__this;

		private SurvivorsEvolveViewInfo _003CviewInfo_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsRogueEvolveView survivorsRogueEvolveView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c1;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02e7;
				}
				_003CviewInfo_003E5__2 = ((survivorsRogueEvolveView.CurrentViewInfoIndex < survivorsRogueEvolveView.ViewInfoList.Count) ? survivorsRogueEvolveView.ViewInfoList[survivorsRogueEvolveView.CurrentViewInfoIndex] : null);
				SurvivorsWeapon value2;
				if (_003CviewInfo_003E5__2 != null)
				{
					survivorsRogueEvolveView.IsSpecialEvolve = false;
					LguiUtil.Instance.SetLocalTextNew(survivorsRogueEvolveView.GetText(0), _003CviewInfo_003E5__2.TitleId);
					ESurvivorsRogueItemType sourceType = _003CviewInfo_003E5__2.SourceType;
					UniTask val2;
					if (sourceType == ESurvivorsRogueItemType.Weapon)
					{
						Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(_003CviewInfo_003E5__2.SourceId);
						Nullable survivorsWeaponEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponEvolve(_003CviewInfo_003E5__2.EvolveId);
						SurvivorsRogueWeaponCard survivorsRogueWeaponCard = new SurvivorsRogueWeaponCard
						{
							Type = ESurvivorsRogueItemType.Weapon,
							Id = _003CviewInfo_003E5__2.SourceId,
							LvUpCount = 0,
							Index = 0
						};
						SurvivorsWeaponEvolve value = survivorsWeaponEvolve.Value;
						survivorsRogueWeaponCard.QualityId = value.Quality;
						value2 = survivorsWeapon.Value;
						survivorsRogueWeaponCard.TitleId = value2.Name;
						value = survivorsWeaponEvolve.Value;
						survivorsRogueWeaponCard.DescId = value.Describe ?? "";
						SurvivorsRogueWeaponCard data = survivorsRogueWeaponCard;
						val2 = survivorsRogueEvolveView.CardItem.Apply(data);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_02e7;
					}
					if (sourceType == ESurvivorsRogueItemType.Character)
					{
						Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(_003CviewInfo_003E5__2.SourceId);
						Nullable survivorsRoleEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsRoleEvolve(_003CviewInfo_003E5__2.EvolveId);
						RoleModel instance = RoleModel.Instance;
						SurvivorsRole value3 = survivorsRole.Value;
						RoleDataBase roleDataById = instance.GetRoleDataById(value3.TrialRoleId);
						SurvivorsRogueCharacterCard survivorsRogueCharacterCard = new SurvivorsRogueCharacterCard
						{
							Type = ESurvivorsRogueItemType.Character,
							Id = _003CviewInfo_003E5__2.SourceId,
							LvUpCount = 0,
							Index = 0
						};
						SurvivorsRoleEvolve value4 = survivorsRoleEvolve.Value;
						survivorsRogueCharacterCard.QualityId = value4.Quality;
						survivorsRogueCharacterCard.TitleText = roleDataById.GetName();
						value4 = survivorsRoleEvolve.Value;
						survivorsRogueCharacterCard.DescId = value4.Describe ?? "";
						SurvivorsRogueCharacterCard data2 = survivorsRogueCharacterCard;
						val2 = survivorsRogueEvolveView.CardItem.Apply(data2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__25>(ref val, ref this);
							return;
						}
						goto IL_01c1;
					}
				}
				goto end_IL_000e;
				IL_02e7:
				val.GetResult();
				if (_003CviewInfo_003E5__2.BondId.HasValue)
				{
					survivorsRogueEvolveView.IsSpecialEvolve = true;
					Nullable survivorsWeapon2 = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(_003CviewInfo_003E5__2.BondId.Value);
					value2 = survivorsWeapon2.Value;
					survivorsRogueEvolveView.SetTextureShowUntilLoaded(value2.Icon, survivorsRogueEvolveView.GetTexture(4));
					LguiUtil instance2 = LguiUtil.Instance;
					UUIText? text = survivorsRogueEvolveView.GetText(5);
					value2 = survivorsWeapon2.Value;
					instance2.SetLocalTextNew(text, "SurvivorsWeaponEvolution_SuperTips", new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null)));
					survivorsRogueEvolveView.GetItem(3).SetUIActive(true);
				}
				else
				{
					survivorsRogueEvolveView.GetItem(3).SetUIActive(false);
				}
				goto end_IL_000e;
				IL_01c1:
				val.GetResult();
				survivorsRogueEvolveView.GetItem(3).SetUIActive(false);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CviewInfo_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CviewInfo_003E5__2 = null;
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

	public int CommandIncId;

	public SurvivorsRogueCommandEvolve Command;

	private SurvivorsRogueCardBase? CardItem;

	private SurvivorsRogueRoleStatePanel? RoleStatePanel;

	private List<SurvivorsEvolveViewInfo> ViewInfoList = new List<SurvivorsEvolveViewInfo>();

	private int CurrentViewInfoIndex;

	private bool IsSpecialEvolve;

	private bool ViewAnimVisibleState = true;

	int ISurvivorsRogueCommandView.CommandIncId => CommandIncId;

	SurvivorsRogueCommandBase ISurvivorsRogueCommandView.Command => Command;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickBtnClose)) };
	}

	public void CloseView()
	{
		CloseMe();
	}

	private void OnClickBtnClose()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(EndEvolveFlow(), (Action)(() =>
		{
			CurrentViewInfoIndex++;
			if (CurrentViewInfoIndex >= ViewInfoList.Count)
			{
				UiViewSequence.CloseSequenceName = (ViewAnimVisibleState ? "Close" : "Close01");
				Command.Execute();
			}
			else
			{
				RefreshNextView(playSwitch: true, refreshContent: true);
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CEndEvolveFlow_003Ed__16))]
	private UniTask EndEvolveFlow()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEndEvolveFlow_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndEvolveFlow_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GetViewInfo()
	{
		List<SurvivorsEvolveViewInfo> viewInfoList = Command.GetViewInfoList();
		ViewInfoList = viewInfoList;
		CurrentViewInfoIndex = 0;
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnAfterShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
		Command?.BindView(null);
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (!(sequenceName == "LevelUp") || !(eventName == "LevelUp"))
		{
			return;
		}
		SurvivorsEvolveViewInfo survivorsEvolveViewInfo = ((CurrentViewInfoIndex < ViewInfoList.Count) ? ViewInfoList[CurrentViewInfoIndex] : null);
		if (survivorsEvolveViewInfo != null && survivorsEvolveViewInfo.PlayTween == true)
		{
			int sourceId = survivorsEvolveViewInfo.SourceId;
			int evolveQualityId = GetEvolveQualityId(survivorsEvolveViewInfo.WeaponEvolveIds);
			SurvivorsRogueWeaponStateGrid weaponGrid = RoleStatePanel.GetWeaponGrid(sourceId);
			if (weaponGrid != null)
			{
				weaponGrid.SetQualityById(evolveQualityId);
				weaponGrid.SetLevelUp();
			}
		}
	}

	public void Refresh()
	{
		GetViewInfo();
		RefreshWeaponQuality();
		RefreshNextView(playSwitch: false, refreshContent: true);
	}

	private void RefreshNextView(bool playSwitch, bool refreshContent)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass24_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.refreshContent = refreshContent;
		CS_0024_003C_003E8__locals4.playSwitch = playSwitch;
		UiAsyncTask task = new UiAsyncTask("SurvivorsRogueEvolveView.Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass24_0._003C_003CRefreshNextView_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass24_0._003C_003CRefreshNextView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass24_0._003C_003CRefreshNextView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__25))]
	private UniTask RefreshAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void PlayTween(int weaponId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponId);
		UUITexture texture = GetTexture(6);
		SurvivorsWeapon value = survivorsWeapon.Value;
		SetTextureShowUntilLoaded(value.Icon, texture);
		TArray<UActorComponent> val = ((UActorComponent)texture).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UActorComponent val2 = val.Get(i);
			ULGUIPlayTweenComponent val3 = (ULGUIPlayTweenComponent)(object)((val2 is ULGUIPlayTweenComponent) ? val2 : null);
			if (val3 != null)
			{
				ULGUIPlayTween playTween = val3.GetPlayTween();
				ULGUIPlayTween obj = ((playTween is ULGUIPlayTween_Vector3) ? playTween : null);
				UUIItem textureIconItem = CardItem.GetTextureIconItem();
				UUIItem rootItem = RoleStatePanel.GetWeaponGrid(weaponId).GetRootItem();
				((ULGUIPlayTween_Vector3)obj).from = Vector.Create((IVector)(object)textureIconItem.GetLGUISpaceAbsolutePosition()).ToUeVectorOld();
				((ULGUIPlayTween_Vector3)obj).to = Vector.Create((IVector)(object)rootItem.GetLGUISpaceAbsolutePosition()).ToUeVectorOld();
				val3.Stop();
				val3.Play();
			}
		}
	}

	private void RefreshWeaponQuality()
	{
		foreach (SurvivorsEvolveViewInfo viewInfo in ViewInfoList)
		{
			if (viewInfo.WeaponEvolveIds == null)
			{
				continue;
			}
			int sourceId = viewInfo.SourceId;
			SurvivorsWeaponGainData weaponDataByWeaponId = SurvivorsRogueModel.Instance.GainData.GetWeaponDataByWeaponId(sourceId);
			if (weaponDataByWeaponId == null)
			{
				continue;
			}
			RepeatedField<int> evolves = weaponDataByWeaponId.Data.Evolves;
			List<int> list = new List<int>();
			foreach (int item in evolves)
			{
				bool flag = false;
				int[] weaponEvolveIds = viewInfo.WeaponEvolveIds;
				foreach (int num in weaponEvolveIds)
				{
					if (item == num)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(item);
				}
			}
			int evolveQualityId = GetEvolveQualityId(list.ToArray());
			RoleStatePanel.GetWeaponGrid(sourceId)?.SetQualityById(evolveQualityId);
		}
	}

	private int GetEvolveQualityId(int[] evolveIds)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (int evolveId in evolveIds)
		{
			Nullable survivorsWeaponEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponEvolve(evolveId);
			int val = num;
			SurvivorsWeaponEvolve value = survivorsWeaponEvolve.Value;
			num = Math.Max(val, value.Quality);
		}
		return num;
	}
}
