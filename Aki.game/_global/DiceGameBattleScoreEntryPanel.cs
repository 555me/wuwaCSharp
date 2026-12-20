using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameBattleScoreEntryPanel : UiPanelBase, IGridProxy<DiceGameBattleScoreEntryData>, IGridProxy
{
	private enum EComponents
	{
		BackgroundSprite,
		DiceFaceLayout,
		DiceFaceTemplate,
		ScoreGreenText,
		ScoreRedText,
		AttackScoreText,
		WeatherIconTexture,
		BadgeRoot
	}

	private sealed class BadgeScoreIconPanel : UiPanelBase
	{
		private enum EComponents
		{
			IconTexture,
			OutlineSprite
		}

		private string? IconPath;

		protected override void OnRegisterComponent()
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUITexture));
			num2++;
			span[num2] = (1, typeof(UUISprite));
			ComponentRegisterInfos = list;
		}

		internal void RefreshIcon(string? iconPath, bool isCoreBadge, DiceGameScoreDisplayStyle displayStyle)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			bool flag = !string.IsNullOrEmpty(iconPath);
			SetUiActive(flag);
			bool flag2 = flag & isCoreBadge;
			UUISprite sprite = GetSprite(1);
			((UUIItem)sprite).SetUIActive(flag2);
			if (flag2)
			{
				((UUIItem)sprite).SetColor(DiceGameMatchDefine.GetScoreSourceOutlineColor(displayStyle));
			}
			if (!(IconPath == iconPath))
			{
				IconPath = iconPath;
				UUITexture texture = GetTexture(0);
				((UUITextureBase)texture).SetTexture((UTexture)null);
				if (flag)
				{
					SetTextureByPath(iconPath, texture);
				}
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameBattleScoreEntryPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameBattleScoreEntryPanel diceGameBattleScoreEntryPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIHorizontalLayout horizontalLayout = diceGameBattleScoreEntryPanel.GetHorizontalLayout(1);
					AUIBaseActor gridActor = (AUIBaseActor)((UActorComponent)diceGameBattleScoreEntryPanel.GetItem(2)).GetOwner();
					diceGameBattleScoreEntryPanel.DiceFaces = new GenericLayout<DiceGameScoreSourceItem, DiceGameScoreSourceData>((UUILayoutBase)(object)horizontalLayout, () => new DiceGameScoreSourceItem(), gridActor);
					UniTask val = diceGameBattleScoreEntryPanel.BadgeIconPanel.CreateThenShowByActorAsync(((UActorComponent)diceGameBattleScoreEntryPanel.GetItem(7)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				diceGameBattleScoreEntryPanel.Clear();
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

	private GenericLayout<DiceGameScoreSourceItem, DiceGameScoreSourceData> DiceFaces;

	private readonly BadgeScoreIconPanel BadgeIconPanel = new BadgeScoreIconPanel();

	private string? WeatherIconPath;

	public IScrollViewDelegate? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	public void Refresh(DiceGameBattleScoreEntryData data, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		UUISprite sprite = GetSprite(0);
		((UUIItem)sprite).SetAlpha(1f);
		string scoreEntryBackgroundResourceId = DiceGameMatchDefine.GetScoreEntryBackgroundResourceId(data.DisplayStyle);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(scoreEntryBackgroundResourceId);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
		string amount = ((data.Score > 0) ? $"+{data.Score}" : data.Score.ToString());
		RefreshScoreText(amount, data.DisplayStyle);
		((UUIItem)GetText(5)).SetUIActive(false);
		DiceFaces.GetRootUiItem().SetUIActive(data.FaceSources.Count > 0);
		DiceFaces.RefreshByData(data.FaceSources);
		RefreshWeatherIcon(data.WeatherIcon);
		BadgeIconPanel.RefreshIcon(data.BadgeIcon, data.IsCoreBadge, data.DisplayStyle);
	}

	private void RefreshScoreText(string amount, DiceGameScoreDisplayStyle displayStyle)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = displayStyle == DiceGameScoreDisplayStyle.NpcCurrent;
		UUIText text = GetText(3);
		bool flag2 = displayStyle == DiceGameScoreDisplayStyle.SelfCurrent;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		text.SetText(flag ? string.Empty : amount, true);
		((UUIItem)text).SetUIActive(!flag);
		UUIText text2 = GetText(4);
		bool flag3 = flag;
		val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag3, ref val);
		text2.SetText(flag ? amount : string.Empty, true);
		((UUIItem)text2).SetUIActive(flag);
	}

	private void RefreshWeatherIcon(string? iconPath)
	{
		UUITexture texture = GetTexture(6);
		bool flag = !string.IsNullOrEmpty(iconPath);
		((UUIItem)texture).SetUIActive(flag);
		if (!(WeatherIconPath == iconPath))
		{
			WeatherIconPath = iconPath;
			((UUITextureBase)texture).SetTexture((UTexture)null);
			if (flag)
			{
				SetTextureByPath(iconPath, texture);
			}
		}
	}

	public void Clear()
	{
		UUISprite sprite = GetSprite(0);
		CancelSpriteLoad(sprite);
		((UUIItem)sprite).SetAlpha(0.35f);
		RefreshScoreText(string.Empty, DiceGameScoreDisplayStyle.History);
		((UUIItem)GetText(3)).SetUIActive(false);
		((UUIItem)GetText(5)).SetUIActive(false);
		DiceFaces.GetRootUiItem().SetUIActive(false);
		DiceFaces.RefreshByData(Array.Empty<DiceGameScoreSourceData>());
		RefreshWeatherIcon(null);
		BadgeIconPanel.RefreshIcon(null, isCoreBadge: false, DiceGameScoreDisplayStyle.History);
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(DiceGameBattleScoreEntryData data, int gridIndex)
	{
		return gridIndex;
	}
}
