using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleSkillInputPanel : UiPanelBase
{
	private enum ETeachingJumpType
	{
		RoleTeachingView,
		InstanceDungeon
	}

	private enum EComponent
	{
		FeatureTitleItem,
		FeatureDescLayout,
		TrickLayout,
		TrickSmallTitleItem,
		TrickSkillTexItem,
		TrickSkillDescItem,
		TrickSkillInputItem,
		TrickLineItem,
		TrailItem,
		TrailBtn,
		FeatureDescItem,
		TrickItem,
		TrickTitleItem,
		EmptyItem
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRefresh_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.RefreshUiAsync(obj.roleId, obj.isTrial, obj.showSkipButton);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefresh_003Eb__0_003Ed>(ref val2, ref this);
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

		public RoleSkillInputPanel _003C_003E4__this;

		public int roleId;

		public bool isTrial;

		public bool showSkipButton;

		[AsyncStateMachine(typeof(_003C_003CRefresh_003Eb__0_003Ed))]
		internal UniTask _003CRefresh_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshUiAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkillInputPanel _003C_003E4__this;

		public int roleId;

		public bool showSkipButton;

		public bool isTrial;

		private Nullable _003CroleSkillInputConfig_003E5__2;

		private List<UniTask> _003CrefreshPromiseList_003E5__3;

		private Dictionary<RoleSkillTrickSmallTitleItem, string> _003CtitleItemMap_003E5__4;

		private Dictionary<RoleSkillTrickTextureItem, string> _003CtextureItemMap_003E5__5;

		private Dictionary<RoleSkillTrickInputItem, List<IRoleSkillInputParam>> _003CinputItemMap_003E5__6;

		private Dictionary<RoleSkillTrickDescItem, List<string>> _003CdescItemMap_003E5__7;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0317: Unknown result type (might be due to invalid IL or missing references)
			//IL_031c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0340: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_0543: Unknown result type (might be due to invalid IL or missing references)
			//IL_0548: Unknown result type (might be due to invalid IL or missing references)
			//IL_0550: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0432: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0485: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0513: Unknown result type (might be due to invalid IL or missing references)
			//IL_0528: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleSkillInputPanel roleSkillInputPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0333;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_055f;
				}
				UniTask val7;
				if (!roleSkillInputPanel.HasRefresh)
				{
					roleSkillInputPanel.RoleId = roleId;
					_003CroleSkillInputConfig_003E5__2 = RoleSkillConfig.Instance.GetRoleSkillInputConfigById(roleId);
					if (_003CroleSkillInputConfig_003E5__2.HasValue)
					{
						RoleSkillFightTrick[] roleSkillFightTrickList = RoleSkillConfig.Instance.GetRoleSkillFightTrickList(roleId);
						if (roleSkillFightTrickList != null)
						{
							UUIItem rootComponent = ((ULGUIBehaviour)roleSkillInputPanel.GetVerticalLayout(2)).GetRootComponent();
							List<UniTask> list = new List<UniTask>();
							_003CrefreshPromiseList_003E5__3 = new List<UniTask>();
							_003CtitleItemMap_003E5__4 = new Dictionary<RoleSkillTrickSmallTitleItem, string>();
							_003CtextureItemMap_003E5__5 = new Dictionary<RoleSkillTrickTextureItem, string>();
							_003CinputItemMap_003E5__6 = new Dictionary<RoleSkillTrickInputItem, List<IRoleSkillInputParam>>();
							_003CdescItemMap_003E5__7 = new Dictionary<RoleSkillTrickDescItem, List<string>>();
							RoleSkillFightTrick[] array = roleSkillFightTrickList;
							for (int i = 0; i < array.Length; i++)
							{
								RoleSkillFightTrick val2 = array[i];
								UUIItem val3 = LguiUtil.Instance.CopyItem(roleSkillInputPanel.GetItem(3), (USceneComponent?)(object)rootComponent);
								RoleSkillTrickSmallTitleItem roleSkillTrickSmallTitleItem = new RoleSkillTrickSmallTitleItem();
								list.Add(roleSkillTrickSmallTitleItem.CreateThenShowByActorAsync(((UActorComponent)val3).GetOwner()));
								_003CtitleItemMap_003E5__4.Add(roleSkillTrickSmallTitleItem, val2.SkillTitle);
								int[] array2 = val2.SkillDesc();
								bool flag = val2.Type == 1;
								if (flag)
								{
									LguiUtil.Instance.CopyItem(roleSkillInputPanel.GetItem(7), (USceneComponent?)(object)rootComponent).SetUIActive(true);
								}
								int num2 = 1;
								int[] array3 = array2;
								foreach (int skillInputId in array3)
								{
									SkillInput value = RoleSkillConfig.Instance.GetSkillInputConfigById(skillInputId).Value;
									for (int k = 0; k < value.ImageArrayLength; k++)
									{
										string value2 = value.ImageArray(k);
										UUIItem val4 = LguiUtil.Instance.CopyItem(roleSkillInputPanel.GetItem(4), (USceneComponent?)(object)rootComponent);
										RoleSkillTrickTextureItem roleSkillTrickTextureItem = new RoleSkillTrickTextureItem();
										list.Add(roleSkillTrickTextureItem.CreateThenShowByActorAsync(((UActorComponent)val4).GetOwner()));
										_003CtextureItemMap_003E5__5.Add(roleSkillTrickTextureItem, value2);
									}
									if ((value.InputArrayLength > 0 && value.SkillArrayLength > 0) & flag)
									{
										UUIItem val5 = LguiUtil.Instance.CopyItem(roleSkillInputPanel.GetItem(6), (USceneComponent?)(object)rootComponent);
										RoleSkillTrickInputItem roleSkillTrickInputItem = new RoleSkillTrickInputItem();
										list.Add(roleSkillTrickInputItem.CreateThenShowByActorAsync(((UActorComponent)val5).GetOwner()));
										RoleSkillInputParam item = new RoleSkillInputParam
										{
											InputId = value.Id,
											InputIndex = num2
										};
										_003CinputItemMap_003E5__6.Add(roleSkillTrickInputItem, new List<IRoleSkillInputParam> { item });
									}
									else
									{
										UUIItem val6 = LguiUtil.Instance.CopyItem(roleSkillInputPanel.GetItem(5), (USceneComponent?)(object)rootComponent);
										RoleSkillTrickDescItem roleSkillTrickDescItem = new RoleSkillTrickDescItem();
										list.Add(roleSkillTrickDescItem.CreateThenShowByActorAsync(((UActorComponent)val6).GetOwner()));
										_003CdescItemMap_003E5__7.Add(roleSkillTrickDescItem, new List<string> { value.Description });
									}
									num2++;
								}
							}
							val7 = UniTask.WhenAll((IEnumerable<UniTask>)list);
							val = val7.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshUiAsync_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_0333;
						}
					}
				}
				goto end_IL_000e;
				IL_0333:
				val.GetResult();
				RoleSkillInput value3 = _003CroleSkillInputConfig_003E5__2.Value;
				int skillDescListLength = value3.SkillDescListLength;
				List<string> list2 = new List<string>();
				for (int l = 0; l < skillDescListLength; l++)
				{
					value3 = _003CroleSkillInputConfig_003E5__2.Value;
					list2.Add(value3.SkillDescList(l));
				}
				roleSkillInputPanel.GetItem(0).SetUIActive(list2.Count > 0);
				_003CrefreshPromiseList_003E5__3.Add(roleSkillInputPanel.FeatureDescLayout.RefreshByDataAsync(list2));
				Dictionary<RoleSkillTrickSmallTitleItem, string>.Enumerator enumerator = _003CtitleItemMap_003E5__4.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<RoleSkillTrickSmallTitleItem, string> current = enumerator.Current;
						current.Key.SetText(current.Value);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				Dictionary<RoleSkillTrickTextureItem, string>.Enumerator enumerator2 = _003CtextureItemMap_003E5__5.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<RoleSkillTrickTextureItem, string> current2 = enumerator2.Current;
						_003CrefreshPromiseList_003E5__3.Add(current2.Key.SetTexture(current2.Value));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				Dictionary<RoleSkillTrickInputItem, List<IRoleSkillInputParam>>.Enumerator enumerator3 = _003CinputItemMap_003E5__6.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						KeyValuePair<RoleSkillTrickInputItem, List<IRoleSkillInputParam>> current3 = enumerator3.Current;
						_003CrefreshPromiseList_003E5__3.Add(current3.Key.RefreshAsync(current3.Value));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				Dictionary<RoleSkillTrickDescItem, List<string>>.Enumerator enumerator4 = _003CdescItemMap_003E5__7.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						KeyValuePair<RoleSkillTrickDescItem, List<string>> current4 = enumerator4.Current;
						_003CrefreshPromiseList_003E5__3.Add(current4.Key.RefreshAsync(current4.Value));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val7 = UniTask.WhenAll((IEnumerable<UniTask>)_003CrefreshPromiseList_003E5__3);
				val = val7.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshUiAsync_003Ed__13>(ref val, ref this);
					return;
				}
				goto IL_055f;
				IL_055f:
				val.GetResult();
				if (!showSkipButton)
				{
					roleSkillInputPanel.GetItem(8).SetUIActive(false);
				}
				else
				{
					bool flag2 = FunctionModel.Instance.IsShow(10043);
					bool flag3 = FunctionModel.Instance.IsOpen(10043);
					roleSkillInputPanel.GetItem(8).SetUIActive(!isTrial & flag2 & flag3);
				}
				roleSkillInputPanel.HasRefresh = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CroleSkillInputConfig_003E5__2 = null;
				_003CrefreshPromiseList_003E5__3 = null;
				_003CtitleItemMap_003E5__4 = null;
				_003CtextureItemMap_003E5__5 = null;
				_003CinputItemMap_003E5__6 = null;
				_003CdescItemMap_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CroleSkillInputConfig_003E5__2 = null;
			_003CrefreshPromiseList_003E5__3 = null;
			_003CtitleItemMap_003E5__4 = null;
			_003CtextureItemMap_003E5__5 = null;
			_003CinputItemMap_003E5__6 = null;
			_003CdescItemMap_003E5__7 = null;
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

	private int RoleId;

	private float BaseEmptyHeight;

	private GenericLayout<RoleSkillInputDescItem, string>? FeatureDescLayout;

	private bool HasRefresh;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickTrailBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		FeatureDescLayout = new GenericLayout<RoleSkillInputDescItem, string>((UUILayoutBase)(object)GetVerticalLayout(1), InitSkillDescItem);
		BaseEmptyHeight = GetItem(13).Height;
	}

	private RoleSkillInputDescItem InitSkillDescItem()
	{
		return new RoleSkillInputDescItem();
	}

	private void OnClickTrailBtn()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleSkillInput value = RoleSkillConfig.Instance.GetRoleSkillInputConfigById(RoleId).Value;
		if (value.TeachingJumpType == 1)
		{
			OpenTeachingDungeon();
		}
		else
		{
			OpenRoleTeachingView();
		}
	}

	private void OpenRoleTeachingView()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!AdventureGuideModel.Instance.GetRoleTeachingDataList().Exists((RoleTeachingData data) => data.RoleInfo.Id == RoleId))
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId).Value;
			string roleName = RoleConfig.Instance.GetRoleName(value.Name);
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice02", roleName);
		}
		else
		{
			int roleId = RoleId;
			UiManager.Instance.CloseView(EUiViewName.RoleSkillInputView, (bool _) =>
			{
				AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.RoleTeachingView, roleId);
			});
		}
	}

	private void OpenTeachingDungeon()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice01");
			return;
		}
		if (FormationDataController.Instance.GlobalIsInFight)
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice06");
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice05");
			return;
		}
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId).Value;
		int dungeonId = value.RoleGuide;
		if (dungeonId == 0)
		{
			GenericPromptController.Instance.ShowPromptByCode("RoleGuideNotice02", string.Empty);
			return;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(dungeonId);
		if (!config.HasValue)
		{
			return;
		}
		InstanceDungeon value2 = config.Value;
		string text = ConfigMultiTextLang.GetLocalTextNew(value2.MapName, (string)null) ?? string.Empty;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ConfirmBox_94_Content_01", (string)null);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleTeachTip);
		confirmBoxDataNew.CustomContentText = StringUtils.Format(localTextNew, new string[1] { text });
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeon value3 = InstanceDungeonConfig.Instance.GetConfig(dungeonId).Value;
			int fightFormationId = value3.FightFormationId;
			Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
			object obj;
			if (!fightFormationConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				FightFormation valueOrDefault = fightFormationConfig.GetValueOrDefault();
				obj = valueOrDefault.AutoRole();
			}
			int[] array = (int[])obj;
			if ((array?.Length ?? 0) > 0)
			{
				List<int> list = new List<int>();
				int[] array2 = array;
				foreach (int id in array2)
				{
					list.Add(RoleConfig.Instance.GetTrialRoleIdConfigByGroupId(id));
				}
				RoleTeachEnterCtx val = RoleTeachEnterCtx.Create();
				val.RoleId = RoleId;
				InstanceDungeonModel.Instance.InstanceEnterContentText.RoleTeachCtx = val;
				UniTaskExtensions.Forget<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(dungeonId, list));
			}
			else
			{
				Log.Instance.Error((ELogModule)65, (ELogAuthor)44, "未配置出战人物", default(ReadOnlySpan<(string, object)>));
			}
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void Refresh(int roleId, bool isTrial, bool showSkipButton = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.roleId = roleId;
		CS_0024_003C_003E8__locals5.isTrial = isTrial;
		CS_0024_003C_003E8__locals5.showSkipButton = showSkipButton;
		UiAsyncTask task = new UiAsyncTask("Refresh", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CRefresh_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CRefreshUiAsync_003Ed__13))]
	public UniTask RefreshUiAsync(int roleId, bool isTrial, bool showSkipButton = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshUiAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj.isTrial = isTrial;
		obj.showSkipButton = showSkipButton;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshUiAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetFeatureActive(bool isShow)
	{
		GetItem(0).SetUIActive(isShow);
		GetItem(10).SetUIActive(isShow);
	}

	public void SetTrickActive(bool isShow)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		GetItem(12).SetUIActive(isShow);
		((ULGUIBehaviour)GetVerticalLayout(2)).RootUIComp.Get().SetUIActive(isShow);
	}

	public void SetEmptyActive(bool isShow)
	{
		if (isShow)
		{
			FeatureDescLayout.BindLateUpdate((float _) =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				float height = GetRootItem().Height;
				float height2 = GetItem(0).Height;
				float height3 = ((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().Height;
				float num = height - height2 - height3;
				if (num < BaseEmptyHeight)
				{
					GetItem(13).SetUIActive(false);
				}
				else
				{
					GetItem(13).SetHeight(num);
					FeatureDescLayout.UnBindLateUpdate();
				}
			});
		}
		GetItem(13).SetUIActive(isShow);
	}
}
