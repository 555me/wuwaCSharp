using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Morale.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.SubViews.SceneGameplayPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapSecondaryUiLayout;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.CommonGamePlay;

public class CommonGamePlayPanel : WorldMapSecondaryUiLayoutA
{
	public static class EComponents
	{
		public const int CommonGamePlayPanel = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRewardItemBar_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonGamePlayPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonGamePlayPanel commonGamePlayPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0093;
				}
				if (commonGamePlayPanel.RewardsView == null)
				{
					commonGamePlayPanel.RewardsView = new RewardItemBar();
					AActor owner = ((UActorComponent)commonGamePlayPanel.GetItem(8)).GetOwner();
					UniTask val2 = commonGamePlayPanel.RewardsView.CreateThenShowByActorAsync(owner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRewardItemBar_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_0093;
				}
				goto end_IL_000e;
				IL_0093:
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
	private struct _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public object[] param;

		public CommonGamePlayPanel _003C_003E4__this;

		private ConfigMarkItem _003CconfigMarkItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0255: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0263: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonGamePlayPanel commonGamePlayPanel = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				bool flag;
				Nullable markConfig;
				MapMark value;
				switch (num)
				{
				default:
					if (param.Length != 0)
					{
						object obj = param[0];
						_003CconfigMarkItem_003E5__2 = obj as ConfigMarkItem;
						if (_003CconfigMarkItem_003E5__2 != null)
						{
							if (_003CconfigMarkItem_003E5__2.View != null && _003CconfigMarkItem_003E5__2.View.LoadingPromise != null)
							{
								val3 = _003CconfigMarkItem_003E5__2.View.LoadingPromise.Task;
								val = val3.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23>(ref val, ref this);
									return;
								}
								goto IL_00dc;
							}
							goto IL_00e3;
						}
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0144;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b5;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00dc:
					val.GetResult();
					goto IL_00e3;
					IL_00e3:
					val2 = commonGamePlayPanel.UpdateMoraleItem(_003CconfigMarkItem_003E5__2).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23>(ref val2, ref this);
						return;
					}
					goto IL_0144;
					IL_01c1:
					if (flag)
					{
						commonGamePlayPanel.SetMoraleItemHide();
					}
					if (!commonGamePlayPanel.UpdateNightMareItem(_003CconfigMarkItem_003E5__2))
					{
						commonGamePlayPanel.SetNightMareItemHide();
					}
					markConfig = _003CconfigMarkItem_003E5__2.MarkConfig;
					value = markConfig.Value;
					if (value.RelativeType == 1 && _003CconfigMarkItem_003E5__2.IsGameplayHasReward())
					{
						UniTask[] array = new UniTask[2];
						LevelPlayReportController instance = LevelPlayReportController.Instance;
						value = markConfig.Value;
						int relativeDungeonId = value.RelativeDungeonId;
						value = markConfig.Value;
						array[0] = instance.RequestLevelPlayRewardsAsync(relativeDungeonId, value.RelativeId);
						array[1] = commonGamePlayPanel.CreateRewardItemBar();
						val3 = UniTask.WhenAll(array);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
					IL_0144:
					flag = !val2.GetResult();
					if (flag)
					{
						val2 = commonGamePlayPanel.UpdateFlagChallengeItem(_003CconfigMarkItem_003E5__2).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23>(ref val2, ref this);
							return;
						}
						goto IL_01b5;
					}
					goto IL_01c1;
					IL_01b5:
					flag = !val2.GetResult();
					goto IL_01c1;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CconfigMarkItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CconfigMarkItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonGamePlayPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonGamePlayPanel commonGamePlayPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((WorldMapSecondaryUiLayoutA)commonGamePlayPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__22>(ref val2, ref this);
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
				commonGamePlayPanel._listLayout = new GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>((UUILayoutBase)(object)commonGamePlayPanel.GetVerticalLayout(5), () => new MapVerticalLayoutItem());
				commonGamePlayPanel._progressLayout = new GenericLayout<MapProgressItem, MapProgressItemData>((UUILayoutBase)(object)commonGamePlayPanel.GetVerticalLayout(16), () => new MapProgressItem());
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
	private struct _003CUpdateFlagChallengeItem_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ConfigMarkItem markItem;

		public CommonGamePlayPanel _003C_003E4__this;

		private FlagChallengeStrongholdData _003CstrongholdData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonGamePlayPanel commonGamePlayPanel = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010e;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018d;
				}
				UniTask val2;
				if (!markItem.IsFlagChallengeFlag())
				{
					result = false;
				}
				else
				{
					FlagChallengeData flagChallengeData = FlagChallengeModel.Instance.GetFlagChallengeData(FlagChallengeBattleModel.Instance.ActivityId);
					if (flagChallengeData == null)
					{
						result = false;
					}
					else
					{
						_003CstrongholdData_003E5__2 = flagChallengeData.GetStrongholdDataByMarkId(markItem.MarkId);
						if (_003CstrongholdData_003E5__2 != null)
						{
							if (commonGamePlayPanel.MapMoraleLvItem != null)
							{
								commonGamePlayPanel.MapMoraleLvItem?.SetActive(visibility: true);
								goto IL_0194;
							}
							commonGamePlayPanel.MapMoraleLvItem = new MapMoraleLvItem();
							val2 = commonGamePlayPanel.MapMoraleLvItem.Init(commonGamePlayPanel.GetItem(43), "UiItem_MapTipMorale1");
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateFlagChallengeItem_003Ed__38>(ref val, ref this);
								return;
							}
							goto IL_010e;
						}
						result = false;
					}
				}
				goto end_IL_000e;
				IL_010e:
				val.GetResult();
				commonGamePlayPanel.MapMoraleWarnItem = new MapMoraleWarnItem();
				val2 = commonGamePlayPanel.MapMoraleWarnItem.Init(commonGamePlayPanel.GetItem(44));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateFlagChallengeItem_003Ed__38>(ref val, ref this);
					return;
				}
				goto IL_018d;
				IL_0194:
				commonGamePlayPanel.MapMoraleLvItem?.UpdateData(_003CstrongholdData_003E5__2.GetMapFlagChallengeLvItemData());
				bool flag = _003CstrongholdData_003E5__2.IsLowLevel();
				commonGamePlayPanel.MapMoraleWarnItem?.SetActive(flag);
				if (flag)
				{
					commonGamePlayPanel.MapMoraleWarnItem?.UpdateTitle("Morale_32_MapIcon_LowLv_Tip");
				}
				UUIItem? item = commonGamePlayPanel.GetItem(25);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIText? text = commonGamePlayPanel.GetText(30);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
				bool flag2 = _003CstrongholdData_003E5__2.IsBossStronghold();
				UUIItem? item2 = commonGamePlayPanel.GetItem(45);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				commonGamePlayPanel.UiBgItem?.ShowMoraleBg(flag2);
				WorldMapSecondaryUiLayoutHelper.SetTitleUseChangeColor(commonGamePlayPanel.LayoutContext, flag2);
				result = true;
				goto end_IL_000e;
				IL_018d:
				val.GetResult();
				goto IL_0194;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstrongholdData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstrongholdData_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CUpdateMoraleItem_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ConfigMarkItem markItem;

		public CommonGamePlayPanel _003C_003E4__this;

		private MoraleAreaFlagData _003CflagData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonGamePlayPanel commonGamePlayPanel = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val2;
				Awaiter val;
				bool flag;
				bool uIActive;
				UUIItem? item;
				UUIText? text;
				bool flag2;
				UUIItem? item2;
				switch (num)
				{
				default:
					if (!markItem.IsMoraleFlag())
					{
						result = false;
					}
					else
					{
						_003CflagData_003E5__2 = MoraleModel.Instance.GetFlagDataByMarkId(markItem.MarkId);
						if (_003CflagData_003E5__2 != null)
						{
							if (commonGamePlayPanel.MapMoraleLvItem != null)
							{
								commonGamePlayPanel.MapMoraleLvItem?.SetActive(visibility: true);
								goto IL_017e;
							}
							commonGamePlayPanel.MapMoraleLvItem = new MapMoraleLvItem();
							val2 = commonGamePlayPanel.MapMoraleLvItem.Init(commonGamePlayPanel.GetItem(43));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateMoraleItem_003Ed__32>(ref val, ref this);
								return;
							}
							goto IL_00f8;
						}
						result = false;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f8;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0177;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00f8:
					val.GetResult();
					commonGamePlayPanel.MapMoraleWarnItem = new MapMoraleWarnItem();
					val2 = commonGamePlayPanel.MapMoraleWarnItem.Init(commonGamePlayPanel.GetItem(44));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateMoraleItem_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0177;
					IL_0177:
					val.GetResult();
					goto IL_017e;
					IL_017e:
					commonGamePlayPanel.MapMoraleLvItem?.UpdateData(_003CflagData_003E5__2.GetMapMoraleLvItemData());
					flag = _003CflagData_003E5__2.IsLowMoraleLv();
					commonGamePlayPanel.MapMoraleWarnItem?.SetActive(flag);
					if (flag)
					{
						commonGamePlayPanel.MapMoraleWarnItem?.UpdateTitle("Morale_title_7");
					}
					uIActive = _003CflagData_003E5__2.HasBoxCanGet();
					item = commonGamePlayPanel.GetItem(25);
					if (item != null)
					{
						item.SetUIActive(uIActive);
					}
					text = commonGamePlayPanel.GetText(30);
					if (text != null)
					{
						text.ShowTextNew("Morale_title_9");
					}
					flag2 = _003CflagData_003E5__2.IsHighDifficultyChallenge();
					item2 = commonGamePlayPanel.GetItem(45);
					if (item2 != null)
					{
						item2.SetUIActive(flag2);
					}
					commonGamePlayPanel.UiBgItem?.ShowMoraleBg(flag2);
					WorldMapSecondaryUiLayoutHelper.SetTitleUseChangeColor(commonGamePlayPanel.LayoutContext, flag2);
					val2 = commonGamePlayPanel.CreateRewardItemBar();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateMoraleItem_003Ed__32>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CflagData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CflagData_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	private const long RED_NAME_PRO_MAX_COUNT = 999999L;

	private SceneGameplayTipGrid? RewardGrid;

	private SceneGameplayTipGrid? FirstRewardGrid;

	private LevelPlayInfo? LevelPlayInfo;

	private Nullable RewardConfig;

	private Nullable FirstRewardConfig;

	private GenericLayout<MapVerticalLayoutItem, IMapSubViewListItemData>? _listLayout;

	private GenericLayout<MapProgressItem, MapProgressItemData>? _progressLayout;

	public MapMoraleLvItem? MapMoraleLvItem { get; set; }

	public MapMoraleWarnItem? MapMoraleWarnItem { get; set; }

	public RewardItemBar? RewardsView { get; set; }

	public override string GetResourceId()
	{
		return "UiItem_GeneralPanel_Prefab";
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__22))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23))]
	protected override UniTask OnBeforeShowWorldMapSecondaryUiAsync(params object[] param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowWorldMapSecondaryUiAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void SetupWorldMapSecondaryUiLayout()
	{
		base.SetupWorldMapSecondaryUiLayout();
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		SetPanelItemLayoutActive(active: false);
	}

	private void SetPanelItemLayoutActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(active);
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length != 0 && param[0] is ConfigMarkItem configMarkItem)
		{
			LayoutContext.MarkItem = configMarkItem;
			UpdateEnableFastMoveLayout();
			UpdateMultiMap();
			WorldMapSecondaryUiLayoutHelper.UpdateIconAndTitle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateAreaTxtByConfigMarkItem(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDesc(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateConfirmButtonTextWithFastMoveStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateTrackButtonTextWithTrackStyle(LayoutContext);
			WorldMapSecondaryUiLayoutHelper.UpdateDownStateIcon(LayoutContext);
			UpdateTopRightIconActive();
			if (!UpdateDeliveryPropLayout())
			{
				UpdateMoraleFlagReward(configMarkItem);
			}
			MapMark value = configMarkItem.MarkConfig.Value;
			if (value.RelativeType == 1)
			{
				RefreshRewardItemBar(configMarkItem);
			}
			RefreshListLayout(configMarkItem);
		}
	}

	private void RefreshListLayout(ConfigMarkItem markItem)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		bool flag = markItem.IsRedNameProGameplay();
		List<IMapSubViewListItemData> list = (flag ? GetRedNameProLayoutData() : new List<IMapSubViewListItemData>());
		List<MapProgressItemData> list2 = (flag ? new List<MapProgressItemData>() : GetTreasureChestRows(markItem.MarkConfig.Value));
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(list.Count > 0 || list2.Count > 0);
		}
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(5);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(list.Count > 0);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(16);
		if (verticalLayout2 != null)
		{
			((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(list2.Count > 0);
		}
		_listLayout?.RefreshByData(list);
		_progressLayout?.RefreshByData(list2);
	}

	private List<MapProgressItemData> GetTreasureChestRows(MapMark markConfig)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int[] treasureChestCountTargetArray = markConfig.GetTreasureChestCountTargetArray();
		if (treasureChestCountTargetArray.Length < 2)
		{
			return new List<MapProgressItemData>();
		}
		TreasureChestCountTargetType targetType = (TreasureChestCountTargetType)treasureChestCountTargetArray[0];
		List<TreasureChestStatType> list = new List<TreasureChestStatType>();
		Dictionary<TreasureChestStatType, (int, int)> dictionary = new Dictionary<TreasureChestStatType, (int, int)>();
		for (int i = 1; i < treasureChestCountTargetArray.Length; i++)
		{
			List<TreasureChestCountData> treasureChestCountList = MapModel.Instance.GetTreasureChestCountList(targetType, treasureChestCountTargetArray[i]);
			if (treasureChestCountList == null)
			{
				continue;
			}
			foreach (TreasureChestCountData item in treasureChestCountList)
			{
				if (!dictionary.TryGetValue(item.StatType, out var value))
				{
					list.Add(item.StatType);
				}
				dictionary[item.StatType] = (value.Item1 + item.CurrentCount, value.Item2 + item.TotalCount);
			}
		}
		List<MapProgressItemData> list2 = new List<MapProgressItemData>(list.Count);
		foreach (TreasureChestStatType item2 in list)
		{
			var (num, num2) = dictionary[item2];
			list2.Add(new MapProgressItemData
			{
				TitleTextId = MapDefine.TreasureChestTitleTextId[item2],
				CountText = $"{num}/{num2}",
				Completed = (num >= num2),
				IconPath = UiResourceConfig.Instance.GetResourcePath(MapDefine.TreasureChestIconResourceId[item2])
			});
		}
		return list2;
	}

	private List<IMapSubViewListItemData> GetRedNameProLayoutData()
	{
		long num = WorldMapConfig.Instance.GetCommonValue("RedNameStartTimestamp");
		long elapsedSeconds = Math.Max(0L, (long)TimeUtil.Instance.GetServerTime() - num);
		int num2 = 1;
		List<IMapSubViewListItemData> list = new List<IMapSubViewListItemData>(num2);
		CollectionsMarshal.SetCount(list, num2);
		Span<IMapSubViewListItemData> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = new MapSubViewListItemData
		{
			LeftTextId = "MapMark_3750004_RedNameProDefeatsNum",
			RightText = CalcRedNameProCount(elapsedSeconds).ToString(),
			ShowBtnHelp = false,
			ShowIcon = false,
			ShowSprite = false,
			ShowScaleIcon = false
		};
		return list;
	}

	private long CalcRedNameProCount(long elapsedSeconds)
	{
		int commonValue = WorldMapConfig.Instance.GetCommonValue("RedNameProBase");
		int commonValue2 = WorldMapConfig.Instance.GetCommonValue("RedNameProPerMinute");
		int commonValue3 = WorldMapConfig.Instance.GetCommonValue("RedNameProInterval");
		IReadOnlyList<int> commonIntArray = WorldMapConfig.Instance.GetCommonIntArray("RedNameProBuckets");
		if (commonIntArray == null || commonIntArray.Count == 0)
		{
			return commonValue;
		}
		long num = elapsedSeconds / 60;
		int num2 = (int)(elapsedSeconds % 60) / commonValue3;
		if (num2 >= commonIntArray.Count)
		{
			num2 = commonIntArray.Count - 1;
		}
		long num3 = 0L;
		for (int i = 0; i <= num2; i++)
		{
			num3 += commonIntArray[i];
		}
		return Math.Min(commonValue + num * commonValue2 + num3, 999999L);
	}

	public void UpdateMoraleFlagReward(ConfigMarkItem markItem)
	{
		if (!markItem.IsMoraleFlag())
		{
			return;
		}
		MoraleAreaFlagData flagDataByMarkId = MoraleModel.Instance.GetFlagDataByMarkId(markItem.MarkId);
		if (flagDataByMarkId == null)
		{
			return;
		}
		int boxRewardId = flagDataByMarkId.Config.BoxRewardId;
		if (boxRewardId > 0)
		{
			SetPanelItemLayoutActive(active: true);
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			RewardsView?.RebuildRewardsByData(GetItemListByDropId(boxRewardId));
			RewardsView?.SetTitleNewTxt("Morale_title_18");
		}
	}

	[AsyncStateMachine(typeof(_003CUpdateMoraleItem_003Ed__32))]
	private UniTask<bool> UpdateMoraleItem(ConfigMarkItem markItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateMoraleItem_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.markItem = markItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateMoraleItem_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetMoraleItemHide()
	{
		WorldMapSecondaryUiLayoutHelper.SetTitleUseChangeColor(LayoutContext, useChangeColor: false);
		UUIItem? item = GetItem(45);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		MapMoraleLvItem?.SetActive(visibility: false);
		MapMoraleWarnItem?.SetActive(visibility: false);
		UiBgItem?.ShowMoraleBg(show: false);
	}

	private void SetNightMareItemHide()
	{
		RewardGrid?.SetUiActive(visibility: false);
		FirstRewardGrid?.SetUiActive(visibility: false);
		SetPanelItemLayoutActive(active: false);
	}

	private bool UpdateNightMareItem(ConfigMarkItem markItem)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!markItem.IsNightMareFlag() && !markItem.IsVisionSettlementFlag())
		{
			return false;
		}
		LevelPlayModel instance = LevelPlayModel.Instance;
		int id;
		MapMark value;
		if (markItem == null)
		{
			id = 0;
		}
		else
		{
			value = markItem.MarkConfig.Value;
			id = value.RelativeId;
		}
		LevelPlayInfo = instance.GetLevelPlayInfo(id);
		if (LevelPlayInfo == null)
		{
			int id2;
			if (markItem == null)
			{
				id2 = 0;
			}
			else
			{
				value = markItem.MarkConfig.Value;
				id2 = value.RelativeId;
			}
			LevelPlayInfo = new LevelPlayInfo(id2);
			LevelPlayInfo.InitConfig();
		}
		InitNightMareRewards(markItem);
		return true;
	}

	public void InitNightMareRewards(ConfigMarkItem markItem)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		var (flag, num, num2, textStringId, textStringId2) = MapHelper.GetDoubleRestAndMaxTimes(markItem);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(20), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
			LguiUtil.Instance.SetLocalTextNew(GetText(42), textStringId2);
			UUIText? text = GetText(42);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(flag);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(42), "Double_reward_tips_02");
		}
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (RewardGrid == null)
		{
			AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
			TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetVerticalLayout(7)).RootUIComp;
			FirstRewardGrid = new SceneGameplayTipGrid();
			FirstRewardGrid.Initialize(LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp)));
			RewardGrid = new SceneGameplayTipGrid();
			RewardGrid.Initialize(LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)TWeakObjectPtr<UUIItem>.op_Implicit(rootUIComp)));
		}
		FirstRewardGrid?.SetBtnPreviewVisible(visible: false);
		Nullable rewardConfig;
		if (markItem != null)
		{
			MapMark value = markItem.MarkConfig.Value;
			_ = value.Reward;
			ExchangeRewardConfig instance = ExchangeRewardConfig.Instance;
			value = markItem.MarkConfig.Value;
			rewardConfig = instance.GetExchangeRewardConfig(value.Reward);
		}
		else
		{
			rewardConfig = null;
		}
		RewardConfig = rewardConfig;
		LevelPlayInfo? levelPlayInfo = LevelPlayInfo;
		Nullable firstRewardConfig;
		if (levelPlayInfo != null)
		{
			_ = levelPlayInfo.FirstRewardId;
			if (true)
			{
				firstRewardConfig = ExchangeRewardConfig.Instance.GetExchangeRewardConfig(LevelPlayInfo.FirstRewardId);
				goto IL_01d7;
			}
		}
		firstRewardConfig = null;
		goto IL_01d7;
		IL_01d7:
		FirstRewardConfig = firstRewardConfig;
		LevelPlayInfo? levelPlayInfo2 = LevelPlayInfo;
		if (levelPlayInfo2 != null && levelPlayInfo2.IsFirstPass)
		{
			UpdateNightMareReward(FirstRewardGrid, null, "");
		}
		else
		{
			UpdateNightMareReward(FirstRewardGrid, FirstRewardConfig, "FirstReward");
		}
		UpdateNightMareReward(RewardGrid, RewardConfig, "ProbReward", flag);
	}

	private void UpdateNightMareReward(SceneGameplayTipGrid? grid, Nullable rewardConfig, string title, bool showDouble = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (grid == null)
		{
			return;
		}
		if (!rewardConfig.HasValue)
		{
			grid.SetUiActive(visibility: false);
			return;
		}
		AdventureGuideConfig instance = AdventureGuideConfig.Instance;
		ExchangeReward value = rewardConfig.Value;
		Dictionary<int, int> nightMareShowReward = instance.GetNightMareShowReward(value.RewardIdCalabash());
		if (nightMareShowReward != null)
		{
			grid.Refresh(nightMareShowReward, title, useNew: false, showGet: false, showDouble);
			grid.SetUiActive(visibility: true);
		}
		else
		{
			grid.SetUiActive(visibility: false);
		}
		SetPanelItemLayoutActive(active: true);
	}

	[AsyncStateMachine(typeof(_003CUpdateFlagChallengeItem_003Ed__38))]
	private UniTask<bool> UpdateFlagChallengeItem(ConfigMarkItem markItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateFlagChallengeItem_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.markItem = markItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateFlagChallengeItem_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRewardItemBar_003Ed__39))]
	public UniTask CreateRewardItemBar()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRewardItemBar_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRewardItemBar_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRewardItemBar(ConfigMarkItem selectedMarkItem)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		MapMark value = selectedMarkItem.MarkConfig.Value;
		int relativeId = value.RelativeId;
		if (LevelPlayModel.Instance.GetLevelPlayConfig(relativeId) == null)
		{
			UUIVerticalLayout? verticalLayout = GetVerticalLayout(7);
			if (verticalLayout != null)
			{
				((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		List<TItem> gameplayDropPreviewItemList = selectedMarkItem.GameplayDropPreviewItemList;
		if (gameplayDropPreviewItemList.Count <= 0)
		{
			UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(7);
			if (verticalLayout2 != null)
			{
				((ULGUIBehaviour)verticalLayout2).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		UUIVerticalLayout? verticalLayout3 = GetVerticalLayout(7);
		if (verticalLayout3 != null)
		{
			((ULGUIBehaviour)verticalLayout3).RootUIComp.Get().SetUIActive(true);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		bool finishRecord = ((selectedMarkItem.GameplayCompleteRewardIds.Count > 0) ? selectedMarkItem.IsGamePlayFinishWithReward : selectedMarkItem.IsAllRewardReceived);
		RewardsView?.RebuildRewardsByLevelRewardData(new CommonLevelPlayPanelRewardData
		{
			FinishRecord = finishRecord,
			ItemList = gameplayDropPreviewItemList
		});
		RewardsView?.SetTitleNewTxt("GameplayMark_Reward_Text");
	}

	protected override void OnBeforeDestroy()
	{
		if (RewardGrid != null)
		{
			AddChild(RewardGrid);
			RewardGrid = null;
		}
		if (FirstRewardGrid != null)
		{
			AddChild(FirstRewardGrid);
			FirstRewardGrid = null;
		}
		RewardConfig = null;
		FirstRewardConfig = null;
		CalabashModel.Instance.ClearOnlyShowData();
		base.OnBeforeDestroy();
	}
}
