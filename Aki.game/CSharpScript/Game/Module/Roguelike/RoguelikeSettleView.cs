using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSettleView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	public static class ERoguelikeSettleViewDefine
	{
		public const int QualityPanel = 0;

		public const int RoleSprite = 1;

		public const int TxtRoleName = 2;

		public const int PhantomSprite = 3;

		public const int TxtPhantomName = 4;

		public const int ResultTex = 5;

		public const int ResultTxt = 6;

		public const int TxtTitle = 7;

		public const int TxtDifficulty = 8;

		public const int TxtTime = 9;

		public const int TxtPlayer = 10;

		public const int RecordPanel = 11;

		public const int RecordItem = 12;

		public const int TxtProgress = 13;

		public const int TxtRate = 14;

		public const int RewardPanel = 15;

		public const int RewardItem = 16;

		public const int BtnBack = 17;

		public const int RewardItem2 = 18;

		public const int TextureQualityBg = 19;

		public const int TxtPassTitle = 20;

		public const int TxtPassTime = 21;

		public const int TxtLevelProgress = 22;

		public const int BtnAchieve = 23;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenAchieveViewAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass16_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass16_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						RogueArchiveInfoData rogueArchiveInfoData = new RogueArchiveInfoData();
						if (obj.achieveData != null)
						{
							rogueArchiveInfoData.Update(obj.achieveData);
						}
						RoguelikeAchieveViewInfo viewInfo = new RoguelikeAchieveViewInfo
						{
							Mode = ERoguelikeAchieveViewMode.Archive,
							TempRecordInfo = rogueArchiveInfoData
						};
						UniTask val = RoguelikeController.Instance.OpenRoguelikeAchieveView(viewInfo);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenAchieveViewAsync_003Eb__0_003Ed>(ref val2, ref this);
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

		public RogueArchiveInfo achieveData;

		[AsyncStateMachine(typeof(_003C_003COpenAchieveViewAsync_003Eb__0_003Ed))]
		internal UniTask _003COpenAchieveViewAsync_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenAchieveViewAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenAchieveViewAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSettleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSettleView roguelikeSettleView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0108;
					}
					roguelikeSettleView.SkillPointRewardItem = new RoguelikeSettleCurrencyItem();
					val2 = roguelikeSettleView.SkillPointRewardItem.CreateThenShowByActorAsync(((UActorComponent)roguelikeSettleView.GetItem(18)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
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
				roguelikeSettleView.OutSideRewardItem = new RoguelikeSettleCurrencyItem();
				val2 = roguelikeSettleView.OutSideRewardItem.CreateThenShowByActorAsync(((UActorComponent)roguelikeSettleView.GetItem(16)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0108;
				IL_0108:
				val.GetResult();
				roguelikeSettleView.BtnAchieveItem = new ButtonItem(roguelikeSettleView.GetItem(23));
				roguelikeSettleView.BtnAchieveItem.SetFunction(roguelikeSettleView.OnBtnAchieveClick);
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

	public List<RoguelikeSettleRecordItem> RecordItemList = new List<RoguelikeSettleRecordItem>();

	public RoguelikeSettleCurrencyItem? SkillPointRewardItem;

	public RoguelikeSettleCurrencyItem? OutSideRewardItem;

	private ButtonItem? BtnAchieveItem;

	private bool FirstShowFlag = true;

	protected override void OnRegisterComponent()
	{
		int num = 24;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (17, new Action(OnBtnBackClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (FirstShowFlag)
		{
			FirstShowFlag = false;
			SkillPointRewardItem.StartAnim();
			OutSideRewardItem.StartAnim();
		}
	}

	protected override void OnStart()
	{
		InitBaseInfo();
		EventSystem.Instance.Add<int>(EEventName.RoguelikeArchiveSaved, OnArchiveSaved);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoguelikeArchiveSaved, OnArchiveSaved);
		RecordItemList.ForEach((RoguelikeSettleRecordItem item) =>
		{
			item.Destroy();
		});
		RecordItemList = new List<RoguelikeSettleRecordItem>();
	}

	private void InitBaseInfo()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Invalid comparison between Unknown and I4
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Invalid comparison between Unknown and I4
		RoguelikeResultInfo val = (RoguelikeResultInfo)OpenParam;
		RoleDataBase? roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(val.RoleEntry.ConfigId);
		RoleInfo roleConfig = roguelikeRoleData.GetRoleConfig();
		Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(val.PhantomEntry.ConfigId);
		string timeString = TimeUtil.Instance.GetTimeString(val.TotalCostTime);
		GetText(21).SetText(timeString, true);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), roleConfig.Name);
		string formationRoleCard = roleConfig.FormationRoleCard;
		int roleSkinId = roguelikeRoleData.GetRoleSkinId();
		if (roleSkinId != -1)
		{
			RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
			formationRoleCard = value.FormationRoleCard;
		}
		SetTextureByPath(formationRoleCard, GetTexture(1));
		if (roguePhantomConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(4);
			RoguePokemon value2 = roguePhantomConfig.Value;
			instance.SetLocalTextNew(text, value2.PokemonName);
			value2 = roguePhantomConfig.Value;
			SetTextureByPath(value2.PokemonSettleIcon, GetTexture(3));
		}
		else
		{
			((UUIItem)GetText(4)).SetUIActive(false);
			((UUIItem)GetTexture(3)).SetUIActive(false);
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(val.InstId);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(7);
		InstanceDungeon value3 = config.Value;
		instance2.SetLocalTextNew(text2, value3.MapName);
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text3 = GetText(8);
		value3 = config.Value;
		string textStringId;
		if (value3.DifficultyDescLength <= 0)
		{
			textStringId = "";
		}
		else
		{
			value3 = config.Value;
			textStringId = value3.DifficultyDesc(0);
		}
		instance3.SetLocalTextNew(text3, textStringId);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "RoguelikeSettlePlayerName", new _003C_003Ez__ReadOnlySingleElementList<object>(FunctionModel.Instance.GetPlayerName()));
		string text4 = TimeUtil.Instance.DateFormatString(val.Time);
		GetText(9).SetText(text4, true);
		int num = (int)Math.Floor((double)val.CurLayer / (double)val.MaxLayer * 100.0);
		LguiUtil.Instance.SetLocalTextNew(GetText(13), "RoguelikeSettleProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		UUIItem item = GetItem(0);
		UUITexture texture = GetTexture(19);
		RogueParam value4 = paramConfigBySeasonId.Value;
		if (num >= value4.RoguelikeSettleS)
		{
			item.SetUIActive(true);
			value4 = paramConfigBySeasonId.Value;
			SetTextureByPath(value4.RoguelikeSettleBgS, texture);
		}
		else
		{
			value4 = paramConfigBySeasonId.Value;
			if (num >= value4.RoguelikeSettleA)
			{
				item.SetUIActive(false);
				value4 = paramConfigBySeasonId.Value;
				SetTextureByPath(value4.RoguelikeSettleBgNormal, texture);
			}
			else
			{
				value4 = paramConfigBySeasonId.Value;
				if (num >= value4.RoguelikeSettleB)
				{
					item.SetUIActive(false);
					value4 = paramConfigBySeasonId.Value;
					SetTextureByPath(value4.RoguelikeSettleBgNormal, texture);
				}
				else
				{
					item.SetUIActive(false);
					value4 = paramConfigBySeasonId.Value;
					SetTextureByPath(value4.RoguelikeSettleBgNormal, texture);
				}
			}
		}
		UUITexture texture2 = GetTexture(5);
		int selectHotEntryGroupId = val.SelectHotEntryGroupId;
		Nullable rogueHotEntryGroupConfig = RoguelikeConfig.Instance.GetRogueHotEntryGroupConfig(selectHotEntryGroupId);
		if (rogueHotEntryGroupConfig.HasValue)
		{
			RogueHotEntryGroup value5 = rogueHotEntryGroupConfig.Value;
			SetTextureByPath(value5.SettleIcon, texture2);
			UUIText? text5 = GetText(6);
			value5 = rogueHotEntryGroupConfig.Value;
			((UUIItem)text5).SetColor(FColor.FromHex(value5.SettleTextColor));
			UUIText? text6 = GetText(22);
			value5 = rogueHotEntryGroupConfig.Value;
			((UUIItem)text6).SetColor(FColor.FromHex(value5.SettleTextColor));
			UUIText? text7 = GetText(14);
			value5 = rogueHotEntryGroupConfig.Value;
			text7.SetText((float)value5.Rate / 100f + "%", true);
			value5 = rogueHotEntryGroupConfig.Value;
			switch (value5.SettleAudioState)
			{
			case 1:
				AudioSystem.Instance.SetState("ui_rogue_settle", "settle_s", true);
				break;
			case 2:
				AudioSystem.Instance.SetState("ui_rogue_settle", "settle_a", true);
				break;
			case 3:
				AudioSystem.Instance.SetState("ui_rogue_settle", "settle_b", true);
				break;
			case 4:
				AudioSystem.Instance.SetState("ui_rogue_settle", "settle_c", true);
				break;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(22), "RogueEnd_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { val.CurLayer, val.MaxLayer }));
		UUIItem val2 = LguiUtil.Instance.CopyItem(GetItem(12), (USceneComponent?)(object)GetItem(11));
		UUIItem val3 = LguiUtil.Instance.CopyItem(GetItem(12), (USceneComponent?)(object)GetItem(11));
		int count = 0;
		int count2 = 0;
		int num2 = 0;
		Nullable paramConfigBySeasonId2 = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		foreach (int key in val.Rewards.Keys)
		{
			value4 = paramConfigBySeasonId2.Value;
			if (key == value4.SkillPoint)
			{
				count = val.Rewards[key];
				continue;
			}
			value4 = paramConfigBySeasonId2.Value;
			if (key == value4.TokenItem)
			{
				count2 = val.Rewards[key];
				continue;
			}
			value4 = paramConfigBySeasonId2.Value;
			if (key == value4.InsideCurrency)
			{
				num2 = val.Rewards[key];
			}
		}
		RoguelikeSettleRecordItem roguelikeSettleRecordItem = new RoguelikeSettleRecordItem(ERoguelikeSettleItemType.KillCount, val.KillEnemyCount);
		roguelikeSettleRecordItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(12)).GetOwner());
		RoguelikeSettleRecordItem roguelikeSettleRecordItem2 = new RoguelikeSettleRecordItem(ERoguelikeSettleItemType.TokenCount, val.GetGainCount);
		roguelikeSettleRecordItem2.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner());
		RoguelikeSettleRecordItem roguelikeSettleRecordItem3 = new RoguelikeSettleRecordItem(ERoguelikeSettleItemType.MoneyCount, num2);
		roguelikeSettleRecordItem3.CreateThenShowByActorAsync(((UActorComponent)val3).GetOwner());
		RecordItemList = new List<RoguelikeSettleRecordItem> { roguelikeSettleRecordItem, roguelikeSettleRecordItem2, roguelikeSettleRecordItem3 };
		RoguelikeSettleCurrencyItem? skillPointRewardItem = SkillPointRewardItem;
		value4 = paramConfigBySeasonId2.Value;
		skillPointRewardItem.Refresh(value4.SkillPoint, count, val.Rate);
		RoguelikeSettleCurrencyItem? outSideRewardItem = OutSideRewardItem;
		value4 = paramConfigBySeasonId2.Value;
		outSideRewardItem.Refresh(value4.TokenItem, count2, val.Rate);
		RogueArchiveState rogueArchiveState = val.RogueArchiveState;
		bool flag = (int)rogueArchiveState > 0;
		BtnAchieveItem?.SetUiActive(flag);
		if (flag)
		{
			if ((int)rogueArchiveState == 2)
			{
				BtnAchieveItem?.SetLocalTextNew("Rogue_NormalResult_Saved");
				BtnAchieveItem?.SetEnableClick(state: false);
			}
			else
			{
				BtnAchieveItem?.SetLocalTextNew("Rogue_NormalResult_CanSave");
				BtnAchieveItem?.SetEnableClick(state: true);
			}
		}
	}

	private void OnBtnAchieveClick(int _)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		RoguelikeResultInfo val = (RoguelikeResultInfo)OpenParam;
		if ((int)val.RogueArchiveState == 1)
		{
			OpenAchieveViewAsync(val.RogueArchiveInfo);
		}
	}

	private void OnArchiveSaved(int slotId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((RoguelikeResultInfo)OpenParam).RogueArchiveState = (RogueArchiveState)2;
		BtnAchieveItem?.SetLocalTextNew("Rogue_NormalResult_Saved");
		BtnAchieveItem?.SetEnableClick(state: false);
	}

	private void OnBtnBackClick()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		RoguelikeResultInfo settleData = (RoguelikeResultInfo)OpenParam;
		RogueArchiveState rogueArchiveState = settleData.RogueArchiveState;
		Action<bool> exit = (bool fireEvent) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			if (RoguelikeModel.Instance.CheckInRoguelike())
			{
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action<bool>)((bool _) =>
				{
					if (UiManager.Instance.IsViewShow(ViewInfo.Name))
					{
						CloseMe();
					}
				}));
			}
			else
			{
				CloseMe();
			}
		};
		Action value = () =>
		{
			RoguelikeController.Instance.RoguelikeAchieveGiveUpRequest(exit);
		};
		Action value2 = () =>
		{
			OpenAchieveViewAsync(settleData.RogueArchiveInfo);
		};
		if ((int)rogueArchiveState == 1)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoguelikeGiveUpArchiveConfirm);
			confirmBoxDataNew.FunctionMap[1] = value;
			confirmBoxDataNew.FunctionMap[2] = value2;
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			exit(obj: true);
		}
	}

	private void OpenAchieveViewAsync(RogueArchiveInfo? achieveData)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals2.achieveData = achieveData;
		UniTaskExtensions.Forget(new UiAsyncTask("RoguelikeSettleView.OpenRoguelikeAchieveView", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass16_0._003C_003COpenAchieveViewAsync_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass16_0._003C_003COpenAchieveViewAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass16_0._003C_003COpenAchieveViewAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}).Run());
	}
}
