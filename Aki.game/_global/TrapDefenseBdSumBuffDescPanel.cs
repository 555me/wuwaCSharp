using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseBdSumBuffDescPanel : UiPanelBase
{
	private class EChildType
	{
		public const int ItemSwitchComponent = 0;

		public const int TextureBgQualityLight = 1;

		public const int TextureIconQualityLight = 2;

		public const int TextureIcon = 3;

		public const int ItemStrengthenTips = 4;

		public const int TextTitle = 5;

		public const int TextDesc = 6;

		public const int ItemBdIcon = 7;

		public const int TextureBdIcon = 8;

		public const int SpriteRecommendQualityLight = 9;

		public const int SpriteRecommendQualityLine = 10;

		public const int ToggleRoot = 11;

		public const int ItemRecommendEffectBlue = 12;

		public const int ItemRecommendEffectPurple = 13;

		public const int ItemRecommendEffectGold = 14;

		public const int ItemStrengthenEffectPurple = 15;

		public const int ItemStrengthenEffectGold = 16;

		public const int TextureSubIcon = 17;

		public const int ItemRecommendEffectGreen = 18;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdSumBuffDescPanel _003C_003E4__this;

		public UUIItem item;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdSumBuffDescPanel trapDefenseBdSumBuffDescPanel = _003C_003E4__this;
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
						goto IL_00fc;
					}
					val2 = trapDefenseBdSumBuffDescPanel.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val, ref this);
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
				UUIItem val3 = trapDefenseBdSumBuffDescPanel.GetItem(0);
				trapDefenseBdSumBuffDescPanel.SwitchComponent = new CommonSwitchItem();
				val2 = trapDefenseBdSumBuffDescPanel.SwitchComponent.CreateByActorAsync(((UActorComponent)val3).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_00fc;
				IL_00fc:
				val.GetResult();
				trapDefenseBdSumBuffDescPanel.SwitchComponent.SetOnStateChangedCallback(trapDefenseBdSumBuffDescPanel.OnClickSwitchStrengthen);
				trapDefenseBdSumBuffDescPanel.GetExtendToggle(11).CanExecuteChange.Bind((Func<bool>)trapDefenseBdSumBuffDescPanel.CanExecuteChange);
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
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdSumBuffDescPanel _003C_003E4__this;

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
			TrapDefenseBdSumBuffDescPanel trapDefenseBdSumBuffDescPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)trapDefenseBdSumBuffDescPanel).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	public TrapDefenseBdBuffData BdBuffData;

	public CommonSwitchItem SwitchComponent;

	public Action<bool, TrapDefenseBdBuffData> SwitchStrengthenCallback;

	public Action<TrapDefenseBdBuffData> OnSelectCallback;

	public Func<bool> OnCanClickCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__6))]
	public UniTask Init(UUIItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeCreate()
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (11, new Action<EToggleState>(OnClickToggleRoot));
		BtnBindInfo = list2;
	}

	[Conditional("WITH_EDITOR")]
	private void EditorShowActorLabel()
	{
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(6),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.TrapDefenseBuff
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeShow()
	{
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(11).CanExecuteChange).Unbind();
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(6));
	}

	private void UpdateDataBase(TrapDefenseBdBuffData data, Nullable config = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		BdBuffData = data;
		UpdateBgQuality();
		UpdateBuffConfig(config ?? data.BdBuffConfig);
		UpdateBdIcon();
	}

	private void UpdateBuffConfig(TrapDefenseBdBuff config)
	{
		GetText(5).ShowTextNew(config.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), config.Desc, config.DescArgs());
		SetTextureByPath(config.Icon, GetTexture(3));
		SetTextureByPath(config.SubIcon, GetTexture(17));
	}

	public void UpdateBuffLockShowState()
	{
		GetText(5).ShowTextNew(ETrapDefenseTextKey.BdBuffLockShowName.ToString());
	}

	public void UpdateDataShowMode(TrapDefenseBdBuffData data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		bool isInstance = TrapDefenseModel.Instance.ViewModelBdSum.IsInstance;
		TrapDefenseBdBuff showBdBuffConfig = data.GetShowBdBuffConfig(isInstance);
		UpdateDataBase(data, showBdBuffConfig);
		SetSwitchStrengthenShowState(data.IsCanSwitchStrengthen(isInstance));
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(showBdBuffConfig.Level > 1);
		}
		SetRecommendByType();
		SetStrengthenEffect();
	}

	public void UpdateDataSelectMode(TrapDefenseBdBuffData data)
	{
		UpdateDataBase(data);
		SetSwitchStrengthenShowState(show: false);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetStrengthenEffect();
		UpdateRecommendState();
	}

	public void UpdateDataGetMode(TrapDefenseBdBuffData data)
	{
		UpdateDataBase(data);
		SetSwitchStrengthenShowState(show: false);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(data.IsStrengthenFinish());
		}
		SetRecommendByType();
		SetStrengthenEffect();
	}

	public void UpdateDataStrengthenModeBefore(TrapDefenseBdBuffData data)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UpdateDataBase(data, data.GetStrengthenBeforeConfig());
		SetSwitchStrengthenShowState(show: false);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetRecommendByType();
		SetStrengthenEffect();
	}

	public void UpdateDataStrengthenModeAfter(TrapDefenseBdBuffData data)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UpdateDataBase(data, data.GetStrengthenConfig());
		SetSwitchStrengthenShowState(show: false);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		SetRecommendByType();
		switch (data.Config.Quality)
		{
		case 5:
			SetStrengthenEffect(16);
			break;
		case 4:
			SetStrengthenEffect(15);
			break;
		default:
			SetStrengthenEffect();
			break;
		}
	}

	public void UpdateBdIcon()
	{
		string icon = BdBuffData.GetBelongBdData().Config.Icon;
		SetTextureByPath(icon, GetTexture(8));
	}

	private void UpdateBgQuality()
	{
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(2);
		int quality = BdBuffData.Config.Quality;
		string resId = $"T_TipsQualityTypeLevel{quality}";
		string resId2 = $"T_TermsIconBgLight{quality}";
		SetTextureBgByResId(resId, texture);
		SetTextureBgByResId(resId2, texture2);
	}

	public void SetSelect(bool select)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(11);
		EToggleState val = (EToggleState)(select ? 1 : 0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, false, false, false);
		}
	}

	private int GetRecommendEffectType(int quality)
	{
		return quality switch
		{
			5 => 14, 
			4 => 13, 
			3 => 12, 
			_ => 18, 
		};
	}

	public void SetRecommendByType(int? type = null)
	{
		foreach (int item2 in new List<int> { 18, 12, 13, 14 })
		{
			UUIItem? item = GetItem(item2);
			if (item != null)
			{
				item.SetUIActive(item2 == type);
			}
		}
	}

	public void SetRecommendQualityLight(bool active, int quality)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(9);
		UUISprite sprite2 = GetSprite(10);
		((UUIItem)sprite).SetUIActive(active);
		((UUIItem)sprite2).SetUIActive(active);
		if (active)
		{
			string text = "#A0FFB2FF";
			switch (quality)
			{
			case 5:
				text = "#FFDD56FF";
				break;
			case 4:
				text = "#FE69FFFF";
				break;
			case 3:
				text = "#8DF7FFFF";
				break;
			}
			((UUIItem)sprite).SetColor(FColor.FromHex(text));
			((UUIItem)sprite2).SetColor(FColor.FromHex(text));
		}
	}

	public void SetStrengthenEffect(int? type = null)
	{
		foreach (int item in new List<int> { 15, 16 })
		{
			GetItem(item).SetUIActive(item == type);
		}
	}

	public void SetTextureBgByResId(string resId, UUITexture uiTexture)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetTextureByPath(resourcePath, uiTexture);
	}

	public void SetSpriteBgByResId(string resId, UUISprite uiSprite)
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resId);
		SetSpriteByPath(resourcePath, uiSprite, setSize: false);
	}

	public void SetSwitchStrengthenShowState(bool show)
	{
		SwitchComponent.SetActive(show);
		if (show)
		{
			SwitchComponent.SetToggleState(BdBuffData.IsShowStrengthen);
		}
	}

	private void OnClickSwitchStrengthen(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		SwitchStrengthenCallback?.Invoke((int)state == 1, BdBuffData);
	}

	private void OnClickToggleRoot(EToggleState check)
	{
		OnSelectCallback?.Invoke(BdBuffData);
	}

	private bool CanExecuteChange()
	{
		return OnCanClickCallback?.Invoke() ?? false;
	}

	public void UpdateRecommendState()
	{
		bool item = BdBuffData.GetBelongBdData().PreAddedBuffIsActiveNewQuality(1).Item1;
		int quality = BdBuffData.Config.Quality;
		int? recommendByType = (item ? new int?(GetRecommendEffectType(quality)) : ((int?)null));
		SetRecommendByType(recommendByType);
		SetRecommendQualityLight(item, quality);
	}
}
