using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class RogueBattleTeamEditView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public RogueBattleTeamEditView _003C_003E4__this;

		public MapRogueGameInfo gameInfo;

		internal void _003COnClickBtnConfirm_003Eb__2(bool isSelectOn)
		{
			gameInfo.NotTipsInactiveLink = isSelectOn;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COnClickBtnConfirm_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass11_1 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private Awaiter<bool> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00db: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass11_1 obj = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					Awaiter val3;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_010d;
						}
						obj.CS_0024_003C_003E8__locals1._003C_003E4__this.WaitClose = true;
						UniTask val2 = RogueBattleController.Instance.SwitchFormationRequest(obj.CS_0024_003C_003E8__locals1._003C_003E4__this.TabComponent.GetSelectedIndex());
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COnClickBtnConfirm_003Eb__1_003Ed>(ref val3, ref this);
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
					if (SceneTeamModel.Instance.LoadTeamPromise != null)
					{
						val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003COnClickBtnConfirm_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
						goto IL_010d;
					}
					goto IL_0115;
					IL_010d:
					val.GetResult();
					goto IL_0115;
					IL_0115:
					MapRogueModel.Instance.ExecuteOpData(obj.incId);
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

		public int incId;

		public _003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003COnClickBtnConfirm_003Eb__1_003Ed))]
		internal UniTask _003COnClickBtnConfirm_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COnClickBtnConfirm_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COnClickBtnConfirm_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleTeamEditView _003C_003E4__this;

		private FormationRoleDragItem _003CdragRoleItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0305: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleTeamEditView rogueBattleTeamEditView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rogueBattleTeamEditView.RoleSlotList.Clear();
					for (int i = 0; i < 3; i++)
					{
						RogueBattleTeamEditSlot item = new RogueBattleTeamEditSlot(i)
						{
							OnClickCallBack = rogueBattleTeamEditView.OnClickSlot,
							OnPointDown = FormationViewDragController.OnFormationRoleViewPointDown,
							OnDragStart = FormationViewDragController.OnFormationRoleViewStartDrag,
							OnGamePadDown = FormationViewDragController.OnFormationRoleViewGamePadDown,
							OnDragMove = FormationViewDragController.OnFormationRoleViewMoveDrag,
							OnDragEnd = FormationViewDragController.OnFormationRoleViewEndDrag
						};
						rogueBattleTeamEditView.RoleSlotList.Add(item);
					}
					CommonTabComponentData<RogueBattleTeamEditTab> data = new CommonTabComponentData<RogueBattleTeamEditTab>((UUIItem? _, int? _) => new RogueBattleTeamEditTab(), rogueBattleTeamEditView.OnClickTab, rogueBattleTeamEditView.GetCommonData);
					rogueBattleTeamEditView.TabComponent = new TabComponentWithCaptionItem<RogueBattleTeamEditTab>(rogueBattleTeamEditView.GetItem(5), data, () =>
					{
					});
					rogueBattleTeamEditView.ProgressLevelSequencePlayer = new LevelSequencePlayer(rogueBattleTeamEditView.GetItem(9));
					rogueBattleTeamEditView.LinkItem = new RogueBattleLinkItem();
					rogueBattleTeamEditView.LinkItem.OnClickCallBack = rogueBattleTeamEditView.OnClickBtnLink;
					rogueBattleTeamEditView.PanelFetter = new MapRoguePanelFetter();
					rogueBattleTeamEditView.PanelFetter.CheckCanOpenMenu = rogueBattleTeamEditView.CheckCanOpenFetter;
					_003CdragRoleItem_003E5__2 = new FormationRoleDragItem();
					UniTask val = UniTask.WhenAll(new UniTask[7]
					{
						rogueBattleTeamEditView.RoleSlotList[0].CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamEditView.GetItem(0)).GetOwner()),
						rogueBattleTeamEditView.RoleSlotList[1].CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamEditView.GetItem(1)).GetOwner()),
						rogueBattleTeamEditView.RoleSlotList[2].CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamEditView.GetItem(2)).GetOwner()),
						rogueBattleTeamEditView.LinkItem.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamEditView.GetItem(7)).GetOwner()),
						rogueBattleTeamEditView.PanelFetter.CreateThenShowByActorAsync(((UActorComponent)rogueBattleTeamEditView.GetItem(10)).GetOwner()),
						rogueBattleTeamEditView.TabComponent.RefreshTabItemByLengthAsync(1),
						_003CdragRoleItem_003E5__2.CreateByActorAsync(((UActorComponent)rogueBattleTeamEditView.GetItem(12)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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
				FormationViewDragController.InitDragData(new FormationDragData
				{
					DragRoleItem = _003CdragRoleItem_003E5__2,
					ExchangeRoleCallBack = rogueBattleTeamEditView.ExchangeRoleCallBack,
					FormationRoleViewList = rogueBattleTeamEditView.RoleSlotList.ConvertAll((Converter<RogueBattleTeamEditSlot, IDraggableSlot>)((RogueBattleTeamEditSlot s) => s))
				});
				rogueBattleTeamEditView.TabComponent.SetCloseBtnShowState(state: false);
				rogueBattleTeamEditView.TabComponent.SelectToggleByIndex(0, bIgnored: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdragRoleItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdragRoleItem_003E5__2 = null;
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
	private struct _003COnTeamEditConfirm_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueBattleTeamEditView _003C_003E4__this;

		public List<int> roleIdList;

		private int _003CformationIndex_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueBattleTeamEditView rogueBattleTeamEditView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				_003CformationIndex_003E5__2 = rogueBattleTeamEditView.TabComponent.GetSelectedIndex();
				RogueResFormation formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(_003CformationIndex_003E5__2);
				if (!roleIdList.Equals(new List<int>((IEnumerable<int>)formationDataByIndex.RoleId)))
				{
					UniTask val2 = RogueBattleController.Instance.ChangeFormationAllListRequest(_003CformationIndex_003E5__2, roleIdList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnTeamEditConfirm_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00be;
				}
				goto end_IL_000e;
				IL_00be:
				val.GetResult();
				RogueResFormation formationDataByIndex2 = RogueBattleModel.Instance.GetFormationDataByIndex(_003CformationIndex_003E5__2);
				int num2 = 0;
				for (int i = 0; i < formationDataByIndex2.RoleId.Count; i++)
				{
					if (formationDataByIndex2.RoleId[i] != 0)
					{
						rogueBattleTeamEditView.RoleSlotList[num2].UpdateRoleInfo(formationDataByIndex2.RoleId[i], _003CformationIndex_003E5__2);
						num2++;
					}
				}
				for (int j = num2; j < rogueBattleTeamEditView.RoleSlotList.Count; j++)
				{
					rogueBattleTeamEditView.RoleSlotList[j].UpdateRoleInfo(0, _003CformationIndex_003E5__2);
				}
				rogueBattleTeamEditView.RefreshView();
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

	private RogueBattleLinkItem? LinkItem;

	private MapRoguePanelFetter? PanelFetter;

	private List<RogueBattleTeamEditSlot> RoleSlotList = new List<RogueBattleTeamEditSlot>();

	private TabComponentWithCaptionItem<RogueBattleTeamEditTab>? TabComponent;

	private bool WaitClose;

	private LevelSequencePlayer? ProgressLevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickBtnConfirm)),
			(6, new Action(OnClickBtnBuffDetail))
		};
	}

	private void OnClickBtnBuffDetail()
	{
		MapRogueOp opData = MapRogueModel.Instance.GetOpData((int)OpenParam);
		if (opData != null)
		{
			UiManager instance = UiManager.Instance;
			EUiViewName rogueBattleEnvironmentBuffView = EUiViewName.RogueBattleEnvironmentBuffView;
			RogueGotoLevelPlayOp rogueGotoLevelPlayOp = opData.Data.RogueGotoLevelPlayOp;
			instance.OpenView(rogueBattleEnvironmentBuffView, (rogueGotoLevelPlayOp != null) ? new int?(rogueGotoLevelPlayOp.RoomId) : ((int?)null));
		}
	}

	private void OnClickBtnLink()
	{
		if (!WaitClose)
		{
			RogueBattleTeamEditData param = new RogueBattleTeamEditData(TabComponent.GetSelectedIndex(), OnTeamEditConfirm);
			UiManager.Instance.OpenView(EUiViewName.RogueBattleTeamRoleSelectView, param);
		}
	}

	private void OnClickSlot(int position)
	{
		if (!WaitClose)
		{
			RogueBattleTeamEditData param = new RogueBattleTeamEditData(TabComponent.GetSelectedIndex(), OnTeamEditConfirm);
			UiManager.Instance.OpenView(EUiViewName.RogueBattleTeamRoleSelectView, param);
		}
	}

	private void OnClickBtnConfirm()
	{
		MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
		RogueResFormation formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(TabComponent.GetSelectedIndex());
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals2;
		if (!gameInfo.NotTipsInactiveLink && formationDataByIndex.LinkId == 0 && RogueBattleModel.Instance.IsAnyBondLinkCanActivate())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RogueResInactiveLinkConfirm);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleTextKey = "RogueRes_LvlHint_Desc";
			confirmBoxDataNew.FunctionMap.Add(1, OnClickBtnLink);
			confirmBoxDataNew.FunctionMap.Add(2, Confirm);
			confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
			{
				gameInfo.NotTipsInactiveLink = isSelectOn;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			Confirm();
		}
		void Confirm()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass11_1 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass11_1();
			CS_0024_003C_003E8__locals4.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals2;
			if (!WaitClose)
			{
				GetItem(9).SetUIActive(true);
				ProgressLevelSequencePlayer?.PlaySequencePurely("Progressing");
				CS_0024_003C_003E8__locals4.incId = (int)OpenParam;
				UiAsyncTask task = new UiAsyncTask("RogueBattleTeamEditView.OnClickBtnConfirm", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_1._003C_003COnClickBtnConfirm_003Eb__1_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass11_1._003C_003COnClickBtnConfirm_003Eb__1_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_1._003C_003COnClickBtnConfirm_003Eb__1_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				});
				RunAsyncTask(task);
			}
		}
	}

	private bool CheckCanOpenFetter()
	{
		return !WaitClose;
	}

	private CommonTabData GetCommonData(int index)
	{
		string resourceId = FormationDefine.FormationIndexSprites[index];
		CommonTabData commonTabData = new CommonTabData(UiResourceConfig.Instance.GetResourcePath(resourceId), new CommonTabTitleData("RogueRes_TeamName"));
		commonTabData.SetSmallIcon(UiResourceConfig.Instance.GetResourcePath("SP_TeamTitle"));
		return commonTabData;
	}

	private void OnClickTab(int index)
	{
		RogueResFormation formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(index);
		if (formationDataByIndex != null)
		{
			for (int i = 0; i < RoleSlotList.Count; i++)
			{
				if (i >= formationDataByIndex.RoleId.Count)
				{
					RoleSlotList[i].UpdateRoleInfo(0, index);
				}
				else
				{
					RoleSlotList[i].UpdateRoleInfo(formationDataByIndex.RoleId[i], index);
				}
			}
		}
		RefreshView();
	}

	[AsyncStateMachine(typeof(_003COnTeamEditConfirm_003Ed__15))]
	private UniTask OnTeamEditConfirm(List<int> roleIdList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnTeamEditConfirm_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleIdList = roleIdList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnTeamEditConfirm_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	protected override void OnBeforeDestroy()
	{
		ProgressLevelSequencePlayer?.StopPlayingSequence();
		ProgressLevelSequencePlayer?.Clear();
		ProgressLevelSequencePlayer = null;
		FormationViewDragController.ClearDragData();
	}

	protected override void OnTick(float delta)
	{
		foreach (RogueBattleTeamEditSlot roleSlot in RoleSlotList)
		{
			roleSlot?.OnTick(delta);
		}
	}

	private void RefreshView()
	{
		RefreshLinkItem();
		RefreshConfirmButton();
		RefreshBuffDetailButton();
	}

	private void RefreshLinkItem()
	{
		LinkItem?.RefreshLinkInfo(TabComponent.GetSelectedIndex());
	}

	private void RefreshBuffDetailButton()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		MapRogueOp opData = MapRogueModel.Instance.GetOpData((int)OpenParam);
		if (opData == null)
		{
			return;
		}
		Nullable roomPoolConfig = RogueBattleConfig.Instance.GetRoomPoolConfig(opData.Data.RogueGotoLevelPlayOp.RoomId);
		int num;
		if (roomPoolConfig.HasValue)
		{
			RogueResRoomPool valueOrDefault = roomPoolConfig.GetValueOrDefault();
			if (valueOrDefault.EnvDescLength == 0)
			{
				if (!roomPoolConfig.HasValue)
				{
					num = 1;
				}
				else
				{
					valueOrDefault = roomPoolConfig.GetValueOrDefault();
					num = ((valueOrDefault.MonsterDescLength != 0) ? 1 : 0);
				}
				goto IL_0076;
			}
		}
		num = 1;
		goto IL_0076;
		IL_0076:
		bool uIActive = (byte)num != 0;
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshConfirmButton()
	{
		RogueResFormation formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(TabComponent.GetSelectedIndex());
		bool flag = true;
		if (formationDataByIndex != null)
		{
			foreach (int item in formationDataByIndex.RoleId)
			{
				if (item != 0)
				{
					flag = false;
					break;
				}
			}
		}
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(!flag);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "FirstFetter")
		{
			return PanelFetter?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}

	private void ExchangeRoleCallBack(int position1, int position2, int roleId1, int roleId2)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = TabComponent.GetSelectedIndex();
		RogueResFormation? formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(selectedIndex);
		List<int> list = new List<int>();
		RepeatedField<int> roleId3 = formationDataByIndex.RoleId;
		for (int i = 1; i < 4; i++)
		{
			int item = ((roleId3.Count >= i) ? roleId3[i - 1] : 0);
			if (i == position1)
			{
				item = roleId1;
			}
			if (i == position2)
			{
				item = roleId2;
			}
			list.Add(item);
		}
		UniTaskExtensions.Forget(RogueBattleController.Instance.ChangeFormationAllListRequest(selectedIndex, list));
		RoleSlotList[position1 - 1].UpdateRoleInfo(roleId1, selectedIndex);
		RoleSlotList[position2 - 1].UpdateRoleInfo(roleId2, selectedIndex);
	}
}
