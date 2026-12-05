using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGridEvent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGridEvent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGridEvent mapRogueGridEvent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c9;
				}
				if (mapRogueGridEvent.Data != null)
				{
					RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
					if (NoLinq.Contains<int>(value.GetEventDisappearEventTypeBytes(), mapRogueGridEvent.Data.EventType))
					{
						CustomPromise<bool> stopPromise = new CustomPromise<bool>();
						UniTask val2 = mapRogueGridEvent.LevelSequencePlayer.PlaySequenceAsync("EventComplete", stopPromise);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_00c9;
					}
				}
				goto end_IL_000e;
				IL_00c9:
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

	private MapGridData? Data;

	private int EventId = -1;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private const string SPECIAL_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeStar_Start_Color.NS_Fx_LGUI_RouGeStar_Start_Color";

	private const string NORMAL_NIAGARA_PATH = "/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeStar_Start.NS_Fx_LGUI_RouGeStar_Start";

	private const string SPECIAL_SPRITE_PATH = "/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventVfx2.SP_EventVfx2";

	private const string NORMAL_SPRITE_PATH = "/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventVfx1.SP_EventVfx1";

	private const string SPECIAL_NIAGARA_COLOR = "FFFFFFFF";

	private const int STAR_MAX_COUNT = 3;

	private const string LOW_LEVEL_COLOR = "c25757";

	private const string SKIP_LEVEL_COLOR = "5cc35e";

	public readonly Dictionary<int, string> starSpriteMap = new Dictionary<int, string>
	{
		{ 1, "/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventStar1.SP_EventStar1" },
		{ 2, "/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventStar2.SP_EventStar2" },
		{ 3, "/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventStar3.SP_EventStar3" }
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUINiagara)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__14))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(MapGridData data)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		if (EventId == data.GridEventId)
		{
			return;
		}
		Data = data;
		EventId = data.GridEventId;
		Nullable gridEventConfigById = MapRogueConfig.Instance.GetGridEventConfigById(data.GridEventId);
		if (!gridEventConfigById.HasValue)
		{
			return;
		}
		MapRogueConfig instance = MapRogueConfig.Instance;
		RogueResGridEvent value = gridEventConfigById.Value;
		Nullable rogueResEventCueByType = instance.GetRogueResEventCueByType(value.Fx);
		if (rogueResEventCueByType.HasValue)
		{
			RogueResEventCue value2 = rogueResEventCueByType.Value;
			if (value2.IsSpecial)
			{
				SetEventSpecial();
			}
			else
			{
				value2 = rogueResEventCueByType.Value;
				string fxColor = value2.FxColor;
				value2 = rogueResEventCueByType.Value;
				SetEventNormal(fxColor, value2.SpriteColor);
			}
			value2 = rogueResEventCueByType.Value;
			SetTextureShowUntilLoaded(value2.IconPath, GetTexture(1));
			value = gridEventConfigById.Value;
			bool isActive = value.Star > 0;
			value = gridEventConfigById.Value;
			RefreshStar(isActive, value.Star);
			RefreshLv();
		}
	}

	private void SetEventSpecial()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite1 = GetSprite(2);
		UUISprite sprite2 = GetSprite(3);
		UUINiagara uiNiagara = GetUiNiagara(0);
		SetNiagaraSystemByPath("/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeStar_Start_Color.NS_Fx_LGUI_RouGeStar_Start_Color", uiNiagara);
		FKuroCurveLinearColor val = uiNiagara.ColorParameter.Get("Color");
		FColor val2 = FColor.FromHex("FFFFFFFF");
		val.Constant = FLinearColor.FromSRGBColor(ref val2);
		((UUIItem)uiNiagara).SetUIActive(true);
		SetSpriteByPath("/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventVfx2.SP_EventVfx2", sprite1, setSize: false, null, (bool _) =>
		{
			((UUIItem)sprite1).SetUIActive(true);
		});
		SetSpriteByPath("/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventVfx2.SP_EventVfx2", sprite2, setSize: false, null, (bool _) =>
		{
			((UUIItem)sprite2).SetUIActive(true);
		});
	}

	private void SetEventNormal(string fxColor, string spriteColor)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(2);
		UUISprite sprite2 = GetSprite(3);
		UUINiagara uiNiagara = GetUiNiagara(0);
		bool flag = !StringUtils.IsEmpty(fxColor);
		if (flag)
		{
			SetNiagaraSystemByPath("/Game/Aki/Effect/UI/Niagaras/RouGe/NS_Fx_LGUI_RouGeStar_Start.NS_Fx_LGUI_RouGeStar_Start", uiNiagara);
			FKuroCurveLinearColor val = uiNiagara.ColorParameter.Get("Color");
			FColor val2 = FColor.FromHex(fxColor);
			val.Constant = FLinearColor.FromSRGBColor(ref val2);
		}
		((UUIItem)uiNiagara).SetUIActive(flag);
		bool flag2 = !StringUtils.IsEmpty(spriteColor);
		if (flag2)
		{
			SetSpriteByPath("/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventVfx1.SP_EventVfx1", sprite, setSize: false);
			SetSpriteByPath("/Game/Aki/UI/UIResources/UiRogue/Atlas/RogueMap/SP_EventVfx1.SP_EventVfx1", sprite2, setSize: false);
			((UUIItem)sprite).SetColor(FColor.FromHex(spriteColor));
			((UUIItem)sprite2).SetColor(FColor.FromHex(spriteColor));
		}
		((UUIItem)sprite).SetUIActive(flag2);
		((UUIItem)sprite2).SetUIActive(flag2);
	}

	private void RefreshStar(bool isActive, int starNum)
	{
		UUISprite sprite = GetSprite(4);
		if (isActive)
		{
			int key = Math.Min(3, starNum);
			SetSpriteByPath(starSpriteMap[key], sprite, setSize: false);
		}
		((UUIItem)sprite).SetUIActive(isActive);
	}

	private void SetLv(bool isActive, int lv, bool useChangeColor, string changeColor)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		GetItem(5).SetUIActive(isActive);
		if (isActive)
		{
			UUIText? text = GetText(6);
			bool flag = useChangeColor;
			Nullable val = FColor.FromHex(changeColor);
			((UUIItem)text).SetChangeColor(flag, ref val);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "RogueRes_MapPointLvl", new _003C_003Ez__ReadOnlySingleElementList<object>(lv));
		}
	}

	public void RefreshLv(bool bShowLv = true)
	{
		if (Data != null)
		{
			MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
			if (!gameInfo.IsOverEventRecommendLv(Data.GridIndex))
			{
				SetLv((Data.Lv > 0) & bShowLv, Data.Lv, useChangeColor: true, "c25757");
			}
			else if (gameInfo.IsGridCanSkipBattle(Data.GridIndex))
			{
				SetLv((Data.Lv > 0) & bShowLv, Data.Lv, useChangeColor: true, "5cc35e");
			}
			else
			{
				SetLv((Data.Lv > 0) & bShowLv, Data.Lv, useChangeColor: false, "5cc35e");
			}
		}
	}

	public void SetVision(bool bHasVision)
	{
		SetActive(bHasVision);
	}
}
