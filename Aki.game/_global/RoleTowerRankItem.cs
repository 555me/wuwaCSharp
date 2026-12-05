using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RoleTowerRankItem : GridProxyAbstract<RoleTowerRankData>
{
	private static class EChildType
	{
		public const int Item = 0;

		public const int TexRankBg = 1;

		public const int SpriteRankNormal = 2;

		public const int ArtTxtSort = 3;

		public const int TxtSort = 4;

		public const int TxtPlayerName = 5;

		public const int TxtWave = 6;

		public const int PnlNewRecord = 7;

		public const int TxtTime = 8;

		public const int BtnFunc = 9;

		public const int ItemGlowFirst = 10;

		public const int ItemGlowSecond = 11;

		public const int ItemGlowThird = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleTowerRankItem _003C_003E4__this;

		public RoleTowerRankData data;

		public bool isSelected;

		public int gridIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleTowerRankItem roleTowerRankItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					roleTowerRankItem.Refresh(data, isSelected, gridIndex);
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__9>(ref val, ref this);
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

	private RoleTowerRankData? Data;

	public ERoleTowerRankRowMode RowMode;

	public bool CanGetServerReward;

	public Func<bool>? NewRecordTagFilter;

	public Action<RoleTowerRankData>? OnClickFuncCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIArtText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClickFunc)) };
	}

	public override void Refresh(RoleTowerRankData data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool hasRecord = data.PassWave > 0;
		RefreshRankNum(data, hasRecord);
		RefreshDataFields(data, hasRecord);
		RefreshFuncBtn(data, hasRecord);
		RefreshTopGlow(data, hasRecord);
		RefreshSelfHighlight(data);
	}

	private void RefreshSelfHighlight(RoleTowerRankData data)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(RowMode == ERoleTowerRankRowMode.Friend && data.IsSelf);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__9))]
	public override UniTask RefreshAsync(RoleTowerRankData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.isSelected = isSelected;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshRankNum(RoleTowerRankData data, bool hasRecord)
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		UUISprite sprite = GetSprite(2);
		UUIArtText artText = GetArtText(3);
		UUIText text = GetText(4);
		if (!hasRecord)
		{
			bool flag = RowMode == ERoleTowerRankRowMode.SelfServer;
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(flag);
			}
			if (artText != null)
			{
				((UUIItem)artText).SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(flag);
			}
			if (flag)
			{
				SetSelfServerRankText(text, data);
			}
			return;
		}
		if (RowMode == ERoleTowerRankRowMode.SelfServer)
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			if (artText != null)
			{
				((UUIItem)artText).SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			SetSelfServerRankText(text, data);
			return;
		}
		int rank = data.Rank;
		bool flag2 = rank >= 1 && rank <= 3;
		bool flag3 = data.Rank >= 1;
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag2);
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag2);
		}
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(flag3);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag3);
		}
		if (flag2 && texture != null)
		{
			string resourceId = "T_MowingTowerRankBg" + (char)(65 + data.Rank - 1);
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), texture);
		}
		if (flag3)
		{
			if (artText != null)
			{
				artText.SetText(data.Rank.ToString("D2"));
			}
			if (artText != null)
			{
				((UUIItem)artText).SetColor(FColor.FromHex(GetRankArtColorHex(data.Rank)));
			}
		}
		else if (text != null)
		{
			text.SetText(data.Rank.ToString(), true);
		}
	}

	private static string GetRankArtColorHex(int rank)
	{
		return rank switch
		{
			1 => "e6c582", 
			2 => "a0bdc8", 
			3 => "dba3a1", 
			_ => "ced6e1", 
		};
	}

	public static void SetSelfServerRankText(UUIText? txt, RoleTowerRankData? data)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (data == null || data.PassWave <= 0)
		{
			LguiUtil.Instance.SetLocalTextNew(txt, "RoleTowerNotRanked");
			return;
		}
		Nullable paramByActivityId = RoleTowerConfig.Instance.GetParamByActivityId(RoleTowerModel.Instance.ActivityId);
		int num;
		if (!paramByActivityId.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleTowerParam valueOrDefault = paramByActivityId.GetValueOrDefault();
			num = valueOrDefault.MaxRankDisplay;
		}
		int num2 = num;
		if (num2 <= 0 || data.FuzzyPercent <= num2)
		{
			LguiUtil.Instance.SetLocalTextNew(txt, "RoleTowerRankedTop", new _003C_003Ez__ReadOnlySingleElementList<object>(FormatRankPercent(data.FuzzyPercent)));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(txt, "RoleTowerRankedLow", new _003C_003Ez__ReadOnlySingleElementList<object>(FormatRankPercentInt(num2)));
		}
	}

	private static string FormatRankPercentInt(int tenThousandth)
	{
		return $"{(tenThousandth + 99) / 100}%";
	}

	private static string FormatRankPercent(int tenThousandth)
	{
		int num = Math.Max(10, (tenThousandth + 9) / 10);
		return $"{num / 10}.{num % 10}%";
	}

	private void RefreshDataFields(RoleTowerRankData data, bool hasRecord)
	{
		bool flag = RowMode == ERoleTowerRankRowMode.SelfServer;
		bool uIActive = hasRecord | flag;
		string text;
		if (flag && string.IsNullOrEmpty(data.PlayerName))
		{
			text = FunctionModel.Instance.GetPlayerName() ?? "";
		}
		else
		{
			text = ((!string.IsNullOrEmpty(data.Remark)) ? data.Remark : data.PlayerName);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(uIActive);
		}
		UUIText? text4 = GetText(6);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(uIActive);
		}
		UUIText? text5 = GetText(8);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(uIActive);
		}
		bool flag2 = data.IsSelf | flag;
		bool flag3 = data.IsNewRecord || (flag2 && NewRecordTagFilter != null);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive((hasRecord & flag3) && (NewRecordTagFilter?.Invoke() ?? true));
		}
		if (!hasRecord)
		{
			if (flag)
			{
				UUIText? text6 = GetText(6);
				if (text6 != null)
				{
					text6.SetText("-", true);
				}
				UUIText? text7 = GetText(8);
				if (text7 != null)
				{
					text7.SetText("-", true);
				}
			}
		}
		else
		{
			UUIText? text8 = GetText(6);
			if (text8 != null)
			{
				text8.SetText(data.PassWave.ToString(), true);
			}
			UUIText? text9 = GetText(8);
			if (text9 != null)
			{
				text9.SetText(RoleTowerTimeUtil.Format(data.RemainTime), true);
			}
		}
	}

	private void RefreshTopGlow(RoleTowerRankData data, bool hasRecord)
	{
		int num = ((hasRecord && RowMode == ERoleTowerRankRowMode.Friend) ? data.Rank : 0);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(num == 1);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(num == 2);
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(num == 3);
		}
	}

	private void RefreshFuncBtn(RoleTowerRankData data, bool hasRecord)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = (RowMode == ERoleTowerRankRowMode.SelfServer) & hasRecord;
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(uIActive);
			}
		}
	}

	private void OnClickFunc()
	{
		if (Data != null)
		{
			OnClickFuncCallback?.Invoke(Data);
		}
	}
}
